// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum BundleTablet.SlotKind // TypeDefIndex: 372
{
	// Fields
	public int value__; // 0x0
	public const BundleTablet.SlotKind Player = 0;
	public const BundleTablet.SlotKind Item = 1;
	public const BundleTablet.SlotKind Guns = 2;
}

// Namespace: 
[Serializable]
public class BundleTablet.Slot // TypeDefIndex: 373
{
	// Fields
	public string label; // 0x10
	public BundleTablet.SlotKind kind; // 0x18
	[Tooltip("Player: the worn item ids (mask / jacket / hat). Item: the one item id. Guns: one gun skin id per gun, in order.")]
	public string[] ids; // 0x20
	[Tooltip("The item whose store thumbnail is on the slot button.")]
	public string thumbId; // 0x28

	// Methods

	public void .ctor()
	{
		System_String_array *pSVar1;

		this.label = "";
		func_0x026009b8();
		this.kind = 1;
		pSVar1 = func_0x02600adc(string___TypeInfo,0);
		this.ids = pSVar1;
		func_0x026009b8();
		this.thumbId = "";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
private enum BundleTablet.BuyState // TypeDefIndex: 374
{
	// Fields
	public int value__; // 0x0
	public const BundleTablet.BuyState Price = 0;
	public const BundleTablet.BuyState Owned = 1;
	public const BundleTablet.BuyState Buying = 2;
	public const BundleTablet.BuyState Notice = 3;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BundleTablet.<>c // TypeDefIndex: 375
{
	// Fields
	public static readonly BundleTablet.<>c <>9; // 0x0
	public static Predicate<BundleTabletPreview.Spec> <>9__274_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTablet___c_o *this;
		Wardraft_CargoPlane_Shop_BundleTablet___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTablet_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_CargoPlane_Shop_BundleTablet_<>c.__9 = this;
		pWVar4 = Wardraft_CargoPlane_Shop_BundleTablet_<>c_TypeInfo.static_fields;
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

	internal bool <AllSpecs>b__274_0(BundleTabletPreview.Spec s)
	{
		return s == 0x0;
	}
}

// Namespace: Wardraft.CargoPlane.Shop
[DefaultExecutionOrder(1060)]
public sealed class BundleTablet : MonoBehaviour // TypeDefIndex: 376
{
	// Fields
	[Header("Content (the approved copy)")]
	public BundleTabletKind kind; // 0x20
	public BundleDefinition bundle; // 0x28
	[Tooltip("The name on the confirm card: BUY <name>?")]
	public string buyName; // 0x30
	public string eyebrow; // 0x38
	[Tooltip("The big title ('\n' = a second line).")]
	public string title; // 0x40
	[TextArea]
	public string tagLine; // 0x48
	[Tooltip("The small accent line (GORE: who sees the gore).")]
	public string fine; // 0x50
	[Tooltip("Title size in cqw (1 % of the page width).")]
	public float titleSize; // 0x58
	public Color accent; // 0x5C
	public BundleTablet.Slot[] slots; // 0x70
	public BundleTabletMediaSet goreMedia; // 0x78
	[Tooltip("The glass centre: +X right, +Y up the glass, -Z toward the player.")]
	[Header("Parts (builder)")]
	public Transform screen; // 0x80
	public MeshRenderer glass; // 0x88
	public Vector2 screenSize; // 0x90
	public int pageWidth; // 0x98
	public int pageHeight; // 0x9C
	public Material activeMaterial; // 0xA0
	public Material idleMaterial; // 0xA8
	public Material uiMaterial; // 0xB0
	public Material imageMaterial; // 0xB8
	public TMP_FontAsset displayFont; // 0xC0
	public TMP_FontAsset uiFont; // 0xC8
	public Renderer edgeGlow; // 0xD0
	public Renderer rug; // 0xD8
	public AudioSource previewAudio; // 0xE0
	[Header("Rug = the wake zone (the bundle stations' rule)")]
	[Tooltip("The rug's centre in the tablet's local space (on the deck).")]
	public Vector3 rugCenter; // 0xE8
	[Tooltip("The rug size (m): local X (depth, toward the player) x local Z (width).")]
	public Vector2 rugSize; // 0xF4
	public Vector2 rugHeight; // 0xFC
	public float wakeInner; // 0x104
	public float wakeDwell; // 0x108
	public float wakeHeadMax; // 0x10C
	public float wakeMaxSpeed; // 0x110
	public float sleepAfter; // 0x114
	[Tooltip("Within this distance (m, horizontal) the first item is made and shown still on the idle tablet.")]
	public float prewarmDistance; // 0x118
	[Header("Touch (the queue tablet's rule)")]
	public float fingertipRadius; // 0x11C
	[Tooltip("A tip this close to the glass (m, beyond its radius) counts as touching. Small: 2 mm above the glass is NOT a touch.")]
	public float touchSlop; // 0x120
	public float liftHeight; // 0x124
	public float tapCooldown; // 0x128
	[Tooltip("The hover glow shows within this distance of the glass (m).")]
	public float hoverRange; // 0x12C
	[Range(0, 1)]
	public float hapticAmplitude; // 0x130
	public float hapticDuration; // 0x134
	[Tooltip("After a BUY / CONFIRM press, presses are ignored this long (one checkout per press).")]
	public float pressGuard; // 0x138
	public const int HitBuy = 1;
	public const int HitConfirm = 2;
	public const int HitCancel = 3;
	public const int HitPrev = 4;
	public const int HitNext = 5;
	public const int HitStage = 6;
	public const int HitSlot0 = 10;
	public const int HitTile0 = 30;
	public const int HitPad0 = 50;
	private static readonly List<BundleTablet> all; // 0x0
	[CompilerGenerated]
	private static BundleTablet <Active>k__BackingField; // 0x8
	public static BundleTablet ForceNear; // 0x10
	public static Nullable<Vector3> TestTip; // 0x18
	public static Nullable<Vector3> TestTipOther; // 0x28
	public static bool MarketingView; // 0x38
	private static int pageCount; // 0x3C
	private static int lastRenderFrame; // 0x40
	public static bool AlwaysOn; // 0x44
	public static int FarRenderInterval; // 0x48
	public static float FullRateDistance; // 0x4C
	public static float ViewHalfAngle; // 0x50
	public static bool PauseFilmUnlessNearest; // 0x54
	public static int StatsRendersThisSecond; // 0x58
	public static int StatsFarRendersThisSecond; // 0x5C
	public static int StatsPageRendersThisSecond; // 0x60
	public static int StatsVideoFramesThisSecond; // 0x64
	public static int StatsVisible; // 0x68
	private static int statRenders; // 0x6C
	private static int statFar; // 0x70
	private static int statPages; // 0x74
	private static long statVideoBase; // 0x78
	public static bool LogStats; // 0x80
	private static int viewFrame; // 0x84
	private static BundleTablet nearestFull; // 0x88
	private static float statT0; // 0x90
	private bool inView; // 0x13C
	private int order; // 0x140
	private bool farPictureDone; // 0x144
	public static int FarRenderEvery; // 0x94
	public static bool LegacyV58Far; // 0x98
	private static BundleTablet farPick; // 0xA0
	private int lastPreviewFrame; // 0x148
	public static bool FilmOnlyClose; // 0xA8
	private BundleTabletCanvas canvas; // 0x150
	private BundleTabletPreview preview; // 0x158
	private BundleTabletFilm film; // 0x160
	private MaterialPropertyBlock mpb; // 0x168
	private MaterialPropertyBlock glowMpb; // 0x170
	[TupleElementNames(new[] { "r", "id" })]
	private readonly List<ValueTuple<Rect, int>> hits; // 0x178
	private readonly Dictionary<string, BundleTabletPreview.Spec> specs; // 0x180
	private BundleTablet.BuyState buyState; // 0x188
	private string noticeText; // 0x190
	private float noticeUntil; // 0x198
	private float lastBuyPress; // 0x19C
	private float stampAt; // 0x1A0
	private float pressedAt; // 0x1A4
	private float padHitAt; // 0x1A8
	private float asleepSince; // 0x1AC
	private int pressedId; // 0x1B0
	private int padHit; // 0x1B4
	private bool confirmOpen; // 0x1B8
	private bool buying; // 0x1B9
	private bool hintShown; // 0x1BA
	private bool dirty; // 0x1BB
	private bool owned; // 0x1BC
	private bool ownedSeen; // 0x1BD
	private bool prewarmed; // 0x1BE
	private bool animating; // 0x1BF
	private string shownPrice; // 0x1C0
	private float nextPoll; // 0x1C8
	private int sel; // 0x1CC
	private int gunIndex; // 0x1D0
	private int goreTile; // 0x1D4
	private bool touching; // 0x1D8
	private bool armed; // 0x1D9
	private bool dragging; // 0x1DA
	private readonly bool[] cameFromBehind; // 0x1E0
	private readonly bool[] nearSide; // 0x1E8
	private readonly float[] lastAbove; // 0x1F0
	private int touchSide; // 0x1F8
	private int pressSide; // 0x1FC
	private float lastTap; // 0x200
	private Vector2 lastPx; // 0x204
	private float hoverStrength; // 0x20C
	private Vector2 hoverUv; // 0x210
	private Vector2 touchUv; // 0x218
	private float touchAt; // 0x220
	private float rippleAt; // 0x224
	private Vector2 rippleUv; // 0x228
	private Rect flashRect; // 0x230
	private float flashAt; // 0x240
	private float kickAt; // 0x244
	private Rect stageRect; // 0x248
	private Rect heroRect; // 0x258
	private Rect buyRect; // 0x268
	private Rect blinkRect; // 0x278
	private Rect progRect; // 0x288
	private bool buyShine; // 0x298
	private int filmVersion; // 0x29C
	[CompilerGenerated]
	private bool <Near>k__BackingField; // 0x2A0
	[CompilerGenerated]
	private int <Purchases>k__BackingField; // 0x2A4
	[CompilerGenerated]
	private int <Taps>k__BackingField; // 0x2A8
	[CompilerGenerated]
	private int <PageRenders>k__BackingField; // 0x2AC
	private static readonly List<BundleTablet> comingSoonAll; // 0xB0
	private static BundleTabletCanvas comingSoonCanvas; // 0xB8
	private static int comingSoonUsers; // 0xC0
	private bool usesSharedCanvas; // 0x2B0
	[CompilerGenerated]
	private static int <ComingSoonPageRenders>k__BackingField; // 0xC4
	public const float LoadHoldMaxSeconds = 8;
	private static float holdSince; // 0xC8
	private static bool holdAdded; // 0xCC
	[CompilerGenerated]
	private static int <LoadHoldTimeouts>k__BackingField; // 0xD0
	private bool filmHad; // 0x2B1
	[Tooltip("(fixes_1125) metres past the rug edge the head may go before the tablet turns off (no flicker on the edge)")]
	public float edgeHysteresis; // 0x2B4
	public const float PowerOnSeconds = 0.42;
	public const float PowerOffSeconds = 0.3;
	private float bootOnAt; // 0x2B8
	private float bootOffAt; // 0x2BC
	private float finishSleepAt; // 0x2C0
	private float nextOgPulse; // 0x2C4
	[CompilerGenerated]
	private string <ogCountdownDrawn>k__BackingField; // 0x2C8
	[CompilerGenerated]
	private static int <OgRefusals>k__BackingField; // 0xD4
	private static readonly Color Ink; // 0xD8
	private static readonly Color Mute; // 0xE8
	private static readonly Color Go; // 0xF8
	private static readonly Color GoInk; // 0x108
	private static readonly Color CoinC; // 0x118
	private static readonly Color TagC; // 0x128
	private bool canvasDraw; // 0x2D0
	private bool crowdLogged; // 0x2D1
	private bool crowdWarned; // 0x2D2
	private const float TileW = 9.9;
	private const float TileSide = 6.2;
	private const float TileTop = 0.75;
	private const float TileLabelGap = 0.4;
	private const float TileLabelH = 1.6;
	private const float TileFontMax = 1.5;
	private const float TileLabelPad = 0.25;
	private const float TileFootGap = 1.3;
	private const float TileSpacing = 0;
	private static Texture2D coinTex; // 0x138
	private static bool coinLoaded; // 0x140

	// Properties
	public static IReadOnlyList<BundleTablet> All { get; }
	public static BundleTablet Active { get; set; }
	public bool InView { get; }
	public static BundleTablet FullRateTablet { get; }
	public bool Near { get; set; }
	public bool Owned { get; }
	public bool ConfirmOpen { get; }
	public bool Buying { get; }
	public int Purchases { get; set; }
	public int SelectedSlot { get; }
	public int GunIndex { get; }
	public int GoreTile { get; }
	public string BuyText { get; }
	public int Taps { get; set; }
	public int PageRenders { get; set; }
	public BundleTabletPreview Preview { get; }
	public BundleTabletFilm Film { get; }
	public RenderTexture PageTexture { get; }
	private static float ShaderNow { get; }
	public static IReadOnlyList<BundleTablet> ComingSoonAll { get; }
	public bool IsComingSoon { get; }
	public static int ComingSoonPageRenders { get; set; }
	public bool FirstPictureReady { get; }
	public static int LoadHoldTimeouts { get; set; }
	private bool confirmFading { get; }
	public bool PoweringOn { get; }
	public bool PoweringOff { get; }
	public string ogCountdownDrawn { get; set; }
	public static int OgRefusals { get; set; }
	private bool CleanTiles { get; }

	// Methods

	public static IReadOnlyList<BundleTablet> get_All()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_CargoPlane_Shop_BundleTablet.all;
	}

	[CompilerGenerated]
	public static BundleTablet get_Active()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Active(BundleTablet value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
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

	public bool get_InView()
	{
		return this.inView;
	}

	public static BundleTablet get_FullRateTablet()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
	}

	private static void RefreshView()
	{
		longlong lVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *this;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar9;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar11;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar12;
		longlong lVar13;
		int iVar14;
		Wardraft_CargoPlane_Shop_BundleTablet_o *y;
		int iVar15;
		UnityEngine_Object_o *x_00;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		float fStack_d8;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		UnityEngine_Bounds_o UStack_b8;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar5 = Wardraft_CargoPlane_Shop_BundleTablet.viewFrame;
		iVar4 = UnityEngine_Time.get_frameCount();
		if (iVar5 == iVar4) {
			return;
		}
		iVar5 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
		}
		Wardraft_CargoPlane_Shop_BundleTablet.viewFrame = iVar5;
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (x == null) goto LAB_02714e1c;
			this = UnityEngine_Component.get_transform(x);
		}
		else {
			this = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method_00);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar3) {
			if (this == null) goto LAB_02714e1c;
			UVar25 = UnityEngine_Transform.get_position(this);
			fVar21 = UVar25.z;
			fVar23 = UVar25.y;
			fVar18 = UVar25.x;
		}
		else {
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar10.zeroVector).x;
			fVar23 = (pUVar10.zeroVector).y;
			fVar21 = (pUVar10.zeroVector).z;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar3) {
			if (this == null) {
		LAB_02714e1c:
				ThrowNullReferenceException();
			}
			UVar25 = UnityEngine_Transform.get_forward(this);
			fStack_d0 = UVar25.z;
			fStack_cc = UVar25.y;
			fStack_c8 = UVar25.x;
		}
		else {
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_c8 = (pUVar10.forwardVector).x;
			fStack_cc = (pUVar10.forwardVector).y;
			fStack_d0 = (pUVar10.forwardVector).z;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar6 = &Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
		*ppWVar6 = 0x0;
		func_0x026009b8(ppWVar6,0);
		fVar24 = Wardraft_CargoPlane_Shop_BundleTablet.FullRateDistance;
		iVar4 = 0;
		iVar5 = 0;
		fStack_d8 = 0.6;
		do {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			if (pWVar11.all == null) goto LAB_02714e1c;
			iVar15 = pWVar11.all._size;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			if (iVar15 <= iVar4) {
				pWVar11.farPick = 0x0;
				func_0x026009b8(&pWVar11.farPick,0);
				iVar4 = 0;
				iVar15 = 0x7fffffff;
				break;
			}
			if (pWVar11.all == null) goto LAB_02714e1c;
			pWVar7 =  System_Collections_Generic_List<object>.get_Item(pWVar11.all,iVar4,  Method_System_Collections_Generic_List<BundleTablet>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
			if (!bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(this,null);
				if (pWVar7 == null) goto LAB_02714e1c;
				if (bVar3) {
					pWVar7.inView = true;
					iVar5 = iVar5 + 1;
				}
				else {
					x_00 = pWVar7.glass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar3) {
						if (pWVar7.glass == null) goto LAB_02714e1c;
						UnityEngine_Renderer.get_bounds(&UStack_b8,pWVar7.glass);
						fVar2 = UStack_b8.m_Extents.z;
						fVar22 = UStack_b8.m_Extents.y;
						fVar17 = UStack_b8.m_Extents.x;
						fVar20 = UStack_b8.m_Center.z;
						fVar19 = UStack_b8.m_Center.y;
						fVar16 = UStack_b8.m_Center.x;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar17 = SQRT(fVar17 * fVar17 + fVar22 * fVar22 + fVar2 * fVar2);
					}
					else {
						pUVar8 = pWVar7.screen;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
						if (bVar3) {
							pUVar8 = pWVar7.screen;
						}
						else {
							pUVar8 = UnityEngine_Component.get_transform(pWVar7);
						}
						if (pUVar8 == null) goto LAB_02714e1c;
						UVar25 = UnityEngine_Transform.get_position(pUVar8);
						fVar20 = UVar25.z;
						fVar19 = UVar25.y;
						fVar16 = UVar25.x;
						fVar17 = fStack_d8;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar19 = fVar19 - fVar23;
					fVar16 = fVar16 - fVar18;
					fVar20 = fVar20 - fVar21;
					fVar22 = SQRT(fVar20 * fVar20 + fVar16 * fVar16 + fVar19 * fVar19);
					if (fVar22 <= fVar17 + 0.3) {
						pWVar7.inView = true;
		LAB_027149f8:
						iVar5 = iVar5 + 1;
					}
					else {
						fVar19 = fStack_d0 * (fVar20 / fVar22) + fStack_c8 * (fVar16 / fVar22) + fStack_cc * (fVar19 / fVar22);
						fVar16 = fVar19;
						if (1.0 < fVar19) {
							fVar16 = 1.0;
						}
						if (fVar19 < -1.0) {
							fVar16 = -1.0;
						}
						fVar19 = (float)func_0x05699b20(fVar16);
						fVar17 = fVar17 / fVar22;
						fVar16 = fVar17;
						if (1.0 < fVar17) {
							fVar16 = 1.0;
						}
						if (fVar17 < 0.0) {
							fVar16 = 0.0;
						}
						fVar16 = (float)func_0x05699bc0(fVar16);
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = fVar19 * 57.29578 - fVar16 * 57.29578 < Wardraft_CargoPlane_Shop_BundleTablet.ViewHalfAngle;
						pWVar7.inView = bVar3;
						if (bVar3) goto LAB_027149f8;
					}
					pUVar8 = UnityEngine_Component.get_transform(pWVar7);
					if (pUVar8 == null) goto LAB_02714e1c;
					UVar25 = UnityEngine_Transform.TransformPoint(pUVar8,(pWVar7.rugCenter).x,(pWVar7.rugCenter).y,(pWVar7.rugCenter).z);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar16 = fVar18 - UVar25.x;
					fVar19 = fVar21 - UVar25.z;
					fVar16 = SQRT(fVar19 * fVar19 + fVar16 * fVar16 + 0.0);
					if (pWVar7._Near_k__BackingField != false) {
						fVar16 = 0.0;
					}
					if (fVar16 < fVar24) {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppWVar6 = &Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
						*ppWVar6 = pWVar7;
						func_0x026009b8(ppWVar6,pWVar7);
						fVar24 = fVar16;
					}
				}
			}
			iVar4 = iVar4 + 1;
		} while( true );
		LAB_02714ad0:
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if (pWVar11.all == null) goto LAB_02714e1c;
		iVar14 = pWVar11.all._size;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		}
		if (iVar14 <= iVar4) {
			pWVar7 = pWVar11.farPick;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if ((!bVar3) || ((iVar15 != -0x80000000 && (iVar4 = UnityEngine_Time.get_frameCount(), iVar4 - iVar15 < 0x1f)))) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
				}
				if (0 < Wardraft_CargoPlane_Shop_BundleTablet.FarRenderEvery) {
					iVar4 = UnityEngine_Time.get_frameCount();
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
					}
					iVar15 = Wardraft_CargoPlane_Shop_BundleTablet.FarRenderEvery;
					iVar14 = 0;
					if (iVar15 != 0) {
						iVar14 = iVar4 / iVar15;
					}
					if (iVar4 == iVar14 * iVar15) goto LAB_02714ce0;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
				}
				ppWVar6 = &Wardraft_CargoPlane_Shop_BundleTablet.farPick;
				*ppWVar6 = 0x0;
				func_0x026009b8(ppWVar6,0);
			}
		LAB_02714ce0:
			fVar18 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
			if (pWVar11.statT0 < 0.0) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				}
				pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
				pWVar11.statT0 = fVar18;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
					pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
				}
				pWVar11.statVideoBase = Wardraft_CargoPlane_Shop_BundleTabletFilm.FramesAdvanced;
			}
			if ((pWVar9._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
			}
			pWVar11 = pWVar9.static_fields;
			if (fVar18 - pWVar11.statT0 < 1.0) {
				return;
			}
			if ((pWVar9._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			pWVar11.StatsRendersThisSecond = pWVar11.statRenders;
			pWVar11.StatsFarRendersThisSecond = pWVar11.statFar;
			pWVar11.StatsPageRendersThisSecond = pWVar11.statPages;
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			lVar1 = pWVar11.statVideoBase;
			lVar13 = Wardraft_CargoPlane_Shop_BundleTabletFilm.FramesAdvanced;
			pWVar11.StatsVisible = iVar5;
			pWVar11.statRenders = 0;
			pWVar11.statT0 = fVar18;
			pWVar11.statFar = 0;
			pWVar11.statPages = 0;
			pWVar11.statVideoBase = lVar13;
			pWVar11.StatsVideoFramesThisSecond = (int)lVar13 - (int)lVar1;
			return;
		}
		if (pWVar11.all == null) goto LAB_02714e1c;
		pWVar7 =  System_Collections_Generic_List<object>.get_Item(pWVar11.all,iVar4,  Method_System_Collections_Generic_List<BundleTablet>_get_Item__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (!bVar3) {
			if (pWVar7 == null) goto LAB_02714e1c;
			if ((pWVar7.preview != null) && (pWVar7._Near_k__BackingField == false)) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				y = Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar7,y);
				if (!bVar3) {
					pWVar12 = pWVar7.preview;
					if (pWVar7.inView == false) {
						if (pWVar12 == null) goto LAB_02714e1c;
						if (pWVar12._HasPicture_k__BackingField != false) goto LAB_02714c0c;
					}
					else if (pWVar12 == null) goto LAB_02714e1c;
					if (pWVar12._HasPicture_k__BackingField == false) {
						iVar14 = -0x80000000;
					}
					else {
						iVar14 = pWVar7.lastPreviewFrame;
					}
					if (iVar14 < iVar15) {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppWVar6 = &Wardraft_CargoPlane_Shop_BundleTablet.farPick;
						*ppWVar6 = pWVar7;
						func_0x026009b8(ppWVar6,pWVar7);
						iVar15 = iVar14;
					}
				}
			}
		}
		LAB_02714c0c:
		iVar4 = iVar4 + 1;
		goto LAB_02714ad0;
	}

	private bool PreviewDue(out bool full)
	{
		int iVar1;
		char cVar2;
		int iVar3;
		byte bVar4;
		bool bVar5;
		int iVar6;
		uint uVar7;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar8;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar9;

		*full = true;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if ((pWVar8.AlwaysOn != false) && (this._Near_k__BackingField == false)) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar8 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				cVar2 = pWVar8.LegacyV58Far;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar8 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				}
			}
			else {
				cVar2 = pWVar8.LegacyV58Far;
			}
			if (cVar2 != '\0') {
				if (pWVar8.FarRenderInterval < 1) {
					uVar7 = (uint)this.farPictureDone;
				}
				else {
					if (this.inView == false) {
						return false;
					}
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar8 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					}
					pWVar9 = pWVar8.nearestFull;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(this,pWVar9);
					if (bVar5) {
						return true;
					}
					*full = false;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_CargoPlane_Shop_BundleTablet.FarRenderInterval;
					if (iVar1 < 2) {
						iVar1 = 1;
					}
					iVar6 = UnityEngine_Time.get_frameCount();
					iVar6 = this.order + iVar6;
					iVar3 = 0;
					if (iVar1 != 0) {
						iVar3 = iVar6 / iVar1;
					}
					uVar7 = iVar6 - iVar3 * iVar1;
				}
				return uVar7 == 0;
			}
			pWVar9 = pWVar8.nearestFull;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(this,pWVar9);
			if (!bVar5) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet.farPick;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (this == 0x0 && pWVar9 == null) {
					bVar4 = 1;
				}
				else {
					if (pWVar9 == null) {
						pWVar9 = this;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if (this != null) {
							bVar4 = this == pWVar9;
							goto LAB_05467224;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					bVar4 = FUN_05467298(pWVar9);
					bVar4 = bVar4 ^ 1;
				}
		LAB_05467224:
				return (bool)(bVar4 & 1);
			}
		}
		return true;
	}

	private bool FilmShouldRun()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar2;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar3;
		UnityEngine_Transform_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;

		if (this._Near_k__BackingField == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			if (pWVar2.AlwaysOn != false) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					method = extraout_x1_01;
				}
				if (pWVar2.LegacyV58Far == false) {
					return true;
				}
			}
			__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				x = this.screen;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (__this_00 == null) {
		LAB_02715250:
						ThrowNullReferenceException();
					}
					UVar7 = UnityEngine_Transform.get_position(__this_00);
					if (this.screen == null) goto LAB_02715250;
					UVar8 = UnityEngine_Transform.get_position(this.screen);
					fVar4 = UVar7.x - UVar8.x;
					fVar5 = UVar7.y - UVar8.y;
					fVar6 = UVar7.z - UVar8.z;
					if (fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < 5.76) {
						return true;
					}
				}
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			if ((pWVar2.FilmOnlyClose != false) || (this.inView == false)) {
				return false;
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			if (pWVar2.PauseFilmUnlessNearest != false) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				}
				pWVar3 = pWVar2.nearestFull;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar1) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar3,this);
					if (bVar1) {
						return false;
					}
				}
			}
		}
		return true;
	}

	[CompilerGenerated]
	public bool get_Near()
	{
		return this._Near_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Near(bool value)
	{
		this._Near_k__BackingField = value;
		return;
	}

	public bool get_Owned()
	{
		return this.owned;
	}

	public bool get_ConfirmOpen()
	{
		return this.confirmOpen;
	}

	public bool get_Buying()
	{
		return this.buying;
	}

	[CompilerGenerated]
	public int get_Purchases()
	{
		return this._Purchases_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Purchases(int value)
	{
		this._Purchases_k__BackingField = value;
		return;
	}

	public int get_SelectedSlot()
	{
		return this.sel;
	}

	public int get_GunIndex()
	{
		return this.gunIndex;
	}

	public int get_GoreTile()
	{
		return this.goreTile;
	}

	public string get_BuyText()
	{
		System_String_o **ppSVar1;

		if (this.buyState == 1) {
			ppSVar1 = &"OWNED";
		}
		else if (this.buyState == 3) {
			ppSVar1 = &this.noticeText;
		}
		else {
			ppSVar1 = &this.shownPrice;
		}
		return *ppSVar1;
	}

	[CompilerGenerated]
	public int get_Taps()
	{
		return this._Taps_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Taps(int value)
	{
		this._Taps_k__BackingField = value;
		return;
	}

	public void CancelConfirmForTests()
	{
		System_Boolean_array *pSVar1;

		pSVar1 = this.cameFromBehind;
		if (2 < (uint)pSVar1.Length) {
			pSVar1[2] = false;
			if (this.confirmOpen != false) {
				this.confirmOpen = false;
				this.dirty = true;
			}
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	public int get_PageRenders()
	{
		return this._PageRenders_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PageRenders(int value)
	{
		this._PageRenders_k__BackingField = value;
		return;
	}

	public BundleTabletPreview get_Preview()
	{
		return this.preview;
	}

	public BundleTabletFilm get_Film()
	{
		return this.film;
	}

	public RenderTexture get_PageTexture()
	{
		if (this.canvas != null) {
			return this.canvas.Rt;
		}
		return 0x0;
	}

	private static float get_ShaderNow()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		fVar1 = fVar1 - (float)(int)(fVar1 / 600.0) * 600.0;
		if (fVar1 < 0.0) {
			fVar1 = 0.0;
		}
		return fVar1;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		int iVar2;
		uint uVar3;
		char cVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		System_Collections_Generic_List_BundleTablet__o *pSVar8;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_Shop_BundleTablet_array *pWVar9;

		iVar2 = this.kind;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		if (iVar2 == 5) {
			pSVar7 =  Wardraft_CargoPlane_Shop_BundleTablet.comingSoonAll;
			if (pSVar7 == null) goto LAB_02715544;
			bVar6 = System_Collections_Generic_List<object>.Contains(pSVar7,this,  Method_System_Collections_Generic_List<BundleTablet>_Contains__);
			if (bVar6) {
				return;
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_CargoPlane_Shop_BundleTablet.comingSoonAll;
			pMVar5 = Method_System_Collections_Generic_List<BundleTablet>_Add__;
		}
		else {
			pSVar7 =  Wardraft_CargoPlane_Shop_BundleTablet.all;
			if (pSVar7 == null) goto LAB_02715544;
			bVar6 = System_Collections_Generic_List<object>.Contains(pSVar7,this,  Method_System_Collections_Generic_List<BundleTablet>_Contains__);
			if (bVar6) {
				return;
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_CargoPlane_Shop_BundleTablet.all;
			pMVar5 = Method_System_Collections_Generic_List<BundleTablet>_Add__;
		}
		Method_System_Collections_Generic_List<BundleTablet>_Add__ = pMVar5;
		if (pSVar8 != null) {
			pWVar9 = pSVar8._items;
			pSVar8._version = pSVar8._version + 1;
			if (pWVar9 != null) {
				uVar3 = pSVar8._size;
				if (uVar3 < *(uint *)(pWVar9 + 0x18)) {
					pSVar8._size = uVar3 + 1;
					pWVar9 = pWVar9 + (long)(int)uVar3 * 8 + 0x20;
					*(Wardraft_CargoPlane_Shop_BundleTablet_o **)pWVar9 = this;
				}
				else {
					uVar3 = pSVar8._size;
					FUN_03655e08(pSVar8,uVar3 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pWVar9 = pSVar8._items;
					pSVar8._size = uVar3 + 1;
					pWVar9 = pWVar9 + (long)(int)uVar3 * 8 + 0x20;
					*(Wardraft_CargoPlane_Shop_BundleTablet_o **)pWVar9 = this;
				}
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar9 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar4 = '\x01';
						bVar6 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar6) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar9 >> 0xc & 0x3f);
							cVar4 = ExclusiveMonitorsStatus();
						}
					} while (cVar4 != '\0');
				}
				return;
			}
		}
		LAB_02715544:
		ThrowNullReferenceException();
	}

	public static IReadOnlyList<BundleTablet> get_ComingSoonAll()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_CargoPlane_Shop_BundleTablet.comingSoonAll;
	}

	public bool get_IsComingSoon()
	{
		return this.kind == 5;
	}

	[CompilerGenerated]
	public static int get_ComingSoonPageRenders()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ComingSoonPageRenders(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField = value;
		return;
	}

	private void StartComingSoon()
	{
		UnityEngine_MaterialPropertyBlock_o **ppUVar1;
		int iVar2;
		uint h;
		UnityEngine_Material_o *uiMaterial;
		UnityEngine_Material_o *imageMaterial;
		undefined1 auVar3 [12];
		bool bVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o **ppWVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar7;
		UnityEngine_Renderer_o *pUVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar9;
		System_Collections_Generic_List_ValueTuple_Rect__int___o *pSVar10;
		TMPro_TMP_FontAsset_o *pTVar11;
		UnityEngine_Object_o *pUVar12;
		TMPro_TMP_FontAsset_o **ppTVar13;
		TMPro_TMP_FontAsset_o **ppTVar14;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *pWVar15;
		float value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		undefined8 uVar16;
		float fVar17;

		pUVar5 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar5);
		ppUVar1 = &this.mpb;
		this.mpb = pUVar5;
		func_0x026009b8(ppUVar1,pUVar5);
		pUVar5 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar5);
		this.glowMpb = pUVar5;
		func_0x026009b8(&this.glowMpb,pUVar5);
		ppTVar13 = &this.displayFont;
		pTVar11 = *ppTVar13;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pTVar11,null);
		if (bVar4) {
			pTVar11 = TMPro_TMP_Settings.get_defaultFontAsset();
			*ppTVar13 = pTVar11;
			func_0x026009b8(ppTVar13,pTVar11);
		}
		ppTVar14 = &this.uiFont;
		pTVar11 = *ppTVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(pTVar11,null);
		if (bVar4) {
			*ppTVar14 = *ppTVar13;
			func_0x026009b8(ppTVar14);
		}
		this.usesSharedCanvas = true;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		pWVar9 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		pWVar15 = pWVar9.comingSoonCanvas;
		pWVar9.comingSoonUsers = pWVar9.comingSoonUsers + 1;
		if (pWVar15 == null) {
			iVar2 = this.pageWidth;
			h = this.pageHeight;
			uiMaterial = this.uiMaterial;
			imageMaterial = this.imageMaterial;
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletCanvas_TypeInfo);
			method_00 = (ulong)h;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.ctor(__this_00,iVar2,h,uiMaterial,imageMaterial, (UnityEngine_Vector3_o)ZEXT812(0xc60ca000c53b8000));
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar6 = &Wardraft_CargoPlane_Shop_BundleTablet.comingSoonCanvas;
			*ppWVar6 = __this_00;
			func_0x026009b8(ppWVar6,__this_00);
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		}
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		}
		this.canvas = pWVar7.static_fields.comingSoonCanvas;
		func_0x026009b8(&this.canvas);
		if (pWVar15 == null) {
			Wardraft_CargoPlane_Shop_BundleTablet.Layout(this,true,method_00);
			if (this.canvas == null) goto LAB_02715e44;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Render(this.canvas);
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField = iVar2 + 1;
		}
		pSVar10 = this.hits;
		if (pSVar10 != null) {
			pSVar10._size = 0;
			pSVar10._version = pSVar10._version + 1;
			pUVar12 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (!bVar4) {
		LAB_02715e20:
				pUVar12 = this.edgeGlow;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
				if (!bVar4) {
					if (this.edgeGlow != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.edgeGlow,this.glowMpb);
						if (this.glowMpb != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(this.glowMpb,"_On",1.0);
							pUVar8 = this.edgeGlow;
							if (pUVar8 != null) {
								pUVar5 = this.glowMpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar8,pUVar5);
								return;
							}
						}
					}
					ThrowNullReferenceException();
				}
				return;
			}
			pUVar12 = this.activeMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar4) {
				if (this.glass == null) goto LAB_02715e44;
				UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
			}
			if (this.glass != null) {
				UnityEngine_Renderer.GetPropertyBlock(this.glass,*ppUVar1);
				pWVar15 = this.canvas;
				if ((pWVar15 != null) && (*ppUVar1 != null)) {
					UnityEngine_MaterialPropertyBlock.SetTexture(*ppUVar1,"_MainTex",pWVar15.Rt);
					if (this.mpb != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Style",(float)this.kind);
						if (this.mpb != null) {
							value = -0.5;
							if (3 < this.kind - 6U) {
								value = 0.0;
							}
							UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_UiBias",value);
							if (this.mpb != null) {
								UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_Acc",this.accent);
								if (this.mpb != null) {
									value_00.y = (float)this.pageHeight;
									value_00.x = (float)this.pageWidth;
									value_00.z = 0.0;
									value_00.w = 0.0;
									UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Px",value_00);
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_T",2.0);
										if (*ppUVar1 != null) {
											UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar1,"_Boot", (UnityEngine_Vector4_o)ZEXT816(0xc2c80000c2c80000));
											if (*ppUVar1 != null) {
												UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_StageOn",0.0);
												if (*ppUVar1 != null) {
													UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_PreviewOn",0.0);
													pUVar5 = *ppUVar1;
													if (pUVar5 != null) {
														UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_BuyRect", UnityEngine_Vector4.zeroVector);
														pUVar5 = *ppUVar1;
														if (pUVar5 != null) {
															UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_ProgRect", UnityEngine_Vector4.zeroVector);
															pUVar5 = *ppUVar1;
															if (pUVar5 != null) {
																UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_BlinkRect", UnityEngine_Vector4.zeroVector);
																pUVar5 = *ppUVar1;
																if (pUVar5 != null) {
																	UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_Flash", UnityEngine_Vector4.zeroVector);
																	if (*ppUVar1 != null) {
																		UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_FlashT",-100.0);
																		pUVar5 = *ppUVar1;
																		if (pUVar5 != null) {
																			UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_Hover", UnityEngine_Vector4. zeroVector);
																			pUVar5 = *ppUVar1;
																			if (pUVar5 != null) {
																				UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_Touch", UnityEngine_Vector4. zeroVector);
																				if (*ppUVar1 != null) {
																					auVar3 = ZEXT412(0xc2c80000) << 0x40;
																					value_01.w = 0.0;
																					value_01.x = (float)auVar3._0_4_;
																					uVar16._4_4_ = (float)auVar3._4_4_;
																					register0x00005040 = (float)auVar3._8_4_;
																					UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar1,"_Ripple",value_01);
																					if (this.glass != null) {
																						UnityEngine_Renderer.SetPropertyBlock(this.glass, *ppUVar1);
																						goto LAB_02715e20;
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
		LAB_02715e44:
		ThrowNullReferenceException();
	}

	private void ComingSoonPage(BundleTabletCanvas c, float q)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined1 auVar3 [16];
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o col;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		TMPro_TextMeshPro_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar12;
		undefined4 uVar13;
		TMPro_TMP_FontAsset_o *pTVar14;
		float fVar15;
		int iVar16;
		float x1;
		float in_s6;
		float in_s7;
		float lineSpacing;
		float x0;
		float fVar17;
		float y0;
		UnityEngine_Color_o c_03;

		if (c != null) {
			iVar16 = this.pageHeight;
			x0 = q * 6.0;
			fVar15 = (float)this.pageWidth;
			fVar17 = (float)iVar16 * 0.3;
			x1 = fVar15 - x0;
			c_00.b = 1.0;
			c_00.r = 1.0;
			c_00.g = 1.0;
			c_00.a = 1.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,"COMING",this.displayFont,q * 11.0,x0,fVar17 - q * 12.0,x1,fVar17, c_00,0x202,in_s6,false,in_s7);
			pTVar14 = this.displayFont;
			uVar6 = (this.accent).r;
			uVar7 = (this.accent).g;
			uVar8 = (this.accent).b;
			c_01.b = (float)uVar8;
			c_01.g = (float)uVar7;
			c_01.r = (float)uVar6;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			c_01.a = 1.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,"SOON",pTVar14,q * 11.0,x0,fVar17,x1,q * 12.0 + fVar17,c_01,0x202, in_s6,false,in_s7);
			y0 = q + q + q * 13.0 + fVar17;
			uVar1 = (this.accent).r;
			uVar2 = (this.accent).g;
			c_03.g = (float)uVar2;
			c_03.r = (float)uVar1;
			c_03.b = (this.accent).b;
			lineSpacing = 0.7;
			c_03.a = 0.7;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,fVar15 * 0.5 - q * 14.0,y0,q * 14.0 + fVar15 * 0.5,q * 0.3 + y0,c_03);
			pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			pTVar14 = this.uiFont;
			uVar13 = (pWVar12.Mute).b;
			uVar4 = (pWVar12.Mute).r;
			uVar5 = (pWVar12.Mute).g;
			c_02.g = (float)uVar5;
			c_02.r = (float)uVar4;
			fVar17 = (pWVar12.Mute).a;
			c_02.b = (float)uVar13;
			c_02.a = fVar17;
			__this_00 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,"NEW GEAR IS ON THE WAY",pTVar14,q * 2.4,x0,q * 1.6 + y0,x1,q * 5.2 + y0, c_02,0x202,fVar17,false,lineSpacing);
			uVar9 = (this.accent).r;
			uVar10 = (this.accent).g;
			uVar11 = (this.accent).b;
			col.b = (float)uVar11;
			col.g = (float)uVar10;
			col.r = (float)uVar9;
			col.a = 0.55;
			auVar3._4_4_ = (float)iVar16;
			auVar3._0_4_ = fVar15;
			auVar3._8_8_ = 0;
			Wardraft_CargoPlane_Shop_BundleTablet.Brackets(__this_00,c, (UnityEngine_Rect_o)(auVar3 << 0x40),q,col,pTVar14);
			return;
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		ulonglong uVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *pSVar3;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		ulong uVar5;
		System_Boolean_array *pSVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Transform_o *x;
		float fVar9;
		UnityEngine_Vector3_o position;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		pSVar3 =  Wardraft_CargoPlane_Shop_BundleTablet.comingSoonAll;
		if (pSVar3 != null) {
			System_Collections_Generic_List<object>.Remove(pSVar3,this, Method_System_Collections_Generic_List<BundleTablet>_Remove__);
			pSVar3 =  Wardraft_CargoPlane_Shop_BundleTablet.all;
			if (pSVar3 != null) {
				System_Collections_Generic_List<object>.Remove(pSVar3,this, Method_System_Collections_Generic_List<BundleTablet>_Remove__);
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar7,this);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppWVar4 = &Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
					*ppWVar4 = 0x0;
					func_0x026009b8(ppWVar4,0);
				}
				if (this._Near_k__BackingField == false) {
					return;
				}
				this._Near_k__BackingField = false;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar7,this);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppWVar4 = &Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
					*ppWVar4 = 0x0;
					func_0x026009b8(ppWVar4,0);
				}
				fVar9 = UnityEngine_Time.get_unscaledTime();
				this.asleepSince = fVar9;
				this.confirmOpen = false;
				if ((this.dragging != false) && (this.preview != null)) {
					Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
				}
				pSVar6 = this.cameFromBehind;
				this.dragging = false;
				this.touching = false;
				if (pSVar6 == null) {
		LAB_02716f80:
					ThrowNullReferenceException();
				}
				uVar1 = pSVar6.Length;
				uVar5 = 0;
				do {
					pSVar6[uVar5] = false;
					uVar5 = uVar5 + 1;
				} while (uVar5 != 3);
				this.pressSide = -1;
				this.armed = true;
				this.hoverStrength = 0.0;
				pUVar8 = this.previewAudio;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar2) {
					if (this.previewAudio == null) goto LAB_02716f80;
					UnityEngine_AudioSource.Stop(this.previewAudio);
				}
				this.dirty = true;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar9 = UnityEngine_Time.get_unscaledTime();
					fVar9 = fVar9 - (float)(int)(fVar9 / 600.0) * 600.0;
					if (fVar9 < 0.0) {
						fVar9 = 0.0;
					}
					this.bootOffAt = fVar9;
					fVar9 = UnityEngine_Time.get_unscaledTime();
					x = this.screen;
					this.finishSleepAt = fVar9 + 0.3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if ((bVar2) && (bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(this), bVar2)) {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false)
						{
							if (this.screen == null) goto LAB_02716f80;
							position = UnityEngine_Transform.get_position(this.screen);
							Wardraft_Audio_UiSounds.PlayTabletOff(position);
						}
					}
					bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
					if (!bVar2) {
						this.finishSleepAt = -1.0;
						if (this.preview != null) {
							Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,false);
						}
						if (this.film != null) {
							Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,false);
						}
						pUVar8 = this.glass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
						if (bVar2) {
							pUVar8 = this.idleMaterial;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_00 = 0x0;
							bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar2) {
								method_00 = 0x0;
								UnityEngine_Renderer.set_sharedMaterial(this.glass,this.idleMaterial);
							}
						}
						Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,false,method_00);
						this.dirty = true;
						return;
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_FirstPictureReady()
	{
		bool bVar1;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Texture_o *x;

		if ((this.preview != null) && (this.preview._HasPicture_k__BackingField == false)) {
			return false;
		}
		__this_00 = this.film;
		if (__this_00 != null) {
			x = __this_00._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				bVar1 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_ShowingBlack(__this_00,method_00);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		return true;
	}

	[CompilerGenerated]
	public static int get_LoadHoldTimeouts()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet. _LoadHoldTimeouts_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LoadHoldTimeouts(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		Wardraft_CargoPlane_Shop_BundleTablet._LoadHoldTimeouts_k__BackingField = value;
		return;
	}

	private static bool LoadHold()
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		Il2CppObject *pIVar3;
		System_String_o *message;
		uint uVar4;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar5;
		float fVar6;
		float fVar7;
		float afStack_68 [4];
		UnityEngine_Object_o *pUStack_58;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if (pWVar5.AlwaysOn != false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			if (0.0 <= pWVar5.holdSince) {
				fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
				uVar4 = (Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished;
				if (uVar4 == 0) {
					func_0x02600b6c();
					uVar4 = (Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished;
				}
				fVar7 = Wardraft_CargoPlane_Shop_BundleTablet.holdSince;
				if (uVar4 == 0) {
					func_0x02600b6c();
				}
				if (fVar6 - fVar7 <= 8.0) {
					this =  Wardraft_CargoPlane_Shop_BundleTablet.all;
					System_Collections_Generic_List<object>.GetEnumerator(afStack_68,this,  Method_System_Collections_Generic_List<BundleTablet>_GetEnumerator__);
					SStack_50._index = (int)afStack_68[2];
					SStack_50._version = (int)afStack_68[3];
					SStack_50._current = pUStack_58;
					while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<BundleTablet>_MoveNext__), pIVar3 = SStack_50._current, bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
						if (bVar2) {
							bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar3);
							if ((bVar2) && ((((((long)pIVar3 + 0x150)).monitor != (void *)0x0 && (*(char *)((long)(((long)pIVar3 + 0x150)).monitor + 0x99) == '\0')) || (( (((long)pIVar3 + 0x150)).m_CachedPtr != 0x0 && (bVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture( (((long)pIVar3 + 0x150)).m_CachedPtr), !bVar2)))))) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<BundleTablet>_Dispose__);
								return true;
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<BundleTablet>_Dispose__);
					afStack_68[0] = UnityEngine_Time.get_realtimeSinceStartup();
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					afStack_68[0] = afStack_68[0] - Wardraft_CargoPlane_Shop_BundleTablet.holdSince;
					pIVar3 = func_0x02600b74(float_TypeInfo,afStack_68);
					message = System_String.Format("[BundleTablet] every tablet has its first picture ({0:F1} s after load).",pIVar3);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(message);
				}
				else {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_CargoPlane_Shop_BundleTablet. _LoadHoldTimeouts_k__BackingField;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Shop_BundleTablet. _LoadHoldTimeouts_k__BackingField = iVar1 + 1;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning("[BundleTablet] load hold: not every tablet had its first picture after 8 s; fading in anyway.");
				}
				Wardraft_CargoPlane_Shop_BundleTablet.holdSince = -1.0;
				return false;
			}
		}
		return false;
	}

	private void Start()
	{
		UnityEngine_MaterialPropertyBlock_o **ppUVar1;
		long lVar2;
		int iVar3;
		int h;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_Material_o *pUVar5;
		int iVar6;
		undefined1 auVar7 [12];
		bool bVar8;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o **ppWVar10;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar11;
		UnityEngine_Renderer_o *pUVar12;
		System_Func_bool__o *__this_01;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *pWVar14;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar15;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *specs;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *s;
		System_String_o *pSVar16;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar17;
		uint uVar18;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar19;
		System_Collections_Generic_List_ValueTuple_Rect__int___o *pSVar20;
		TMPro_TMP_FontAsset_o *pTVar21;
		UnityEngine_Object_o *pUVar22;
		TMPro_TMP_FontAsset_o **ppTVar23;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_o *pWVar24;
		UnityEngine_AudioSource_o *source;
		Wardraft_Arsenal_BundleDefinition_o *pWVar25;
		TMPro_TMP_FontAsset_o **ppTVar26;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *pWVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		UnityEngine_Vector2_o heroSize;
		float value;
		undefined8 uVar31;
		UnityEngine_Vector3_o farAway;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		undefined8 uVar32;
		float fVar33;

		if (this.kind != 5) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn != false) {
				fVar28 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
				pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				pWVar19.holdSince = fVar28;
				if (pWVar19.holdAdded == false) {
					if ((pWVar11._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					}
					pWVar19.holdAdded = true;
					__this_01 = func_0x02600c80(System_Func<bool>_TypeInfo);
					System_Func<bool>.ctor(__this_01,0x0, (longlong)Method_Wardraft_CargoPlane_Shop_BundleTablet_LoadHold__, 0x0);
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_LoadingScreen.AddHold(__this_01);
				}
			}
			pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
			ppUVar1 = &this.mpb;
			this.mpb = pUVar9;
			func_0x026009b8(ppUVar1,pUVar9);
			pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
			this.glowMpb = pUVar9;
			func_0x026009b8(&this.glowMpb,pUVar9);
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_CargoPlane_Shop_BundleTablet.pageCount;
			Wardraft_CargoPlane_Shop_BundleTablet.pageCount = iVar6 + 1;
			this.order = iVar6;
			iVar3 = this.pageWidth;
			h = this.pageHeight;
			pUVar4 = this.uiMaterial;
			pUVar5 = this.imageMaterial;
			pWVar27 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletCanvas_TypeInfo);
			farAway.y = -9000.0;
			farAway.x = (float)iVar6 * 4000.0 + 3000.0;
			farAway.z = 0.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.ctor(pWVar27,iVar3,h,pUVar4,pUVar5,farAway);
			this.canvas = pWVar27;
			func_0x026009b8(&this.canvas,pWVar27);
			pWVar27 = this.canvas;
			if (pWVar27 == null) goto LAB_02717cbc;
			pWVar27.SnapText = this.kind - 6U < 4;
			fVar28 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_Cq(pWVar27);
			pWVar27.SnapMaxPx = fVar28 * 2.5;
			ppTVar23 = &this.displayFont;
			pTVar21 = *ppTVar23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pTVar21,null);
			if (bVar8) {
				pTVar21 = TMPro_TMP_Settings.get_defaultFontAsset();
				*ppTVar23 = pTVar21;
				func_0x026009b8(ppTVar23,pTVar21);
			}
			ppTVar26 = &this.uiFont;
			pTVar21 = *ppTVar26;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pTVar21,null);
			if (bVar8) {
				*ppTVar26 = *ppTVar23;
				func_0x026009b8(ppTVar26);
			}
			if (this.kind == 0) {
				pWVar24 = this.goreMedia;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar24,null);
				if (bVar8) {
					pWVar24 = this.goreMedia;
					pUVar13 = UnityEngine_Component.get_transform(this);
					pWVar14 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
					Wardraft_CargoPlane_Shop_BundleTabletFilm.ctor(pWVar14,pWVar24,pUVar13);
					this.film = pWVar14;
					func_0x026009b8(&this.film,pWVar14);
					if (this.film == null) goto LAB_02717cbc;
					Wardraft_CargoPlane_Shop_BundleTabletFilm.SetTile(this.film,0);
				}
			}
			pUVar13 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar17 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (((bVar8) && (this.slots != null)) && (this.slots.Length != 0)) {
				Wardraft_CargoPlane_Shop_BundleTablet.Layout(this,false,pMVar17);
				uVar29 = (this.heroRect).m_Width;
				uVar30 = (this.heroRect).m_Height;
				uVar31._0_4_ = this.pageWidth;
				uVar31._4_4_ = this.pageHeight;
				uVar31 = NEON_scvtf(uVar31,4);
				heroSize.x = (this.screenSize).x * ((float)uVar29 / (float)uVar31);
				heroSize.y = (this.screenSize).y * ((float)uVar30 / (float)((ulong)uVar31 >> 0x20));
				pWVar15 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
				Wardraft_CargoPlane_Shop_BundleTabletPreview.ctor(pWVar15,heroSize);
				this.preview = pWVar15;
				func_0x026009b8(&this.preview,pWVar15);
				pWVar15 = this.preview;
				specs = Wardraft_CargoPlane_Shop_BundleTablet.AllSpecs(this,method_00);
				if (pWVar15 == null) goto LAB_02717cbc;
				pMVar17 = 0x0;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Preload(pWVar15,specs);
				pWVar15 = this.preview;
				s = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,this.sel,pMVar17);
				if (pWVar15 == null) goto LAB_02717cbc;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Select(pWVar15,s);
				this.prewarmed = true;
			}
			Wardraft_Audio_UiSounds.WarmTablet();
			pUVar22 = this.previewAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar8) {
				if (this.previewAudio == null) goto LAB_02717cbc;
				UnityEngine_AudioSource.set_playOnAwake(this.previewAudio,false);
				if (this.previewAudio == null) goto LAB_02717cbc;
				UnityEngine_AudioSource.set_dopplerLevel(this.previewAudio,0.0);
				source = this.previewAudio;
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(source,1);
			}
			pWVar25 = this.bundle;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar25,null);
			if (bVar8) {
				if (this.bundle == null) goto LAB_02717cbc;
				bVar8 = Wardraft_Arsenal_Entitlements.Owns(this.bundle.sku);
				this.owned = bVar8;
				if (bVar8) {
					this.ownedSeen = true;
					pWVar25 = this.bundle;
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_BundleGrants.ApplyUnlessVerified(pWVar25);
					uVar18 = (uint)this.owned;
					pMVar17 = extraout_x1_02;
				}
				else {
					uVar18 = 0;
					pMVar17 = extraout_x1_01;
				}
			}
			else {
				uVar18 = 0;
				this.owned = false;
				pMVar17 = extraout_x1_00;
			}
			this.buyState = uVar18;
			pSVar16 = Wardraft_CargoPlane_Shop_BundleTablet.PriceText(this,pMVar17);
			this.shownPrice = pSVar16;
			func_0x026009b8(&this.shownPrice);
			pUVar22 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar17 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar8) {
				pUVar12 = this.glass;
				pUVar22 = this.idleMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
				if (pUVar12 == null) {
		LAB_02717cbc:
					ThrowNullReferenceException();
				}
				lVar2 = 0xa8;
				if (!bVar8) {
					lVar2 = 0xa0;
				}
				UnityEngine_Renderer.set_sharedMaterial(pUVar12,*(UnityEngine_Material_o **)((long)&this.klass + lVar2));
				if (this.glass == null) goto LAB_02717cbc;
				UnityEngine_Renderer.GetPropertyBlock(this.glass,*ppUVar1);
				pWVar27 = this.canvas;
				if ((pWVar27 == null) || (*ppUVar1 == null)) goto LAB_02717cbc;
				UnityEngine_MaterialPropertyBlock.SetTexture(*ppUVar1,"_MainTex",pWVar27.Rt);
				if (*ppUVar1 == null) goto LAB_02717cbc;
				UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_Style",(float)this.kind);
				if (this.mpb == null) goto LAB_02717cbc;
				fVar28 = -0.5;
				if (3 < this.kind - 6U) {
					fVar28 = 0.0;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_UiBias",fVar28);
				if (this.mpb == null) goto LAB_02717cbc;
				UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_Acc",this.accent);
				if (this.mpb == null) goto LAB_02717cbc;
				value_02.y = (float)this.pageHeight;
				value_02.x = (float)this.pageWidth;
				value_02.z = 0.0;
				value_02.w = 0.0;
				UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Px",value_02);
				if (this.mpb == null) goto LAB_02717cbc;
				UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_T",2.0);
				if (this.glass == null) goto LAB_02717cbc;
				pMVar17 = 0x0;
				UnityEngine_Renderer.SetPropertyBlock(this.glass,*ppUVar1);
			}
			Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,false,pMVar17);
			this.dirty = true;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
				return;
			}
			pUVar22 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar8) {
				pUVar22 = this.activeMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
				if (bVar8) {
					if (this.glass == null) goto LAB_02718580;
					UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
				}
			}
			pUVar22 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar17 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar8) {
				if (this.glass == null) goto LAB_02718580;
				UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
				if (this.mpb == null) goto LAB_02718580;
				UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Boot", (UnityEngine_Vector4_o)ZEXT816(0xc2c80000c2c80000));
				pUVar9 = this.mpb;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar28 = UnityEngine_Time.get_unscaledTime();
				if (pUVar9 == null) goto LAB_02718580;
				fVar28 = fVar28 - (float)(int)(fVar28 / 600.0) * 600.0;
				value = fVar28;
				if (600.0 < fVar28) {
					value = 600.0;
				}
				if (fVar28 < 0.0) {
					value = 0.0;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,"_T",value);
				if (this.glass == null) goto LAB_02718580;
				pMVar17 = 0x0;
				UnityEngine_Renderer.SetPropertyBlock(this.glass,this.mpb);
			}
			if (this.preview != null) {
				pMVar17 = 0x0;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,true);
			}
			pWVar14 = this.film;
			if (pWVar14 != null) {
				pUVar13 = this.screen;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar8) {
					pUVar13 = this.screen;
				}
				else {
					pUVar13 = UnityEngine_Component.get_transform(this);
				}
				Wardraft_CargoPlane_Shop_BundleTabletFilm.UseCloseAudio(pWVar14,pUVar13);
				if (this.film == null) {
		LAB_02718580:
					ThrowNullReferenceException();
				}
				pMVar17 = 0x0;
				Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,true);
			}
			Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,true,pMVar17);
			this.dirty = true;
			return;
		}
		pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
		ppUVar1 = &this.mpb;
		this.mpb = pUVar9;
		func_0x026009b8(ppUVar1,pUVar9);
		pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
		this.glowMpb = pUVar9;
		func_0x026009b8(&this.glowMpb,pUVar9);
		ppTVar23 = &this.displayFont;
		pTVar21 = *ppTVar23;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pTVar21,null);
		if (bVar8) {
			pTVar21 = TMPro_TMP_Settings.get_defaultFontAsset();
			*ppTVar23 = pTVar21;
			func_0x026009b8(ppTVar23,pTVar21);
		}
		ppTVar26 = &this.uiFont;
		pTVar21 = *ppTVar26;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar17 = 0x0;
		bVar8 = UnityEngine_Object.op_Equality(pTVar21,null);
		if (bVar8) {
			*ppTVar26 = *ppTVar23;
			func_0x026009b8(ppTVar26);
		}
		this.usesSharedCanvas = true;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		pWVar27 = pWVar19.comingSoonCanvas;
		pWVar19.comingSoonUsers = pWVar19.comingSoonUsers + 1;
		if (pWVar27 == null) {
			iVar3 = this.pageWidth;
			uVar18 = this.pageHeight;
			pUVar4 = this.uiMaterial;
			pUVar5 = this.imageMaterial;
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletCanvas_TypeInfo);
			pMVar17 = (ulong)uVar18;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.ctor(__this_00,iVar3,uVar18,pUVar4,pUVar5, (UnityEngine_Vector3_o)ZEXT812(0xc60ca000c53b8000));
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar10 = &Wardraft_CargoPlane_Shop_BundleTablet.comingSoonCanvas;
			*ppWVar10 = __this_00;
			func_0x026009b8(ppWVar10,__this_00);
			pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		}
		if ((pWVar11._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar11 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		}
		this.canvas = pWVar11.static_fields.comingSoonCanvas;
		func_0x026009b8(&this.canvas);
		if (pWVar27 == null) {
			Wardraft_CargoPlane_Shop_BundleTablet.Layout(this,true,pMVar17);
			if (this.canvas == null) goto LAB_02715e44;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Render(this.canvas);
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleTablet. _ComingSoonPageRenders_k__BackingField = iVar3 + 1;
		}
		pSVar20 = this.hits;
		if (pSVar20 != null) {
			pSVar20._size = 0;
			pSVar20._version = pSVar20._version + 1;
			pUVar22 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (!bVar8) {
		LAB_02715e20:
				pUVar22 = this.edgeGlow;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(pUVar22,null);
				if (!bVar8) {
					if (this.edgeGlow != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.edgeGlow,this.glowMpb);
						if (this.glowMpb != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(this.glowMpb,"_On",1.0);
							pUVar12 = this.edgeGlow;
							if (pUVar12 != null) {
								pUVar9 = this.glowMpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar12,pUVar9);
								return;
							}
						}
					}
					ThrowNullReferenceException();
				}
				return;
			}
			pUVar22 = this.activeMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar8) {
				if (this.glass == null) goto LAB_02715e44;
				UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
			}
			if (this.glass != null) {
				UnityEngine_Renderer.GetPropertyBlock(this.glass,*ppUVar1);
				pWVar27 = this.canvas;
				if ((pWVar27 != null) && (*ppUVar1 != null)) {
					UnityEngine_MaterialPropertyBlock.SetTexture(*ppUVar1,"_MainTex",pWVar27.Rt);
					if (this.mpb != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Style",(float)this.kind);
						if (this.mpb != null) {
							fVar28 = -0.5;
							if (3 < this.kind - 6U) {
								fVar28 = 0.0;
							}
							UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_UiBias",fVar28);
							if (this.mpb != null) {
								UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_Acc",this.accent);
								if (this.mpb != null) {
									value_00.y = (float)this.pageHeight;
									value_00.x = (float)this.pageWidth;
									value_00.z = 0.0;
									value_00.w = 0.0;
									UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Px",value_00);
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_T",2.0);
										if (*ppUVar1 != null) {
											UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar1,"_Boot", (UnityEngine_Vector4_o)ZEXT816(0xc2c80000c2c80000));
											if (*ppUVar1 != null) {
												UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_StageOn",0.0);
												if (*ppUVar1 != null) {
													UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_PreviewOn",0.0);
													pUVar9 = *ppUVar1;
													if (pUVar9 != null) {
														UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_BuyRect", UnityEngine_Vector4.zeroVector);
														pUVar9 = *ppUVar1;
														if (pUVar9 != null) {
															UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_ProgRect", UnityEngine_Vector4.zeroVector);
															pUVar9 = *ppUVar1;
															if (pUVar9 != null) {
																UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_BlinkRect", UnityEngine_Vector4.zeroVector);
																pUVar9 = *ppUVar1;
																if (pUVar9 != null) {
																	UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_Flash", UnityEngine_Vector4.zeroVector);
																	if (*ppUVar1 != null) {
																		UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar1,"_FlashT",-100.0);
																		pUVar9 = *ppUVar1;
																		if (pUVar9 != null) {
																			UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_Hover", UnityEngine_Vector4. zeroVector);
																			pUVar9 = *ppUVar1;
																			if (pUVar9 != null) {
																				UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_Touch", UnityEngine_Vector4. zeroVector);
																				if (*ppUVar1 != null) {
																					auVar7 = ZEXT412(0xc2c80000) << 0x40;
																					value_01.w = 0.0;
																					value_01.x = (float)auVar7._0_4_;
																					uVar32._4_4_ = (float)auVar7._4_4_;
																					register0x00005040 = (float)auVar7._8_4_;
																					UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar1,"_Ripple",value_01);
																					if (this.glass != null) {
																						UnityEngine_Renderer.SetPropertyBlock(this.glass, *ppUVar1);
																						goto LAB_02715e20;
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
		LAB_02715e44:
		ThrowNullReferenceException();
	}

	private void GoLive()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		float value;

		pUVar2 = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.activeMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (this.glass == null) goto LAB_02718580;
				UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
			}
		}
		pUVar2 = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.glass == null) goto LAB_02718580;
			UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
			if (this.mpb == null) goto LAB_02718580;
			UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Boot",(UnityEngine_Vector4_o)ZEXT816(0xc2c80000c2c80000));
			__this_00 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = UnityEngine_Time.get_unscaledTime();
			if (__this_00 == null) goto LAB_02718580;
			fVar4 = fVar4 - (float)(int)(fVar4 / 600.0) * 600.0;
			value = fVar4;
			if (600.0 < fVar4) {
				value = 600.0;
			}
			if (fVar4 < 0.0) {
				value = 0.0;
			}
			UnityEngine_MaterialPropertyBlock.SetFloat(__this_00,"_T",value);
			if (this.glass == null) goto LAB_02718580;
			method_00 = 0x0;
			UnityEngine_Renderer.SetPropertyBlock(this.glass,this.mpb);
		}
		if (this.preview != null) {
			method_00 = 0x0;
			Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,true);
		}
		__this_01 = this.film;
		if (__this_01 != null) {
			pUVar3 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 = this.screen;
			}
			else {
				pUVar3 = UnityEngine_Component.get_transform(this);
			}
			Wardraft_CargoPlane_Shop_BundleTabletFilm.UseCloseAudio(__this_01,pUVar3);
			if (this.film == null) {
		LAB_02718580:
				ThrowNullReferenceException();
			}
			method_00 = 0x0;
			Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,true);
		}
		Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,true,method_00);
		this.dirty = true;
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		if (this.usesSharedCanvas == false) {
			if (this.canvas != null) {
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Dispose(this.canvas);
			}
			this.canvas = 0x0;
		}
		else {
			this.usesSharedCanvas = false;
			this.canvas = 0x0;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.canvas >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.canvas >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void LateUpdate()
	{
		int H;
		UnityEngine_Rect_o r;
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar3;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *__this_00;
		UnityEngine_RenderTexture_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		UnityEngine_Texture_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Object_o *x_00;
		Wardraft_CargoPlane_Shop_BundleTablet_o *y;
		float value_00;
		UnityEngine_Vector4_o value_01;
		bool abStack_24 [4];

		abStack_24[0] = false;
		if (this._Near_k__BackingField == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
				method = extraout_x1_00;
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
				return;
			}
		}
		if (this.preview == null) {
			return;
		}
		x_00 = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_BundleTablet.RefreshView(pWVar3);
		bVar1 = Wardraft_CargoPlane_Shop_BundleTablet.PreviewDue(this,abStack_24,method_00);
		if (!bVar1) {
			return;
		}
		if (this.preview == null) goto LAB_02718a10;
		Wardraft_CargoPlane_Shop_BundleTabletPreview.Render(this.preview,abStack_24[0]);
		iVar2 = UnityEngine_Time.get_frameCount();
		this.lastPreviewFrame = iVar2;
		if (this._Near_k__BackingField == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			y = Wardraft_CargoPlane_Shop_BundleTablet.nearestFull;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(this,y);
			if (bVar1) goto LAB_02718830;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
			Wardraft_CargoPlane_Shop_BundleTablet.statFar = Wardraft_CargoPlane_Shop_BundleTablet.statFar + 1;
		}
		else {
		LAB_02718830:
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
			Wardraft_CargoPlane_Shop_BundleTablet.statRenders = Wardraft_CargoPlane_Shop_BundleTablet.statRenders + 1;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		}
		if ((pWVar3.static_fields.AlwaysOn != false) && (this._Near_k__BackingField == false)) {
			if (this.preview == null) goto LAB_02718a10;
			if (this.preview._HasPicture_k__BackingField != false) {
				this.farPictureDone = true;
			}
		}
		if (this.glass == null) goto LAB_02718a10;
		UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
		__this_00 = this.preview;
		if (__this_00 == null) goto LAB_02718a10;
		if (__this_00._HasPicture_k__BackingField == false) {
		LAB_027188f0:
			pUVar4 = this.mpb;
			if (pUVar4 == null) goto LAB_02718a10;
			value_00 = 0.0;
		}
		else {
			x = Wardraft_CargoPlane_Shop_BundleTabletPreview.get_Texture(__this_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if ((!bVar1) || (this.confirmOpen != false)) goto LAB_027188f0;
			if (this.preview == null) goto LAB_02718a10;
			pUVar4 = this.mpb;
			value =  Wardraft_CargoPlane_Shop_BundleTabletPreview.get_Texture(this.preview);
			if (pUVar4 == null) goto LAB_02718a10;
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar4,"_PreviewTex",value);
			pUVar4 = this.mpb;
			r = this.heroRect;
			iVar2 = this.pageWidth;
			H = this.pageHeight;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			value_01 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(r,iVar2,H,value);
			if (pUVar4 == null) goto LAB_02718a10;
			UnityEngine_MaterialPropertyBlock.SetVector(pUVar4,"_PreviewRect",value_01);
			pUVar4 = this.mpb;
			if (pUVar4 == null) goto LAB_02718a10;
			value_00 = 1.0;
		}
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,"_PreviewOn",value_00);
		if (this.glass != null) {
			UnityEngine_Renderer.SetPropertyBlock(this.glass,this.mpb);
			return;
		}
		LAB_02718a10:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		UnityEngine_Rect_o UVar3;
		System_String_o *pSVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Wardraft_CargoPlane_Shop_BundleTablet_c *method_00;
		UnityEngine_MeshRenderer_o *pUVar8;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *in_x2;
		MethodInfo *pMVar9;
		UnityEngine_Vector4_StaticFields *pUVar10;
		UnityEngine_Texture_o *pUVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_MaterialPropertyBlock_o *pUVar13;
		float fVar14;
		float fVar15;
		float now;
		float fVar16;
		float fVar17;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector4_o UVar18;
		UnityEngine_Vector4_o value_04;

		if (this.canvas == null) {
			return;
		}
		if (this.usesSharedCanvas != false) {
			return;
		}
		fVar14 = UnityEngine_Time.get_unscaledTime();
		fVar15 = UnityEngine_Time.get_unscaledDeltaTime();
		method_00 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar15 = (float)NEON_fminnm(fVar15,0x3d4ccccd);
		Wardraft_CargoPlane_Shop_BundleTablet.RefreshView(method_00);
		Wardraft_CargoPlane_Shop_BundleTablet.WakeRule(this,now,method_01);
		Wardraft_CargoPlane_Shop_BundleTablet.Poll(this,fVar14,method_02);
		pMVar9 = method_03;
		if (this._Near_k__BackingField != false) {
			Wardraft_CargoPlane_Shop_BundleTablet.Touch(this,fVar15,method_03);
			pMVar9 = extraout_x1;
		}
		if (this.film != null) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar9 = extraout_x1_00;
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
				if (this._Near_k__BackingField != false) {
		LAB_02718bc0:
					if (this.film == null) goto LAB_02718ea0;
					Wardraft_CargoPlane_Shop_BundleTabletFilm.Tick(this.film);
				}
			}
			else {
				bVar5 = Wardraft_CargoPlane_Shop_BundleTablet.FilmShouldRun(this,pMVar9);
				if (this.film == null) goto LAB_02718ea0;
				Wardraft_CargoPlane_Shop_BundleTabletFilm.SetPaused(this.film,(bool)(~bVar5 & 1));
				if ((~bVar5 & 1U) == 0) goto LAB_02718bc0;
			}
			if (this.film == null) goto LAB_02718ea0;
			in_x2 = 0x0;
			Wardraft_CargoPlane_Shop_BundleTabletFilm.SetRugAudio(this.film,this._Near_k__BackingField,fVar15);
		}
		if (this.preview != null) {
			Wardraft_CargoPlane_Shop_BundleTabletPreview.Tick(this.preview,fVar15);
		}
		if (this.film != null) {
			pUVar11 = this.film._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar5 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (this.filmHad != bVar5) {
				if (this.film == null) goto LAB_02718ea0;
				pUVar11 = this.film._Shown_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pUVar11,null);
				this.filmHad = bVar5;
				this.dirty = true;
			}
		}
		if (2.7 <= fVar14 - this.stampAt) {
			if (0.2 <= fVar14 - this.pressedAt) {
				if (0.2 <= fVar14 - this.padHitAt) {
					bVar5 = false;
				}
				else {
					bVar5 = true;
				}
			}
			else {
				bVar5 = true;
			}
			if (this == null) goto LAB_02718ea0;
		}
		else {
			bVar5 = true;
		}
		this.animating = bVar5;
		if ((this.buyState == 3) && (this.noticeUntil < fVar14)) {
			this.dirty = true;
			this.buyState = (uint)this.owned;
		}
		if (this.dirty == false) {
			if (this.animating == false) goto LAB_02718dc4;
			if (this._Near_k__BackingField != false) goto LAB_02718d1c;
		LAB_02718de0:
			if ((0.0 <= this.finishSleepAt) && (fVar14 = UnityEngine_Time.get_unscaledTime(), this.finishSleepAt <= fVar14)) {
				Wardraft_CargoPlane_Shop_BundleTablet.FinishSleep(this,method_05);
			}
		}
		else {
		LAB_02718d1c:
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_CargoPlane_Shop_BundleTablet.lastRenderFrame;
			iVar6 = UnityEngine_Time.get_frameCount();
			if ((iVar7 == iVar6) && (this._Near_k__BackingField == false)) goto LAB_02718de0;
			iVar7 = UnityEngine_Time.get_frameCount();
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
			}
			Wardraft_CargoPlane_Shop_BundleTablet.lastRenderFrame = iVar7;
			this.dirty = false;
			Wardraft_CargoPlane_Shop_BundleTablet.Layout(this,true,in_x2);
			if (this.canvas == null) {
		LAB_02718ea0:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Render(this.canvas);
			this._PageRenders_k__BackingField = this._PageRenders_k__BackingField + 1;
			Wardraft_CargoPlane_Shop_BundleTablet.statPages = Wardraft_CargoPlane_Shop_BundleTablet.statPages + 1;
			Wardraft_CargoPlane_Shop_BundleTablet.ApplyStatic(this,method_04);
		LAB_02718dc4:
			if (this._Near_k__BackingField == false) goto LAB_02718de0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
			if ((this._Near_k__BackingField == false) && (this.finishSleepAt < 0.0)) {
				if (this.film == null) {
					return;
				}
				if (this.film._Version_k__BackingField == this.filmVersion) {
					return;
				}
				pUVar12 = this.glass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pUVar12,null);
				if (bVar5) {
					return;
				}
				if (this.glass == null) goto LAB_02719f44;
				UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
				if ((this.canvas == null) || (this.mpb == null)) goto LAB_02719f44;
				UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_MainTex",this.canvas.Rt);
				if (this.mpb == null) goto LAB_02719f44;
				UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Style",(float)this.kind);
				if (this.mpb == null) goto LAB_02719f44;
				fVar14 = -0.5;
				if (3 < this.kind - 6U) {
					fVar14 = 0.0;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_UiBias",fVar14);
				if (this.mpb == null) goto LAB_02719f44;
				UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_Acc",this.accent);
				if (this.mpb == null) goto LAB_02719f44;
				UVar18.y = (float)this.pageHeight;
				UVar18.x = (float)this.pageWidth;
				UVar18.z = 0.0;
				UVar18.w = 0.0;
				UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Px",UVar18);
				if (this.canvas == null) goto LAB_02719f44;
				pUVar13 = this.mpb;
				fVar14 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_Cq(this.canvas);
				if (pUVar13 == null) goto LAB_02719f44;
				pMVar9 = 0x0;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar13,"_StageRadius",fVar14 * 1.4);
				pUVar13 = this.mpb;
				UVar3 = this.blinkRect;
				iVar7 = this.pageWidth;
				iVar6 = this.pageHeight;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar18 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar7,iVar6,pMVar9);
				if (pUVar13 == null) goto LAB_02719f44;
				pMVar9 = 0x0;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar13,"_BlinkRect",UVar18);
				pSVar4 = "_BuyRect";
				pUVar13 = this.mpb;
				if (this.buyShine == false) {
					pUVar10 = UnityEngine_Vector4_TypeInfo.static_fields;
					fVar14 = (pUVar10.zeroVector).x;
					fVar15 = (pUVar10.zeroVector).y;
					fVar16 = (pUVar10.zeroVector).z;
					fVar17 = (pUVar10.zeroVector).w;
				}
				else {
					UVar3 = this.buyRect;
					iVar7 = this.pageWidth;
					iVar6 = this.pageHeight;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar18 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar7,iVar6,pMVar9);
					fVar17 = UVar18.w;
					fVar16 = UVar18.z;
					fVar15 = UVar18.y;
					fVar14 = UVar18.x;
				}
				if (pUVar13 == null) goto LAB_02719f44;
				value.y = fVar15;
				value.x = fVar14;
				value.w = fVar17;
				value.z = fVar16;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar13,pSVar4,value);
				pSVar4 = "_ProgRect";
				pUVar13 = this.mpb;
				if ((this.kind == 0) && (this.film != null)) {
					pUVar11 = this.film._Shown_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar9 = 0x0;
					bVar5 = UnityEngine_Object.op_Inequality(pUVar11,null);
					if (!bVar5) goto LAB_02719e50;
					UVar3 = this.progRect;
					iVar7 = this.pageWidth;
					iVar6 = this.pageHeight;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar18 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar7,iVar6,pMVar9);
					fVar17 = UVar18.w;
					fVar16 = UVar18.z;
					fVar15 = UVar18.y;
					fVar14 = UVar18.x;
				}
				else {
		LAB_02719e50:
					pUVar10 = UnityEngine_Vector4_TypeInfo.static_fields;
					fVar14 = (pUVar10.zeroVector).x;
					fVar15 = (pUVar10.zeroVector).y;
					fVar16 = (pUVar10.zeroVector).z;
					fVar17 = (pUVar10.zeroVector).w;
				}
				if (pUVar13 == null) {
		LAB_02719f44:
					ThrowNullReferenceException();
				}
				value_00.y = fVar15;
				value_00.x = fVar14;
				value_00.w = fVar17;
				value_00.z = fVar16;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar13,pSVar4,value_00);
				Wardraft_CargoPlane_Shop_BundleTablet.BindFilm(this,method_06);
				pUVar8 = this.glass;
				if (pUVar8 == null) goto LAB_02719f44;
				pUVar13 = this.mpb;
				goto UnityEngine_Renderer__SetPropertyBlock;
			}
		}
		else if ((this.inView == false) && (this._Near_k__BackingField == false)) {
			return;
		}
		pUVar12 = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar5) {
			return;
		}
		if (this.glass != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
			pUVar13 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar14 = UnityEngine_Time.get_unscaledTime();
			if (pUVar13 != null) {
				fVar14 = fVar14 - (float)(int)(fVar14 / 600.0) * 600.0;
				fVar15 = fVar14;
				if (600.0 < fVar14) {
					fVar15 = 600.0;
				}
				fVar16 = 0.0;
				if (fVar14 < 0.0) {
					fVar15 = fVar16;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar13,"_T",fVar15);
				if (this.mpb != null) {
					value_01.z = this.hoverStrength;
					value_01.x = (this.hoverUv).x;
					value_01.y = (this.hoverUv).y;
					value_01.w = 0.0;
					UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Hover",value_01);
					if ((this.touching != false) && (fVar16 = 1.0, this.kind != 3)) {
						fVar16 = 0.0;
					}
					if (this.mpb != null) {
						value_02.z = this.touchAt;
						value_02.w = fVar16;
						value_02.x = (this.touchUv).x;
						value_02.y = (this.touchUv).y;
						UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Touch",value_02);
						if (this.mpb != null) {
							value_03.z = this.rippleAt;
							pMVar9 = 0x0;
							value_03.x = (this.rippleUv).x;
							value_03.y = (this.rippleUv).y;
							value_03.w = 0.0;
							UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Ripple",value_03);
							pUVar13 = this.mpb;
							UVar3 = this.flashRect;
							iVar7 = this.pageWidth;
							iVar6 = this.pageHeight;
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar18 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar7,iVar6,pMVar9);
							if (pUVar13 != null) {
								UnityEngine_MaterialPropertyBlock.SetVector(pUVar13,"_Flash",UVar18);
								if (this.mpb != null) {
									UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_FlashT",this.flashAt);
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Kick",this.kickAt);
										if (this.mpb != null) {
											uVar1 = this.bootOnAt;
											uVar2 = this.bootOffAt;
											value_04.y = (float)uVar2;
											value_04.x = (float)uVar1;
											value_04.z = 0.0;
											value_04.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Boot",value_04);
											if ((this.film != null) && (this.film._Version_k__BackingField != this.filmVersion)) {
												Wardraft_CargoPlane_Shop_BundleTablet.BindFilm(this,method_07);
											}
											pUVar8 = this.glass;
											if (pUVar8 != null) {
												pUVar13 = this.mpb;
		UnityEngine_Renderer__SetPropertyBlock:
												if (pcRam0000000005e1a1c0 == (code *)0x0) {
													pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
												}
												(*pcRam0000000005e1a1c0)(pUVar8,pUVar13);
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
		ThrowNullReferenceException();
	}

	private bool get_confirmFading()
	{
		return false;
	}

	private float HeadDistance()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		MethodInfo *in_x2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		pUVar2 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			if (pUVar2 != null) {
				UVar5 = UnityEngine_Transform.get_position(pUVar2);
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar6 = UnityEngine_Transform.TransformPoint(pUVar2,(this.rugCenter).x,(this.rugCenter).y,(this.rugCenter).z);
					fVar4 = UVar5.x - UVar6.x;
					fVar3 = UVar5.z - UVar6.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return SQRT(fVar3 * fVar3 + fVar4 * fVar4 + 0.0);
				}
			}
			ThrowNullReferenceException();
		}
		return 3.4028235e+38;
	}

	private void WakeRule(float now)
	{
		ulonglong uVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar6;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *specs;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *s;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *pMVar7;
		ulong uVar8;
		System_Boolean_array *pSVar9;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar10;
		UnityEngine_Object_o *pUVar11;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;

		pUVar5 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
		bVar3 = this._Near_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar2) {
			UVar14 = UnityEngine_Transform.get_position(pUVar5);
			if (this._Near_k__BackingField == false) {
				bVar2 = Wardraft_CargoPlane_Shop_BundleTablet.InWakeZone(this,UVar14,method_00);
				bVar2 = bVar3 != false || bVar2;
			}
			else {
				bVar2 = Wardraft_CargoPlane_Shop_BundleTablet.OnRug(this,UVar14,this.edgeHysteresis,method_00);
				bVar2 = bVar3 != false && bVar2;
			}
		}
		else {
			bVar2 = false;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet.ForceNear;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar3) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet.ForceNear;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar12,this);
		}
		if (bVar2 == (this._Near_k__BackingField != false)) {
			return;
		}
		this._Near_k__BackingField = bVar2;
		if (bVar2 == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar12,this);
			if (bVar3) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppWVar4 = &Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
				*ppWVar4 = 0x0;
				func_0x026009b8(ppWVar4,0);
			}
			fVar13 = UnityEngine_Time.get_unscaledTime();
			this.asleepSince = fVar13;
			this.confirmOpen = false;
			if ((this.dragging != false) && (this.preview != null)) {
				Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
			}
			pSVar9 = this.cameFromBehind;
			this.dragging = false;
			this.touching = false;
			if (pSVar9 == null) {
		LAB_02716f80:
				ThrowNullReferenceException();
			}
			uVar1 = pSVar9.Length;
			uVar8 = 0;
			do {
				pSVar9[uVar8] = false;
				uVar8 = uVar8 + 1;
			} while (uVar8 != 3);
			this.pressSide = -1;
			this.armed = true;
			this.hoverStrength = 0.0;
			pUVar11 = this.previewAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar3) {
				if (this.previewAudio == null) goto LAB_02716f80;
				UnityEngine_AudioSource.Stop(this.previewAudio);
			}
			this.dirty = true;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar13 = UnityEngine_Time.get_unscaledTime();
				fVar13 = fVar13 - (float)(int)(fVar13 / 600.0) * 600.0;
				if (fVar13 < 0.0) {
					fVar13 = 0.0;
				}
				this.bootOffAt = fVar13;
				fVar13 = UnityEngine_Time.get_unscaledTime();
				pUVar5 = this.screen;
				this.finishSleepAt = fVar13 + 0.3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if ((bVar3) && (bVar3 = UnityEngine_Behaviour.get_isActiveAndEnabled(this), bVar3)) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
						if (this.screen == null) goto LAB_02716f80;
						UVar14 = UnityEngine_Transform.get_position(this.screen);
						Wardraft_Audio_UiSounds.PlayTabletOff(UVar14);
					}
				}
				bVar3 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
				if (!bVar3) {
					this.finishSleepAt = -1.0;
					if (this.preview != null) {
						Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,false);
					}
					if (this.film != null) {
						Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,false);
					}
					pUVar11 = this.glass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar7 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
					if (bVar3) {
						pUVar11 = this.idleMaterial;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar7 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
						if (bVar3) {
							pMVar7 = 0x0;
							UnityEngine_Renderer.set_sharedMaterial(this.glass,this.idleMaterial);
						}
					}
					Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,false,pMVar7);
					this.dirty = true;
					return;
				}
			}
			return;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar3) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar12,this);
			if (bVar3) {
				pMVar7 = extraout_x1_00;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_01;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_03;
				}
				pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
				if (pWVar12 == null) goto LAB_0271a9c4;
				if (pWVar12._Near_k__BackingField != false) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_04;
					}
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_06;
					}
					pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
					pWVar12 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
					if (pWVar12 == null) goto LAB_0271a9c4;
					pWVar12._Near_k__BackingField = false;
					if ((pWVar6._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
						pMVar7 = extraout_x1_08;
					}
					pWVar12 = pWVar6.static_fields._Active_k__BackingField;
					if (pWVar12 == null) goto LAB_0271a9c4;
					Wardraft_CargoPlane_Shop_BundleTablet.Sleep(pWVar12,pMVar7);
				}
			}
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar4 = &Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
		*ppWVar4 = this;
		func_0x026009b8(ppWVar4,this);
		this.hintShown = true;
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_StorePrices.RequestRefresh();
		pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
			this.finishSleepAt = -1.0;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = UnityEngine_Time.get_unscaledTime();
			fVar13 = fVar13 - (float)(int)(fVar13 / 600.0) * 600.0;
			if (fVar13 < 0.0) {
				fVar13 = 0.0;
			}
			this.bootOnAt = fVar13;
			this.bootOffAt = -100.0;
			pUVar5 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar3) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
					if (this.screen == null) goto LAB_0271a9c4;
					UVar14 = UnityEngine_Transform.get_position(this.screen);
					Wardraft_Audio_UiSounds.PlayTabletBoot(UVar14);
				}
			}
			if (this.preview != null) {
				Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,true);
				pWVar10 = this.preview;
				specs = Wardraft_CargoPlane_Shop_BundleTablet.AllSpecs(this,method_01);
				if (pWVar10 == null) goto LAB_0271a9c4;
				pMVar7 = 0x0;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Preload(pWVar10,specs);
				pWVar10 = this.preview;
				s = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,this.sel,pMVar7);
				if (pWVar10 == null) goto LAB_0271a9c4;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Select(pWVar10,s);
				this.prewarmed = true;
			}
			if (this.film != null) {
				Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,true);
			}
			pUVar11 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar7 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar3) {
				pUVar11 = this.activeMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar7 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar3) {
					if (this.glass == null) {
		LAB_0271a9c4:
						ThrowNullReferenceException();
					}
					pMVar7 = 0x0;
					UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
				}
			}
			Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,true,pMVar7);
		}
		this.dirty = true;
		return;
	}

	private Vector3 RugLocal(Vector3 world)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Quaternion_o UVar4;
		UnityEngine_Vector3_o point;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar4 = UnityEngine_Transform.get_rotation(pUVar1);
			UVar4 = UnityEngine_Quaternion.Inverse(UVar4);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar2 = UnityEngine_Transform.get_position(pUVar1);
				point.x = world.x - UVar2.x;
				point.y = world.y - UVar2.y;
				point.z = world.z - UVar2.z;
				UVar2 = UnityEngine_Quaternion.op_Multiply(UVar4,point);
				UVar3.x = UVar2.x - (this.rugCenter).x;
				UVar3.y = UVar2.y - (this.rugCenter).y;
				UVar3.z = UVar2.z - (this.rugCenter).z;
				return UVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public bool InWakeZone(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		UVar2 = Wardraft_CargoPlane_Shop_BundleTablet.RugLocal(this,world,method);
		if ((((this.rugSize).x * 0.5 * this.wakeInner < ABS(UVar2.x)) || (this.wakeInner * (this.rugSize).y * 0.5 < ABS(UVar2.z))) || (UVar2.y < (this.rugHeight).x)) {
			bVar1 = false;
		}
		else {
			bVar1 = UVar2.y <= this.wakeHeadMax;
		}
		return bVar1;
	}

	public bool OnRug(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		UVar2 = Wardraft_CargoPlane_Shop_BundleTablet.RugLocal(this,world,method);
		if ((((this.rugSize).x * 0.5 + 0.0 < ABS(UVar2.x)) || ((this.rugSize).y * 0.5 + 0.0 < ABS(UVar2.z))) || (UVar2.y < (this.rugHeight).x)) {
			bVar1 = false;
		}
		else {
			bVar1 = UVar2.y <= (this.rugHeight).y;
		}
		return bVar1;
	}

	public bool OnRug(Vector3 world, float margin)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		UVar2 = Wardraft_CargoPlane_Shop_BundleTablet.RugLocal(this,world,method);
		if ((((this.rugSize).x * 0.5 + margin < ABS(UVar2.x)) || ((this.rugSize).y * 0.5 + margin < ABS(UVar2.z))) || (UVar2.y < (this.rugHeight).x)) {
			bVar1 = false;
		}
		else {
			bVar1 = UVar2.y <= (this.rugHeight).y;
		}
		return bVar1;
	}

	public bool get_PoweringOn()
	{
		MethodInfo *extraout_x1;
		float fVar1;

		if (this._Near_k__BackingField != false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			}
			fVar1 = UnityEngine_Time.get_unscaledTime();
			fVar1 = fVar1 - (float)(int)(fVar1 / 600.0) * 600.0;
			if (fVar1 < 0.0) {
				fVar1 = 0.0;
			}
			if (fVar1 - this.bootOnAt < 0.42) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar1 = UnityEngine_Time.get_unscaledTime();
				fVar1 = fVar1 - (float)(int)(fVar1 / 600.0) * 600.0;
				if (fVar1 < 0.0) {
					fVar1 = 0.0;
				}
				return this.bootOnAt <= fVar1;
			}
		}
		return false;
	}

	public bool get_PoweringOff()
	{
		if (this._Near_k__BackingField != false) {
			return false;
		}
		return 0.0 <= this.finishSleepAt;
	}

	private void Wake()
	{
		bool bVar1;
		Wardraft_CargoPlane_Shop_BundleTablet_c *pWVar2;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar3;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *specs;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *s;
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
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar5;
		UnityEngine_Object_o *pUVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar7;
		UnityEngine_Transform_o *x;
		float fVar8;
		UnityEngine_Vector3_o position;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar7,this);
			if (bVar1) {
				pMVar4 = extraout_x1_03;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_04;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_06;
				}
				pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
				if (pWVar7 == null) goto LAB_0271a9c4;
				if (pWVar7._Near_k__BackingField != false) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_07;
					}
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_09;
					}
					pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
					pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
					if (pWVar7 == null) goto LAB_0271a9c4;
					pWVar7._Near_k__BackingField = false;
					if ((pWVar2._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
						pMVar4 = extraout_x1_11;
					}
					pWVar7 = pWVar2.static_fields._Active_k__BackingField;
					if (pWVar7 == null) goto LAB_0271a9c4;
					Wardraft_CargoPlane_Shop_BundleTablet.Sleep(pWVar7,pMVar4);
				}
			}
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar3 = &Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
		*ppWVar3 = this;
		func_0x026009b8(ppWVar3,this);
		this.hintShown = true;
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_StorePrices.RequestRefresh();
		pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
			this.finishSleepAt = -1.0;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = UnityEngine_Time.get_unscaledTime();
			fVar8 = fVar8 - (float)(int)(fVar8 / 600.0) * 600.0;
			if (fVar8 < 0.0) {
				fVar8 = 0.0;
			}
			this.bootOnAt = fVar8;
			this.bootOffAt = -100.0;
			x = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
					if (this.screen == null) goto LAB_0271a9c4;
					position = UnityEngine_Transform.get_position(this.screen);
					Wardraft_Audio_UiSounds.PlayTabletBoot(position);
				}
			}
			if (this.preview != null) {
				Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,true);
				pWVar5 = this.preview;
				specs = Wardraft_CargoPlane_Shop_BundleTablet.AllSpecs(this,method_00);
				if (pWVar5 == null) goto LAB_0271a9c4;
				pMVar4 = 0x0;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Preload(pWVar5,specs);
				pWVar5 = this.preview;
				s = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,this.sel,pMVar4);
				if (pWVar5 == null) goto LAB_0271a9c4;
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Select(pWVar5,s);
				this.prewarmed = true;
			}
			if (this.film != null) {
				Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,true);
			}
			pUVar6 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				pUVar6 = this.activeMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar4 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar1) {
					if (this.glass == null) {
		LAB_0271a9c4:
						ThrowNullReferenceException();
					}
					pMVar4 = 0x0;
					UnityEngine_Renderer.set_sharedMaterial(this.glass,this.activeMaterial);
				}
			}
			Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,true,pMVar4);
		}
		this.dirty = true;
		return;
	}

	private void Sleep()
	{
		ulonglong uVar1;
		bool bVar2;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		ulong uVar4;
		System_Boolean_array *pSVar5;
		Wardraft_CargoPlane_Shop_BundleTablet_o *x;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Transform_o *x_00;
		float fVar7;
		UnityEngine_Vector3_o position;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_Shop_BundleTablet._Active_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,this);
		if (bVar2) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar3 = &Wardraft_CargoPlane_Shop_BundleTablet. _Active_k__BackingField;
			*ppWVar3 = 0x0;
			func_0x026009b8(ppWVar3,0);
		}
		fVar7 = UnityEngine_Time.get_unscaledTime();
		this.asleepSince = fVar7;
		this.confirmOpen = false;
		if ((this.dragging != false) && (this.preview != null)) {
			Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
		}
		pSVar5 = this.cameFromBehind;
		this.dragging = false;
		this.touching = false;
		if (pSVar5 == null) {
		LAB_02716f80:
			ThrowNullReferenceException();
		}
		uVar1 = pSVar5.Length;
		uVar4 = 0;
		do {
			pSVar5[uVar4] = false;
			uVar4 = uVar4 + 1;
		} while (uVar4 != 3);
		this.pressSide = -1;
		this.armed = true;
		this.hoverStrength = 0.0;
		pUVar6 = this.previewAudio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			if (this.previewAudio == null) goto LAB_02716f80;
			UnityEngine_AudioSource.Stop(this.previewAudio);
		}
		this.dirty = true;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Shop_BundleTablet.AlwaysOn == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = UnityEngine_Time.get_unscaledTime();
			fVar7 = fVar7 - (float)(int)(fVar7 / 600.0) * 600.0;
			if (fVar7 < 0.0) {
				fVar7 = 0.0;
			}
			this.bootOffAt = fVar7;
			fVar7 = UnityEngine_Time.get_unscaledTime();
			x_00 = this.screen;
			this.finishSleepAt = fVar7 + 0.3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if ((bVar2) && (bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(this), bVar2)) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
					if (this.screen == null) goto LAB_02716f80;
					position = UnityEngine_Transform.get_position(this.screen);
					Wardraft_Audio_UiSounds.PlayTabletOff(position);
				}
			}
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
			if (!bVar2) {
				this.finishSleepAt = -1.0;
				if (this.preview != null) {
					Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,false);
				}
				if (this.film != null) {
					Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,false);
				}
				pUVar6 = this.glass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar2) {
					pUVar6 = this.idleMaterial;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar2) {
						method_00 = 0x0;
						UnityEngine_Renderer.set_sharedMaterial(this.glass,this.idleMaterial);
					}
				}
				Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,false,method_00);
				this.dirty = true;
				return;
			}
		}
		return;
	}

	private void FinishSleep()
	{
		bool bVar1;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar2;

		this.finishSleepAt = -1.0;
		if (this.preview != null) {
			Wardraft_CargoPlane_Shop_BundleTabletPreview.SetAwake(this.preview,false);
		}
		if (this.film != null) {
			Wardraft_CargoPlane_Shop_BundleTabletFilm.SetAwake(this.film,false);
		}
		pUVar2 = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.idleMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				method_00 = 0x0;
				UnityEngine_Renderer.set_sharedMaterial(this.glass,this.idleMaterial);
			}
		}
		Wardraft_CargoPlane_Shop_BundleTablet.SetGlow(this,false,method_00);
		this.dirty = true;
		return;
	}

	private void SetGlow(bool on)
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;
		UnityEngine_Object_o *x;
		float value;

		x = this.edgeGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.edgeGlow != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.edgeGlow,this.glowMpb);
			if (this.glowMpb != null) {
				value = 1.0;
				if (!on) {
					value = 0.35;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(this.glowMpb,"_On",value);
				pUVar2 = this.edgeGlow;
				if (pUVar2 != null) {
					pUVar3 = this.glowMpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar2,pUVar3);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private string PriceText()
	{
		bool bVar1;
		Wardraft_Arsenal_IEntitlements_o *pWVar2;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		Wardraft_Arsenal_BundleDefinition_o *pWVar10;
		System_String_o *pSVar11;

		pWVar10 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar10 = this.bundle;
			if (pWVar10 == null) goto LAB_02718334;
			ppSVar5 = &pWVar10.priceText;
		}
		else {
			pWVar10 = this.bundle;
			ppSVar5 = &"$1.99";
		}
		pSVar11 = *ppSVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar2 = Wardraft_Arsenal_Entitlements.get_Current();
			plVar3 = (long *)func_0x02600b70(pWVar2,Wardraft_Backend_IStorePrices_TypeInfo);
			if (plVar3 != (long *)0x0) {
				if (this.bundle == null) {
		LAB_02718334:
					ThrowNullReferenceException();
				}
				lVar6 = *plVar3;
				pSVar9 = this.bundle.sku;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(Wardraft_Backend_IStorePrices_c **)(piVar8 + -2) == Wardraft_Backend_IStorePrices_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
							goto LAB_027182fc;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(plVar3,Wardraft_Backend_IStorePrices_TypeInfo,0);
		LAB_027182fc:
				pSVar9 = (*(code *)*puVar4)(plVar3,pSVar9,puVar4[1]);
				bVar1 = System_String.IsNullOrEmpty(pSVar9);
				if (!bVar1) {
					return pSVar9;
				}
			}
		}
		return pSVar11;
	}

	private void Poll(float now)
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		Wardraft_Arsenal_BundleDefinition_o *pWVar5;
		System_String_o *pSVar6;

		pWVar5 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		method_00 = extraout_x1_00;
		if (bVar2) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
				if (this.bundle == null) goto LAB_027193c4;
				pSVar6 = this.bundle.sku;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Arsenal_OgBadgeSale.IsOgOffer(pSVar6);
				method_00 = extraout_x1_02;
				if (!bVar2) goto LAB_02719204;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_Arsenal_OgBadgeSale.get_State();
				if (iVar4 == 3) {
					pSVar6 = "NO LONGER AVAILABLE";
					if (this.owned != false) {
						pSVar6 = 0x0;
					}
				}
				else if (iVar4 == 0) {
					pSVar6 = 0x0;
				}
				else {
					if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Arsenal_OgBadgeSale.get_Label();
				}
				bVar2 = System_String.op_Inequality(pSVar6,this._ogCountdownDrawn_k__BackingField);
				if (bVar2) {
		LAB_027191c4:
					this.dirty = true;
				}
				else if ((iVar4 == 2) && (this.nextOgPulse <= now)) {
					this.nextOgPulse = now + 0.1;
					goto LAB_027191c4;
				}
				method_00 = extraout_x1_03;
				if (((iVar4 == 3) && (this.confirmOpen != false)) && (this.owned == false)) {
					this.confirmOpen = false;
					this.dirty = true;
				}
			}
		}
		LAB_02719204:
		if (now < this.nextPoll) {
			return;
		}
		this.nextPoll = now + 0.5;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_04;
		}
		if (Wardraft_CargoPlane_Shop_BundleTablet.MarketingView == false) {
			pWVar5 = this.bundle;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			method_00 = extraout_x1_05;
			if (bVar2) {
				if (this.bundle == null) {
		LAB_027193c4:
					ThrowNullReferenceException();
				}
				bVar2 = Wardraft_Arsenal_Entitlements.Owns(this.bundle.sku);
				method_00 = extraout_x1_06;
				goto LAB_0271928c;
			}
		}
		bVar2 = false;
		LAB_0271928c:
		pSVar6 = Wardraft_CargoPlane_Shop_BundleTablet.PriceText(this,method_00);
		if ((bVar2 != this.owned) || (bVar3 = System_String.op_Inequality(pSVar6,this.shownPrice), bVar3)) {
			this.owned = bVar2;
			this.shownPrice = pSVar6;
			func_0x026009b8(&this.shownPrice,pSVar6);
			if ((bVar2 != false) && (this.ownedSeen == false)) {
				this.ownedSeen = true;
				pWVar5 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_BundleGrants.Apply(pWVar5);
			}
			cVar1 = this.buying;
			if (((bool)cVar1 == false) && (this.buyState != 3)) {
				this.buyState = (uint)this.owned;
			}
			this.dirty = true;
		}
		else {
			cVar1 = this.buying;
		}
		if (((cVar1 == '\0') && (this.buyState == 0)) && (this.owned != false)) {
			this.buyState = 1;
			this.dirty = true;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet.MarketingView != false) && (this.buyState == 1)) {
			this.buyState = 0;
			this.stampAt = -10.0;
			this.dirty = true;
		}
		return;
	}

	private void Touch(float dt)
	{
		ulong uVar1;
		long lVar2;
		uint uVar3;
		ulonglong uVar4;
		bool bVar5;
		Wardraft_Player_PlayerModelRig_o *rig;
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
		MethodInfo *method_00;
		MethodInfo *extraout_x1_11;
		MethodInfo *method_01;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar6;
		bool *pbVar7;
		ulong uVar8;
		System_Boolean_array *pSVar9;
		System_Single_array *pSVar10;
		UnityEngine_Transform_o *pUVar11;
		Wardraft_Combat_CombatNetwork_o *pWVar12;
		GorillaLocomotion_Player_o *x;
		float fVar13;
		int iVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o world;
		UnityEngine_Vector3_o UVar18;
		MethodInfo *in_stack_ffffffffffffff40;
		UnityEngine_Vector3_o UStack_b8;
		bool abStack_a8 [4];
		uint uStack_a4;
		UnityEngine_Vector2_o UStack_a0;
		UnityEngine_Vector2_o UStack_98;
		float fStack_88;
		float fStack_84;

		_fStack_88 = 0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_98.x = 0.0;
		UStack_98.y = 0.0;
		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_02;
		}
		pUVar11 = this.screen;
		pWVar12 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar11,null);
		if ((bVar5) || ((pWVar12 != 0x0 && (pWVar12._LocalDead_k__BackingField != false)))) {
			if ((this.dragging != false) && (this.preview != null)) {
				Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
			}
			this.dragging = false;
			this.touching = false;
			this.hoverStrength = 0.0;
			return;
		}
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_98.x = 0.0;
		UStack_98.y = 0.0;
		_fStack_88 = 0x7f7fffff7f7fffff;
		uStack_a4 = 0xffffffff;
		abStack_a8[0] = false;
		pSVar9 = this.nearSide;
		if (pSVar9 == null) goto LAB_02719ae0;
		uVar4 = pSVar9.Length;
		uVar8 = 0;
		do {
			if ((uint)uVar4 <= uVar8) goto LAB_02719adc;
			pSVar9[uVar8] = false;
			pSVar10 = this.lastAbove;
			if (pSVar10 == null) goto LAB_02719ae0;
			if ((uint)pSVar10.Length <= uVar8) goto LAB_02719adc;
			uVar1 = uVar8 + 1;
			pSVar10[uVar8] = 3.4028235e+38;
			uVar8 = uVar1;
		} while (uVar1 != 3);
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet.TestTip).hasValue == false) {
			pSVar9 = this.cameFromBehind;
			if (pSVar9 == null) goto LAB_02719ae0;
			if ((uint)pSVar9.Length < 3) goto LAB_02719adc;
			pSVar9[2] = false;
		}
		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		rig = Wardraft_CargoPlane_PlaneButton.LocalRig();
		iVar14 = 0;
		do {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(rig,null);
			if (bVar5) {
				if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar5 = Wardraft_CargoPlane_PlaneButton.IndexTip(iVar14 == 0,&UStack_b8);
				method_00 = extraout_x1_03;
				if (bVar5) {
					UVar18.y = UStack_b8.y;
					UVar18.x = UStack_b8.x;
					UVar18.z = UStack_b8.z;
					if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar5 = Wardraft_Player_VisibleHands.TipReachable(rig,iVar14 == 0,UVar18,0.045);
					method_00 = extraout_x1_04;
					if (bVar5) goto LAB_02719744;
				}
			}
			else {
				x = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(x,null);
				pUVar11 = 0x0;
				if (!bVar5) {
					if (x == null) goto LAB_02719ae0;
					lVar2 = 0x30;
					if (iVar14 != 0) {
						lVar2 = 0x38;
					}
					pUVar11 = *(UnityEngine_Transform_o **)((long)&x.klass + lVar2);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar5 = UnityEngine_Object.op_Equality(pUVar11,null);
				method_00 = extraout_x1_05;
				if (!bVar5) {
					if (pUVar11 == null) goto LAB_02719ae0;
					UVar18 = UnityEngine_Transform.get_position(pUVar11);
					UStack_b8.z = UVar18.z;
					UStack_b8.y = UVar18.y;
					UStack_b8.x = UVar18.x;
		LAB_02719744:
					method_01 = &fStack_84;
					world.y = UStack_b8.y;
					world.x = UStack_b8.x;
					world.z = UStack_b8.z;
					Wardraft_CargoPlane_Shop_BundleTablet.TestPoint(this,world,iVar14,(float *)method_01,&UStack_98,(int *)&uStack_a4,abStack_a8, &fStack_88,&UStack_a0,in_stack_ffffffffffffff40);
					method_00 = extraout_x1_06;
				}
			}
			iVar14 = iVar14 + 1;
		} while (iVar14 != 2);
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_07;
		}
		pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if ((pWVar6.TestTip).hasValue != false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			UVar18 = System_Nullable<Vector3>.get_Value(&pWVar6.TestTip, Method_System_Nullable<Vector3>_get_Value__);
			method_01 = &fStack_84;
			Wardraft_CargoPlane_Shop_BundleTablet.TestPoint(this,UVar18,2,(float *)method_01,&UStack_98,(int *)&uStack_a4,abStack_a8,&fStack_88,&UStack_a0,in_stack_ffffffffffffff40);
			method_00 = extraout_x1_08;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_09;
		}
		pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if ((pWVar6.TestTipOther).hasValue != false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			UVar18 = System_Nullable<Vector3>.get_Value(&pWVar6.TestTipOther, Method_System_Nullable<Vector3>_get_Value__);
			method_01 = &fStack_84;
			Wardraft_CargoPlane_Shop_BundleTablet.TestPoint(this,UVar18,0,(float *)method_01,&UStack_98,(int *)&uStack_a4,abStack_a8,&fStack_88,&UStack_a0,in_stack_ffffffffffffff40);
			method_00 = extraout_x1_10;
		}
		uVar3 = uStack_a4;
		fVar13 = this.hoverRange;
		fVar16 = 0.0;
		if (fStack_88 < fVar13) {
			fVar15 = (fStack_88 - this.fingertipRadius) / (fVar13 - this.fingertipRadius);
			fVar16 = fVar15;
			if (1.0 < fVar15) {
				fVar16 = 1.0;
			}
			fVar16 = 1.0 - fVar16;
			if (fVar15 < 0.0) {
				fVar16 = 1.0;
			}
		}
		fVar17 = this.hoverStrength;
		fVar15 = dt * 8.0;
		if (fVar16 - fVar17 < 0.0) {
			fVar15 = -(dt * 8.0);
		}
		fVar15 = fVar17 + fVar15;
		if (ABS(fVar16 - fVar17) <= dt * 8.0) {
			fVar15 = fVar16;
		}
		this.hoverStrength = fVar15;
		if (fStack_88 < fVar13) {
			iVar14 = this.pageHeight;
			(this.hoverUv).x = UStack_a0.x / (float)this.pageWidth;
			(this.hoverUv).y = 1.0 - UStack_a0.y / (float)iVar14;
		}
		bVar5 = this.touching;
		fVar16 = this.fingertipRadius + this.touchSlop;
		if (fStack_84 <= fVar16) {
			if (-1 < (int)uStack_a4 && bVar5 == false) {
				pSVar9 = this.cameFromBehind;
				if (pSVar9 == null) goto LAB_02719ae0;
				if ((uint)pSVar9.Length <= uStack_a4) goto LAB_02719adc;
				if (pSVar9[uStack_a4] != false) goto LAB_027199fc;
			}
			if (bVar5 == false) {
				if (this.armed != false) {
					fVar16 = UnityEngine_Time.get_unscaledTime();
					if (this.tapCooldown <= fVar16 - this.lastTap) {
						this.touching = true;
						this.armed = false;
						fVar16 = UnityEngine_Time.get_unscaledTime();
						this.lastTap = fVar16;
						this.touchSide = uVar3;
						this.pressSide = uVar3;
						this.lastPx = UStack_98;
						Wardraft_CargoPlane_Shop_BundleTablet.Tap(this,UStack_98,uVar3,method_01);
					}
					else {
						method_00 = extraout_x1_11;
						if (this.touching != false) goto LAB_027199ec;
					}
				}
			}
			else {
		LAB_027199ec:
				Wardraft_CargoPlane_Shop_BundleTablet.Drag(this,UStack_98,dt,method_00);
			}
		}
		else if (fVar16 + 0.002 < fStack_84 && bVar5 != false) {
			uVar3 = this.touchSide;
			if (-1 < (int)uVar3) {
				pSVar10 = this.lastAbove;
				if (pSVar10 == null) goto LAB_02719ae0;
				if ((uint)pSVar10.Length <= uVar3) goto LAB_02719adc;
				if (pSVar10[uVar3] < -0.006) {
					pSVar9 = this.cameFromBehind;
					if (pSVar9 == null) goto LAB_02719ae0;
					if ((uint)pSVar9.Length <= uVar3) goto LAB_02719adc;
					pSVar9[uVar3] = true;
				}
			}
			if ((this.dragging != false) && (this.preview != null)) {
				Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
			}
			this.dragging = false;
			this.touching = false;
		}
		LAB_027199fc:
		uVar3 = this.pressSide;
		if ((int)uVar3 < 0) {
			pbVar7 = abStack_a8;
		}
		else {
			pSVar9 = this.nearSide;
			if (pSVar9 == null) {
		LAB_02719ae0:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar9.Length <= uVar3) {
		LAB_02719adc:
				ThrowIndexOutOfRangeException();
			}
			pbVar7 = pSVar9.m_Items + uVar3;
		}
		if (this.armed == false && *pbVar7 == false) {
			this.armed = true;
		}
		return;
	}

	private void TestPoint(Vector3 world, int side, ref float best, ref Vector2 bestPx, ref int bestSide, ref bool anyNear, ref float hover, ref Vector2 hoverPx)
	{
		bool bVar1;
		System_Boolean_array *pSVar2;
		System_Single_array *pSVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		if (this.screen == null) {
		LAB_0271ae14:
			ThrowNullReferenceException();
		}
		UVar9 = UnityEngine_Transform.InverseTransformPoint(this.screen,world);
		fVar4 = UVar9.z;
		fVar7 = (this.screenSize).x * 0.5;
		if ((fVar7 + 0.004 < ABS(UVar9.x)) || (fVar6 = (this.screenSize).y * 0.5, fVar6 + 0.004 < ABS(UVar9.y))) {
			pSVar2 = this.cameFromBehind;
			if (pSVar2 != null) {
				if ((uint)side < (uint)pSVar2.Length) {
					pSVar2[side] = false;
					return;
				}
		LAB_0271ae18:
				ThrowIndexOutOfRangeException();
			}
			goto LAB_0271ae14;
		}
		pSVar3 = this.lastAbove;
		if (pSVar3 == null) goto LAB_0271ae14;
		if ((uint)pSVar3.Length <= (uint)side) goto LAB_0271ae18;
		fVar5 = -fVar4;
		pSVar3[side] = fVar5;
		fVar8 = this.fingertipRadius + this.liftHeight;
		if ((fVar4 < 0.25) && (fVar5 < fVar8)) {
			pSVar2 = this.nearSide;
			if (pSVar2 == null) goto LAB_0271ae14;
			if ((uint)pSVar2.Length <= (uint)side) goto LAB_0271ae18;
			pSVar2[side] = true;
		}
		if (((fVar4 <= 0.006) || (0.25 <= fVar4)) || ((this.touching != false && (this.touchSide == side)))) {
			if (fVar5 < fVar8) goto code_r0x0271ad68;
			pSVar2 = this.cameFromBehind;
			if (pSVar2 == null) goto LAB_0271ae14;
			if ((uint)pSVar2.Length <= (uint)side) goto LAB_0271ae18;
			bVar1 = false;
		}
		else {
			pSVar2 = this.cameFromBehind;
			if (pSVar2 == null) goto LAB_0271ae14;
			if ((uint)pSVar2.Length <= (uint)side) goto LAB_0271ae18;
			bVar1 = true;
		}
		pSVar2[side] = bVar1;
		code_r0x0271ad68:
		if (fVar4 <= 0.02) {
			if (fVar5 < fVar8) {
				*anyNear = true;
			}
			fVar7 = (UVar9.x + fVar7) / (this.screenSize).x;
			bVar1 = fVar7 < 0.0;
			if (1.0 < fVar7) {
				fVar7 = 1.0;
			}
			fVar6 = (UVar9.y + fVar6) / (this.screenSize).y;
			if (bVar1) {
				fVar7 = 0.0;
			}
			bVar1 = fVar6 < 0.0;
			if (1.0 < fVar6) {
				fVar6 = 1.0;
			}
			fVar6 = 1.0 - fVar6;
			fVar7 = fVar7 * (float)this.pageWidth;
			if (bVar1) {
				fVar6 = 1.0;
			}
			fVar6 = fVar6 * (float)this.pageHeight;
			if (fVar5 < *hover) {
				*hover = fVar5;
				hoverPx.x = fVar7;
				hoverPx.y = fVar6;
			}
			if ((fVar5 < *best) && ((fVar4 <= 0.006 || ((this.touching != false && (this.touchSide == side)))))) {
				*best = fVar5;
				*bestSide = side;
				bestPx.x = fVar7;
				bestPx.y = fVar6;
			}
		}
		return;
	}

	private Vector2 PxToUv(Vector2 px)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = px.x / (float)this.pageWidth;
		UVar1.y = 1.0 - px.y / (float)this.pageHeight;
		return UVar1;
	}

	private void Tap(Vector2 px, int side)
	{
		uint t;
		Il2CppObject *__this_00;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		int iVar5;
		int iVar6;
		UnityEngine_Vector3_o position;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		UnityEngine_Rect_o UStack_60;

		fVar4 = px.y;
		fVar3 = px.x;
		UStack_60.m_XMin = 0.0;
		UStack_60.m_YMin = 0.0;
		UStack_60.m_Width = 0.0;
		UStack_60.m_Height = 0.0;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		this._Taps_k__BackingField = this._Taps_k__BackingField + 1;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = UnityEngine_Time.get_unscaledTime();
		fVar2 = fVar2 - (float)(int)(fVar2 / 600.0) * 600.0;
		if (fVar2 < 0.0) {
			fVar2 = 0.0;
		}
		if (this.screen != null) {
			position = UnityEngine_Transform.TransformPoint(this.screen, (this.screenSize).x * (fVar3 / (float)this.pageWidth + -0.5), (this.screenSize).y * (0.5 - fVar4 / (float)this.pageHeight),0.0);
			Wardraft_Audio_UiSounds.PlayTabletTap(position,1.0);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Interaction_HandGrabber.All;
			if (__this_01 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._list = SStack_98._list;
				SStack_80._current = SStack_98._current;
				do {
					do {
						bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
						__this_00 = SStack_80._current;
						if (!bVar1) goto LAB_0271b050;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					} while (!bVar1);
				} while ((side == 0) == (*(int *)((long)__this_00 + 0x20) != 4));
				Wardraft_Interaction_HandGrabber.Haptic(__this_00,this.hapticAmplitude, this.hapticDuration);
		LAB_0271b050:
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				if ((this.kind == 3) || (this.kind == 6)) {
					iVar5 = this.pageHeight;
					this.touchAt = fVar2;
					(this.touchUv).x = fVar3 / (float)this.pageWidth;
					(this.touchUv).y = 1.0 - fVar4 / (float)iVar5;
				}
				iVar5 = Wardraft_CargoPlane_Shop_BundleTablet.HitAt(this,px,&UStack_60,method);
				if (-1 < iVar5) {
					if (iVar5 == 6) {
						this.dirty = true;
						if ((this.confirmOpen == false) && (this.preview != null)) {
							this.dragging = true;
							Wardraft_CargoPlane_Shop_BundleTabletPreview.BeginDrag(this.preview);
							if (this.hintShown != false) {
								this.hintShown = false;
								this.dirty = true;
							}
						}
					}
					else {
						iVar6 = this.pageHeight;
						this.rippleAt = fVar2;
						(this.rippleUv).x = fVar3 / (float)this.pageWidth;
						(this.rippleUv).y = 1.0 - fVar4 / (float)iVar6;
						this.flashAt = fVar2;
						this.pressedId = iVar5;
						(this.flashRect).m_Width = UStack_60.m_Width;
						(this.flashRect).m_Height = UStack_60.m_Height;
						(this.flashRect).m_XMin = UStack_60.m_XMin;
						(this.flashRect).m_YMin = UStack_60.m_YMin;
						fVar3 = UnityEngine_Time.get_unscaledTime();
						this.pressedAt = fVar3;
						this.dirty = true;
						if (this.confirmOpen == false) {
							if (iVar5 - 4U < 2) {
								iVar6 = -1;
								if (iVar5 == 5) {
									iVar6 = 1;
								}
								Wardraft_CargoPlane_Shop_BundleTablet.StepGun(this,iVar6,method);
							}
							else if (iVar5 == 1) {
								Wardraft_CargoPlane_Shop_BundleTablet.PressBuy(this,method_00);
							}
							else if (iVar5 - 10U < 0x14) {
								Wardraft_CargoPlane_Shop_BundleTablet.SelectSlot(this,iVar5 - 10U,method);
							}
							else {
								t = iVar5 - 0x1e;
								if (t < 0x14) {
									this.goreTile = t;
									if (this.film != null) {
										Wardraft_CargoPlane_Shop_BundleTabletFilm.SetTile(this.film,t);
									}
								}
								else if (iVar5 - 0x32U < 0x14) {
									Wardraft_CargoPlane_Shop_BundleTablet.PlayPad(this,iVar5 - 0x32U,method);
								}
							}
						}
						else if (iVar5 == 3) {
							this.confirmOpen = false;
						}
						else if (iVar5 == 2) {
							Wardraft_CargoPlane_Shop_BundleTablet.Purchase(this,method_00);
						}
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Drag(Vector2 px, float dt)
	{
		float fVar1;
		int iVar2;
		float fVar3;

		fVar1 = px.x;
		if (this.kind == 3) {
			iVar2 = this.pageHeight;
			(this.touchUv).x = fVar1 / (float)this.pageWidth;
			(this.touchUv).y = 1.0 - px.y / (float)iVar2;
		}
		if ((this.dragging != false) && (this.preview != null)) {
			fVar3 = (this.heroRect).m_Width;
			if (fVar3 <= 1.0) {
				fVar3 = 1.0;
			}
			Wardraft_CargoPlane_Shop_BundleTabletPreview.Drag(this.preview,((fVar1 - (this.lastPx).x) / fVar3) * 300.0,dt);
		}
		(this.lastPx).x = fVar1;
		(this.lastPx).y = px.y;
		return;
	}

	private void EndTouch()
	{
		if ((this.dragging != false) && (this.preview != null)) {
			Wardraft_CargoPlane_Shop_BundleTabletPreview.EndDrag(this.preview);
		}
		this.dragging = false;
		this.touching = false;
		return;
	}

	private int HitAt(Vector2 px, out Rect r)
	{
		int index;
		System_ValueTuple_Rect__int__o SStack_78;
		System_ValueTuple_Rect__int__o SStack_60;

		if (this.hits != null) {
			index = this.hits._size;
			do {
				index = index + -1;
				if (index < 0) {
					r.m_XMin = 0.0;
					r.m_YMin = 0.0;
					r.m_Width = 0.0;
					r.m_Height = 0.0;
					return -1;
				}
				if (this.hits == null) goto LAB_0271b48c;
				System_Collections_Generic_List<ValueTuple<Rect,_int>>.get_Item(&SStack_60,this.hits,index,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_get_Item__);
			} while ((((SStack_60.Item1.m_YMin + SStack_60.Item1.m_Height <= px.y) || (px.y < SStack_60.Item1.m_YMin)) || (px.x < SStack_60.Item1.m_XMin)) || (SStack_60.Item1.m_XMin + SStack_60.Item1.m_Width <= px.x));
			if (this.hits != null) {
				System_Collections_Generic_List<ValueTuple<Rect,_int>>.get_Item(&SStack_78,this.hits,index,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_get_Item__);
				SStack_60.Item1.m_Width = SStack_78.Item1.m_Width;
				SStack_60.Item1.m_Height = SStack_78.Item1.m_Height;
				SStack_60.Item1.m_XMin = SStack_78.Item1.m_XMin;
				SStack_60.Item1.m_YMin = SStack_78.Item1.m_YMin;
				SStack_60.Item2 = SStack_78.Item2;
				r.m_Width = SStack_78.Item1.m_Width;
				r.m_Height = SStack_78.Item1.m_Height;
				r.m_XMin = SStack_78.Item1.m_XMin;
				r.m_YMin = SStack_78.Item1.m_YMin;
				if (this.hits != null) {
					System_Collections_Generic_List<ValueTuple<Rect,_int>>.get_Item(&SStack_78,this.hits,index,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_get_Item__);
					return SStack_78.Item2;
				}
			}
		}
		LAB_0271b48c:
		ThrowNullReferenceException();
	}

	private void SelectSlot(int i)
	{
		bool bVar1;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *item;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		Il2CppObject *pIVar2;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar3;
		int index;

		if (((-1 < i) && (this.slots != null)) && (i < (int)this.slots.Length)) {
			pWVar3 = this.preview;
			this.sel = i;
			if (pWVar3 != null) {
				item = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,i,method);
				if (item == null) {
					return;
				}
				pWVar3.wantedKey = item.key;
				func_0x026009b8(&pWVar3.wantedKey);
				if (pWVar3.copies != null) {
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(pWVar3.copies,item.key,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__);
					if (bVar1) {
		LAB_0272d7b4:
						pWVar3.userYaw = 0.0;
						pWVar3.vel = 0.0;
						return;
					}
					__this_00 = pWVar3.queue;
					if (__this_00 != null) {
						index = 0;
						do {
							if (__this_00._size <= index) {
		LAB_0272d79c:
								System_Collections_Generic_List<object>.Insert(__this_00,0, item,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Insert__);
								goto LAB_0272d7b4;
							}
							pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_get_Item__);
							if (pIVar2 == null) break;
							bVar1 = System_String.op_Equality(pIVar2[1].klass,item.key);
							if (bVar1) {
								if (pWVar3.queue != null) {
									System_Collections_Generic_List<object>.RemoveAt(pWVar3.queue,index,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_RemoveAt__);
									__this_00 = pWVar3.queue;
									if (__this_00 != null) goto LAB_0272d79c;
								}
								break;
							}
							__this_00 = pWVar3.queue;
							index = index + 1;
						} while (__this_00 != null);
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void StepGunForTests(int d)
	{
		Wardraft_CargoPlane_Shop_BundleTablet.StepGun(this,d,method);
		this.dirty = true;
		return;
	}

	private void StepGun(int d)
	{
		int iVar1;
		uint uVar2;
		uint slot;
		int iVar3;
		bool bVar4;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *item;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		Il2CppObject *pIVar5;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_o *pWVar7;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_o *pWVar8;
		int iVar9;

		pWVar6 = this.slots;
		if (pWVar6 != null) {
			slot = this.sel;
			uVar2 = (uint)pWVar6.Length;
			if ((int)slot < (int)uVar2) {
				pWVar7 = pWVar6[(int)slot];
				if (pWVar7 == null) {
		LAB_0271b8b4:
					ThrowNullReferenceException();
				}
				if (pWVar7.kind == 2) {
					if (pWVar7.ids == null) goto LAB_0271b8b4;
					iVar9 = (int)pWVar7.ids.Length;
					if (iVar9 != 0) {
						pWVar8 = this.preview;
						iVar1 = iVar9 + d + this.gunIndex;
						iVar3 = 0;
						if (iVar9 != 0) {
							iVar3 = iVar1 / iVar9;
						}
						this.gunIndex = iVar1 - iVar3 * iVar9;
						if (pWVar8 != null) {
							item = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,slot,method);
							if (item == null) {
								return;
							}
							pWVar8.wantedKey = item.key;
							func_0x026009b8(&pWVar8.wantedKey);
							if (pWVar8.copies != null) {
								bVar4 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( pWVar8.copies,item.key,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__);
								if (bVar4) {
		LAB_0272d7b4:
									pWVar8.userYaw = 0.0;
									pWVar8.vel = 0.0;
									return;
								}
								__this_00 = pWVar8.queue;
								if (__this_00 != null) {
									iVar9 = 0;
									do {
										if (__this_00._size <= iVar9) {
		LAB_0272d79c:
											System_Collections_Generic_List<object>.Insert(__this_00,0, item,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Insert__);
											goto LAB_0272d7b4;
										}
										pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,iVar9,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_get_Item__);
										if (pIVar5 == null) break;
										bVar4 = System_String.op_Equality(pIVar5[1].klass,item.key);
										if (bVar4) {
											if (pWVar8.queue != null) {
												System_Collections_Generic_List<object>.RemoveAt(pWVar8.queue,iVar9,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_RemoveAt__);
												__this_00 = pWVar8.queue;
												if (__this_00 != null) goto LAB_0272d79c;
											}
											break;
										}
										__this_00 = pWVar8.queue;
										iVar9 = iVar9 + 1;
									} while (__this_00 != null);
								}
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		return;
	}

	private void PlayPad(int i)
	{
		bool bVar1;
		Wardraft_Soundboard_SoundboardSettings_o *x;
		UnityEngine_AudioSource_o *pUVar2;
		UnityEngine_AudioClip_array *pUVar3;
		UnityEngine_Object_o *x_00;
		UnityEngine_AudioClip_o *x_01;
		float fVar4;

		x = Wardraft_Soundboard_SoundboardSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x == null) {
		LAB_0271bae0:
				ThrowNullReferenceException();
			}
			if (((-1 < i) && (x.clips != null)) && (i < (int)x.clips.Length)) {
				this.padHit = i;
				fVar4 = UnityEngine_Time.get_unscaledTime();
				this.padHitAt = fVar4;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar4 = UnityEngine_Time.get_unscaledTime();
				fVar4 = fVar4 - (float)(int)(fVar4 / 600.0) * 600.0;
				if (fVar4 < 0.0) {
					fVar4 = 0.0;
				}
				this.kickAt = fVar4;
				x_00 = this.previewAudio;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					pUVar3 = x.clips;
					if (pUVar3 != null) {
						if ((uint)pUVar3.Length <= (uint)i) {
		LAB_0271bae4:
							ThrowIndexOutOfRangeException();
						}
						x_01 = pUVar3[(uint)i];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
						if (!bVar1) {
							return;
						}
						if (this.previewAudio != null) {
							UnityEngine_AudioSource.Stop(this.previewAudio);
							pUVar3 = x.clips;
							if (pUVar3 != null) {
								if ((uint)pUVar3.Length <= (uint)i) goto LAB_0271bae4;
								if (this.previewAudio != null) {
									UnityEngine_AudioSource.set_clip(this.previewAudio,pUVar3[(uint)i]);
									if (this.previewAudio != null) {
										UnityEngine_AudioSource.set_volume(this.previewAudio,x.volume);
										pUVar2 = this.previewAudio;
										if (pUVar2 != null) {
											if (pcRam0000000005e19728 == (code *)0x0) {
												pcRam0000000005e19728 = (code *)func_0x026009d0(&UNK_01168f44 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
											}
											(*pcRam0000000005e19728)(pUVar2,0);
											return;
										}
									}
								}
							}
						}
					}
					goto LAB_0271bae0;
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public string get_ogCountdownDrawn()
	{
		return this._ogCountdownDrawn_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ogCountdownDrawn(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._ogCountdownDrawn_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._ogCountdownDrawn_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._ogCountdownDrawn_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_OgRefusals()
	{
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet._OgRefusals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_OgRefusals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo,method);
		}
		Wardraft_CargoPlane_Shop_BundleTablet._OgRefusals_k__BackingField = value;
		return;
	}

	private bool RefuseEndedOg()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_BundleDefinition_o *x;
		System_String_o *pSVar3;
		float fVar4;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return false;
		}
		if (this.bundle != null) {
			pSVar3 = this.bundle.sku;
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Arsenal_OgBadgeSale.IsBuyable(pSVar3);
			if (bVar2) {
				return false;
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_CargoPlane_Shop_BundleTablet. _OgRefusals_k__BackingField;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleTablet._OgRefusals_k__BackingField = iVar1 + 1;
			this.confirmOpen = false;
			this.noticeText = "NO LONGER AVAILABLE";
			func_0x026009b8(&this.noticeText);
			fVar4 = UnityEngine_Time.get_unscaledTime();
			this.buyState = 3;
			this.noticeUntil = fVar4 + 3.0;
			this.dirty = true;
			if (this.bundle != null) {
				pSVar3 = System_String.Concat("[BundleTablet] ",this.bundle.sku,": the OG badge sale has ended: purchase refused.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				return true;
			}
		}
		ThrowNullReferenceException();
	}

	public void PressBuy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Arsenal_BundleDefinition_o *x;
		float fVar2;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if ((((this.bundle.comingSoon == false) && (this.owned == false)) && (this.buying == false)) && ((bVar1 = Wardraft_CargoPlane_Shop_BundleTablet.RefuseEndedOg(this,method_00), !bVar1 && (fVar2 = UnityEngine_Time.get_unscaledTime(), this.pressGuard <= fVar2 - this.lastBuyPress)))) {
				fVar2 = UnityEngine_Time.get_unscaledTime();
				this.lastBuyPress = fVar2;
				this.confirmOpen = true;
				this.dirty = true;
			}
		}
		return;
	}

	public void Purchase()
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Arsenal_GorePackSku_o *pWVar3;
		System_Action_bool__o *pSVar4;
		Wardraft_Arsenal_IEntitlements_o *pWVar5;
		VirtualInvokeData *pVVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Arsenal_IEntitlements_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Arsenal_BundleDefinition_o *x;
		System_String_o *pSVar10;
		float fVar11;

		this.confirmOpen = false;
		this.dirty = true;
		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if ((((!bVar2) && (this.owned == false)) && (this.buying == false)) && (bVar2 = Wardraft_CargoPlane_Shop_BundleTablet.RefuseEndedOg(this,method_00), !bVar2)) {
			this.buying = true;
			this.buyState = 2;
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.lastBuyPress = fVar11;
			pSVar10 = this.bundle.sku;
			pWVar3 = Wardraft_Arsenal_GorePackSku.Get();
			bVar2 = System_String.op_Equality(pSVar10,pWVar3.sku);
			if (bVar2) {
				pSVar4 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleTablet_<Purchase>g__Done_273_0__, 0x0);
				Wardraft_Arsenal_GorePackEntitlement.Buy(pSVar4);
			}
			else {
				pWVar5 = Wardraft_Arsenal_Entitlements.get_Current();
				pSVar10 = this.bundle.sku;
				pSVar4 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleTablet_<Purchase>g__Done_273_0__, 0x0);
				pWVar7 = pWVar5.klass;
				uVar1._0_1_ = (pWVar7._2).rank;
				uVar1._1_1_ = (pWVar7._2).minimumAlignment;
				uVar8 = (ulong)uVar1;
				if (uVar8 != 0) {
					piVar9 = &((pWVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
							pVVar6 = pWVar7.vtable + (*piVar9 + 1);
							goto LAB_0271b660;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_0271b660:
				(*pVVar6.methodPtr)(pWVar5,pSVar10,pSVar4,pVVar6.method);
			}
		}
		return;
	}

	private List<BundleTabletPreview.Spec> AllSpecs()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *pWVar3;
		System_Predicate_BundleTabletPreview_Spec__o **ppSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_array *pWVar5;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar6;
		System_String_array *pSVar7;
		uint uVar8;
		System_Predicate_object__o *__this_01;
		uint uVar9;
		Wardraft_CargoPlane_Shop_BundleTablet___c_o *object;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<BundleTabletPreview_Spec>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>__ctor__);
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,this.sel,in_x2);
		pMVar2 = Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Add__;
		if (__this_00 != null) {
			pWVar5 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pWVar5 != null) {
				uVar9 = __this_00._size;
				if (uVar9 < (uint)pWVar5.Length) {
					__this_00._size = uVar9 + 1;
					pWVar5[(int)uVar9] = pWVar3;
					func_0x026009b8();
				}
				else {
					in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pWVar3, in_x2);
				}
				pWVar6 = this.slots;
				if (pWVar6 != null) {
					uVar9 = 0;
					do {
						uVar8 = (uint)pWVar6.Length;
						if ((int)uVar8 <= (int)uVar9) {
							if ((Wardraft_CargoPlane_Shop_BundleTablet_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_01 =  Wardraft_CargoPlane_Shop_BundleTablet_<>c. __9__274_0;
							if (__this_01 == null) {
								if ((Wardraft_CargoPlane_Shop_BundleTablet_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								object = Wardraft_CargoPlane_Shop_BundleTablet_<>c.__9;
								__this_01 =  func_0x02600c80(System_Predicate<BundleTabletPreview_Spec>_TypeInfo);
								System_Predicate<object>.ctor(__this_01,object, (longlong) Method_Wardraft_CargoPlane_Shop_BundleTablet_<>c_<AllSpecs>b__274_0__, 0x0);
								ppSVar4 = &Wardraft_CargoPlane_Shop_BundleTablet_<>c. __9__274_0;
								*ppSVar4 = __this_01;
								func_0x026009b8(ppSVar4,__this_01);
							}
							System_Collections_Generic_List<object>.RemoveAll(__this_00, __this_01,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_RemoveAll__);
							return __this_00;
						}
						if (uVar8 <= uVar9) {
		LAB_02717fe8:
							ThrowIndexOutOfRangeException();
						}
						if (pWVar6[(int)uVar9] == null) break;
						if (pWVar6[(int)uVar9].kind == 2) {
							if (uVar8 <= uVar9) goto LAB_02717fe8;
							uVar8 = 0;
							while( true ) {
								if ((pWVar6[(int)uVar9] == null) || (pSVar7 = pWVar6[(int)uVar9].ids, pSVar7 == null)) goto LAB_02717f40;
								if ((int)pSVar7.Length <= (int)uVar8) break;
								in_x2 = (ulong)uVar8;
								pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet.GunSpec(this,uVar9,uVar8,in_x3);
								pMVar2 = Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Add__;
								pWVar5 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pWVar5 == null) goto LAB_02717f40;
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pWVar5.Length) {
									__this_00._size = uVar1 + 1;
									pWVar5[(int)uVar1] = pWVar3;
									func_0x026009b8();
								}
								else {
									in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<object>.AddWithResize(__this_00, pWVar3,in_x2);
								}
								pWVar6 = this.slots;
								if (pWVar6 == null) goto LAB_02717f40;
								uVar8 = uVar8 + 1;
								if ((uint)pWVar6.Length <= uVar9) goto LAB_02717fe8;
							}
						}
						else {
							pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet.SpecOf(this,uVar9,in_x2);
							pMVar2 = Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Add__;
							pWVar5 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pWVar5 == null) break;
							uVar8 = __this_00._size;
							if (uVar8 < (uint)pWVar5.Length) {
								__this_00._size = uVar8 + 1;
								pWVar5[(int)uVar8] = pWVar3;
								func_0x026009b8();
							}
							else {
								in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<object>.AddWithResize(__this_00, pWVar3,in_x2);
							}
						}
						pWVar6 = this.slots;
						uVar9 = uVar9 + 1;
					} while (pWVar6 != null);
				}
			}
		}
		LAB_02717f40:
		ThrowNullReferenceException();
	}

	private BundleTabletPreview.Spec SpecOf(int slot)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *pWVar3;
		System_String_o *pSVar4;
		System_String_array *value;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar5;
		System_Collections_Generic_Dictionary_string__BundleTabletPreview_Spec__o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_o *pWVar6;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *pWStack_28;

		pWStack_28 = 0x0;
		if (((slot < 0) || (pWVar5 = this.slots, pWVar5 == null)) || (uVar1 = (uint)pWVar5.Length, (int)uVar1 <= slot)) {
			return 0x0;
		}
		if (uVar1 <= (uint)slot) {
		LAB_027181c4:
			ThrowIndexOutOfRangeException();
		}
		pWVar6 = pWVar5[(uint)slot];
		if (pWVar6 != null) {
			if (pWVar6.kind == 2) {
				pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet.GunSpec(this,slot,this.gunIndex,in_x3);
				return pWVar3;
			}
			value = pWVar6.ids;
			if (pWVar6.kind == 0) {
				pSVar4 = System_String.Join("+",value);
				pSVar4 = System_String.Concat("player:",pSVar4);
			}
			else {
				if (value == null) goto LAB_027181c0;
				pSVar4 = "";
				if (value.Length != 0) {
					if ((int)value.Length == 0) goto LAB_027181c4;
					pSVar4 = value[0];
				}
			}
			if (this.specs != null) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.specs, pSVar4,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>_TryGetValue__);
				if (bVar2) {
					return pWStack_28;
				}
				__this_00 = this.specs;
				pWVar3 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_TypeInfo);
				Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec.ctor(pWVar3);
				if (pWVar3 != null) {
					pWVar3.key = pSVar4;
					func_0x026009b8(&pWVar3.key,pSVar4);
					pWVar3.kind = pWVar6.kind;
					pWVar3.ids = pWVar6.ids;
					func_0x026009b8();
					pWStack_28 = pWVar3;
					if (__this_00 != null) {
						System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00, pSVar4,pWVar3,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>_set_Item__);
						return pWStack_28;
					}
				}
			}
		}
		LAB_027181c0:
		ThrowNullReferenceException();
	}

	private BundleTabletPreview.Spec GunSpec(int slot, int g)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar4;
		System_String_array *pSVar5;
		uint uVar6;
		System_Collections_Generic_Dictionary_string__BundleTabletPreview_Spec__o *__this_01;
		System_String_o *key;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *pWStack_28;

		pWStack_28 = 0x0;
		pWVar4 = this.slots;
		if (pWVar4 != null) {
			if ((uint)pWVar4.Length <= (uint)slot) {
		LAB_0271c258:
				ThrowIndexOutOfRangeException();
			}
			if ((pWVar4[slot] != null) && (pSVar5 = pWVar4[slot].ids, pSVar5 != null)) {
				if (pSVar5.Length == 0) {
					return 0x0;
				}
				uVar6 = (uint)pSVar5.Length;
				uVar2 = uVar6 - 1;
				if (g <= (int)uVar2) {
					uVar2 = g;
				}
				uVar1 = 0;
				if (-1 < g) {
					uVar1 = uVar2;
				}
				if (uVar6 <= uVar1) goto LAB_0271c258;
				if (this.specs != null) {
					key = pSVar5[(int)uVar1];
					bVar3 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.specs, key,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>_TryGetValue__);
					if (bVar3) {
						return pWStack_28;
					}
					__this_01 = this.specs;
					__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_TypeInfo);
					Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec.ctor(__this_00);
					if (__this_00 != null) {
						__this_00.key = key;
						func_0x026009b8(&__this_00.key,key);
						__this_00.kind = 1;
						pSVar5 = func_0x02600adc(string___TypeInfo,1);
						if (pSVar5 != null) {
							if ((int)pSVar5.Length == 0) goto LAB_0271c258;
							pSVar5[0] = key;
							func_0x026009b8(pSVar5.m_Items,key);
							__this_00.ids = pSVar5;
							func_0x026009b8(&__this_00.ids,pSVar5);
							pWStack_28 = __this_00;
							if (__this_01 != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_01, key,__this_00,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>_set_Item__);
								return pWStack_28;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Color A(Color c, float a)
	{
		UnityEngine_Color_o UVar1;

		UVar1.b = c.b;
		UVar1.a = a;
		UVar1.r = (float)(int)c._0_8_;
		UVar1.g = (float)(int)((ulong)c._0_8_ >> 0x20);
		return UVar1;
	}

	private static Color Hx(string h)
	{
		bool bVar1;
		UnityEngine_Color_o UVar2;
		UnityEngine_Color_o UStack_30;

		UStack_30.r = 0.0;
		UStack_30.g = 0.0;
		UStack_30.b = 0.0;
		UStack_30.a = 0.0;
		if (h != null) {
			bVar1 = System_String.StartsWith(h,"#");
			if (!bVar1) {
				h = System_String.Concat("#",h);
			}
			bVar1 = UnityEngine_ColorUtility.TryParseHtmlString(h,&UStack_30);
			if (bVar1) {
			}
			else {
				UStack_30.g = 0.0;
				UStack_30.r = 1.0;
				UStack_30.b = 1.0;
				UStack_30.a = 1.0;
			}
			UVar2.g = UStack_30.g;
			UVar2.r = UStack_30.r;
			UVar2.a = UStack_30.a;
			UVar2.b = UStack_30.b;
			return UVar2;
		}
		ThrowNullReferenceException();
	}

	private Vector2 PageToLocal(Vector2 px)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = (this.screenSize).x * (px.x / (float)this.pageWidth + -0.5);
		UVar1.y = (this.screenSize).y * (0.5 - px.y / (float)this.pageHeight);
		return UVar1;
	}

	private Vector3 PageToLocal3(Vector2 px)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = (this.screenSize).x * (px.x / (float)this.pageWidth + -0.5);
		UVar1.y = (this.screenSize).y * (0.5 - px.y / (float)this.pageHeight);
		UVar1.z = 0.0;
		return UVar1;
	}

	public Vector3 PageToWorld(Vector2 px, float above)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Transform_o *pUVar2;
		undefined8 uVar3;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar2 = this.screen;
		if (pUVar2 != null) {
			uVar3._0_4_ = this.pageWidth;
			uVar3._4_4_ = this.pageHeight;
			fStack_28 = 0.0 - above;
			uVar3 = NEON_scvtf(uVar3,4);
			fStack_30 = (this.screenSize).x * (px.x / (float)uVar3 + -0.5) + 0.0;
			fStack_2c = (this.screenSize).y * (0.5 - px.y / (float)((ulong)uVar3 >> 0x20)) + 0.0;
			fStack_38 = 0.0;
			uStack_40 = 0;
			if (pcRam0000000005e1b3c0 == (code *)0x0) {
				pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c0)(pUVar2,&fStack_30,&uStack_40);
			UVar1.z = fStack_38;
			UVar1.x = (float)(undefined4)uStack_40;
			UVar1.y = (float)uStack_40._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	public bool TryHitRect(int id, out Rect r)
	{
		int index;
		System_ValueTuple_Rect__int__o SStack_68;
		System_ValueTuple_Rect__int__o SStack_50;

		if (this.hits != null) {
			index = this.hits._size;
			do {
				index = index + -1;
				if (index < 0) {
					r.m_XMin = 0.0;
					r.m_YMin = 0.0;
					r.m_Width = 0.0;
					r.m_Height = 0.0;
					goto LAB_0271c3b0;
				}
				if (this.hits == null) goto LAB_0271c3cc;
				System_Collections_Generic_List<ValueTuple<Rect,_int>>.get_Item(&SStack_50,this.hits,index,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_get_Item__);
			} while (SStack_50.Item2 != id);
			if (this.hits != null) {
				System_Collections_Generic_List<ValueTuple<Rect,_int>>.get_Item(&SStack_68,this.hits,index,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_get_Item__);
				r.m_Width = SStack_68.Item1.m_Width;
				r.m_Height = SStack_68.Item1.m_Height;
				r.m_XMin = SStack_68.Item1.m_XMin;
				r.m_YMin = SStack_68.Item1.m_YMin;
		LAB_0271c3b0:
				return (bool)((byte)~(byte)((uint)index >> 0x18) >> 7);
			}
		}
		LAB_0271c3cc:
		ThrowNullReferenceException();
	}

	private void AddHit(Rect r, int id)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_ValueTuple_Rect__int__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_Rect__int___o *__this_00;
		System_ValueTuple_Rect__int__o SStack_98;
		UnityEngine_Rect_o UStack_80;
		int iStack_70;
		System_ValueTuple_Rect__int__o SStack_60;

		if (this.canvasDraw == false) {
			return;
		}
		__this_00 = this.hits;
		SStack_98.Item1.m_XMin = 0.0;
		SStack_98.Item1.m_YMin = 0.0;
		SStack_98.Item1.m_Width = 0.0;
		SStack_98.Item1.m_Height = 0.0;
		SStack_98.Item2 = 0;
		System_ValueTuple<Rect,_int>.ctor(&SStack_98,r,id,Method_System_ValueTuple<Rect,_int>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>_Add__;
		if (__this_00 != null) {
			UStack_80.m_Width = SStack_98.Item1.m_Width;
			UStack_80.m_Height = SStack_98.Item1.m_Height;
			UStack_80.m_XMin = SStack_98.Item1.m_XMin;
			UStack_80.m_YMin = SStack_98.Item1.m_YMin;
			iStack_70 = SStack_98.Item2;
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1].Item2 = SStack_98.Item2;
					pSVar3[(int)uVar1].Item1.m_Width = SStack_98.Item1.m_Width;
					pSVar3[(int)uVar1].Item1.m_Height = SStack_98.Item1.m_Height;
					pSVar3[(int)uVar1].Item1.m_XMin = SStack_98.Item1.m_XMin;
					pSVar3[(int)uVar1].Item1.m_YMin = SStack_98.Item1.m_YMin;
					return;
				}
				SStack_60.Item1.m_Width = SStack_98.Item1.m_Width;
				SStack_60.Item1.m_Height = SStack_98.Item1.m_Height;
				SStack_60.Item1.m_XMin = SStack_98.Item1.m_XMin;
				SStack_60.Item1.m_YMin = SStack_98.Item1.m_YMin;
				SStack_60.Item2 = SStack_98.Item2;
				System_Collections_Generic_List<ValueTuple<Rect,_int>>.AddWithResize(__this_00,&SStack_60, *(MethodInfo_3467EA8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static Rect R(float x0, float y0, float x1, float y1)
	{
		UnityEngine_Rect_o UVar1;

		UVar1.m_Width = x1 - x0;
		UVar1.m_Height = y1 - y0;
		UVar1.m_YMin = y0;
		UVar1.m_XMin = x0;
		return UVar1;
	}

	private static Rect Shrink(Rect r, float s)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Rect_o UVar3;

		fVar2 = r.m_Width * s;
		fVar1 = r.m_Height * s;
		UVar3.m_XMin = (r.m_XMin + r.m_Width * 0.5) - fVar2 * 0.5;
		UVar3.m_YMin = (r.m_YMin + r.m_Height * 0.5) - fVar1 * 0.5;
		UVar3.m_Height = fVar1;
		UVar3.m_Width = fVar2;
		return UVar3;
	}

	private bool Pressed(int id)
	{
		bool bVar1;
		float fVar2;

		if (this.pressedId == id) {
			fVar2 = UnityEngine_Time.get_unscaledTime();
			bVar1 = fVar2 - this.pressedAt < 0.15;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void Layout(bool draw)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined1 auVar3 [16];
		UnityEngine_Color_o right;
		UnityEngine_Color_o right_00;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Color_o col;
		UnityEngine_Color_o c_04;
		UnityEngine_Color_o c_05;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		bool bVar20;
		TMPro_TextMeshPro_o *__this_00;
		undefined4 uVar21;
		System_Collections_Generic_List_ValueTuple_Rect__int___o *pSVar22;
		undefined4 uVar24;
		undefined4 uVar25;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar23;
		undefined4 uVar26;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *__this_01;
		TMPro_TMP_FontAsset_o *pTVar27;
		System_String_o *pSVar28;
		float q;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		undefined8 uVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		int iVar40;
		float fVar41;
		float fVar42;
		float in_s7;
		float fVar43;
		UnityEngine_Vector2_o centre;
		UnityEngine_Color_o UVar44;
		UnityEngine_Color_o left;
		UnityEngine_Color_o left_00;
		UnityEngine_Color_o c_06;

		__this_01 = this.canvas;
		if (__this_01 == null) {
		LAB_02716534:
			ThrowNullReferenceException();
		}
		q = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_Cq(__this_01);
		iVar40 = this.pageHeight;
		this.canvasDraw = draw;
		if (draw) {
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Begin(__this_01);
			pSVar22 = this.hits;
			if (pSVar22 == null) goto LAB_02716534;
			pSVar22._size = 0;
			pSVar22._version = pSVar22._version + 1;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar43 = (float)iVar40;
		fVar29 = q * 46.6;
		fVar35 = q * 2.4;
		fVar37 = q * 97.4 - fVar29;
		fVar41 = (fVar43 - fVar35) - fVar35;
		(this.stageRect).m_Width = fVar37;
		(this.stageRect).m_XMin = fVar29;
		fVar30 = fVar37 * 0.08 + fVar29;
		fVar42 = fVar41 + fVar35;
		(this.stageRect).m_YMin = fVar35;
		fVar35 = fVar41 * 0.08 + fVar35;
		(this.heroRect).m_XMin = fVar30;
		(this.stageRect).m_Height = fVar41;
		(this.heroRect).m_YMin = fVar35;
		(this.heroRect).m_Width = ((fVar37 + fVar29) - fVar37 * 0.08) - fVar30;
		(this.heroRect).m_Height = (fVar42 + fVar41 * -0.22) - fVar35;
		if (draw) {
			this.buyShine = false;
			if (this.kind == 5) {
				if (__this_01 != null) {
					iVar40 = this.pageHeight;
					fVar35 = q * 6.0;
					fVar29 = (float)this.pageWidth;
					fVar37 = (float)iVar40 * 0.3;
					fVar30 = fVar29 - fVar35;
					fVar41 = 0.3;
					UVar44.b = 1.0;
					UVar44.r = 1.0;
					UVar44.g = 1.0;
					UVar44.a = 1.0;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,"COMING",this.displayFont,q * 11.0,fVar35, fVar37 - q * 12.0,fVar30,fVar37,UVar44,0x202,fVar42,false,in_s7);
					pTVar27 = this.displayFont;
					uVar8 = (this.accent).r;
					uVar9 = (this.accent).g;
					uVar10 = (this.accent).b;
					c_02.b = (float)uVar10;
					c_02.g = (float)uVar9;
					c_02.r = (float)uVar8;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					c_02.a = 1.0;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,"SOON",pTVar27,q * 11.0,fVar35,fVar37,fVar30, q * 12.0 + fVar37,c_02,0x202,fVar42,false,in_s7);
					fVar43 = q + q + q * 13.0 + fVar37;
					uVar1 = (this.accent).r;
					uVar2 = (this.accent).g;
					c_06.g = (float)uVar2;
					c_06.r = (float)uVar1;
					c_06.b = (this.accent).b;
					fVar42 = 0.7;
					c_06.a = 0.7;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(__this_01,fVar29 * 0.5 - q * 14.0,fVar43,q * 14.0 + fVar29 * 0.5, q * fVar41 + fVar43,c_06);
					pWVar23 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					pTVar27 = this.uiFont;
					uVar26 = (pWVar23.Mute).b;
					uVar6 = (pWVar23.Mute).r;
					uVar7 = (pWVar23.Mute).g;
					c_03.g = (float)uVar7;
					c_03.r = (float)uVar6;
					fVar37 = (pWVar23.Mute).a;
					c_03.b = (float)uVar26;
					c_03.a = fVar37;
					__this_00 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,"NEW GEAR IS ON THE WAY",pTVar27,q * 2.4,fVar35, q * 1.6 + fVar43,fVar30,q * 5.2 + fVar43,c_03,0x202,fVar37,false, fVar42);
					uVar11 = (this.accent).r;
					uVar12 = (this.accent).g;
					uVar13 = (this.accent).b;
					col.b = (float)uVar13;
					col.g = (float)uVar12;
					col.r = (float)uVar11;
					col.a = 0.55;
					auVar3._4_4_ = (float)iVar40;
					auVar3._0_4_ = fVar29;
					auVar3._8_8_ = 0;
					Wardraft_CargoPlane_Shop_BundleTablet.Brackets(__this_00,__this_01, (UnityEngine_Rect_o)(auVar3 << 0x40),q,col,pTVar27);
					return;
				}
				ThrowNullReferenceException();
			}
			fVar29 = q * 46.0;
			if (this.kind == 3) {
				fVar42 = 0.015686275;
				right.b = 0.015686275;
				right.r = 0.007843138;
				right.g = 0.011764706;
				right.a = 0.88;
				left.b = 0.015686275;
				left.a = 0.94;
				left.r = 0.007843138;
				left.g = 0.011764706;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.GradientH(__this_01,0.0,0.0,fVar29 * 0.78,fVar43,left,right);
				in_s7 = 0.88;
				right_00.b = 0.015686275;
				right_00.r = 0.007843138;
				right_00.g = 0.011764706;
				right_00.a = 0.0;
				left_00.b = 0.015686275;
				left_00.a = 0.88;
				left_00.r = 0.007843138;
				left_00.g = 0.011764706;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.GradientH(__this_01,fVar29 * 0.78,0.0,fVar29,fVar43,left_00,right_00);
			}
			(this.blinkRect).m_Width = 0.0;
			(this.blinkRect).m_Height = 0.0;
			(this.blinkRect).m_XMin = 0.0;
			(this.blinkRect).m_YMin = 0.0;
			fVar30 = q * 4.4;
			fVar35 = q * 4.2;
			bVar20 = System_String.IsNullOrEmpty(this.eyebrow);
			if (!bVar20) {
				in_s7 = 0.5;
				fVar41 = q * 1.6;
				fVar37 = fVar35 + fVar41 * 0.5;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Disc(__this_01,fVar30 + q * 0.4,fVar37,q * 0.4,this.accent,0x18);
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar31 = 1.45;
				if (3 < this.kind - 6U) {
					fVar31 = 1.25;
				}
				fVar32 = (this.accent).a;
				fVar36 = fVar30 + q * -0.2;
				uVar21 = (this.accent).g;
				uVar24 = (this.accent).b;
				(this.blinkRect).m_XMin = fVar36;
				fVar38 = (this.accent).r;
				method = this.uiFont;
				pSVar28 = this.eyebrow;
				fVar33 = fVar37 - q * 0.6;
				fVar42 = (q * 0.6 + fVar37) - fVar33;
				(this.blinkRect).m_YMin = fVar33;
				(this.blinkRect).m_Width = (q + fVar30) - fVar36;
				(this.blinkRect).m_Height = fVar42;
				c.g = (float)uVar21;
				c.r = fVar38;
				c.b = (float)uVar24;
				c.a = fVar32;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,pSVar28,method,q * fVar31,fVar30 + fVar41,fVar35,fVar29 - q,fVar35 + fVar41,c,0x1001,fVar42,false,in_s7);
				fVar35 = fVar35 + fVar41 + q * 1.3;
			}
			fVar37 = fVar29 - fVar30;
			fVar35 = Wardraft_CargoPlane_Shop_BundleTablet.Title(this,__this_01,fVar30,fVar29 - q,fVar35,q,method);
			fVar35 = q * 1.3 + fVar35;
			bVar20 = System_String.IsNullOrEmpty(this.tagLine);
			if (!bVar20) {
				fVar41 = 1.25;
				if (8.0 <= this.titleSize) {
					fVar41 = 1.0;
				}
				fVar41 = q * 31.5 * fVar41;
				if (fVar37 - q <= fVar41) {
					fVar41 = fVar37 - q;
				}
				fVar31 = q * 1.75;
				fVar32 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureHeight(__this_01,this.tagLine,this.uiFont,fVar31,fVar41,0.0,0.0);
				pSVar28 = this.tagLine;
				method = this.uiFont;
				iVar40 = this.kind;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar40 == 3) {
					UVar44 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#e4e9ee");
					fVar39 = UVar44.a;
					fVar38 = UVar44.b;
					fVar36 = UVar44.g;
					fVar33 = UVar44.r;
				}
				else {
					pWVar23 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					fVar33 = (pWVar23.TagC).r;
					fVar36 = (pWVar23.TagC).g;
					fVar38 = (pWVar23.TagC).b;
					fVar39 = (pWVar23.TagC).a;
				}
				c_00.g = fVar36;
				c_00.r = fVar33;
				c_00.b = fVar38;
				c_00.a = fVar39;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,pSVar28,method,fVar31,fVar30,fVar35, fVar30 + fVar41,fVar35 + fVar32,c_00,0x101,fVar42,true,in_s7);
				fVar35 = fVar35 + q * 1.3 + fVar32;
			}
			if (this.kind == 0) {
				fVar35 = Wardraft_CargoPlane_Shop_BundleTablet.GoreTiles(this,__this_01,fVar30,fVar37,fVar35,q,method);
			}
			else if ((this.slots != null) && (this.slots.Length != 0)) {
				fVar35 = Wardraft_CargoPlane_Shop_BundleTablet.Slots(this,__this_01,fVar30,fVar37,q * 0.6 + fVar35,q,method);
			}
			bVar20 = System_String.IsNullOrEmpty(this.fine);
			if (!bVar20) {
				method = this.uiFont;
				uVar25 = (this.accent).b;
				uVar4 = (this.accent).r;
				uVar5 = (this.accent).g;
				c_01.g = (float)uVar5;
				c_01.r = (float)uVar4;
				c_01.b = (float)uVar25;
				c_01.a = (this.accent).a;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,this.fine,method,q * 1.2,fVar30,fVar35, fVar29 - q,q * 1.6 + fVar35,c_01,0x1001,fVar42,false,in_s7);
			}
			Wardraft_CargoPlane_Shop_BundleTablet.Foot(this,__this_01,fVar30,fVar43 + q * -3.6,q,method);
			if (this.kind == 4) {
				Wardraft_CargoPlane_Shop_BundleTablet.PadStage(this,__this_01,q,method);
			}
			else if (this.kind == 0) {
				Wardraft_CargoPlane_Shop_BundleTablet.GoreStage(this,__this_01,q,method);
			}
			else {
				Wardraft_CargoPlane_Shop_BundleTablet.ItemStage(this,__this_01,q,method);
			}
			if (this.confirmOpen != false) {
				Wardraft_CargoPlane_Shop_BundleTablet.Confirm(this,__this_01,q,method);
			}
			fVar29 = UnityEngine_Time.get_unscaledTime();
			fVar29 = fVar29 - this.stampAt;
			if ((0.0 <= fVar29) && (fVar29 < 2.6)) {
				if (__this_01 != null) {
					fVar35 = fVar29 / 0.7;
					fVar30 = fVar35;
					if (1.0 < fVar35) {
						fVar30 = 1.0;
					}
					if (fVar35 < 0.0) {
						fVar30 = 0.0;
					}
					fVar37 = fVar30 + -1.0;
					__this_01._Layer_k__BackingField = 2;
					fVar35 = (float)func_0x05699ba0(fVar37,0x40400000);
					if ((0.7 <= fVar29) && (fVar30 = 1.0, 1.2 <= fVar29)) {
						fVar29 = (fVar29 + -1.2) / -1.4 + 1.0;
						fVar30 = 0.0;
						if ((0.0 <= fVar29) && (fVar30 = fVar29, 1.0 < fVar29)) {
							fVar30 = 1.0;
						}
					}
					uVar34._0_4_ = this.pageWidth;
					uVar34._4_4_ = this.pageHeight;
					uVar34 = NEON_scvtf(uVar34,4);
					centre.x = (float)uVar34 * 0.5;
					fVar41 = (float)((ulong)uVar34 >> 0x20) * 0.5;
					centre.y = fVar41;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.SetTransform(__this_01,centre,8.0, (fVar37 * fVar37 * 1.70158 + fVar35 * 2.70158 + 1.0) * -0.6 + 1.6);
					fVar35 = q * 9.0;
					fVar29 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(__this_01,"OWNED",this.displayFont,fVar35,0.06);
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar23 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					fVar37 = (centre.x - fVar29 * 0.5) - q * 3.0;
					fVar43 = (fVar41 - fVar35 * 0.5) - q;
					uVar14 = (pWVar23.Go).r;
					uVar15 = (pWVar23.Go).g;
					uVar16 = (pWVar23.Go).b;
					c_04.b = (float)uVar16;
					c_04.g = (float)uVar15;
					c_04.r = (float)uVar14;
					fVar29 = fVar37 + ((q * 3.0 + centre.x + fVar29 * 0.5) - fVar37);
					fVar41 = fVar43 + ((fVar35 * 0.5 + fVar41 + q) - fVar43);
					c_04.a = fVar30;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Frame(__this_01,fVar37,fVar43,fVar29,fVar41,q * 0.6,c_04);
					pWVar23 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					uVar17 = (pWVar23.Go).r;
					uVar18 = (pWVar23.Go).g;
					uVar19 = (pWVar23.Go).b;
					c_05.b = (float)uVar19;
					c_05.g = (float)uVar18;
					c_05.r = (float)uVar17;
					c_05.a = fVar30;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(__this_01,"OWNED",this.displayFont,fVar35,q + q + fVar37,fVar43, fVar29 - (q + q),fVar41,c_05,0x202,fVar42,false,in_s7);
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.ClearTransform(__this_01);
					__this_01._Layer_k__BackingField = 0;
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private float Title(BundleTabletCanvas c, float x0, float x1, float y, float q)
	{
		uint uVar1;
		UnityEngine_Color_o c_00;
		undefined1 auVar2 [12];
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Color_o c_04;
		UnityEngine_Color_o c_05;
		UnityEngine_Color_o c_06;
		UnityEngine_Color_o c_07;
		UnityEngine_Color_o c_08;
		UnityEngine_Color_o c_09;
		UnityEngine_Color_o c_10;
		System_String_array *pSVar3;
		TMPro_TextMeshPro_o *pTVar4;
		undefined8 *puVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		TMPro_TMP_FontAsset_o *pTVar9;
		float fVar10;
		float x0_00;
		float x0_01;
		float fVar11;
		float size;
		float fVar12;
		float x0_02;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		ulong uVar16;
		float fVar17;
		float x1_00;
		float size_00;
		float size_01;
		ulong in_d7;
		float size_02;
		float y0;
		UnityEngine_Color_o UVar18;
		UnityEngine_Color_o UVar19;
		undefined8 uStack_220;
		undefined8 uStack_218;
		undefined8 uStack_210;
		undefined8 uStack_208;
		undefined8 uStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		undefined8 uStack_1c8;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		pSVar8 = "";
		if (this.title != null) {
			pSVar8 = this.title;
		}
		if ((pSVar8 != null) && (pSVar3 = System_String.Split(pSVar8,10,0), pSVar3 != null)) {
			size_02 = this.titleSize * q;
			uVar6 = pSVar3.Length & 0xffffffff;
			if (0 < (int)pSVar3.Length) {
				uVar7 = 0;
				do {
					if (uVar6 <= uVar7) goto LAB_0271d230;
					if (c == null) goto LAB_0271d22c;
					fVar10 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,pSVar3[uVar7],this.displayFont,size_02,0.01);
					if ((x1 - x0 < fVar10) && (0.01 < fVar10)) {
						size_02 = size_02 * ((x1 - x0) / fVar10);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar6 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			fVar10 = size_02 * 0.08 + y;
			if (0 < (int)uVar6) {
				size_00 = size_02 * 1.015;
				x0_00 = x0 + size_02 * -0.003;
				size_01 = size_02 * 1.02;
				uVar16 = (ulong)(uint)size_01;
				fVar14 = q * 0.35;
				x0_01 = x0 + size_02 * -0.005;
				uVar7 = 0;
				y0 = fVar10;
				do {
					uVar13 = 0;
					fVar12 = (float)in_d7;
					fVar11 = (float)uVar16;
					if (uVar6 <= uVar7) {
		LAB_0271d230:
						ThrowIndexOutOfRangeException();
					}
					pSVar8 = pSVar3[uVar7];
					fVar10 = size_02 + y0;
					switch(this.kind) {
					case 0:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#00e5ff55");
						if (c != null) {
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_02,x0 - fVar14,y0,x1 - fVar14,fVar10,UVar18,0x1001, (float)uVar16,false,(float)in_d7);
							pTVar9 = this.displayFont;
							UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ff2233aa");
							fVar17 = UVar18.a;
							fVar15 = UVar18.b;
							fVar12 = UVar18.g;
							fVar11 = UVar18.r;
							size = size_02;
							x0_02 = fVar14 + x0;
							x1_00 = fVar14 + x1;
							goto code_r0x0271ccac;
						}
						goto LAB_0271d22c;
					case 1:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ff4a4a");
						if (c != null) {
							auVar2 = UVar18._0_12_;
							c_00.a = 0.22;
							c_00.r = (float)auVar2._0_4_;
							c_00.g = (float)auVar2._4_4_;
							c_00.b = (float)auVar2._8_4_;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_01,x0_01,y0,x1,fVar10,c_00,0x1001,fVar11,false,fVar12);
							c_01.b = 1.0;
							c_01.r = 1.0;
							c_01.g = 1.0;
							c_01.a = 1.0;
							pTVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,c_01,0x1001, fVar11,false,fVar12);
							if (pTVar4 != null) {
								TMPro_TMP_Text.set_enableVertexGradient(pTVar4,true);
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffd0cc");
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffd0cc");
								uStack_b8 = 0;
								uStack_c0 = 0;
								uStack_a8 = 0;
								uStack_b0 = 0;
								uStack_d8 = 0;
								uStack_e0 = 0;
								uStack_c8 = 0;
								uStack_d0 = 0;
								uVar16 = 0x3f800000;
								in_d7 = 0x3f800000;
								FUN_052d8f58(0x3f800000,0x3f800000,0x3f800000,0x3f800000,0x3f800000,0x3f800000, &uStack_e0,0);
								uStack_118 = uStack_d8;
								uStack_120 = uStack_e0;
								uStack_108 = uStack_c8;
								uStack_110 = uStack_d0;
								uStack_f8 = uStack_b8;
								uStack_100 = uStack_c0;
								uStack_e8 = uStack_a8;
								uStack_f0 = uStack_b0;
								FUN_052f644c(pTVar4,&uStack_120,0);
								goto LAB_0271d1dc;
							}
						}
						goto LAB_0271d22c;
					case 2:
						if ((c == null) || (c_02.b = 1.0, c_02.r = 1.0, c_02.g = 1.0, c_02.a = 1.0, pTVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,c_02,0x1001, fVar11,false,fVar12), pTVar4 == null)) goto LAB_0271d22c;
						TMPro_TMP_Text.set_enableVertexGradient(pTVar4,true);
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#fff1c4");
						UVar19 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#c08b23");
						in_d7 = (ulong)(uint)UVar19.a;
						uVar16 = (ulong)(uint)UVar19.b;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#a8761a");
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffdf8a");
						uStack_b8 = 0;
						uStack_c0 = 0;
						uStack_a8 = 0;
						uStack_b0 = 0;
						uStack_d8 = 0;
						uStack_e0 = 0;
						uStack_c8 = 0;
						uStack_d0 = 0;
						FUN_052d8f58(UVar18.r,UVar18.g,UVar18.b,UVar18.a,UVar19.r,UVar19.g,&uStack_e0,0);
						puVar5 = &uStack_160;
						uStack_158 = uStack_d8;
						uStack_160 = uStack_e0;
						uStack_148 = uStack_c8;
						uStack_150 = uStack_d0;
						uStack_138 = uStack_b8;
						uStack_140 = uStack_c0;
						uStack_128 = uStack_a8;
						uStack_130 = uStack_b0;
						break;
					case 3:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (c != null) {
							c_03.b = 1.0;
							c_03.r = 1.0;
							c_03.g = 1.0;
							c_03.a = 0.18;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_00,x0_00,y0,x1,fVar10,c_03,0x1001,(float)uVar16,false, (float)in_d7);
							c_04.b = 1.0;
							c_04.r = 1.0;
							c_04.g = 1.0;
							c_04.a = 1.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,c_04,0x1001, (float)uVar16,false,(float)in_d7);
							goto LAB_0271d1dc;
						}
						goto LAB_0271d22c;
					default:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff");
						fVar15 = UVar18.b;
						fVar12 = UVar18.g;
						fVar11 = UVar18.r;
						if (c != null) {
							fVar17 = 0.3;
							size = size_00;
							x0_02 = x0_00;
							x1_00 = x1;
		code_r0x0271ccac:
							c_05.g = fVar12;
							c_05.r = fVar11;
							c_05.b = fVar15;
							c_05.a = fVar17;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size,x0_02,y0,x1_00,fVar10,c_05,0x1001,(float)uVar16,false, (float)in_d7);
							pTVar9 = this.displayFont;
		LAB_0271cedc:
							c_09.b = 1.0;
							c_09.r = 1.0;
							c_09.g = 1.0;
							c_09.a = 1.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_02,x0,y0,x1,fVar10,c_09,0x1001,(float)uVar16,false, (float)in_d7);
							goto LAB_0271d1dc;
						}
						goto LAB_0271d22c;
					case 6:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#9fd8ff");
						if (c == null) goto LAB_0271d22c;
						auVar2 = UVar18._0_12_;
						c_06.a = 0.3;
						c_06.r = (float)auVar2._0_4_;
						c_06.g = (float)auVar2._4_4_;
						c_06.b = (float)auVar2._8_4_;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_01,x0_01,y0,x1,fVar10,c_06,0x1001,fVar11,false,fVar12);
						c_07.b = 1.0;
						c_07.r = 1.0;
						c_07.g = 1.0;
						c_07.a = 1.0;
						pTVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,c_07,0x1001, fVar11,false,fVar12);
						if (pTVar4 == null) goto LAB_0271d22c;
						TMPro_TMP_Text.set_enableVertexGradient(pTVar4,true);
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#e6f6ff");
						in_d7 = (ulong)(uint)UVar18.a;
						uVar16 = (ulong)(uint)UVar18.b;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#a9d6f5");
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#d8efff");
						uStack_b8 = 0;
						uStack_c0 = 0;
						uStack_a8 = 0;
						uStack_b0 = 0;
						uStack_d8 = 0;
						uStack_e0 = 0;
						uStack_c8 = 0;
						uStack_d0 = 0;
						FUN_052d8f58(0x3f800000,0x3f800000,0x3f800000,0x3f800000,UVar18.r,UVar18.g,&uStack_e0,0);
						puVar5 = &uStack_1a0;
						uStack_198 = uStack_d8;
						uStack_1a0 = uStack_e0;
						uStack_188 = uStack_c8;
						uStack_190 = uStack_d0;
						uStack_178 = uStack_b8;
						uStack_180 = uStack_c0;
						uStack_168 = uStack_a8;
						uStack_170 = uStack_b0;
						break;
					case 7:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#e0262e");
						if (c != null) {
							auVar2 = UVar18._0_12_;
							c_08.a = 0.3;
							c_08.r = (float)auVar2._0_4_;
							c_08.g = (float)auVar2._4_4_;
							c_08.b = (float)auVar2._8_4_;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_00,x0_00,y0,x1,fVar10,c_08,0x1001,(float)uVar16,false, (float)in_d7);
							pTVar9 = this.displayFont;
							goto LAB_0271cedc;
						}
						goto LAB_0271d22c;
					case 8:
						pTVar9 = this.displayFont;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#a8c070");
						if (c == null) goto LAB_0271d22c;
						auVar2 = UVar18._0_12_;
						UVar19.a = 0.25;
						UVar19.r = (float)auVar2._0_4_;
						UVar19.g = (float)auVar2._4_4_;
						UVar19.b = (float)auVar2._8_4_;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,pTVar9,size_00,x0_00,y0,x1,fVar10,UVar19,0x1001,fVar11,false,fVar12);
						c_10.b = 1.0;
						c_10.r = 1.0;
						c_10.g = 1.0;
						c_10.a = 1.0;
						pTVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,c_10,0x1001, fVar11,false,fVar12);
						if (pTVar4 == null) goto LAB_0271d22c;
						TMPro_TMP_Text.set_enableVertexGradient(pTVar4,true);
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#f2f4ea");
						UVar19 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#f2f4ea");
						in_d7 = (ulong)(uint)UVar19.a;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#c9d3b0");
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#c9d3b0");
						uStack_b8 = 0;
						uStack_c0 = 0;
						uStack_a8 = 0;
						uStack_b0 = 0;
						uStack_d8 = 0;
						uStack_e0 = 0;
						uStack_c8 = 0;
						uStack_d0 = 0;
						uVar16 = (ulong)(uint)UVar19.b;
						FUN_052d8f58(UVar18.r,UVar18.g,UVar18.b,UVar18.a,UVar19.r,CONCAT44(uVar13,UVar19.g), &uStack_e0,0);
						puVar5 = &uStack_1e0;
						uStack_1d8 = uStack_d8;
						uStack_1e0 = uStack_e0;
						uStack_1c8 = uStack_c8;
						uStack_1d0 = uStack_d0;
						uStack_1b8 = uStack_b8;
						uStack_1c0 = uStack_c0;
						uStack_1a8 = uStack_a8;
						uStack_1b0 = uStack_b0;
						break;
					case 9:
						if ((c == null) || (UVar18.b = 1.0, UVar18.r = 1.0, UVar18.g = 1.0, UVar18.a = 1.0, pTVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar8,this.displayFont,size_02,x0,y0,x1,fVar10,UVar18,0x1001, fVar11,false,fVar12), pTVar4 == null)) goto LAB_0271d22c;
						TMPro_TMP_Text.set_enableVertexGradient(pTVar4,true);
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#fff1c4");
						UVar19 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#c08b23");
						in_d7 = (ulong)(uint)UVar19.a;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#a8761a");
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffdf8a");
						uStack_b8 = 0;
						uStack_c0 = 0;
						uStack_a8 = 0;
						uStack_b0 = 0;
						uStack_d8 = 0;
						uStack_e0 = 0;
						uStack_c8 = 0;
						uStack_d0 = 0;
						uVar16 = (ulong)(uint)UVar19.b;
						FUN_052d8f58(UVar18.r,UVar18.g,UVar18.b,UVar18.a,UVar19.r,CONCAT44(uVar13,UVar19.g), &uStack_e0,0);
						puVar5 = &uStack_220;
						uStack_218 = uStack_d8;
						uStack_220 = uStack_e0;
						uStack_208 = uStack_c8;
						uStack_210 = uStack_d0;
						uStack_1f8 = uStack_b8;
						uStack_200 = uStack_c0;
						uStack_1e8 = uStack_a8;
						uStack_1f0 = uStack_b0;
					}
					FUN_052f644c(pTVar4,puVar5,0);
		LAB_0271d1dc:
					uVar1 = (uint)pSVar3.Length;
					uVar6 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					y0 = fVar10;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return size_02 * 0.02 + fVar10;
		}
		LAB_0271d22c:
		ThrowNullReferenceException();
	}

	private bool get_CleanTiles()
	{
		return this.kind - 6U < 4;
	}

	private float FootTop(float q)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_BundleDefinition_o *pWVar2;
		int iVar3;
		float fVar4;
		float fVar5;

		iVar3 = this.pageHeight;
		pWVar2 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		fVar5 = (float)iVar3 + q * -3.6 + q * -5.8;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this.bundle;
			if (pWVar2 == null) goto LAB_02721474;
			if (0 < pWVar2.coins) {
				fVar5 = fVar5 - (q * 2.8 + q);
			}
		}
		else {
			pWVar2 = this.bundle;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this.bundle;
			if (pWVar2 == null) {
		LAB_02721474:
				ThrowNullReferenceException();
			}
			if (0 < pWVar2.valuePercent) {
				bVar1 = System_String.IsNullOrEmpty(pWVar2.valueLine);
				fVar4 = 0.0;
				if (!bVar1) {
					fVar4 = q * 0.35 + q * 1.35 * 1.25;
				}
				fVar5 = fVar5 - (q * 1.1 + q * 3.3 + q * 0.35 + q * 1.05 * 1.3 + fVar4);
			}
		}
		return fVar5;
	}

	private float CleanTileFont(BundleTabletCanvas c, float q, float labelW)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_BundleTablet__c *pSVar7;
		long lVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		System_Collections_Generic_List_BundleTablet__o *pSVar12;
		TMPro_TMP_FontAsset_o *x_00;
		long lVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		UnityEngine_TextCore_FaceInfo_o UStack_e0;

		UStack_e0.m_SubscriptSize = 0.0;
		UStack_e0.m_UnderlineOffset = 0.0;
		UStack_e0.m_SuperscriptSize = 0.0;
		UStack_e0.m_SubscriptOffset = 0.0;
		UStack_e0.m_StrikethroughThickness = 0.0;
		UStack_e0.m_TabWidth = 0.0;
		UStack_e0.m_UnderlineThickness = 0.0;
		UStack_e0.m_StrikethroughOffset = 0.0;
		UStack_e0.m_AscentLine = 0.0;
		UStack_e0.m_CapLine = 0.0;
		UStack_e0.m_UnitsPerEM = 0;
		UStack_e0.m_LineHeight = 0.0;
		UStack_e0.m_DescentLine = 0.0;
		UStack_e0.m_SuperscriptOffset = 0.0;
		UStack_e0.m_MeanLine = 0.0;
		UStack_e0.m_Baseline = 0.0;
		UStack_e0.m_FamilyName = 0x0;
		UStack_e0.m_FaceIndex = 0;
		UStack_e0._4_4_ = 0;
		UStack_e0.m_PointSize = 0;
		UStack_e0.m_Scale = 0.0;
		UStack_e0.m_StyleName = 0x0;
		uStack_f8 = 0;
		uStack_100 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_118 = 0;
		uStack_120 = 0;
		uStack_108 = 0;
		uStack_110 = 0;
		uStack_138 = 0;
		uStack_140 = 0;
		uStack_128 = 0;
		uStack_130 = 0;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar12 = Wardraft_CargoPlane_Shop_BundleTablet.all;
		if (pSVar12 != null) {
			pSVar7 = pSVar12.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar11 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleTablet>_TypeInfo) {
						pVVar4 = &(pSVar7.vtable)._0_Equals + *piVar11;
						goto LAB_027215d4;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar12,System_Collections_Generic_IEnumerable<BundleTablet>_TypeInfo,0);
		LAB_027215d4:
			fVar16 = q * 1.5;
			plVar5 = (long *)(*pVVar4.methodPtr)(pSVar12,pVVar4.method);
			do {
				lVar8 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar6 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02721664;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02721664:
				uVar10 = (*(code *)*puVar6)(plVar5,puVar6[1]);
				if ((uVar10 & 1) == 0) {
					if (plVar5 == (long *)0x0) goto LAB_027217e8;
					lVar8 = *plVar5;
					uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
					if (uVar10 == 0) goto LAB_027217c0;
					piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					goto LAB_027217a8;
				}
				lVar8 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_BundleTablet__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<BundleTablet>_TypeInfo) {
							puVar6 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_027216c0;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_Generic_IEnumerator<BundleTablet>_TypeInfo, 0);
		LAB_027216c0:
				x = (*(code *)*puVar6)(plVar5,puVar6[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (((*(int *)&x[1].monitor - 6U < 4) && (lVar8 = x[4].m_CachedPtr, lVar8 != 0)) && (uVar10 = *(ulong *)(lVar8 + 0x18), 0 < (int)uVar10)) {
						lVar13 = 0;
						do {
							lVar9 = *(long *)(lVar8 + 0x20 + lVar13 * 8);
							fVar14 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,*(System_String_o **)(lVar9 + 0x10),this.uiFont,fVar16,0.0);
							if ((labelW < fVar14) && (0.01 < fVar14)) {
								fVar16 = fVar16 * (labelW / fVar14);
							}
							uVar10 = (ulong)*(uint *)(lVar8 + 0x18);
							lVar13 = lVar13 + 1;
						} while ((int)lVar13 < (int)*(uint *)(lVar8 + 0x18));
					}
				}
			} while( true );
		}
		LAB_027218fc:
		ThrowNullReferenceException();
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
		LAB_027217a8:
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar6 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_027217dc;
			}
		}
		LAB_027217c0:
		puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_027217dc:
		(*(code *)*puVar6)(plVar5,puVar6[1]);
		LAB_027217e8:
		x_00 = this.uiFont;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			if (this.uiFont == null) goto LAB_027218fc;
			func_0x05699ae0(&uStack_140,&this.uiFont.m_FaceInfo,0x60);
		}
		else {
			uStack_f8 = 0;
			uStack_100 = 0;
			uStack_e8 = 0;
			uStack_f0 = 0;
			uStack_118 = 0;
			uStack_120 = 0;
			uStack_108 = 0;
			uStack_110 = 0;
			uStack_138 = 0;
			uStack_140 = 0;
			uStack_128 = 0;
			uStack_130 = 0;
		}
		func_0x05699ae0(&UStack_e0,&uStack_140,0x60);
		iVar3 = UnityEngine_TextCore_FaceInfo.get_pointSize(&UStack_e0);
		fVar14 = 0.7;
		if ((0 < iVar3) && (fVar15 = UnityEngine_TextCore_FaceInfo.get_capLine(&UStack_e0), 0.0 < fVar15)) {
			fVar14 = UnityEngine_TextCore_FaceInfo.get_capLine(&UStack_e0);
			iVar3 = UnityEngine_TextCore_FaceInfo.get_pointSize(&UStack_e0);
			fVar14 = fVar14 / (float)iVar3;
		}
		fVar16 = (float)(int)(fVar16 * fVar14);
		if (fVar16 <= 1.0) {
			fVar16 = 1.0;
		}
		return fVar16 / fVar14;
	}

	private float SlotsClean(BundleTabletCanvas c, float x0, float colW, float y, float q)
	{
		uint uVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		uint uVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o tint;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o bottom;
		bool bVar12;
		int iVar13;
		int iVar14;
		System_Object_array *args;
		Il2CppObject *pIVar15;
		long lVar16;
		System_String_o *pSVar17;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_00;
		undefined8 uVar18;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1_00;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1_01;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		TMPro_TMP_FontAsset_o *font;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar19;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar20;
		UnityEngine_Texture_o *tex;
		UnityEngine_Object_o *x;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x_00;
		uint uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float x1;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float x0_00;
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
		float fVar43;
		UnityEngine_Rect_o r;
		UnityEngine_Color_o UVar44;
		UnityEngine_Vector4_o st;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		int iStack_a4;

		method_00 = c;
		if (this.slots == null) {
		LAB_027225d8:
			ThrowNullReferenceException();
		}
		uVar5 = (uint)this.slots.Length;
		uVar1 = uVar5;
		if (3 < (int)uVar5) {
			uVar1 = 4;
		}
		if ((int)uVar1 < 2) {
			uVar1 = 1;
		}
		fVar30 = q * 0.7;
		fVar31 = q * 9.9;
		fVar25 = (colW - fVar30 * (float)(int)(uVar1 - 1)) / (float)(int)uVar1;
		fVar7 = fVar31;
		if (fVar25 <= fVar31) {
			fVar7 = fVar25;
		}
		fVar25 = q * 6.2;
		if (fVar7 - q <= q * 6.2) {
			fVar25 = fVar7 - q;
		}
		fVar38 = q * 0.4;
		fVar28 = q * 1.6;
		fVar26 = q * 0.75;
		fVar35 = (fVar30 + colW) / (fVar30 + fVar7) + 0.001;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		uVar1 = 0x80000000;
		if ((float)(int)fVar35 != INFINITY) {
			uVar1 = (int)fVar35;
		}
		if ((int)uVar1 < 2) {
			uVar1 = 1;
		}
		fVar35 = fVar38 + fVar28 + fVar38 + fVar26 + fVar25;
		iVar13 = 0;
		if (uVar1 != 0) {
			iVar13 = (int)(uVar5 + uVar1 + -1) / (int)uVar1;
		}
		fVar39 = (float)iVar13;
		fVar42 = fVar30 * (float)(iVar13 + -1);
		fVar22 = Wardraft_CargoPlane_Shop_BundleTablet.FootTop(this,q,method_00);
		fVar32 = q * 1.3;
		fVar22 = (((fVar22 - fVar32) - y) - fVar42) / fVar39;
		method_01 = extraout_x1_02;
		if (this.crowdLogged == false) {
			this.crowdLogged = true;
			args = func_0x02600adc(object___TypeInfo,4);
			iStack_a4 = this.kind;
			pIVar15 =  func_0x02600b74(Wardraft_CargoPlane_Shop_BundleTabletKind_TypeInfo,&iStack_a4);
			if (args == null) goto LAB_027225d8;
			if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar16 == 0)) {
		LAB_027225e0:
				uVar18 = func_0x02600cac();
				FUN_02600b5c(uVar18,0);
			}
			if ((int)args.Length == 0) {
		LAB_027225dc:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pIVar15;
			func_0x026009b8(args.m_Items,pIVar15);
			fStack_a8 = fVar22 / q;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_027225e0;
			if ((uint)args.Length < 2) goto LAB_027225dc;
			args[1] = pIVar15;
			func_0x026009b8(args.m_Items + 1,pIVar15);
			fStack_ac = fVar35 / q;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_ac);
			if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_027225e0;
			if ((uint)args.Length < 3) goto LAB_027225dc;
			args[2] = pIVar15;
			func_0x026009b8(args.m_Items + 2,pIVar15);
			fStack_b0 = (((fVar22 - fVar26) - (fVar38 + fVar38)) - fVar28) / q;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_b0);
			if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_027225e0;
			if ((uint)args.Length < 4) goto LAB_027225dc;
			args[3] = pIVar15;
			func_0x026009b8(args.m_Items + 3,pIVar15);
			pSVar17 = System_String.Format("[BundleTablet] {0}: tile room {1:F2}q, cell {2:F2}q, max square {3:F2}q (run 6)",args);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar17);
			method_01 = extraout_x1_03;
		}
		fStack_110 = fVar35 * fVar39 + fVar42;
		fVar23 = Wardraft_CargoPlane_Shop_BundleTablet.FootTop(this,q,method_01);
		fVar23 = (fVar23 - fVar32) - fStack_110;
		if (fVar23 < y) {
			fVar22 = ((fVar22 - fVar26) - (fVar38 + fVar38)) - fVar28;
			fVar35 = fVar25;
			if (fVar22 <= fVar25) {
				fVar35 = fVar22;
			}
			fVar25 = q * 4.0;
			if (q * 4.0 <= fVar35) {
				fVar25 = fVar35;
			}
			fVar35 = fVar38 + fVar28 + fVar38 + fVar26 + fVar25;
			fStack_110 = fVar42 + fVar35 * fVar39;
			fVar23 = y;
			if (this.crowdWarned == false) {
				this.crowdWarned = true;
				iStack_a4 = this.kind;
				pIVar15 =  func_0x02600b74(Wardraft_CargoPlane_Shop_BundleTabletKind_TypeInfo,&iStack_a4);
				fStack_a8 = fVar25 / q;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_a8);
				fStack_ac = 6.2;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				pSVar17 = System_String.Format("[BundleTablet] {0}: tile row crowded, squares {1:F2}q (want {2}q)",pIVar15,arg1,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar17);
			}
		}
		__this_00 = Wardraft_Arsenal_ArsenalCatalog.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		font = 0x0;
		bVar12 = UnityEngine_Object.op_Inequality(__this_00,null);
		tex = 0x0;
		if (bVar12) {
			if (__this_00 == null) goto LAB_027225d8;
			x = __this_00.thumbMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			font = 0x0;
			bVar12 = UnityEngine_Object.op_Inequality(x,null);
			tex = 0x0;
			if (bVar12) {
				if (__this_00.thumbMaterial == null) goto LAB_027225d8;
				tex = UnityEngine_Material.get_mainTexture(__this_00.thumbMaterial);
			}
		}
		fVar31 = Wardraft_CargoPlane_Shop_BundleTablet.CleanTileFont(this,c,q,fVar31 + q * -0.5,font);
		if (0 < (int)uVar5) {
			fVar22 = q * 0.09;
			if (q * 0.09 <= 1.2) {
				fVar22 = 1.2;
			}
			fStack_10c = 0.95;
			fVar39 = q * 0.16;
			if (q * 0.16 <= 1.6) {
				fVar39 = 1.6;
			}
			uVar21 = 0;
			fStack_108 = 0.1;
			do {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = 0;
				if (uVar1 != 0) {
					uVar6 = uVar21 / uVar1;
				}
				fVar41 = fVar23 + (fVar30 + fVar35) * (float)(int)uVar6;
				x0_00 = (fVar30 + fVar7) * (float)(int)(uVar21 - uVar6 * uVar1) + x0;
				fVar36 = (fVar35 + fVar41) - fVar41;
				r.m_Width = (fVar7 + x0_00) - x0_00;
				r.m_YMin = fVar41;
				r.m_XMin = x0_00;
				r.m_Height = fVar36;
				Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r,uVar21 + 10,font);
				uVar6 = this.sel;
				fVar42 = 1.0;
				fStack_b4 = r.m_Width;
				if ((uVar21 + 10 == this.pressedId) && (fVar24 = UnityEngine_Time.get_unscaledTime(), fVar42 = 1.0, fVar24 - this.pressedAt < 0.15)) {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar42 = fVar36 * 0.5;
					fStack_b4 = r.m_Width * 0.95;
					fVar36 = fVar36 * 0.95;
					x0_00 = (x0_00 + r.m_Width * 0.5) - fStack_b4 * 0.5;
					fVar41 = (fVar41 + fVar42) - fVar36 * 0.5;
					fVar42 = fStack_10c;
				}
				if (uVar21 == uVar6) {
					fVar24 = (this.accent).r;
					fVar37 = (this.accent).g;
					fVar33 = (this.accent).b;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar34 = (this.accent).r;
					fVar40 = (this.accent).g;
					fVar43 = (this.accent).b;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar27 = 0.2;
					fVar29 = fStack_108;
				}
				else {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar44 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#11151af0");
					fVar27 = UVar44.a;
					fVar33 = UVar44.b;
					fVar37 = UVar44.g;
					fVar24 = UVar44.r;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar44 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0a0c0ff0");
					fVar29 = UVar44.a;
					fVar43 = UVar44.b;
					fVar40 = UVar44.g;
					fVar34 = UVar44.r;
				}
				if (c == null) goto LAB_027225d8;
				x1 = x0_00 + fStack_b4;
				UVar44.g = fVar37;
				UVar44.r = fVar24;
				UVar44.b = fVar33;
				UVar44.a = fVar27;
				bottom.g = fVar40;
				bottom.r = fVar34;
				bottom.b = fVar43;
				bottom.a = fVar29;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0_00,fVar41,x1,fVar41 + fVar36,q,q,UVar44,bottom);
				if (uVar21 == uVar6) {
					fVar37 = (this.accent).r;
					fVar33 = (this.accent).g;
					fVar27 = (this.accent).b;
					fVar29 = (this.accent).a;
					fVar24 = fVar39;
				}
				else {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar44 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff26");
					fVar29 = UVar44.a;
					fVar27 = UVar44.b;
					fVar33 = UVar44.g;
					fVar37 = UVar44.r;
					fVar24 = fVar22;
				}
				c_00.g = fVar33;
				c_00.r = fVar37;
				c_00.b = fVar27;
				c_00.a = fVar29;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,x0_00,fVar41,x1,fVar41 + fVar36,q,fVar24,c_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(__this_00,null);
				x_00 = 0x0;
				if (bVar12) {
					pWVar19 = this.slots;
					if (pWVar19 == null) goto LAB_027225d8;
					if ((uint)pWVar19.Length <= uVar21) goto LAB_027225dc;
					if ((pWVar19[(int)uVar21] == null) || (__this_00 == null)) goto LAB_027225d8;
					x_00 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_00,pWVar19[(int)uVar21].thumbId);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar36 = fVar25 * fVar42;
				fVar41 = fVar41 + fVar26 * fVar42;
				bVar12 = UnityEngine_Object.op_Inequality(tex,null);
				if (bVar12) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar12) {
						if (x_00 == null) goto LAB_027225d8;
						fVar24 = (x_00.thumbRect).z;
						if (0.0 < fVar24) {
							if (tex == null) goto LAB_027225d8;
							iVar13 = (*(tex.klass.vtable)._4_get_width.methodPtr) (tex,(tex.klass.vtable)._4_get_width.method);
							fVar37 = (x_00.thumbRect).w;
							iVar14 = (*(tex.klass.vtable)._6_get_height.methodPtr) (tex,(tex.klass.vtable)._6_get_height.method);
							fVar24 = (fVar24 * (float)iVar13) / (fVar37 * (float)iVar14);
							if (fVar24 <= 1.0) {
								fVar37 = fVar36 * fVar24;
								fVar24 = fVar36;
							}
							else {
								fVar37 = fVar36;
								fVar24 = fVar36 / fVar24;
							}
							uVar8 = (x_00.thumbRect).x;
							uVar9 = (x_00.thumbRect).y;
							st.w = (float)uVar9;
							st.z = (float)uVar8;
							uVar10 = (x_00.thumbRect).z;
							uVar11 = (x_00.thumbRect).w;
							st.y = (float)uVar11;
							st.x = (float)uVar10;
							fVar27 = x0_00 + fStack_b4 * 0.5;
							fVar33 = fVar41 + (fVar36 - fVar24) * 0.5;
							tint.b = 1.0;
							tint.r = 1.0;
							tint.g = 1.0;
							tint.a = 1.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Image(c,tex,st,fVar27 - fVar37 * 0.5,fVar33,fVar27 + fVar37 * 0.5,fVar24 + fVar33, tint);
						}
					}
				}
				pWVar19 = this.slots;
				if (pWVar19 == null) goto LAB_027225d8;
				if ((uint)pWVar19.Length <= uVar21) goto LAB_027225dc;
				if (pWVar19[(int)uVar21] == null) goto LAB_027225d8;
				pSVar17 = pWVar19[(int)uVar21].label;
				font = this.uiFont;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = uVar21 != uVar6;
				fVar24 = q * 0.25 * fVar42;
				fVar41 = fVar38 * fVar42 + fVar36 + fVar41;
				pWVar20 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
				lVar16 = 0xd8;
				if (bVar12) {
					lVar16 = 0x128;
				}
				lVar2 = 0xdc;
				if (bVar12) {
					lVar2 = 300;
				}
				lVar3 = 0xe0;
				if (bVar12) {
					lVar3 = 0x130;
				}
				lVar4 = 0xe4;
				if (bVar12) {
					lVar4 = 0x134;
				}
				fVar36 = *(float *)((long)&pWVar20.all + lVar3);
				fVar37 = *(float *)((long)&pWVar20.all + lVar2);
				c_01.g = fVar37;
				c_01.r = (float)*(undefined4 *)((long)&pWVar20.all + lVar16);
				c_01.b = fVar36;
				c_01.a = *(float *)((long)&pWVar20.all + lVar4);
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar17,font,fVar31 * fVar42,x0_00 + fVar24,fVar41,x1 - fVar24, fVar28 * fVar42 + fVar41,c_01,0x202,fVar36,false,fVar37);
				uVar21 = uVar21 + 1;
			} while (uVar5 != uVar21);
		}
		return fVar32 + fVar23 + fStack_110;
	}

	private float Slots(BundleTabletCanvas c, float x0, float colW, float y, float q)
	{
		UnityEngine_Color_o *pUVar1;
		uint uVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		uint uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o tint;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Color_o c_04;
		UnityEngine_Color_o tint_00;
		UnityEngine_Color_o c_05;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		bool bVar20;
		int iVar21;
		int iVar22;
		System_Object_array *args;
		Il2CppObject *pIVar23;
		long lVar24;
		System_String_o *pSVar25;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		Wardraft_Arsenal_ArsenalCatalog_o *pWVar26;
		undefined8 uVar27;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1_00;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *extraout_x1_01;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas_o *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		TMPro_TMP_FontAsset_o *pTVar28;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar29;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar30;
		undefined4 uVar31;
		UnityEngine_Texture_o *pUVar32;
		UnityEngine_Object_o *pUVar33;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar34;
		uint uVar35;
		uint uVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float x1;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		ulong uVar49;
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
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		UnityEngine_Rect_o r;
		UnityEngine_Vector4_o st;
		UnityEngine_Rect_o r_00;
		UnityEngine_Color_o UVar66;
		UnityEngine_Vector4_o st_00;
		float fVar67;
		float fStack_d4;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		fStack_ac = x0;
		fStack_a8 = y;
		fVar39 = fStack_a8;
		fVar42 = fStack_ac;
		if (this.kind - 6U < 4) {
			method_00 = c;
			if (this.slots == null) {
		LAB_027225d8:
				ThrowNullReferenceException();
			}
			uVar35 = (uint)this.slots.Length;
			uVar2 = uVar35;
			if (3 < (int)uVar35) {
				uVar2 = 4;
			}
			if ((int)uVar2 < 2) {
				uVar2 = 1;
			}
			fVar47 = q * 0.7;
			fVar48 = q * 9.9;
			fVar41 = (colW - fVar47 * (float)(int)(uVar2 - 1)) / (float)(int)uVar2;
			fVar40 = fVar48;
			if (fVar41 <= fVar48) {
				fVar40 = fVar41;
			}
			fVar41 = q * 6.2;
			if (fVar40 - q <= q * 6.2) {
				fVar41 = fVar40 - q;
			}
			fVar59 = q * 0.4;
			fVar44 = q * 1.6;
			fVar43 = q * 0.75;
			fVar56 = (fVar47 + colW) / (fVar47 + fVar40) + 0.001;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			uVar2 = 0x80000000;
			if ((float)(int)fVar56 != INFINITY) {
				uVar2 = (int)fVar56;
			}
			if ((int)uVar2 < 2) {
				uVar2 = 1;
			}
			fVar56 = fVar59 + fVar44 + fVar59 + fVar43 + fVar41;
			iVar21 = 0;
			if (uVar2 != 0) {
				iVar21 = (int)(uVar35 + uVar2 + -1) / (int)uVar2;
			}
			fVar60 = (float)iVar21;
			fVar64 = fVar47 * (float)(iVar21 + -1);
			fVar37 = Wardraft_CargoPlane_Shop_BundleTablet.FootTop(this,q,method_00);
			fVar51 = q * 1.3;
			fVar37 = (((fVar37 - fVar51) - fVar39) - fVar64) / fVar60;
			method_01 = extraout_x1_02;
			if (this.crowdLogged == false) {
				this.crowdLogged = true;
				args = func_0x02600adc(object___TypeInfo,4);
				fStack_a4 = (float)this.kind;
				pIVar23 =  func_0x02600b74(Wardraft_CargoPlane_Shop_BundleTabletKind_TypeInfo,&fStack_a4);
				if (args == null) goto LAB_027225d8;
				if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((args.obj).klass)._1).element_class), lVar24 == 0)) {
		LAB_027225e0:
					uVar27 = func_0x02600cac();
					FUN_02600b5c(uVar27,0);
				}
				if ((int)args.Length == 0) {
		LAB_027225dc:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar23;
				func_0x026009b8(args.m_Items,pIVar23);
				fStack_a8 = fVar37 / q;
				pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_a8);
				if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((args.obj).klass)._1).element_class), lVar24 == 0)) goto LAB_027225e0;
				if ((uint)args.Length < 2) goto LAB_027225dc;
				args[1] = pIVar23;
				func_0x026009b8(args.m_Items + 1,pIVar23);
				fStack_ac = fVar56 / q;
				pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((args.obj).klass)._1).element_class), lVar24 == 0)) goto LAB_027225e0;
				if ((uint)args.Length < 3) goto LAB_027225dc;
				args[2] = pIVar23;
				func_0x026009b8(args.m_Items + 2,pIVar23);
				fStack_b0 = (((fVar37 - fVar43) - (fVar59 + fVar59)) - fVar44) / q;
				pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_b0);
				if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((args.obj).klass)._1).element_class), lVar24 == 0)) goto LAB_027225e0;
				if ((uint)args.Length < 4) goto LAB_027225dc;
				args[3] = pIVar23;
				func_0x026009b8(args.m_Items + 3,pIVar23);
				pSVar25 = System_String.Format("[BundleTablet] {0}: tile room {1:F2}q, cell {2:F2}q, max square {3:F2}q (run 6)",args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar25);
				method_01 = extraout_x1_03;
			}
			fVar62 = fVar56 * fVar60 + fVar64;
			fVar38 = Wardraft_CargoPlane_Shop_BundleTablet.FootTop(this,q,method_01);
			fVar38 = (fVar38 - fVar51) - fVar62;
			if (fVar38 < fVar39) {
				fVar37 = ((fVar37 - fVar43) - (fVar59 + fVar59)) - fVar44;
				fVar56 = fVar41;
				if (fVar37 <= fVar41) {
					fVar56 = fVar37;
				}
				fVar41 = q * 4.0;
				if (q * 4.0 <= fVar56) {
					fVar41 = fVar56;
				}
				fVar56 = fVar59 + fVar44 + fVar59 + fVar43 + fVar41;
				fVar62 = fVar64 + fVar56 * fVar60;
				fVar38 = fVar39;
				if (this.crowdWarned == false) {
					this.crowdWarned = true;
					fStack_a4 = (float)this.kind;
					pIVar23 =  func_0x02600b74(Wardraft_CargoPlane_Shop_BundleTabletKind_TypeInfo,&fStack_a4);
					fStack_a8 = fVar41 / q;
					arg1 = func_0x02600b74(float_TypeInfo,&fStack_a8);
					fStack_ac = 6.2;
					arg2 = func_0x02600b74(float_TypeInfo,&fStack_ac);
					pSVar25 = System_String.Format("[BundleTablet] {0}: tile row crowded, squares {1:F2}q (want {2}q)",pIVar23,arg1,arg2);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar25);
				}
			}
			pWVar26 = Wardraft_Arsenal_ArsenalCatalog.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pTVar28 = 0x0;
			bVar20 = UnityEngine_Object.op_Inequality(pWVar26,null);
			pUVar32 = 0x0;
			if (bVar20) {
				if (pWVar26 == null) goto LAB_027225d8;
				pUVar33 = pWVar26.thumbMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pTVar28 = 0x0;
				bVar20 = UnityEngine_Object.op_Inequality(pUVar33,null);
				pUVar32 = 0x0;
				if (bVar20) {
					if (pWVar26.thumbMaterial == null) goto LAB_027225d8;
					pUVar32 = UnityEngine_Material.get_mainTexture(pWVar26.thumbMaterial);
				}
			}
			fVar39 = Wardraft_CargoPlane_Shop_BundleTablet.CleanTileFont(this,c,q,fVar48 + q * -0.5,pTVar28);
			if (0 < (int)uVar35) {
				fVar48 = q * 0.09;
				if (q * 0.09 <= 1.2) {
					fVar48 = 1.2;
				}
				fVar60 = 0.95;
				fVar37 = q * 0.16;
				if (q * 0.16 <= 1.6) {
					fVar37 = 1.6;
				}
				uVar36 = 0;
				fVar67 = 0.15;
				fVar64 = 0.1;
				do {
					fVar54 = fVar64;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						fVar54 = fVar64;
					}
					uVar6 = 0;
					if (uVar2 != 0) {
						uVar6 = uVar36 / uVar2;
					}
					fVar63 = fVar38 + (fVar47 + fVar56) * (float)(int)uVar6;
					fVar52 = (fVar47 + fVar40) * (float)(int)(uVar36 - uVar6 * uVar2) + fVar42;
					fVar57 = (fVar56 + fVar63) - fVar63;
					r_00.m_Width = (fVar40 + fVar52) - fVar52;
					r_00.m_YMin = fVar63;
					r_00.m_XMin = fVar52;
					r_00.m_Height = fVar57;
					Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r_00,uVar36 + 10,pTVar28);
					uVar6 = this.sel;
					fVar50 = 1.0;
					fStack_b4 = r_00.m_Width;
					if ((uVar36 + 10 == this.pressedId) && (fVar64 = UnityEngine_Time.get_unscaledTime(), fVar50 = 1.0, fVar64 - this.pressedAt < fVar67)) {
						fVar50 = fVar60;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							fVar50 = fVar60;
						}
						fVar60 = fVar57 * 0.5;
						fStack_b4 = r_00.m_Width * fVar50;
						fVar57 = fVar57 * fVar50;
						fVar52 = (fVar52 + r_00.m_Width * 0.5) - fStack_b4 * 0.5;
						fVar63 = (fVar63 + fVar60) - fVar57 * 0.5;
						fVar60 = fVar50;
					}
					if (uVar36 == uVar6) {
						fVar46 = (this.accent).r;
						fVar58 = (this.accent).g;
						fVar53 = (this.accent).b;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar55 = (this.accent).r;
						fVar61 = (this.accent).g;
						fVar65 = (this.accent).b;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar45 = 0.2;
						fVar64 = fVar54;
					}
					else {
						fVar64 = fVar54;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							fVar64 = fVar54;
						}
						UVar66 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#11151af0");
						fVar45 = UVar66.a;
						fVar53 = UVar66.b;
						fVar58 = UVar66.g;
						fVar46 = UVar66.r;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar66 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0a0c0ff0");
						fVar54 = UVar66.a;
						fVar65 = UVar66.b;
						fVar61 = UVar66.g;
						fVar55 = UVar66.r;
					}
					if (c == null) goto LAB_027225d8;
					x1 = fVar52 + fStack_b4;
					UVar66.g = fVar58;
					UVar66.r = fVar46;
					UVar66.b = fVar53;
					UVar66.a = fVar45;
					bottom.g = fVar61;
					bottom.r = fVar55;
					bottom.b = fVar65;
					bottom.a = fVar54;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar52,fVar63,x1,fVar63 + fVar57,q,q,UVar66,bottom);
					if (uVar36 == uVar6) {
						fVar46 = (this.accent).r;
						fVar58 = (this.accent).g;
						fVar53 = (this.accent).b;
						fVar45 = (this.accent).a;
						fVar54 = fVar37;
					}
					else {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar66 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff26");
						fVar45 = UVar66.a;
						fVar53 = UVar66.b;
						fVar58 = UVar66.g;
						fVar46 = UVar66.r;
						fVar54 = fVar48;
					}
					c_00.g = fVar58;
					c_00.r = fVar46;
					c_00.b = fVar53;
					c_00.a = fVar45;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar52,fVar63,x1,fVar63 + fVar57,q,fVar54,c_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar20 = UnityEngine_Object.op_Inequality(pWVar26,null);
					pWVar34 = 0x0;
					if (bVar20) {
						pWVar29 = this.slots;
						if (pWVar29 == null) goto LAB_027225d8;
						if ((uint)pWVar29.Length <= uVar36) goto LAB_027225dc;
						if ((pWVar29[(int)uVar36] == null) || (pWVar26 == null)) goto LAB_027225d8;
						pWVar34 = Wardraft_Arsenal_ArsenalCatalog.Find(pWVar26,pWVar29[(int)uVar36].thumbId);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar54 = fVar41 * fVar50;
					fVar63 = fVar63 + fVar43 * fVar50;
					bVar20 = UnityEngine_Object.op_Inequality(pUVar32,null);
					if (bVar20) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar20 = UnityEngine_Object.op_Inequality(pWVar34,null);
						if (bVar20) {
							if (pWVar34 == null) goto LAB_027225d8;
							fVar57 = (pWVar34.thumbRect).z;
							if (0.0 < fVar57) {
								if (pUVar32 == null) goto LAB_027225d8;
								iVar21 = (*(pUVar32.klass.vtable)._4_get_width.methodPtr) (pUVar32,(pUVar32.klass.vtable)._4_get_width.method);
								fVar46 = (pWVar34.thumbRect).w;
								iVar22 = (*(pUVar32.klass.vtable)._6_get_height.methodPtr) (pUVar32,(pUVar32.klass.vtable)._6_get_height.method);
								fVar57 = (fVar57 * (float)iVar21) / (fVar46 * (float)iVar22);
								if (fVar57 <= 1.0) {
									fVar46 = fVar54 * fVar57;
									fVar57 = fVar54;
								}
								else {
									fVar46 = fVar54;
									fVar57 = fVar54 / fVar57;
								}
								uVar11 = (pWVar34.thumbRect).x;
								uVar12 = (pWVar34.thumbRect).y;
								st_00.w = (float)uVar12;
								st_00.z = (float)uVar11;
								uVar13 = (pWVar34.thumbRect).z;
								uVar14 = (pWVar34.thumbRect).w;
								st_00.y = (float)uVar14;
								st_00.x = (float)uVar13;
								fVar53 = fVar52 + fStack_b4 * 0.5;
								fVar58 = fVar63 + (fVar54 - fVar57) * 0.5;
								tint.b = 1.0;
								tint.r = 1.0;
								tint.g = 1.0;
								tint.a = 1.0;
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.Image(c,pUVar32,st_00,fVar53 - fVar46 * 0.5,fVar58,fVar53 + fVar46 * 0.5, fVar57 + fVar58,tint);
							}
						}
					}
					pWVar29 = this.slots;
					if (pWVar29 == null) goto LAB_027225d8;
					if ((uint)pWVar29.Length <= uVar36) goto LAB_027225dc;
					if (pWVar29[(int)uVar36] == null) goto LAB_027225d8;
					pSVar25 = pWVar29[(int)uVar36].label;
					pTVar28 = this.uiFont;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar20 = uVar36 != uVar6;
					fVar57 = q * 0.25 * fVar50;
					fVar54 = fVar59 * fVar50 + fVar54 + fVar63;
					pWVar30 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					lVar24 = 0xd8;
					if (bVar20) {
						lVar24 = 0x128;
					}
					lVar3 = 0xdc;
					if (bVar20) {
						lVar3 = 300;
					}
					lVar4 = 0xe0;
					if (bVar20) {
						lVar4 = 0x130;
					}
					lVar5 = 0xe4;
					if (bVar20) {
						lVar5 = 0x134;
					}
					fVar63 = *(float *)((long)&pWVar30.all + lVar4);
					fVar46 = *(float *)((long)&pWVar30.all + lVar3);
					c_01.g = fVar46;
					c_01.r = (float)*(undefined4 *)((long)&pWVar30.all + lVar24);
					c_01.b = fVar63;
					c_01.a = *(float *)((long)&pWVar30.all + lVar5);
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar25,pTVar28,fVar39 * fVar50,fVar52 + fVar57,fVar54,x1 - fVar57, fVar44 * fVar50 + fVar54,c_01,0x202,fVar63,false,fVar46);
					uVar36 = uVar36 + 1;
				} while (uVar35 != uVar36);
			}
			return fVar51 + fVar38 + fVar62;
		}
		fVar42 = q * 0.9;
		fVar39 = (fVar42 + colW) / (q * 9.6 + fVar42);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = 0x80000000;
		if ((float)(int)fVar39 != INFINITY) {
			uVar2 = (int)fVar39;
		}
		if ((int)uVar2 < 2) {
			uVar2 = 1;
		}
		pWVar26 = Wardraft_Arsenal_ArsenalCatalog.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pTVar28 = 0x0;
		bVar20 = UnityEngine_Object.op_Inequality(pWVar26,null);
		pUVar32 = 0x0;
		if (bVar20) {
			if (pWVar26 == null) goto LAB_0271e0bc;
			pUVar33 = pWVar26.thumbMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pTVar28 = 0x0;
			bVar20 = UnityEngine_Object.op_Inequality(pUVar33,null);
			pUVar32 = 0x0;
			if (bVar20) {
				if (pWVar26.thumbMaterial == null) goto LAB_0271e0bc;
				pUVar32 = UnityEngine_Material.get_mainTexture(pWVar26.thumbMaterial);
			}
		}
		if (this.slots != null) {
			fVar39 = (colW - fVar42 * (float)(int)(uVar2 - 1)) / (float)(int)uVar2;
			if ((int)this.slots.Length < 1) {
				iVar21 = 0;
			}
			else {
				fVar40 = q * 0.09;
				if (q * 0.09 <= 1.2) {
					fVar40 = 1.2;
				}
				fVar51 = 1.05;
				uVar49 = 0x3ecccccd;
				fVar41 = q * 1.4;
				fStack_d4 = 0.16;
				fVar56 = q * 0.2;
				fVar47 = q * 0.35;
				fVar48 = q * 0.17;
				fVar59 = q * 1.05;
				fVar43 = q * 0.4;
				uVar35 = 0;
				fVar37 = q * 0.6;
				fVar44 = q * 2.6;
				fStack_a4 = q;
				do {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar36 = 0;
					if (uVar2 != 0) {
						uVar36 = uVar35 / uVar2;
					}
					fVar64 = (fVar42 + fVar39) * (float)(int)uVar36 + fStack_a8;
					fVar62 = (fVar42 + fVar39) * (float)(int)(uVar35 - uVar36 * uVar2) + fStack_ac;
					fVar38 = (fVar39 + fVar64) - fVar64;
					fVar60 = (fVar39 + fVar62) - fVar62;
					r.m_YMin = fVar64;
					r.m_XMin = fVar62;
					r.m_Height = fVar38;
					r.m_Width = fVar60;
					Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r,uVar35 + 10,pTVar28);
					uVar6 = this.sel;
					if ((uVar35 + 10 == this.pressedId) && (fVar67 = UnityEngine_Time.get_unscaledTime(), fVar67 - this.pressedAt < 0.15)) {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar67 = fVar60 * 0.5;
						fVar54 = fVar38 * 0.5;
						fVar60 = fVar60 * 0.95;
						fVar38 = fVar38 * 0.95;
						fVar62 = (fVar62 + fVar67) - fVar60 * 0.5;
						fVar64 = (fVar64 + fVar54) - fVar38 * 0.5;
					}
					if (uVar35 == uVar6) {
						fVar54 = (this.accent).r;
						fVar50 = (this.accent).g;
						fVar52 = (this.accent).b;
						fVar67 = fStack_d4;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar66 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0b0d10e6");
						fVar52 = UVar66.b;
						fVar50 = UVar66.g;
						fVar54 = UVar66.r;
						fVar67 = UVar66.a;
					}
					q = fStack_a4;
					if (c == null) goto LAB_0271e0bc;
					fVar57 = fVar60 + fVar62;
					fVar63 = fVar38 + fVar64;
					c_02.g = fVar50;
					c_02.r = fVar54;
					c_02.b = fVar52;
					c_02.a = fVar67;
					fStack_b0 = fVar60;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar62,fVar64,fVar57,fVar63,fStack_a4,c_02);
					if (uVar35 == uVar6) {
						uVar17 = (this.accent).r;
						uVar18 = (this.accent).g;
						uVar19 = (this.accent).b;
						c_03.b = (float)uVar19;
						c_03.g = (float)uVar18;
						c_03.r = (float)uVar17;
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						q = fStack_a4;
						c_03.a = 0.12;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar62,fVar64,fVar57,fVar63,fStack_a4,fVar41,c_03);
						fVar60 = (this.accent).r;
						fVar67 = (this.accent).g;
						fVar54 = (this.accent).b;
						fVar50 = (this.accent).a;
					}
					else {
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar66 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff1f");
						fVar50 = UVar66.a;
						fVar54 = UVar66.b;
						fVar67 = UVar66.g;
						fVar60 = UVar66.r;
					}
					c_04.g = fVar67;
					c_04.r = fVar60;
					c_04.b = fVar54;
					c_04.a = fVar50;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar62,fVar64,fVar57,fVar63,q,fVar40,c_04);
					if (uVar35 == uVar6) {
						pUVar1 = &this.accent;
						fVar51 = pUVar1.r;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar56 + fVar62,fVar63 - fVar47,fVar57 - fVar56,fVar63,0.0,fVar48,*pUVar1, *pUVar1);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar20 = UnityEngine_Object.op_Inequality(pWVar26,null);
					pWVar34 = 0x0;
					if (bVar20) {
						pWVar29 = this.slots;
						if (pWVar29 == null) goto LAB_0271e0bc;
						if ((uint)pWVar29.Length <= uVar35) goto LAB_0271e0c0;
						if ((pWVar29[(int)uVar35] == null) || (pWVar26 == null)) goto LAB_0271e0bc;
						pWVar34 = Wardraft_Arsenal_ArsenalCatalog.Find(pWVar26,pWVar29[(int)uVar35].thumbId);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar20 = UnityEngine_Object.op_Inequality(pUVar32,null);
					if (bVar20) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar20 = UnityEngine_Object.op_Inequality(pWVar34,null);
						if (bVar20) {
							if (pWVar34 == null) goto LAB_0271e0bc;
							if (0.0 < (pWVar34.thumbRect).z) {
								if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar32 == null) goto LAB_0271e0bc;
								fVar54 = (pWVar34.thumbRect).z;
								fVar51 = fStack_b0 * 0.1;
								fStack_b0 = fVar38 * 0.12 + fVar64;
								fVar60 = fVar51 + fVar62;
								fVar67 = (fVar57 - fVar51) - fVar60;
								fVar64 = (fVar63 + fVar38 * -0.3) - fStack_b0;
								iVar21 = (*(pUVar32.klass.vtable)._4_get_width.methodPtr) (pUVar32,(pUVar32.klass.vtable)._4_get_width.method);
								fVar51 = (pWVar34.thumbRect).w;
								iVar22 = (*(pUVar32.klass.vtable)._6_get_height.methodPtr) (pUVar32,(pUVar32.klass.vtable)._6_get_height.method);
								q = fStack_a4;
								fVar51 = fVar51 * (float)iVar22;
								if (fVar51 <= 0.0001) {
									fVar51 = 0.0001;
								}
								fVar51 = (fVar54 * (float)iVar21) / fVar51;
								if (fVar51 <= fVar67 / fVar64) {
									fVar38 = fVar64 * fVar51;
									fVar54 = fVar64;
								}
								else {
									fVar38 = fVar67;
									fVar54 = fVar67 / fVar51;
								}
								uVar9 = (pWVar34.thumbRect).z;
								uVar10 = (pWVar34.thumbRect).w;
								st.y = (float)uVar10;
								st.x = (float)uVar9;
								uVar7 = (pWVar34.thumbRect).x;
								uVar8 = (pWVar34.thumbRect).y;
								st.w = (float)uVar8;
								st.z = (float)uVar7;
								fVar60 = fVar60 + fVar67 * 0.5;
								fVar64 = fStack_b0 + fVar64 * 0.5;
								fVar51 = fVar60 + fVar38 * 0.5;
								fVar67 = fVar64 + fVar54 * 0.5;
								uVar49 = (ulong)(uint)fVar67;
								tint_00.b = 1.0;
								tint_00.r = 1.0;
								tint_00.g = 1.0;
								tint_00.a = 1.0;
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.Image(c,pUVar32,st,fVar60 - fVar38 * 0.5,fVar64 - fVar54 * 0.5,fVar51,fVar67, tint_00);
							}
						}
					}
					pWVar29 = this.slots;
					if (pWVar29 == null) goto LAB_0271e0bc;
					if ((uint)pWVar29.Length <= uVar35) {
		LAB_0271e0c0:
						ThrowIndexOutOfRangeException();
					}
					if (pWVar29[(int)uVar35] == null) goto LAB_0271e0bc;
					pSVar25 = pWVar29[(int)uVar35].label;
					pTVar28 = this.uiFont;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar30 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
					fVar63 = fVar63 - fVar37;
					uVar31 = (pWVar30.Ink).b;
					uVar15 = (pWVar30.Ink).r;
					uVar16 = (pWVar30.Ink).g;
					c_05.g = (float)uVar16;
					c_05.r = (float)uVar15;
					c_05.b = (float)uVar31;
					c_05.a = (pWVar30.Ink).a;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar25,pTVar28,fVar59,fVar43 + fVar62,fVar63 - fVar44,fVar57 - fVar43,fVar63, c_05,0x402,fVar51,true,(float)uVar49);
					if (this.slots == null) goto LAB_0271e0bc;
					uVar35 = uVar35 + 1;
				} while ((int)uVar35 < (int)this.slots.Length);
				iVar21 = uVar36 + 1;
			}
			return q * 1.3 + fVar39 * (float)iVar21 + fStack_a8 + fVar42 * (float)(iVar21 + -1);
		}
		LAB_0271e0bc:
		ThrowNullReferenceException();
	}

	private float GoreTiles(BundleTabletCanvas c, float x0, float colW, float y, float q)
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [12];
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o tint;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		bool bVar3;
		UnityEngine_Texture_o *tex;
		TMPro_TMP_FontAsset_o *pTVar4;
		int iVar5;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar6;
		int iVar7;
		ulong uVar8;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_o *x;
		ulong uVar9;
		System_String_o *s;
		ulong uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float size;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float y0;
		float fVar22;
		float fVar23;
		float r;
		UnityEngine_Rect_o r_00;
		UnityEngine_Color_o UVar24;
		UnityEngine_Vector4_o st;
		undefined4 uStack_e0;

		x = this.goreMedia;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pTVar4 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (this.goreMedia == null) {
		LAB_0271d870:
				ThrowNullReferenceException();
			}
			pWVar6 = this.goreMedia.tiles;
			if (pWVar6 != null) {
				uVar8 = pWVar6.Length;
				iVar7 = (int)uVar8;
				if (iVar7 != 0) {
					fVar13 = (colW - (q + q)) / 3.0;
					fVar20 = q * 1.2 + y;
					fVar14 = fVar13 * 9.0 * 0.0625;
					if (0 < iVar7) {
						fVar16 = 0.2;
						fVar23 = q * 0.5;
						r = q * 0.9;
						size = q * 1.7;
						uVar9 = 0;
						uStack_e0 = 0x3f4ccccd;
						fVar11 = r * 0.32;
						fVar21 = q;
						do {
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = (int)((uVar9 & 0xffffffff) / 3);
							y0 = fVar20 + (fVar14 + q) * (float)iVar5;
							fVar22 = (fVar13 + q) * (float)((int)uVar9 - ((int)((uVar9 & 0xffffffff) / 3) + iVar5 * 2)) + x0;
							fVar19 = (fVar14 + y0) - y0;
							fVar17 = (fVar13 + fVar22) - fVar22;
							r_00.m_YMin = y0;
							r_00.m_XMin = fVar22;
							r_00.m_Height = fVar19;
							r_00.m_Width = fVar17;
							Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r_00,(int)(uVar9 + 0x1e),pTVar4);
							uVar10 = (ulong)(uint)this.goreTile;
							if ((uVar9 + 0x1e == (ulong)(uint)this.pressedId) && (fVar12 = UnityEngine_Time.get_unscaledTime(), fVar12 - this.pressedAt < 0.15)) {
								if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar12 = fVar17 * 0.5;
								fVar15 = fVar19 * 0.5;
								fVar17 = fVar17 * 0.96;
								fVar19 = fVar19 * 0.96;
								fVar22 = (fVar22 + fVar12) - fVar17 * 0.5;
								y0 = (y0 + fVar15) - fVar19 * 0.5;
							}
							fVar17 = fVar17 + fVar22;
							fVar19 = fVar19 + y0;
							if (uVar9 == uVar10) {
								if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar24 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ff3346");
								if (c == null) goto LAB_0271d870;
								fVar16 = fVar22 - fVar23;
								auVar2 = UVar24._0_12_;
								UVar24.a = 0.25;
								UVar24.r = (float)auVar2._0_4_;
								UVar24.g = (float)auVar2._4_4_;
								UVar24.b = (float)auVar2._8_4_;
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar16,y0 - fVar23,fVar23 + fVar17,fVar23 + fVar19,r + fVar23,q * 0.6, UVar24);
							}
							else if (c == null) goto LAB_0271d870;
							c_00.a = 1.0;
							c_00.r = 0.0;
							c_00.g = 0.0;
							c_00.b = 0.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar22,y0,fVar17,fVar19,r,c_00);
							if (this.film == null) {
								tex = 0x0;
							}
							else {
								tex = Wardraft_CargoPlane_Shop_BundleTabletFilm.Poster(this.film,(int)uVar9);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(tex,null);
							if (bVar3) {
								if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar15 = fVar11 + fVar22;
								fVar12 = fVar11 + y0;
								fVar21 = (fVar19 - fVar11) - fVar12;
								fVar16 = (fVar17 - fVar11) - fVar15;
								uVar18 = 0x3f800000;
								if (uVar9 != uVar10) {
									uVar18 = uStack_e0;
								}
								st = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Cover(tex,fVar16 / fVar21);
								fVar16 = fVar15 + fVar16;
								fVar21 = fVar12 + fVar21;
								tint.g = (float)uVar18;
								tint.r = (float)uVar18;
								tint.b = (float)uVar18;
								tint.a = 1.0;
								Wardraft_CargoPlane_Shop_BundleTabletCanvas.Image(c,tex,st,fVar15,fVar12,fVar16,fVar21,tint);
							}
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar1 = &"#ff3346";
							if (uVar9 != uVar10) {
								ppSVar1 = &"#ff334655";
							}
							UVar24 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex(*ppSVar1);
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar22,y0,fVar17,fVar19,r,q * 0.09,UVar24);
							if ((this.goreMedia == null) || (pWVar6 = this.goreMedia.tiles, pWVar6 == null)) goto LAB_0271d870;
							pTVar4 = this.displayFont;
							ppSVar1 = &"";
							if (pWVar6[uVar9] != null) {
								ppSVar1 = &pWVar6[uVar9].label;
							}
							s = *ppSVar1;
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar22 = q * 0.8 + fVar22;
							fVar19 = fVar19 - q * 0.6;
							c_01.a = 0.75;
							c_01.r = 0.0;
							c_01.g = 0.0;
							c_01.b = 0.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,s,pTVar4,size,fVar22,q * 0.2 + (fVar19 - size),fVar17 - fVar23, q * 0.2 + fVar19,c_01,0x1001,fVar16,false,fVar21);
							pTVar4 = this.displayFont;
							c_02.b = 1.0;
							c_02.r = 1.0;
							c_02.g = 1.0;
							c_02.a = 1.0;
							Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,s,pTVar4,size,fVar22,fVar19 - size,fVar17 - fVar23,fVar19,c_02,0x1001, fVar16,false,fVar21);
							uVar9 = uVar9 + 1;
						} while ((uVar8 & 0xffffffff) != uVar9);
					}
					iVar7 = (iVar7 + 2) / 3;
					y = q * 1.3 + fVar20 + fVar14 * (float)iVar7 + (float)(iVar7 + -1) * q;
				}
			}
		}
		return y;
	}

	private void Foot(BundleTabletCanvas c, float x0, float bottom, float q) { /* the decompiler could not read this method */ }

	private static Texture2D CoinTex()
	{
		UnityEngine_Texture2D_o *pUVar1;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar2;

		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		if (pWVar2.coinLoaded == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			}
			pWVar2.coinLoaded = true;
			pUVar1 =  UnityEngine_Resources.Load<object>("UI/DraftsCoin", Method_UnityEngine_Resources_Load<Texture2D>__);
			pWVar2 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			pWVar2.coinTex = pUVar1;
			func_0x026009b8(&pWVar2.coinTex);
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleTablet.coinTex;
	}

	private void Brackets(BundleTabletCanvas c, Rect s, float q, Color col)
	{
		float x1;
		float y1;
		float fVar1;
		float fVar2;
		float fVar3;
		float x0;
		float y0;

		if (c != null) {
			x0 = s.m_XMin + q;
			y0 = s.m_YMin + q;
			fVar1 = q * 3.0;
			fVar2 = q * 0.25;
			x1 = (s.m_Width + s.m_XMin) - q;
			y1 = (s.m_Height + s.m_YMin) - q;
			fVar3 = y0 + fVar2;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x0,y0,x0 + fVar1,fVar3,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x0,fVar3,x0 + fVar2,y0 + fVar1,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x1 - fVar1,y0,x1,fVar3,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x1 - fVar2,fVar3,x1,y0 + fVar1,col);
			fVar3 = y1 - fVar2;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x0,fVar3,x0 + fVar1,y1,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x0,y1 - fVar1,x0 + fVar2,fVar3,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x1 - fVar1,fVar3,x1,y1,col);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Gradient(c,x1 - fVar2,y1 - fVar1,x1,fVar3,col,col);
			return;
		}
		ThrowNullReferenceException();
	}

	private void StageBackdrop(BundleTabletCanvas c, Rect s, float q, bool spotlight)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		UnityEngine_Color_o edge;
		UnityEngine_Color_o bottom;
		System_Nullable_Rect__o *clip;
		float x0;
		float fVar3;
		float y0;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float ry;
		float fVar8;
		float fVar9;
		float fVar10;
		float rTop;
		float fVar11;
		float fVar12;
		float y1;
		float fVar13;
		float x1;
		float fVar14;
		UnityEngine_Color_o UVar15;
		UnityEngine_Color_o centre;
		System_Nullable_Rect__o SStack_f0;
		System_Nullable_Rect__o SStack_d0;
		System_Nullable_Rect__o SStack_b0;
		System_Nullable_Rect__o SStack_98;

		fVar6 = s.m_Height;
		fVar4 = s.m_Width;
		y0 = s.m_YMin;
		x0 = s.m_XMin;
		x1 = fVar4 + x0;
		uVar2 = (Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished;
		y1 = fVar6 + y0;
		rTop = q * 1.4;
		if (spotlight) {
			if (uVar2 == 0) {
				func_0x02600b6c();
			}
			UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0d1013");
			if (c == null) {
		LAB_02722b54:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0,y0,x1,y1,rTop,UVar15);
			UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#56606c");
			fVar8 = UVar15.a;
			fVar13 = UVar15.b;
			fVar11 = UVar15.g;
			fVar9 = UVar15.r;
			UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0d1013");
			fVar7 = UVar15.a;
			fVar14 = UVar15.b;
			fVar12 = UVar15.g;
			fVar10 = UVar15.r;
			SStack_98.hasValue = false;
			SStack_98._1_3_ = 0;
			SStack_98.value.m_XMin = 0.0;
			SStack_98.value.m_YMin = 0.0;
			SStack_98.value.m_Width = 0.0;
			SStack_98.value.m_Height = 0.0;
			System_Nullable<Rect>.ctor(&SStack_98,s,Method_System_Nullable<Rect>__ctor__);
			fVar5 = 0.58;
			SStack_b0.value.m_YMin = SStack_98.value.m_YMin;
			SStack_b0.value.m_Width = SStack_98.value.m_Width;
			SStack_b0.hasValue = SStack_98.hasValue;
			SStack_b0._1_3_ = SStack_98._1_3_;
			SStack_b0.value.m_XMin = SStack_98.value.m_XMin;
			fVar3 = fVar6 * 0.46;
			ry = fVar6 * 0.52;
			SStack_b0.value.m_Height = SStack_98.value.m_Height;
			clip = &SStack_b0;
		}
		else {
			if (uVar2 == 0) {
				func_0x02600b6c();
			}
			if (c == null) goto LAB_02722b54;
			UVar15.b = 1.0;
			UVar15.r = 1.0;
			UVar15.g = 1.0;
			UVar15.a = 0.04;
			bottom.b = 1.0;
			bottom.a = 0.01;
			bottom.r = 1.0;
			bottom.g = 1.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0,y0,x1,y1,rTop,rTop,UVar15,bottom);
			if (this.kind == 6) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#02050c");
				fVar13 = UVar15.b;
				fVar11 = UVar15.g;
				fVar9 = UVar15.r;
				UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#02050c");
				fVar14 = UVar15.b;
				fVar12 = UVar15.g;
				fVar10 = UVar15.r;
				SStack_98.hasValue = false;
				SStack_98._1_3_ = 0;
				SStack_98.value.m_XMin = 0.0;
				SStack_98.value.m_YMin = 0.0;
				SStack_98.value.m_Width = 0.0;
				SStack_98.value.m_Height = 0.0;
				System_Nullable<Rect>.ctor(&SStack_98,s,Method_System_Nullable<Rect>__ctor__);
				fVar5 = 0.46;
				SStack_d0.value.m_YMin = SStack_98.value.m_YMin;
				SStack_d0.value.m_Width = SStack_98.value.m_Width;
				SStack_d0.hasValue = SStack_98.hasValue;
				SStack_d0._1_3_ = SStack_98._1_3_;
				SStack_d0.value.m_XMin = SStack_98.value.m_XMin;
				fVar8 = 0.82;
				ry = fVar6 * 0.44;
				SStack_d0.value.m_Height = SStack_98.value.m_Height;
				clip = &SStack_d0;
			}
			else {
				fVar13 = (this.accent).b;
				fVar9 = (this.accent).r;
				fVar11 = (this.accent).g;
				fVar14 = fVar13;
				fVar10 = fVar9;
				fVar12 = fVar11;
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					fVar10 = (this.accent).r;
					fVar12 = (this.accent).g;
					fVar14 = (this.accent).b;
				}
				SStack_98.hasValue = false;
				SStack_98._1_3_ = 0;
				SStack_98.value.m_XMin = 0.0;
				SStack_98.value.m_YMin = 0.0;
				SStack_98.value.m_Width = 0.0;
				SStack_98.value.m_Height = 0.0;
				System_Nullable<Rect>.ctor(&SStack_98,s,Method_System_Nullable<Rect>__ctor__);
				fVar5 = 0.49;
				SStack_f0.value.m_Height = SStack_98.value.m_Height;
				SStack_f0.value.m_YMin = SStack_98.value.m_YMin;
				SStack_f0.value.m_Width = SStack_98.value.m_Width;
				SStack_f0.hasValue = SStack_98.hasValue;
				SStack_f0._1_3_ = SStack_98._1_3_;
				SStack_f0.value.m_XMin = SStack_98.value.m_XMin;
				fVar8 = 0.22;
				ry = fVar6 * 0.42;
				clip = &SStack_f0;
			}
			fVar7 = 0.0;
			fVar3 = fVar6 * 0.42;
		}
		edge.g = fVar12;
		edge.r = fVar10;
		edge.b = fVar14;
		edge.a = fVar7;
		centre.g = fVar11;
		centre.r = fVar9;
		centre.a = fVar8;
		centre.b = fVar13;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Radial(c,x0 + fVar4 * 0.5,y0 + fVar3,fVar4 * fVar5,ry,centre,edge,clip,0x28);
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar1 = &"#ffffff40";
		if (!spotlight) {
			ppSVar1 = &"#ffffff1a";
		}
		UVar15 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex(*ppSVar1);
		fVar4 = q * 0.09;
		if (q * 0.09 <= 1.2) {
			fVar4 = 1.2;
		}
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,x0,y0,x1,y1,rTop,fVar4,UVar15);
		return;
	}

	private void ItemStage(BundleTabletCanvas c, float q)
	{
		UnityEngine_Rect_o *pUVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		UnityEngine_Color_o edge;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o col;
		UnityEngine_Color_o bottom;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		UnityEngine_Rect_o s;
		bool bVar16;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_00;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		System_String_o *pSVar17;
		System_String_o *str2;
		Wardraft_CargoPlane_Shop_BundleTablet_o *__this_01;
		MethodInfo *pMVar18;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar19;
		System_String_array *pSVar20;
		undefined4 uVar22;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar21;
		undefined4 uVar23;
		undefined4 uVar24;
		System_String_o *pSVar25;
		TMPro_TMP_FontAsset_o *pTVar26;
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_o *pWVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float lineSpacing;
		float x0;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Rect_o r;
		UnityEngine_Rect_o r_00;
		UnityEngine_Color_o centre;
		System_Nullable_Rect__o SStack_b0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined4 uStack_88;
		int iStack_34;

		iStack_34 = 0;
		iVar3 = this.kind;
		pUVar1 = &this.stageRect;
		x0 = pUVar1.m_XMin;
		fVar29 = (this.stageRect).m_YMin;
		fVar30 = (this.stageRect).m_Width;
		fVar31 = (this.stageRect).m_Height;
		s = *pUVar1;
		pMVar18 = (ulong)(iVar3 == 3);
		Wardraft_CargoPlane_Shop_BundleTablet.StageBackdrop(this,c,*pUVar1,q,iVar3 == 3,in_x3);
		Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,this.heroRect,6,pMVar18);
		if (iVar3 == 3) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lineSpacing = 0.5;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = 1.0;
			fVar37 = 1.0;
			fVar28 = 1.0;
			fVar35 = 1.0;
			fVar36 = 1.0;
			fVar38 = 1.0;
		}
		else {
			fVar28 = (this.accent).r;
			fVar37 = (this.accent).g;
			fVar32 = (this.accent).b;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar35 = (this.accent).r;
			fVar36 = (this.accent).g;
			fVar38 = (this.accent).b;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lineSpacing = 0.52;
		}
		uStack_98 = 0;
		uStack_90 = 0;
		uStack_88 = 0;
		if (c == null) goto LAB_02720848;
		fVar33 = fVar29 + fVar31;
		SStack_b0.value.m_YMin = 0.0;
		SStack_b0.value.m_Width = 0.0;
		SStack_b0.hasValue = false;
		SStack_b0._1_3_ = 0;
		SStack_b0.value.m_XMin = 0.0;
		fVar34 = x0 + fVar30 * 0.5;
		SStack_b0.value.m_Height = 0.0;
		edge.g = fVar36;
		edge.r = fVar35;
		edge.b = fVar38;
		edge.a = 0.0;
		centre.g = fVar37;
		centre.r = fVar28;
		centre.a = lineSpacing;
		centre.b = fVar32;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Radial(c,fVar34,fVar33 + fVar31 * -0.17 + fVar31 * -0.045,fVar30 * 0.35,fVar31 * 0.05,centre, edge,&SStack_b0,0x28);
		pSVar25 = "DRAG TO ROTATE";
		if (this.hintShown != false) {
			fVar37 = q * 1.35;
			if (3 < this.kind - 6U) {
				fVar37 = q * 1.1;
			}
			fVar35 = q * 1.1 * 0.6 + (this.heroRect).m_YMin + (this.heroRect).m_Height * 0.02;
			fVar28 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,"DRAG TO ROTATE",this.uiFont,fVar37,0.16);
			pTVar26 = this.uiFont;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			fVar36 = fVar34 - fVar28 * 0.5;
			uVar22 = (pWVar19.Mute).b;
			uVar7 = (pWVar19.Mute).r;
			uVar8 = (pWVar19.Mute).g;
			c_00.g = (float)uVar8;
			c_00.r = (float)uVar7;
			fVar34 = fVar34 + fVar28 * 0.5;
			c_00.b = (float)uVar22;
			c_00.a = (pWVar19.Mute).a;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar25,pTVar26,fVar37,fVar36 + -2.0,fVar35 - fVar37,fVar34 + 2.0,fVar37 + fVar35, c_00,0x202,fVar32,false,lineSpacing);
			fVar36 = fVar36 - q * 0.8;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,fVar36 - q * 2.4,fVar35 + -0.5,fVar36,fVar35 + 0.5, Wardraft_CargoPlane_Shop_BundleTablet.Mute);
			fVar34 = q * 0.8 + fVar34;
			pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			fVar32 = (pWVar19.Mute).b;
			lineSpacing = (pWVar19.Mute).a;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,fVar34,fVar35 + -0.5,q * 2.4 + fVar34,fVar35 + 0.5,pWVar19.Mute);
		}
		fVar30 = x0 + fVar30;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar37 = q * 5.4;
		bottom.a = 0.8;
		bottom.r = 0.0;
		bottom.g = 0.0;
		bottom.b = 0.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0,fVar33 - fVar37,fVar30,fVar33,0.0,q * 1.4,(UnityEngine_Color_o)ZEXT816(0),bottom);
		pWVar21 = this.slots;
		pSVar25 = "";
		pSVar17 = "";
		if (pWVar21 != null) {
			uVar5 = this.sel;
			uVar6 = (uint)pWVar21.Length;
			if ((int)uVar5 < (int)uVar6) {
				if (uVar6 <= uVar5) goto LAB_0272084c;
				pWVar27 = pWVar21[(int)uVar5];
				if (pWVar27 == null) goto LAB_02720848;
				if (pWVar27.kind == 2) {
					if (pWVar27.ids == null) goto LAB_02720848;
					if (pWVar27.ids.Length == 0) goto LAB_027204cc;
					__this_00 = Wardraft_Arsenal_ArsenalCatalog.Get();
					if (__this_00 == null) {
						x = 0x0;
					}
					else {
						pSVar20 = pWVar27.ids;
						if (pSVar20 == null) goto LAB_02720848;
						uVar5 = (uint)pSVar20.Length;
						uVar4 = this.gunIndex;
						uVar6 = uVar5 - 1;
						if ((int)uVar4 <= (int)uVar6) {
							uVar6 = uVar4;
						}
						uVar2 = 0;
						if (-1 < (int)uVar4) {
							uVar2 = uVar6;
						}
						if (uVar5 <= uVar2) goto LAB_0272084c;
						x = Wardraft_Arsenal_ArsenalCatalog.Find(__this_00,pSVar20[(int)uVar2]);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar16 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar16) {
						if (x == null) goto LAB_02720848;
						pSVar25 = x.gunKey;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar25 = Wardraft_CargoPlane_ArsenalMirrorPanel.GunName(pSVar25);
					}
					else {
						pSVar25 = pWVar27.label;
					}
					iStack_34 = this.gunIndex + 1;
					pSVar17 = System_Int32.ToString((int)&iStack_34,"00");
					pWVar21 = pWVar27.ids;
				}
				else {
		LAB_027204cc:
					pSVar25 = pWVar27.label;
					iStack_34 = uVar5 + 1;
					pSVar17 = System_Int32.ToString((int)&iStack_34,"00");
					pWVar21 = this.slots;
				}
				if (pWVar21 == null) goto LAB_02720848;
				iStack_34 = (int)pWVar21.Length;
				str2 = System_Int32.ToString((int)&iStack_34,"00");
				pSVar17 = System_String.Concat(pSVar17," / ",str2);
			}
		}
		pTVar26 = this.displayFont;
		fVar33 = fVar33 - q * 1.4;
		fVar28 = fVar33 + q * -2.8;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		uVar23 = (pWVar19.Ink).b;
		uVar9 = (pWVar19.Ink).r;
		uVar10 = (pWVar19.Ink).g;
		c_01.g = (float)uVar10;
		c_01.r = (float)uVar9;
		c_01.b = (float)uVar23;
		c_01.a = (pWVar19.Ink).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar25,pTVar26,q * 2.6,q + q + x0,fVar28,fVar30 + q * -12.0,fVar33,c_01,0x1001, fVar32,false,lineSpacing);
		pTVar26 = this.uiFont;
		fVar35 = *(float *)(&UNK_01157f00 /* constant table: float[] {1.2, 1.4} or int[] {1067030938, 1068708659, 10, 1} */ + (ulong)(this.kind - 6U < 4) * 4);
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar19 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		uVar24 = (pWVar19.Mute).b;
		uVar11 = (pWVar19.Mute).r;
		uVar12 = (pWVar19.Mute).g;
		c_02.g = (float)uVar12;
		c_02.r = (float)uVar11;
		pMVar18 = 0x1004;
		c_02.b = (float)uVar24;
		c_02.a = (pWVar19.Mute).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar17,pTVar26,fVar35 * q,fVar30 + q * -11.0,fVar28,fVar30 - (q + q),fVar33,c_02, 0x1004,fVar32,false,lineSpacing);
		pWVar21 = this.slots;
		if (pWVar21 != null) {
			uVar5 = this.sel;
			uVar6 = (uint)pWVar21.Length;
			if ((int)uVar5 < (int)uVar6) {
				if (uVar6 <= uVar5) {
		LAB_0272084c:
					ThrowIndexOutOfRangeException();
				}
				if (pWVar21[(int)uVar5] == null) {
		LAB_02720848:
					ThrowNullReferenceException();
				}
				if (pWVar21[(int)uVar5].kind == 2) {
					fVar32 = fVar37 * 0.5;
					fVar29 = fVar32 + fVar29 + fVar31 * 0.42;
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar31 = fVar29 - fVar32;
					fVar29 = (fVar32 + fVar29) - fVar31;
					r.m_XMin = q * 1.6 + x0;
					r.m_Width = (fVar37 + r.m_XMin) - r.m_XMin;
					r.m_YMin = fVar31;
					r.m_Height = fVar29;
					Wardraft_CargoPlane_Shop_BundleTablet.Arrow(this,c,r,-1,q,pMVar18);
					fVar30 = fVar30 - q * 1.6;
					r_00.m_XMin = fVar30 - fVar37;
					r_00.m_Width = fVar30 - r_00.m_XMin;
					pTVar26 = 0x1;
					r_00.m_YMin = fVar31;
					r_00.m_Height = fVar29;
					Wardraft_CargoPlane_Shop_BundleTablet.Arrow(this,c,r_00,1,q,pMVar18);
				}
			}
		}
		uVar13 = (this.accent).r;
		uVar14 = (this.accent).g;
		uVar15 = (this.accent).b;
		col.b = (float)uVar15;
		col.g = (float)uVar14;
		col.r = (float)uVar13;
		__this_01 =  Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			__this_01 = func_0x02600b6c();
		}
		col.a = 0.9;
		Wardraft_CargoPlane_Shop_BundleTablet.Brackets(__this_01,c,s,q,col,pTVar26);
		return;
	}

	private void Arrow(BundleTabletCanvas c, Rect r, int dir, float q)
	{
		UnityEngine_Color_o c_00;
		MethodInfo *method_00;
		int id;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Color_o UVar7;

		fVar3 = r.m_Height;
		fVar4 = r.m_Width;
		fVar5 = r.m_YMin;
		fVar6 = r.m_XMin;
		method_00 = (ulong)(uint)dir;
		id = 4;
		if (-1 < dir) {
			id = 5;
		}
		Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r,id,method_00);
		if ((this.pressedId == id) && (fVar1 = UnityEngine_Time.get_unscaledTime(), fVar1 - this.pressedAt < 0.15)) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = fVar4 * 0.5;
			fVar2 = fVar3 * 0.5;
			fVar4 = fVar4 * 0.9;
			fVar3 = fVar3 * 0.9;
			fVar6 = (fVar6 + fVar1) - fVar4 * 0.5;
			fVar5 = (fVar5 + fVar2) - fVar3 * 0.5;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar7 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0a0d10cc");
		if (c != null) {
			fVar4 = fVar4 * 0.5;
			fVar6 = fVar4 + fVar6;
			fVar5 = fVar3 * 0.5 + fVar5;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Disc(c,fVar6,fVar5,fVar4,UVar7,0x20);
			fVar3 = q * 0.09;
			if (q * 0.09 <= 1.2) {
				fVar3 = 1.2;
			}
			UVar7 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff55");
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Ring(c,fVar6,fVar5,fVar4,fVar3,UVar7,0x20);
			fVar4 = fVar4 * 0.32;
			fVar3 = fVar4 * (float)dir * 0.55;
			fVar1 = fVar6 + fVar3;
			fVar6 = fVar6 - fVar3;
			UVar7.b = 1.0;
			UVar7.a = 1.0;
			UVar7.r = 1.0;
			UVar7.g = 1.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Line(c,fVar6,fVar5 - fVar4,fVar1,fVar5,q * 0.32,UVar7);
			c_00.b = 1.0;
			c_00.a = 1.0;
			c_00.r = 1.0;
			c_00.g = 1.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Line(c,fVar1,fVar5,fVar6,fVar5 + fVar4,q * 0.32,c_00);
			return;
		}
		ThrowNullReferenceException();
	}

	private void GoreStage(BundleTabletCanvas c, float q)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_Color_o top;
		UnityEngine_Color_o top_00;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o col;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o bottom_00;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Rect_o s;
		bool bVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_o *__this_00;
		System_String_o **ppSVar7;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar8;
		UnityEngine_Texture_o *x;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_o *x_00;
		System_String_o *s_00;
		TMPro_TMP_FontAsset_o *pTVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float x1;
		float x1_00;
		float fVar15;
		float fVar16;
		float x0;
		UnityEngine_Color_o UVar17;

		fVar11 = (this.stageRect).m_YMin;
		fVar16 = (this.stageRect).m_Height;
		fVar14 = (this.stageRect).m_XMin;
		fVar12 = (this.stageRect).m_Width;
		s = this.stageRect;
		fVar13 = q * 1.4;
		fVar15 = fVar11 + fVar16;
		if (this.film == null) {
		LAB_0271f544:
			if (c == null) goto LAB_0271f9d0;
			UVar17.a = 1.0;
			UVar17.r = 0.0;
			UVar17.g = 0.0;
			UVar17.b = 0.0;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar14,fVar11,fVar14 + fVar12,fVar15,fVar13,UVar17);
		}
		else {
			x = this.film._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar6) goto LAB_0271f544;
			if (c == null) goto LAB_0271f9d0;
		}
		x1 = fVar14 + fVar12;
		top.a = 1.0;
		top.r = 0.0;
		top.g = 0.0;
		top.b = 0.0;
		bottom.a = 1.0;
		bottom.r = 0.0;
		bottom.g = 0.0;
		bottom.b = 0.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar14,fVar11,x1,fVar11 + fVar16 * 0.09,fVar13,0.0,top,bottom);
		top_00.a = 1.0;
		top_00.r = 0.0;
		top_00.g = 0.0;
		top_00.b = 0.0;
		bottom_00.a = 1.0;
		bottom_00.r = 0.0;
		bottom_00.g = 0.0;
		bottom_00.b = 0.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar14,fVar15 - fVar16 * 0.09,x1,fVar15,0.0,fVar13,top_00,bottom_00);
		fVar10 = q * 0.09;
		if (q * 0.09 <= 1.2) {
			fVar10 = 1.2;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar17 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff1a");
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar14,fVar11,x1,fVar15,fVar13,fVar10,UVar17);
		fVar11 = fVar11 + fVar16 * 0.11;
		x0 = fVar14 + fVar12 * 0.03;
		UVar17 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ff2238");
		fVar10 = UVar17.a;
		fVar13 = fVar10;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Disc(c,q * 0.5 + x0,q * 0.75 + fVar11,q * 0.5,UVar17,0x18);
		c_00.b = 1.0;
		c_00.r = 1.0;
		c_00.g = 1.0;
		c_00.a = 1.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,"GAMEPLAY · REAL GORE",this.uiFont,q * 1.2,q * 1.8 + x0,fVar11, q * 10.0 + fVar14 + fVar12 * 0.5,q * 1.5 + fVar11,c_00,0x1001,fVar10,false,fVar13);
		x_00 = this.goreMedia;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar6) {
			if (this.goreMedia == null) {
		LAB_0271f9d0:
				ThrowNullReferenceException();
			}
			pWVar8 = this.goreMedia.tiles;
			if (pWVar8 == null) {
				ppSVar7 = &"";
			}
			else {
				uVar2 = this.goreTile;
				uVar1 = (uint)pWVar8.Length;
				ppSVar7 = &"";
				if ((int)uVar2 < (int)uVar1) {
					if (pWVar8[(int)uVar2] != null) {
						ppSVar7 = &pWVar8[(int)uVar2].label;
					}
				}
			}
		}
		else {
			ppSVar7 = &"";
		}
		s_00 = *ppSVar7;
		pTVar9 = this.displayFont;
		fVar14 = fVar15 + fVar16 * -0.12;
		fVar11 = fVar14 + q * -3.6;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x1_00 = x1 + q * -3.0;
		c_01.a = 0.7;
		c_01.r = 0.0;
		c_01.g = 0.0;
		c_01.b = 0.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,s_00,pTVar9,q * 3.4,q * 0.15 + x0,q * 0.3 + fVar11,x1_00,q * 0.3 + fVar14,c_01,0x1001,fVar10,false,fVar13);
		pTVar9 = this.displayFont;
		c_02.b = 1.0;
		c_02.r = 1.0;
		c_02.g = 1.0;
		c_02.a = 1.0;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,s_00,pTVar9,q * 3.4,x0,fVar11,x1_00,fVar14,c_02,0x1001,fVar10,false,fVar13);
		(this.progRect).m_XMin = x0;
		fVar15 = fVar15 + fVar16 * -0.1;
		fVar13 = fVar15 + q * -0.35;
		fVar11 = (x1 - fVar12 * 0.03) - x0;
		fVar15 = fVar15 - fVar13;
		(this.progRect).m_YMin = fVar13;
		(this.progRect).m_Width = fVar11;
		(this.progRect).m_Height = fVar15;
		UVar17 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff22");
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,x0,fVar13,x0 + fVar11,fVar13 + fVar15,UVar17);
		uVar3 = (this.accent).r;
		uVar4 = (this.accent).g;
		uVar5 = (this.accent).b;
		col.b = (float)uVar5;
		col.g = (float)uVar4;
		col.r = (float)uVar3;
		col.a = 0.9;
		Wardraft_CargoPlane_Shop_BundleTablet.Brackets(__this_00,c,s,q,col,pTVar9);
		return;
	}

	private void PadStage(BundleTabletCanvas c, float q)
	{
		UnityEngine_Rect_o *pUVar1;
		float th;
		undefined1 auVar2 [12];
		UnityEngine_Color_o col;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Rect_o s;
		bool bVar6;
		Wardraft_Soundboard_SoundboardSettings_o *x;
		Wardraft_CargoPlane_Shop_BundleTablet_o *__this_00;
		TMPro_TMP_FontAsset_o *font;
		MethodInfo *in_x3;
		System_String_array *pSVar7;
		uint uVar8;
		System_String_o *s_00;
		ulong uVar9;
		undefined4 uVar10;
		float fVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar20;
		undefined8 uVar19;
		float fVar21;
		float x0;
		float fVar22;
		float fVar23;
		float th_00;
		float r;
		ulong uVar24;
		float x1;
		float fVar25;
		float fVar26;
		UnityEngine_Rect_o r_00;
		UnityEngine_Color_o UVar27;
		UnityEngine_Color_o UVar28;
		float fStack_c4;
		float fStack_c0;

		pUVar1 = &this.stageRect;
		uVar10 = pUVar1.m_XMin;
		uVar12 = pUVar1.m_YMin;
		uVar16 = (this.stageRect).m_Width;
		uVar20 = (this.stageRect).m_Height;
		s = *pUVar1;
		Wardraft_CargoPlane_Shop_BundleTablet.StageBackdrop(this,c,*pUVar1,q,false,in_x3);
		x = Wardraft_Soundboard_SoundboardSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		font = 0x0;
		bVar6 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar6) {
			if (x == null) {
		LAB_0271ffd8:
				ThrowNullReferenceException();
			}
			if (x.labels != null) {
				uVar8 = (uint)x.labels.Length;
				if (5 < (int)uVar8) {
					uVar8 = 6;
				}
				goto LAB_0271fb08;
			}
		}
		uVar8 = 0;
		LAB_0271fb08:
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		if (0 < (int)uVar8) {
			fVar23 = this.padHitAt;
			uVar24 = 0x3e3851ec3d8f5c29;
			x1 = 1.4;
			th = q * 0.09;
			if (q * 0.09 <= 1.2) {
				th = 1.2;
			}
			r = q * 1.4;
			fVar25 = (float)uVar10 + (float)uVar16 * 0.07;
			fVar26 = (float)uVar12 + (float)uVar20 * 0.08;
			uVar19 = NEON_fmov(0x40400000,4);
			fVar17 = (((((float)uVar10 + (float)uVar16) - (float)uVar16 * 0.07) - fVar25) - (r + r)) / (float)uVar19;
			fVar13 = (((((float)uVar12 + (float)uVar20) - (float)uVar20 * 0.18) - fVar26) - r) * 0.5;
			th_00 = q * 0.8;
			uVar9 = 0;
			do {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar19 = NEON_scvtf(CONCAT44((int)((uVar9 & 0xffffffff) / 3), (int)uVar9 + (int)((uVar9 & 0xffffffff) / 3) * -3),4);
				x0 = fVar25 + (r + fVar17) * (float)uVar19;
				fStack_c4 = fVar26 + (r + fVar13) * (float)((ulong)uVar19 >> 0x20);
				r_00.m_Width = (fVar17 + x0) - x0;
				fVar21 = (fVar13 + fStack_c4) - fStack_c4;
				r_00.m_YMin = fStack_c4;
				r_00.m_XMin = x0;
				r_00.m_Height = fVar21;
				Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r_00,(int)uVar9 + 0x32,font);
				if ((0.14 <= fVar11 - fVar23) || (uVar9 != (uint)this.padHit)) {
					bVar6 = true;
					fStack_c0 = r_00.m_Width;
				}
				else {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar14 = fVar21 * 0.5;
					fStack_c0 = r_00.m_Width * 0.95;
					fVar21 = fVar21 * 0.95;
					bVar6 = false;
					x0 = (x0 + r_00.m_Width * 0.5) - fStack_c0 * 0.5;
					fStack_c4 = (fStack_c4 + fVar14) - fVar21 * 0.5;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_c0 = fStack_c0 + x0;
				fVar21 = fVar21 + fStack_c4;
				if (bVar6) {
					UVar27 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff1c");
					UVar28 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff08");
					if (c == null) goto LAB_0271ffd8;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0,fStack_c4,fStack_c0,fVar21,r,r,UVar27,UVar28);
				}
				else {
					UVar27 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff");
					if (c == null) goto LAB_0271ffd8;
					uVar24 = (ulong)(uint)(x0 - th_00);
					x1 = th_00 + fStack_c0;
					auVar2 = UVar27._0_12_;
					UVar27.a = 0.3;
					UVar27.r = (float)auVar2._0_4_;
					UVar27.g = (float)auVar2._4_4_;
					UVar27.b = (float)auVar2._8_4_;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,x0 - th_00,fStack_c4 - th_00,x1,th_00 + fVar21,r + th_00,th_00,UVar27);
					UVar27 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff");
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,x0,fStack_c4,fStack_c0,fVar21,r,UVar27);
				}
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar27 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#39d5ff55");
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,x0,fStack_c4,fStack_c0,fVar21,r,th,UVar27);
				if ((x == null) || (pSVar7 = x.labels, pSVar7 == null)) goto LAB_0271ffd8;
				s_00 = pSVar7[uVar9];
				font = this.displayFont;
				if (bVar6) {
					fVar14 = 1.0;
					fVar15 = 1.0;
					fVar18 = 1.0;
					fVar22 = 1.0;
				}
				else {
					if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar27 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#032430");
					fVar22 = UVar27.a;
					fVar18 = UVar27.b;
					fVar15 = UVar27.g;
					fVar14 = UVar27.r;
				}
				UVar28.g = fVar15;
				UVar28.r = fVar14;
				UVar28.b = fVar18;
				UVar28.a = fVar22;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,s_00,font,q * 2.4,q * 0.5 + x0,fStack_c4,fStack_c0 - q * 0.5,fVar21,UVar28,0x202, (float)uVar24,false,x1);
				uVar9 = uVar9 + 1;
			} while (uVar8 != uVar9);
		}
		uVar3 = (this.accent).r;
		uVar4 = (this.accent).g;
		uVar5 = (this.accent).b;
		col.b = (float)uVar5;
		col.g = (float)uVar4;
		col.r = (float)uVar3;
		__this_00 =  Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			__this_00 = func_0x02600b6c();
		}
		col.a = 0.9;
		Wardraft_CargoPlane_Shop_BundleTablet.Brackets(__this_00,c,s,q,col,font);
		return;
	}

	private void Confirm(BundleTabletCanvas c, float q)
	{
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		System_String_o *pSVar14;
		System_String_o *pSVar15;
		TMPro_TMP_FontAsset_o *font;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		int iVar22;
		float fVar23;
		int iVar24;
		float fVar25;
		float fVar26;
		float r;
		float fVar27;
		float spacing;
		float lineSpacing;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Color_o UVar33;
		UnityEngine_Color_o UVar34;
		UnityEngine_Rect_o r_00;
		UnityEngine_Rect_o r_01;
		float fStack_b4;
		float fStack_a4;

		iVar22 = this.pageWidth;
		iVar24 = this.pageHeight;
		c._Layer_k__BackingField = 1;
		lineSpacing = 0.77;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Rect(c,0.0,0.0,(float)iVar22,(float)iVar24, (UnityEngine_Color_o)(ZEXT416(0x3f451eb8) << 0x60));
		fVar31 = q * 52.0;
		fVar25 = ((float)iVar22 - fVar31) * 0.5;
		fVar32 = fVar31 + fVar25;
		fVar28 = q * 3.0;
		pSVar14 = System_String.Concat("BUY ",this.buyName,"?");
		pSVar15 = System_String.Concat(this.shownPrice,", charged by Meta. Everything in the bundle is yours for good.");
		fVar30 = q * 1.6;
		fVar31 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureHeight(c,pSVar15,this.uiFont,fVar30,fVar31 - (fVar28 + fVar28),0.0,0.0);
		fVar26 = q * 4.0;
		fVar23 = fVar28 + q * 4.6 + fVar30 + fVar30 + fVar28 + fVar26 + fVar31;
		uVar11 = (this.accent).r;
		uVar12 = (this.accent).g;
		uVar13 = (this.accent).b;
		UVar33.b = (float)uVar13;
		UVar33.g = (float)uVar12;
		UVar33.r = (float)uVar11;
		fVar29 = ((float)iVar24 - fVar23) * 0.5;
		fVar23 = fVar23 + fVar29;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar27 = q * 0.2;
		r = q * 1.8;
		UVar33.a = 0.5;
		spacing = q;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar25 - fVar27,fVar29 - fVar27,fVar27 + fVar32,fVar27 + fVar23,r,fVar27,UVar33);
		UVar33 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#141b21");
		UVar34 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#0b0f12");
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar25,fVar29,fVar32,fVar23,fVar30,fVar30,UVar33,UVar34);
		fVar27 = q * 0.09;
		if (q * 0.09 <= 1.2) {
			fVar27 = 1.2;
		}
		UVar33 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff22");
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fVar25,fVar29,fVar32,fVar23,fVar30,fVar27,UVar33);
		pWVar16 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		fVar29 = fVar28 + fVar29;
		uVar17 = (pWVar16.Ink).b;
		uVar1 = (pWVar16.Ink).r;
		uVar2 = (pWVar16.Ink).g;
		UVar34.g = (float)uVar2;
		UVar34.r = (float)uVar1;
		fVar32 = fVar32 - fVar28;
		UVar34.b = (float)uVar17;
		UVar34.a = (pWVar16.Ink).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar14,this.displayFont,fVar26,fVar28 + fVar25,fVar29,fVar32,fVar26 + fVar29, UVar34,0x1001,spacing,false,lineSpacing);
		pWVar16 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		fVar29 = fVar26 + fVar30 + fVar29;
		uVar18 = (pWVar16.TagC).b;
		uVar3 = (pWVar16.TagC).r;
		uVar4 = (pWVar16.TagC).g;
		c_00.g = (float)uVar4;
		c_00.r = (float)uVar3;
		c_00.b = (float)uVar18;
		c_00.a = (pWVar16.TagC).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar15,this.uiFont,fVar30,fVar28 + fVar25,fVar29,fVar32,fVar31 + fVar29,c_00, 0x101,spacing,true,lineSpacing);
		fVar26 = (fVar23 - fVar28) - q * 4.6;
		pSVar15 = System_String.Concat("CONFIRM ",this.shownPrice);
		pSVar14 = "CANCEL";
		fVar31 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,pSVar15,this.uiFont,r,0.08);
		font = this.uiFont;
		fVar25 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,pSVar14,font,r,0.08);
		fVar30 = fVar32 - (q * 4.8 + fVar31);
		fVar29 = (fVar23 - fVar28) - fVar26;
		fStack_b4 = fVar30 - q * 1.2;
		fStack_a4 = fStack_b4 - (q * 4.8 + fVar25);
		fStack_b4 = fStack_b4 - fStack_a4;
		fVar32 = fVar32 - fVar30;
		r_00.m_YMin = fVar26;
		r_00.m_XMin = fStack_a4;
		r_00.m_Height = fVar29;
		r_00.m_Width = fStack_b4;
		Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r_00,3,font);
		r_01.m_YMin = fVar26;
		r_01.m_XMin = fVar30;
		r_01.m_Height = fVar29;
		r_01.m_Width = fVar32;
		Wardraft_CargoPlane_Shop_BundleTablet.AddHit(this,r_01,2,font);
		iVar22 = this.pressedId;
		fVar31 = fVar29;
		fVar23 = fVar26;
		if (iVar22 == 2) {
			fVar25 = UnityEngine_Time.get_unscaledTime();
			if (fVar25 - this.pressedAt < 0.15) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar31 = fVar32 * 0.5;
				fVar32 = fVar32 * 0.96;
				fVar30 = (fVar30 + fVar31) - fVar32 * 0.5;
				fVar31 = fVar29 * 0.96;
				fVar23 = (fVar26 + fVar29 * 0.5) - fVar29 * 0.96 * 0.5;
			}
			iVar22 = this.pressedId;
		}
		if ((iVar22 == 3) && (fVar25 = UnityEngine_Time.get_unscaledTime(), fVar25 - this.pressedAt < 0.15)) {
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar25 = fStack_b4 * 0.5;
			fVar28 = fVar29 * 0.5;
			fStack_b4 = fStack_b4 * 0.96;
			fVar29 = fVar29 * 0.96;
			fStack_a4 = (fStack_a4 + fVar25) - fStack_b4 * 0.5;
			fVar26 = (fVar26 + fVar28) - fVar29 * 0.5;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar16 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		uVar19 = (pWVar16.Go).b;
		uVar5 = (pWVar16.Go).r;
		uVar6 = (pWVar16.Go).g;
		c_01.g = (float)uVar6;
		c_01.r = (float)uVar5;
		c_01.b = (float)uVar19;
		c_01.a = (pWVar16.Go).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(c,fVar30,fVar23,fVar32 + fVar30,fVar31 + fVar23,q * 0.8,c_01);
		pWVar16 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		uVar20 = (pWVar16.GoInk).b;
		uVar7 = (pWVar16.GoInk).r;
		uVar8 = (pWVar16.GoInk).g;
		c_02.g = (float)uVar8;
		c_02.r = (float)uVar7;
		c_02.b = (float)uVar20;
		c_02.a = (pWVar16.GoInk).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar15,this.uiFont,r,fVar30 + q,fVar23,(fVar32 + fVar30) - q,fVar31 + fVar23,c_02,0x202,spacing,false,lineSpacing);
		UVar33 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#ffffff40");
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRectLine(c,fStack_a4,fVar26,fStack_b4 + fStack_a4,fVar29 + fVar26,q * 0.8,fVar27,UVar33);
		pWVar16 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		uVar21 = (pWVar16.Ink).b;
		uVar9 = (pWVar16.Ink).r;
		uVar10 = (pWVar16.Ink).g;
		c_03.g = (float)uVar10;
		c_03.r = (float)uVar9;
		c_03.b = (float)uVar21;
		c_03.a = (pWVar16.Ink).a;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,pSVar14,this.uiFont,r,fStack_a4 + q,fVar26,(fStack_b4 + fStack_a4) - q, fVar29 + fVar26,c_03,0x202,spacing,false,lineSpacing);
		c._Layer_k__BackingField = 0;
		return;
	}

	private void Stamp(BundleTabletCanvas c, float q, float age)
	{
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		float in_s6;
		float in_s7;
		float fVar11;
		float x0;
		float y0;
		float fVar12;
		UnityEngine_Vector2_o centre;

		if (c != null) {
			fVar9 = age / 0.7;
			fVar12 = fVar9;
			if (1.0 < fVar9) {
				fVar12 = 1.0;
			}
			if (fVar9 < 0.0) {
				fVar12 = 0.0;
			}
			fVar11 = fVar12 + -1.0;
			c._Layer_k__BackingField = 2;
			fVar9 = (float)func_0x05699ba0(fVar11,0x40400000);
			if ((0.7 <= age) && (fVar12 = 1.0, 1.2 <= age)) {
				fVar10 = (age + -1.2) / -1.4 + 1.0;
				fVar12 = 0.0;
				if ((0.0 <= fVar10) && (fVar12 = fVar10, 1.0 < fVar10)) {
					fVar12 = 1.0;
				}
			}
			uVar8._0_4_ = this.pageWidth;
			uVar8._4_4_ = this.pageHeight;
			uVar8 = NEON_scvtf(uVar8,4);
			centre.x = (float)uVar8 * 0.5;
			fVar10 = (float)((ulong)uVar8 >> 0x20) * 0.5;
			centre.y = fVar10;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.SetTransform(c,centre,8.0,(fVar11 * fVar11 * 1.70158 + fVar9 * 2.70158 + 1.0) * -0.6 + 1.6);
			fVar11 = q * 9.0;
			fVar9 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.MeasureWidth(c,"OWNED",this.displayFont,fVar11,0.06);
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			x0 = (centre.x - fVar9 * 0.5) - q * 3.0;
			y0 = (fVar10 - fVar11 * 0.5) - q;
			uVar1 = (pWVar7.Go).r;
			uVar2 = (pWVar7.Go).g;
			uVar3 = (pWVar7.Go).b;
			c_00.b = (float)uVar3;
			c_00.g = (float)uVar2;
			c_00.r = (float)uVar1;
			fVar9 = x0 + ((q * 3.0 + centre.x + fVar9 * 0.5) - x0);
			fVar10 = y0 + ((fVar11 * 0.5 + fVar10 + q) - y0);
			c_00.a = fVar12;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Frame(c,x0,y0,fVar9,fVar10,q * 0.6,c_00);
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
			uVar4 = (pWVar7.Go).r;
			uVar5 = (pWVar7.Go).g;
			uVar6 = (pWVar7.Go).b;
			c_01.b = (float)uVar6;
			c_01.g = (float)uVar5;
			c_01.r = (float)uVar4;
			c_01.a = fVar12;
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Text(c,"OWNED",this.displayFont,fVar11,q + q + x0,y0,fVar9 - (q + q), fVar10,c_01,0x202,in_s6,false,in_s7);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.ClearTransform(c);
			c._Layer_k__BackingField = 0;
			return;
		}
		ThrowNullReferenceException();
	}

	private static Vector4 Uv(Rect r, int W, int H)
	{
		UnityEngine_Vector4_o UVar1;

		if (0.0 < r.m_Width) {
			UVar1.x = r.m_XMin / (float)W;
			UVar1.z = (r.m_Width + r.m_XMin) / (float)W;
			UVar1.y = 1.0 - (r.m_Height + r.m_YMin) / (float)H;
			UVar1.w = 1.0 - r.m_YMin / (float)H;
			return UVar1;
		}
		return UnityEngine_Vector4.zeroVector;
	}

	private void ApplyStatic()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Rect_o UVar3;
		System_String_o *pSVar4;
		bool bVar5;
		UnityEngine_MeshRenderer_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *pMVar7;
		UnityEngine_Vector4_StaticFields *pUVar8;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		UnityEngine_Texture_o *x_00;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector4_o UVar14;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;

		x = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(x,null);
		if (bVar5) {
			return;
		}
		if (this.glass == null) goto LAB_02719f44;
		UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
		if ((this.canvas == null) || (this.mpb == null)) goto LAB_02719f44;
		UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_MainTex",this.canvas.Rt);
		if (this.mpb == null) goto LAB_02719f44;
		UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Style",(float)this.kind);
		if (this.mpb == null) goto LAB_02719f44;
		fVar10 = -0.5;
		if (3 < this.kind - 6U) {
			fVar10 = 0.0;
		}
		UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_UiBias",fVar10);
		if (this.mpb == null) goto LAB_02719f44;
		UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_Acc",this.accent);
		if (this.mpb == null) goto LAB_02719f44;
		UVar14.y = (float)this.pageHeight;
		UVar14.x = (float)this.pageWidth;
		UVar14.z = 0.0;
		UVar14.w = 0.0;
		UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Px",UVar14);
		if (this.canvas == null) goto LAB_02719f44;
		pUVar9 = this.mpb;
		fVar10 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_Cq(this.canvas);
		if (pUVar9 == null) goto LAB_02719f44;
		pMVar7 = 0x0;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,"_StageRadius",fVar10 * 1.4);
		pUVar9 = this.mpb;
		UVar3 = this.blinkRect;
		iVar1 = this.pageWidth;
		iVar2 = this.pageHeight;
		if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar14 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar1,iVar2,pMVar7);
		if (pUVar9 == null) goto LAB_02719f44;
		pMVar7 = 0x0;
		UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,"_BlinkRect",UVar14);
		pSVar4 = "_BuyRect";
		pUVar9 = this.mpb;
		if (this.buyShine == false) {
			pUVar8 = UnityEngine_Vector4_TypeInfo.static_fields;
			fVar10 = (pUVar8.zeroVector).x;
			fVar11 = (pUVar8.zeroVector).y;
			fVar12 = (pUVar8.zeroVector).z;
			fVar13 = (pUVar8.zeroVector).w;
		}
		else {
			UVar3 = this.buyRect;
			iVar1 = this.pageWidth;
			iVar2 = this.pageHeight;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar14 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar1,iVar2,pMVar7);
			fVar13 = UVar14.w;
			fVar12 = UVar14.z;
			fVar11 = UVar14.y;
			fVar10 = UVar14.x;
		}
		if (pUVar9 == null) goto LAB_02719f44;
		value.y = fVar11;
		value.x = fVar10;
		value.w = fVar13;
		value.z = fVar12;
		UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,pSVar4,value);
		pSVar4 = "_ProgRect";
		pUVar9 = this.mpb;
		if ((this.kind == 0) && (this.film != null)) {
			x_00 = this.film._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar7 = 0x0;
			bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar5) goto LAB_02719e50;
			UVar3 = this.progRect;
			iVar1 = this.pageWidth;
			iVar2 = this.pageHeight;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar14 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(UVar3,iVar1,iVar2,pMVar7);
			fVar13 = UVar14.w;
			fVar12 = UVar14.z;
			fVar11 = UVar14.y;
			fVar10 = UVar14.x;
		}
		else {
		LAB_02719e50:
			pUVar8 = UnityEngine_Vector4_TypeInfo.static_fields;
			fVar10 = (pUVar8.zeroVector).x;
			fVar11 = (pUVar8.zeroVector).y;
			fVar12 = (pUVar8.zeroVector).z;
			fVar13 = (pUVar8.zeroVector).w;
		}
		if (pUVar9 != null) {
			value_00.y = fVar11;
			value_00.x = fVar10;
			value_00.w = fVar13;
			value_00.z = fVar12;
			UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,pSVar4,value_00);
			Wardraft_CargoPlane_Shop_BundleTablet.BindFilm(this,method_00);
			pUVar6 = this.glass;
			if (pUVar6 != null) {
				pUVar9 = this.mpb;
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(pUVar6,pUVar9);
				return;
			}
		}
		LAB_02719f44:
		ThrowNullReferenceException();
	}

	private void BindFilm()
	{
		int W;
		int H;
		UnityEngine_Rect_o r;
		System_String_o *pSVar1;
		bool bVar2;
		undefined4 uVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *pWVar5;
		UnityEngine_Texture_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector4_o UVar9;

		if (this.film != null) {
			x = this.film._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pWVar5 = this.film;
				if (pWVar5 != null) {
					this.filmVersion = pWVar5._Version_k__BackingField;
					if (this.mpb != null) {
						UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_StageTex",pWVar5._Shown_k__BackingField);
						if (this.mpb != null) {
							method_00 = 0x0;
							UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_StageOn",1.0);
							pUVar4 = this.mpb;
							r = this.stageRect;
							W = this.pageWidth;
							H = this.pageHeight;
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar9 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(r,W,H,method_00);
							if (pUVar4 != null) {
								UnityEngine_MaterialPropertyBlock.SetVector(pUVar4,"_StageRect",UVar9);
								if (this.film != null) {
									fVar6 = (this.stageRect).m_Height;
									if (fVar6 <= 1.0) {
										fVar6 = 1.0;
									}
									UVar9 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Cover(this.film._Shown_k__BackingField, (this.stageRect).m_Width / fVar6);
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_StageST",UVar9);
										fVar6 = UnityEngine_Time.get_unscaledTime();
										fVar7 = UnityEngine_Time.get_unscaledTime();
										pWVar5 = this.film;
										if ((pWVar5 != null) && (this.mpb != null)) {
											fVar6 = fVar6 - (float)(int)(fVar6 / 600.0) * 600.0;
											fVar8 = 0.0;
											if (fVar6 < 0.0) {
												fVar6 = fVar8;
											}
											if (pWVar5._ShownIsImage_k__BackingField != false) {
												fVar8 = 1.0;
											}
											UVar9.y = fVar8;
											UVar9.x = fVar6 - (fVar7 - pWVar5._ShownAt_k__BackingField);
											UVar9.z = 0.0;
											UVar9.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Kb",UVar9);
											pSVar1 = "_Prog";
											if ((this.film != null) && (pUVar4 = this.mpb, pUVar4 != null))
											{
												if (pcRam0000000005e1a378 == (code *)0x0) {
													pcRam0000000005e1a378 = (code *)func_0x026009d0(&UNK_01181aa2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,"_Prog",0);
												}
												uVar3 = (*pcRam0000000005e1a378)(pSVar1);
												if (pcRam0000000005e1a178 == (code *)0x0) {
													pcRam0000000005e1a178 = (code *)func_0x026009d0(&UNK_01165d6c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
												}
												(*pcRam0000000005e1a178)(pUVar4,uVar3,&stack0xffffffffffffffd0);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
				goto LAB_027230a0;
			}
		}
		pSVar1 = "_StageOn";
		pUVar4 = this.mpb;
		if (pUVar4 != null) {
			if (pcRam0000000005e1a378 == (code *)0x0) {
				pcRam0000000005e1a378 = (code *)func_0x026009d0(&UNK_01181aa2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,"_StageOn",0);
			}
			uVar3 = (*pcRam0000000005e1a378)(pSVar1);
			if (pcRam0000000005e1a140 == (code *)0x0) {
				pcRam0000000005e1a140 = (code *)func_0x026009d0(&UNK_0117ffd0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
			}
			(*pcRam0000000005e1a140)(0,pUVar4,uVar3);
			return;
		}
		LAB_027230a0:
		ThrowNullReferenceException();
	}

	private void ApplyLive()
	{
		int W;
		int H;
		undefined4 uVar1;
		undefined4 uVar2;
		UnityEngine_Rect_o r;
		bool bVar3;
		UnityEngine_MeshRenderer_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		float fVar6;
		float value;
		float fVar7;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o UVar8;
		UnityEngine_Vector4_o value_02;

		x = this.glass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		if (this.glass != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.glass,this.mpb);
			pUVar5 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = UnityEngine_Time.get_unscaledTime();
			if (pUVar5 != null) {
				fVar6 = fVar6 - (float)(int)(fVar6 / 600.0) * 600.0;
				value = fVar6;
				if (600.0 < fVar6) {
					value = 600.0;
				}
				fVar7 = 0.0;
				if (fVar6 < 0.0) {
					value = fVar7;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,"_T",value);
				if (this.mpb != null) {
					UVar8.z = this.hoverStrength;
					UVar8.x = (this.hoverUv).x;
					UVar8.y = (this.hoverUv).y;
					UVar8.w = 0.0;
					UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Hover",UVar8);
					if ((this.touching != false) && (fVar7 = 1.0, this.kind != 3)) {
						fVar7 = 0.0;
					}
					if (this.mpb != null) {
						value_00.z = this.touchAt;
						value_00.w = fVar7;
						value_00.x = (this.touchUv).x;
						value_00.y = (this.touchUv).y;
						UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Touch",value_00);
						if (this.mpb != null) {
							value_01.z = this.rippleAt;
							method_01 = 0x0;
							value_01.x = (this.rippleUv).x;
							value_01.y = (this.rippleUv).y;
							value_01.w = 0.0;
							UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Ripple",value_01);
							pUVar5 = this.mpb;
							r = this.flashRect;
							W = this.pageWidth;
							H = this.pageHeight;
							if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar8 = Wardraft_CargoPlane_Shop_BundleTablet.Uv(r,W,H,method_01);
							if (pUVar5 != null) {
								UnityEngine_MaterialPropertyBlock.SetVector(pUVar5,"_Flash",UVar8);
								if (this.mpb != null) {
									UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_FlashT",this.flashAt);
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,"_Kick",this.kickAt);
										if (this.mpb != null) {
											uVar1 = this.bootOnAt;
											uVar2 = this.bootOffAt;
											value_02.y = (float)uVar2;
											value_02.x = (float)uVar1;
											value_02.z = 0.0;
											value_02.w = 0.0;
											UnityEngine_MaterialPropertyBlock.SetVector(this.mpb,"_Boot",value_02);
											if ((this.film != null) && (this.film._Version_k__BackingField != this.filmVersion)) {
												Wardraft_CargoPlane_Shop_BundleTablet.BindFilm(this,method_00);
											}
											pUVar4 = this.glass;
											if (pUVar4 != null) {
												pUVar5 = this.mpb;
												if (pcRam0000000005e1a1c0 == (code *)0x0) {
													pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
												}
												(*pcRam0000000005e1a1c0)(pUVar4,pUVar5);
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
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_CargoPlane_Shop_BundleTablet_Slot_array *pWVar1;
		System_Collections_Generic_List_ValueTuple_Rect__int___o *__this_00;
		System_Collections_Generic_Dictionary_string__BundleTabletPreview_Spec__o *__this_01;
		System_Boolean_array *pSVar2;
		System_Single_array *pSVar3;

		this.buyName = "GORE BUNDLE";
		func_0x026009b8();
		this.eyebrow = "";
		func_0x026009b8();
		this.title = "GORE\nBUNDLE";
		func_0x026009b8();
		this.tagLine = "";
		func_0x026009b8();
		this.fine = "";
		func_0x026009b8();
		(this.accent).a = 1.0;
		(this.accent).g = 0.2;
		(this.accent).b = 0.275;
		this.titleSize = 8.6;
		(this.accent).r = 1.0;
		pWVar1 =  func_0x02600adc(Wardraft_CargoPlane_Shop_BundleTablet_Slot___TypeInfo,0);
		this.slots = pWVar1;
		func_0x026009b8();
		this.pageWidth = 0x500;
		this.pageHeight = 800;
		(this.screenSize).x = 0.9;
		(this.screenSize).y = 0.5625;
		(this.rugCenter).x = 0.45;
		(this.rugCenter).y = 0.0;
		(this.rugCenter).z = 0.0;
		(this.rugHeight).x = 0.2;
		(this.rugHeight).y = 3.2;
		(this.rugSize).x = 0.7;
		(this.rugSize).y = 1.12;
		this.wakeHeadMax = 2.2;
		this.wakeMaxSpeed = 1.0;
		this.wakeInner = 1.0;
		this.wakeDwell = 0.5;
		this.fingertipRadius = 0.0085;
		this.touchSlop = 0.0008;
		this.sleepAfter = 1.0;
		this.prewarmDistance = 4.5;
		this.hoverRange = 0.05;
		this.hapticAmplitude = 0.22;
		this.liftHeight = 0.01;
		this.tapCooldown = 0.12;
		this.hapticDuration = 0.018;
		this.pressGuard = 1.0;
		this.inView = true;
		this.lastPreviewFrame = -100000;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Rect,_int>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<Rect,_int>>.ctor(__this_00,0x20,  Method_System_Collections_Generic_List<ValueTuple<Rect,_int>>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Spec>__ctor__);
		this.specs = __this_01;
		func_0x026009b8(&this.specs,__this_01);
		this.noticeText = "";
		func_0x026009b8(&this.noticeText);
		this.stampAt = -10.0;
		this.pressedAt = -10.0;
		this.noticeUntil = -1.0;
		this.lastBuyPress = -10.0;
		this.padHitAt = -10.0;
		this.pressedId = -1;
		this.padHit = -1;
		this.hintShown = true;
		this.dirty = true;
		this.shownPrice = "";
		func_0x026009b8(&this.shownPrice);
		this.armed = true;
		pSVar2 = func_0x02600adc(bool___TypeInfo,3);
		this.cameFromBehind = pSVar2;
		func_0x026009b8(&this.cameFromBehind);
		pSVar2 = func_0x02600adc(bool___TypeInfo,3);
		this.nearSide = pSVar2;
		func_0x026009b8(&this.nearSide);
		pSVar3 = func_0x02600adc(float___TypeInfo,3);
		this.lastAbove = pSVar3;
		func_0x026009b8(&this.lastAbove);
		this.touchSide = -1;
		this.pressSide = -1;
		this.lastTap = -10.0;
		this.touchAt = -100.0;
		this.rippleAt = -100.0;
		this.flashAt = -100.0;
		this.kickAt = -100.0;
		this.filmVersion = -1;
		this.bootOffAt = -100.0;
		this.finishSleepAt = -1.0;
		this.edgeHysteresis = 0.08;
		this.bootOnAt = -100.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		System_Collections_Generic_List_object__o *pSVar1;
		System_Collections_Generic_List_BundleTablet__o **ppSVar2;
		Wardraft_CargoPlane_Shop_BundleTablet_StaticFields *pWVar3;
		UnityEngine_Color_o UVar4;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<BundleTablet>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<BundleTablet>__ctor__);
		Wardraft_CargoPlane_Shop_BundleTablet.all = pSVar1;
		func_0x026009b8(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields,pSVar1);
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		pWVar3.lastRenderFrame = -1;
		pWVar3.AlwaysOn = true;
		pWVar3.FarRenderInterval = 0;
		pWVar3.FullRateDistance = 3.0;
		pWVar3.ViewHalfAngle = 65.0;
		pWVar3.viewFrame = -1;
		pWVar3.statT0 = -1.0;
		pWVar3.FarRenderEvery = 2;
		pWVar3.FilmOnlyClose = true;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<BundleTablet>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<BundleTablet>__ctor__);
		ppSVar2 = &Wardraft_CargoPlane_Shop_BundleTablet.comingSoonAll;
		*ppSVar2 = pSVar1;
		func_0x026009b8(ppSVar2,pSVar1);
		Wardraft_CargoPlane_Shop_BundleTablet.holdSince = -1.0;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#eef3f7");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.Ink).r = UVar4.r;
		(pWVar3.Ink).g = UVar4.g;
		(pWVar3.Ink).b = UVar4.b;
		(pWVar3.Ink).a = UVar4.a;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#8d9aa6");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.Mute).r = UVar4.r;
		(pWVar3.Mute).g = UVar4.g;
		(pWVar3.Mute).b = UVar4.b;
		(pWVar3.Mute).a = UVar4.a;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#2ef08a");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.Go).r = UVar4.r;
		(pWVar3.Go).g = UVar4.g;
		(pWVar3.Go).b = UVar4.b;
		(pWVar3.Go).a = UVar4.a;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#03210f");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.GoInk).r = UVar4.r;
		(pWVar3.GoInk).g = UVar4.g;
		(pWVar3.GoInk).b = UVar4.b;
		(pWVar3.GoInk).a = UVar4.a;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#f2c14e");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.CoinC).r = UVar4.r;
		(pWVar3.CoinC).g = UVar4.g;
		(pWVar3.CoinC).b = UVar4.b;
		(pWVar3.CoinC).a = UVar4.a;
		UVar4 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.Hex("#c8d2db");
		pWVar3 = Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo.static_fields;
		(pWVar3.TagC).r = UVar4.r;
		(pWVar3.TagC).g = UVar4.g;
		(pWVar3.TagC).b = UVar4.b;
		(pWVar3.TagC).a = UVar4.a;
		return;
	}

	[CompilerGenerated]
	private void <Purchase>g__Done|273_0(bool ok)
	{
		bool bVar1;
		Wardraft_Arsenal_IEntitlements_o *pWVar2;
		long *plVar3;
		undefined8 *puVar4;
		System_String_o *pSVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Arsenal_BundleDefinition_o *pWVar9;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar10;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar11;
		float fVar12;
		float fVar13;

		this.buying = false;
		pWVar9 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar1) {
			if (this.bundle == null) goto LAB_0271c0b4;
			bVar1 = Wardraft_Arsenal_Entitlements.Owns(this.bundle.sku);
			this.owned = bVar1;
			if (ok) goto LAB_0271bed0;
			if (bVar1) {
				this.buyState = 1;
				goto LAB_0271c09c;
			}
		}
		else {
			this.owned = false;
			if (ok) {
		LAB_0271bed0:
				this.owned = true;
				this.ownedSeen = true;
				this._Purchases_k__BackingField = this._Purchases_k__BackingField + 1;
				pWVar9 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_BundleGrants.Apply(pWVar9);
				this.buyState = 1;
				fVar12 = UnityEngine_Time.get_unscaledTime();
				this.stampAt = fVar12;
				goto LAB_0271c09c;
			}
		}
		pWVar2 = Wardraft_Arsenal_Entitlements.get_Current();
		plVar3 = (long *)func_0x02600b70(pWVar2,Wardraft_Arsenal_IPurchaseInfo_TypeInfo);
		if (plVar3 == (long *)0x0) {
		LAB_0271bfa4:
			bVar1 = false;
			pSVar5 = "CANCELLED";
			pWVar10 = this;
			pWVar11 = 0x0;
		}
		else {
			lVar6 = *plVar3;
			uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
				do {
					if (*(Wardraft_Arsenal_IPurchaseInfo_c **)(piVar8 + -2) == Wardraft_Arsenal_IPurchaseInfo_TypeInfo) {
						puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 2) * 0x10 + 0x138);
						goto LAB_0271bf94;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(plVar3,Wardraft_Arsenal_IPurchaseInfo_TypeInfo,2);
		LAB_0271bf94:
			uVar7 = (*(code *)*puVar4)(plVar3,puVar4[1]);
			if ((uVar7 & 1) != 0) goto LAB_0271bfa4;
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.IsNullOrEmpty(Wardraft_Arsenal_PurchaseErrors. _Last_k__BackingField);
			pSVar5 = "TRY LATER";
			if (!bVar1) {
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Arsenal_PurchaseErrors.Short(0x1e);
			}
			pWVar10 = 0x0;
			bVar1 = true;
			pWVar11 = this;
		}
		this.noticeText = pSVar5;
		func_0x026009b8(&this.noticeText);
		fVar12 = UnityEngine_Time.get_unscaledTime();
		if (!bVar1) {
			pWVar11 = pWVar10;
		}
		if (pWVar11 == null) {
		LAB_0271c0b4:
			ThrowNullReferenceException();
		}
		fVar13 = 6.0;
		if (!bVar1) {
			fVar13 = 2.5;
		}
		pWVar11.noticeUntil = fVar13 + fVar12;
		this.buyState = 3;
		LAB_0271c09c:
		this.dirty = true;
		return;
	}
}

