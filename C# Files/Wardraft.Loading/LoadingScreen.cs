// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct LoadingScreen.Chunk // TypeDefIndex: 657
{
	// Fields
	public Vector2 p; // 0x0
	public Vector2 v; // 0x8
	public Color32 c; // 0x10
	public int s; // 0x14
}

// Namespace: 
[IsReadOnly]
private struct LoadingScreen.Painter // TypeDefIndex: 658
{
	// Fields
	private readonly LoadingScreen s; // 0x0

	// Methods

	public void .ctor(LoadingScreen s)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this.s = s;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)this >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)this >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Text(int x, int yTop, string str, int scale, Color32 c)
	{
		UnityEngine_Color32_array *px;

		if (this.s != null) {
			px = this.s.px;
			if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_PixelFont.Blit(px,200,0x78,x,yTop,str,scale,(UnityEngine_Color32_o)((ulong)c & 0xffffffff));
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class LoadingScreen.<>c // TypeDefIndex: 659
{
	// Fields
	public static readonly LoadingScreen.<>c <>9; // 0x0
	public static Func<float, float, float> <>9__89_0; // 0x8
	public static Func<float, float, float> <>9__89_2; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Loading_LoadingScreen___c_o *this;
		Wardraft_Loading_LoadingScreen___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Loading_LoadingScreen_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Loading_LoadingScreen_<>c.__9 = this;
		pWVar4 = Wardraft_Loading_LoadingScreen_<>c_TypeInfo.static_fields;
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

	internal float <MakeClips>b__89_0(float t, float r)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float extraout_s0;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar1 = 0.0;
		if (0.045 < t) {
			fVar1 = (float)func_0x05699af0(t * 16336.282);
			this = func_0x05699b80((t + -0.045) / -0.012);
			r = fVar1 * 0.3;
			fVar1 = r * extraout_s0;
			method = extraout_x1;
		}
		fVar2 = (float)func_0x05699af0(t * 19792.035,r,this,method);
		fVar3 = (float)func_0x05699af0(t * 32861.06);
		fVar4 = (float)func_0x05699b80(t / -0.018);
		return fVar4 * (fVar2 * 0.5 + fVar3 * 0.3) + fVar1;
	}

	internal float <MakeClips>b__89_2(float t, float r)
	{
		float fVar1;
		float fVar2;

		fVar1 = ((t / 0.16) * -680.0 + 900.0) * 6.2831855;
		if (t / 0.16 < 0.0) {
			fVar1 = 5654.8667;
		}
		fVar1 = (float)func_0x05699af0(fVar1 * t);
		fVar2 = *(float *)(&UNK_01157858 /* constant table: float[] {-0.35, 0.35, 0.03, 0.1} or int[] {-1095552205, 1051931443, 1022739087, 1036831949} */ + (ulong)(0.0 < fVar1) * 4);
		fVar1 = (float)func_0x05699b80(t / -0.05);
		return fVar1 * (r * 0.4 + fVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LoadingScreen.<>c__DisplayClass89_0 // TypeDefIndex: 660
{
	// Fields
	public float lp; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <MakeClips>b__1(float t, float r)
	{
		float fVar1;
		float fVar2;

		fVar1 = t / 0.38;
		fVar2 = fVar1;
		if (1.0 < fVar1) {
			fVar2 = 1.0;
		}
		fVar2 = fVar2 * 3.1415927;
		if (fVar1 < 0.0) {
			fVar2 = 0.0;
		}
		fVar1 = (float)func_0x05699af0(fVar2);
		fVar2 = fVar1;
		if (1.0 < fVar1) {
			fVar2 = 1.0;
		}
		fVar2 = fVar2 * 0.23 + 0.02;
		if (fVar1 < 0.0) {
			fVar2 = 0.02;
		}
		fVar2 = this.lp + fVar2 * (r - this.lp);
		this.lp = fVar2;
		return fVar1 * fVar2 * 1.6;
	}
}

// Namespace: Wardraft.Loading
[DefaultExecutionOrder(31000)]
public sealed class LoadingScreen : MonoBehaviour // TypeDefIndex: 661
{
	// Fields
	public const int Layer = 27;
	public const int OffscreenUiLayer = 30;
	public const int CW = 200;
	public const int CH = 120;
	private const float Distance = 2.75;
	private const float WidthDeg = 40;
	private const float MinSeconds = 1.2;
	private const float FailsafeSeconds = 60;
	[CompilerGenerated]
	private static LoadingScreen <Instance>k__BackingField; // 0x0
	[TupleElementNames(new[] { "line", "load", "total" })]
	public static readonly List<ValueTuple<string, float, float>> History; // 0x8
	public static float TestTime; // 0x10
	public static float TestProgress; // 0x14
	private static readonly List<Func<bool>> holds; // 0x18
	private bool active; // 0x20
	private bool masked; // 0x21
	private bool completeAsked; // 0x22
	private bool exploding; // 0x23
	private string line; // 0x28
	private float begunAt; // 0x30
	private float readyAt; // 0x34
	private float explodeAt; // 0x38
	private float fadeOutAt; // 0x3C
	private float shown; // 0x40
	private float target; // 0x44
	private float stageAt; // 0x48
	private float floor; // 0x4C
	private float ceiling; // 0x50
	private float tau; // 0x54
	private int stage; // 0x58
	private int respawnsAtBegin; // 0x5C
	private int lastDraw; // 0x60
	private MapDefinition mapAtBegin; // 0x68
	private bool sawPending; // 0x70
	private Camera cam; // 0x78
	private int savedMask; // 0x80
	private CameraClearFlags savedClear; // 0x84
	private Color savedBg; // 0x88
	private Transform quadT; // 0x98
	private MeshRenderer quad; // 0xA0
	private Material mat; // 0xA8
	private LoadingCompositorLayer layer; // 0xB0
	private RenderTexture sharp; // 0xB8
	private float fade; // 0xC0
	private int submitsAtBegin; // 0xC4
	public static int LayerFrames; // 0x20
	public static int EyeQuadFrames; // 0x24
	public static int LastLayerFrames; // 0x28
	public static int LastEyeQuadFrames; // 0x2C
	public static float LastLongestMs; // 0x30
	private float longestMs; // 0xC8
	private Texture2D tex; // 0xD0
	private Color32[] px; // 0xD8
	private AudioSource sfx; // 0xE0
	private AudioClip pinClip; // 0xE8
	private AudioClip whooshClip; // 0xF0
	private AudioClip popClip; // 0xF8
	private bool pinPlayed; // 0x100
	private bool whooshPlayed; // 0x101
	private bool popPlayed; // 0x102
	private readonly LoadingScreen.Chunk[] chunks; // 0x108
	private static readonly int FadeId; // 0x34
	private static readonly int MainId; // 0x38
	public static bool GuardOff; // 0x3C
	public static float LastPlaceOffDeg; // 0x40
	public static float LastPlaceAfter; // 0x44
	private bool placed; // 0x110
	private bool sliding; // 0x111
	private float waitHeadSince; // 0x114
	private float anchorYaw; // 0x118
	private float yawVel; // 0x11C
	private Vector3 anchorHead; // 0x120
	private Vector3 headVel; // 0x12C
	private const float FollowBeyond = 30;
	private const float FollowSmooth = 0.13;
	private static float standingEyeY; // 0x48
	private static Transform standingSpace; // 0x50
	public static int RePlaced; // 0x58
	public static int LastCompositorSubmits; // 0x5C
	public const int WarmLayer = 28;
	private MeshRenderer backdrop; // 0x138
	public static Func<bool> GuardSuppressed; // 0x60
	private float lastPendingCheck; // 0x140
	private float mapReadySince; // 0x144
	private float worstMs; // 0x148
	private int startFrame; // 0x14C
	public static readonly List<float> WorstFrames; // 0x68
	private bool guardBegun; // 0x150
	private bool loadTuned; // 0x151
	private ThreadPriority savedPriority; // 0x154
	private int warmPhase; // 0x158
	private float warmSince; // 0x15C
	private int warmStable; // 0x160
	private int warmFrames; // 0x164
	public const float WarmMaxSeconds = 8;
	public const float WarmFrameMs = 13.9;
	private Vector3 warmLastPos; // 0x168
	private int warmMoved; // 0x174
	private int warmPending; // 0x178
	private int warmHeld; // 0x17C
	private int warmSlow; // 0x180
	private int warmSteady; // 0x184
	public const float WarmSteadyMs = 22.2;
	public const int WarmSteadyFrames = 45;
	private readonly float[] steadyRing; // 0x188
	private readonly float[] steadySort; // 0x190
	private int steadyN; // 0x198
	private readonly List<float> warmMs; // 0x1A0
	public static string LastWarmWhy; // 0x70
	public const int WarmStableFrames = 30;
	public static float LastWarmSeconds; // 0x78
	public static int LastWarmFrames; // 0x7C
	public static bool LastWarmStable; // 0x80
	private const float SfxBase = 0.22;
	public static int PinsStarted; // 0x84
	public static int WhooshesStarted; // 0x88
	public static float LastPinPeak; // 0x8C
	public static float LastWhooshPeak; // 0x90
	private float pinAt; // 0x1A8
	private float whooshAt; // 0x1AC
	private float pinPk; // 0x1B0
	private float whooshPk; // 0x1B4
	private AudioSource popSrc; // 0x1B8
	private float popAt; // 0x1C0
	private float popPeak; // 0x1C4
	private int popRestarts; // 0x1C8
	private int popFramesPlaying; // 0x1CC
	private bool popLogged; // 0x1D0
	private readonly float[] outBuf; // 0x1D8
	public static int PopsStarted; // 0x94
	public static int PopsHeard; // 0x98
	public static int PopRestartsTotal; // 0x9C
	public static float LastPopPeak; // 0xA0
	public static bool LastPopHeard; // 0xA4
	private const float ReleaseT = 0.62;
	private static readonly Color32 Black; // 0xA8
	private static readonly Color32 White; // 0xAC
	private static readonly Color32 Grey; // 0xB0
	private static readonly Color32 Mask1; // 0xB4
	private static readonly Color32 Mask2; // 0xB8
	private static readonly Color32 Skin; // 0xBC
	private static readonly Color32 SkinDk; // 0xC0
	private static readonly Color32 Jacket; // 0xC4
	private static readonly Color32 JacketHi; // 0xC8
	private static readonly Color32 JacketDk; // 0xCC
	private static readonly Color32 Zip; // 0xD0
	private static readonly Color32 Olive; // 0xD4
	private static readonly Color32 OliveHi; // 0xD8
	private static readonly Color32 OliveDk; // 0xDC
	private static readonly Color32 HandW; // 0xE0
	private static readonly Color32 HandSh; // 0xE4
	private static readonly Color32 Sweat; // 0xE8
	private static readonly Color32 Yellow; // 0xEC
	private static readonly Color32 GrenOl; // 0xF0
	private static readonly Color32 GrenDk; // 0xF4
	private static readonly Color32 GrenTop; // 0xF8
	private static readonly Color32 GrenTopDk; // 0xFC
	private static readonly Color32 Ring; // 0x100
	private static readonly string[] Frag; // 0x108
	private const int ThrowerX = 12;
	private const int ThrowerY = 36;
	private const int EnemyX = 182;
	private const int EnemyY = 36;
	private const int BarX = 20;
	private const int BarY = 26;
	private const int BarW = 160;
	private const int BarH = 8;
	public const int MaxLineWidth = 192;
	public const int MaxLineRows = 2;
	private readonly string[] wrapped; // 0x1E0
	private string wrapSrc; // 0x1E8
	private int wrapRows; // 0x1F0

	// Properties
	public static LoadingScreen Instance { get; set; }
	public static bool Active { get; }
	public static bool Masking { get; }
	public static string Line { get; }
	public static float Progress { get; }
	public static bool Held { get; }
	public static float StandingEyeY { get; }
	public static Transform ScreenTransform { get; }
	public static bool Placed { get; }
	public static bool CompositorLive { get; }
	public static Camera LoadCamera { get; }
	public static Renderer Backdrop { get; }
	public static int WarmPhaseNow { get; }

	// Methods

	[CompilerGenerated]
	public static LoadingScreen get_Instance()
	{
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(LoadingScreen value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
		}
		Wardraft_Loading_LoadingScreen._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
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

	public static bool get_Active()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_o *pWVar2;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			bVar1 = pWVar2.active != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool get_Masking()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_o *pWVar2;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			bVar1 = pWVar2.masked != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static string get_Line()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		Wardraft_Loading_LoadingScreen_o *pWVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			ppSVar2 = &pWVar3.line;
		}
		else {
			ppSVar2 = &"";
		}
		return *ppSVar2;
	}

	public static float get_Progress()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_o *pWVar2;
		float fVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		fVar3 = 0.0;
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			fVar3 = pWVar2.shown;
		}
		return fVar3;
	}

	public static void AddHold(Func<bool> h)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Func_bool__o **ppSVar6;
		System_Collections_Generic_List_Func_bool___o *pSVar7;
		MethodInfo *extraout_x1;
		System_Func_bool__array *pSVar8;

		if (h == null) {
			return;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
		}
		pSVar7 = Wardraft_Loading_LoadingScreen.holds;
		if (pSVar7 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(pSVar7,h,  Method_System_Collections_Generic_List<Func<bool>>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<Func<bool>>_Add__;
			pSVar7 = Wardraft_Loading_LoadingScreen.holds;
			if (pSVar7 != null) {
				pSVar8 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pSVar8 != null) {
					uVar2 = pSVar7._size;
					if (uVar2 < (uint)pSVar8.Length) {
						pSVar7._size = uVar2 + 1;
						ppSVar6 = pSVar8.m_Items + (int)uVar2;
						*ppSVar6 = h;
					}
					else {
						uVar2 = pSVar7._size;
						FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pSVar8 = pSVar7._items;
						pSVar7._size = uVar2 + 1;
						ppSVar6 = pSVar8.m_Items + (int)uVar2;
						*ppSVar6 = h;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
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

	public static bool get_Held()
	{
		bool bVar1;
		System_Collections_Generic_List_Func_bool___o *this;
		ulong uVar2;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Loading_LoadingScreen.holds;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this,  Method_System_Collections_Generic_List<Func<bool>>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Func<bool>>_MoveNext__);
			if (!bVar1) {
				iVar3 = 7;
				goto LAB_028583ac;
			}
			uVar2 = (*SStack_60._current[1].monitor) (SStack_60._current[4].klass,SStack_60._current[2].monitor);
		} while ((uVar2 & 1) == 0);
		iVar3 = 5;
		LAB_028583ac:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Func<bool>>_Dispose__);
		return bVar1 && iVar3 == 5;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *target;
		Wardraft_Loading_LoadingScreen_c *method_00;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		MethodInfo *method_02;
		undefined8 uVar6;
		undefined8 extraout_x1_04;
		undefined8 extraout_x1_05;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Loading_LoadingScreen_o *pWVar11;
		Wardraft_Combat_LocalPlayerLife_o *x;
		UnityEngine_Material_o *this;
		UnityEngine_ILogger_o *pUVar12;
		float fVar13;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (bVar1) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[LoadingScreen]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pWVar11 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<LoadingScreen>__);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen._Instance_k__BackingField = pWVar11;
		func_0x026009b8(Wardraft_Loading_LoadingScreen_TypeInfo.static_fields,pWVar11);
		pSVar3 = "BOARDING THE PLANE";
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar1) {
			method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.Install(method_00);
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (bVar1) {
				return;
			}
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar3);
		if (bVar1) {
			pMVar5 = extraout_x1;
			if (pWVar11 == null) {
		LAB_02858810:
				ThrowNullReferenceException();
			}
		}
		else {
			if ((pSVar3 == null) || (pSVar3 = System_String.ToUpperInvariant(pSVar3), pWVar11 == null)) goto LAB_02858810;
			pWVar11.line = pSVar3;
			func_0x026009b8();
			pMVar5 = extraout_x1_00;
		}
		if (((pWVar11.active != false) && (pWVar11.exploding == false)) && (pWVar11.fadeOutAt < 0.0)) {
			return;
		}
		Wardraft_Loading_LoadingScreen.Build(pWVar11,pMVar5);
		Wardraft_Loading_LoadingScreen.ClearWarm(pWVar11,method_01);
		pWVar11.completeAsked = false;
		pWVar11.exploding = false;
		pWVar11.guardBegun = false;
		pWVar11.active = true;
		pWVar11.mapReadySince = -1.0;
		fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar11.begunAt = fVar13;
		pWVar11.readyAt = -1.0;
		pWVar11.worstMs = 0.0;
		iVar2 = UnityEngine_Time.get_frameCount();
		pWVar11.stageAt = pWVar11.begunAt;
		pWVar11.startFrame = iVar2;
		pWVar11.shown = 0.0;
		pWVar11.target = 0.02;
		pWVar11.explodeAt = -1.0;
		pWVar11.fadeOutAt = -1.0;
		pWVar11.popPlayed = false;
		pWVar11.tau = 1.4;
		pWVar11.stage = 0;
		pWVar11.floor = 0.02;
		pWVar11.ceiling = 0.45;
		pWVar11.pinPlayed = false;
		pWVar11.whooshPlayed = false;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02858bbc;
			iVar2 = x._Respawns_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		pWVar11.respawnsAtBegin = iVar2;
		pWVar11.mapAtBegin = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(&pWVar11.mapAtBegin);
		pWVar11.sawPending = Wardraft_Maps_MapState.Pending;
		if (pWVar11.loadTuned == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_backgroundLoadingPriority();
			pWVar11.savedPriority = iVar2;
			pWVar11.loadTuned = true;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_backgroundLoadingPriority(1);
		iVar2 = UnityEngine_QualitySettings.get_asyncUploadBufferSize();
		pMVar5 = extraout_x1_02;
		if (iVar2 < 0x40) {
			UnityEngine_QualitySettings.set_asyncUploadBufferSize(0x40);
			UnityEngine_QualitySettings.set_asyncUploadPersistentBuffer(true);
			pMVar5 = extraout_x1_03;
		}
		Wardraft_Loading_LoadingScreen.Mask(pWVar11,pMVar5);
		pWVar11.placed = false;
		pWVar11.sliding = false;
		fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar11.waitHeadSince = fVar13;
		this = pWVar11.mat;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this != null) {
			UnityEngine_Material.SetFloat(this,Wardraft_Loading_LoadingScreen.FadeId,1.0);
			pWVar11.fade = 1.0;
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11.submitsAtBegin = Wardraft_Loading_LoadingCompositorLayer.Submits;
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
			pWVar7.LayerFrames = 0;
			pWVar7.EyeQuadFrames = 0;
			pWVar11.longestMs = 0.0;
			if (pWVar11.quad != null) {
				UnityEngine_Renderer.set_enabled(pWVar11.quad,false);
				Wardraft_Loading_LoadingScreen.TryPlace(pWVar11,method_02);
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_PlayerReady.SyncNow();
				pSVar3 = System_String.Concat("[Loading] up: '",pWVar11.line,"'");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar6 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_05;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar12 = UnityEngine_Debug.s_Logger;
				lVar8 = *(long *)pUVar12;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 != 0) {
					piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar4)(pUVar12,3,pSVar3,puVar4[1]);
				return;
			}
		}
		LAB_02858bbc:
		ThrowNullReferenceException();
	}

	public static void Begin(string destinationLine)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Loading_LoadingScreen_c *method_00;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar5;
		MethodInfo *method_02;
		undefined8 uVar6;
		undefined8 extraout_x1_08;
		undefined8 extraout_x1_09;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Loading_LoadingScreen_o *this;
		Wardraft_Combat_LocalPlayerLife_o *x;
		UnityEngine_Material_o *__this_00;
		UnityEngine_ILogger_o *pUVar11;
		float fVar12;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.Install(method_00);
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(this,null);
			if (bVar1) {
				return;
			}
		}
		bVar1 = System_String.IsNullOrEmpty(destinationLine);
		if (bVar1) {
			pMVar5 = extraout_x1_03;
			if (this == null) {
		LAB_02858810:
				ThrowNullReferenceException();
			}
		}
		else {
			if ((destinationLine == null) || (pSVar3 = System_String.ToUpperInvariant(destinationLine), this == null)) goto LAB_02858810;
			this.line = pSVar3;
			func_0x026009b8();
			pMVar5 = extraout_x1_04;
		}
		if (((this.active != false) && (this.exploding == false)) && (this.fadeOutAt < 0.0)) {
			return;
		}
		Wardraft_Loading_LoadingScreen.Build(this,pMVar5);
		Wardraft_Loading_LoadingScreen.ClearWarm(this,method_01);
		this.completeAsked = false;
		this.exploding = false;
		this.guardBegun = false;
		this.active = true;
		this.mapReadySince = -1.0;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		this.begunAt = fVar12;
		this.readyAt = -1.0;
		this.worstMs = 0.0;
		iVar2 = UnityEngine_Time.get_frameCount();
		this.stageAt = this.begunAt;
		this.startFrame = iVar2;
		this.shown = 0.0;
		this.target = 0.02;
		this.explodeAt = -1.0;
		this.fadeOutAt = -1.0;
		this.popPlayed = false;
		this.tau = 1.4;
		this.stage = 0;
		this.floor = 0.02;
		this.ceiling = 0.45;
		this.pinPlayed = false;
		this.whooshPlayed = false;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02858bbc;
			iVar2 = x._Respawns_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		this.respawnsAtBegin = iVar2;
		this.mapAtBegin = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(&this.mapAtBegin);
		this.sawPending = Wardraft_Maps_MapState.Pending;
		if (this.loadTuned == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_backgroundLoadingPriority();
			this.savedPriority = iVar2;
			this.loadTuned = true;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_backgroundLoadingPriority(1);
		iVar2 = UnityEngine_QualitySettings.get_asyncUploadBufferSize();
		pMVar5 = extraout_x1_06;
		if (iVar2 < 0x40) {
			UnityEngine_QualitySettings.set_asyncUploadBufferSize(0x40);
			UnityEngine_QualitySettings.set_asyncUploadPersistentBuffer(true);
			pMVar5 = extraout_x1_07;
		}
		Wardraft_Loading_LoadingScreen.Mask(this,pMVar5);
		this.placed = false;
		this.sliding = false;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		this.waitHeadSince = fVar12;
		__this_00 = this.mat;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (__this_00 != null) {
			UnityEngine_Material.SetFloat(__this_00,Wardraft_Loading_LoadingScreen.FadeId,1.0);
			this.fade = 1.0;
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.submitsAtBegin = Wardraft_Loading_LoadingCompositorLayer.Submits;
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
			pWVar7.LayerFrames = 0;
			pWVar7.EyeQuadFrames = 0;
			this.longestMs = 0.0;
			if (this.quad != null) {
				UnityEngine_Renderer.set_enabled(this.quad,false);
				Wardraft_Loading_LoadingScreen.TryPlace(this,method_02);
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_PlayerReady.SyncNow();
				pSVar3 = System_String.Concat("[Loading] up: '",this.line,"'");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar6 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_09;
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
							puVar4 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar4)(pUVar11,3,pSVar3,puVar4[1]);
				return;
			}
		}
		LAB_02858bbc:
		ThrowNullReferenceException();
	}

	public static void Complete()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_o *x;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x.active != false) {
				x.completeAsked = true;
			}
		}
		return;
	}

	public static void ForceOffKeepGuard()
	{
		System_String_o **ppSVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		System_ValueTuple_object__float__float__o item;
		bool bVar5;
		Wardraft_Combat_ScreenFx_o *this;
		Wardraft_Loading_LoadingScreen_c *pWVar6;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_ValueTuple_string__float__float__array *pSVar11;
		System_Collections_Generic_List_float__o *pSVar12;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar13;
		System_Single_array *pSVar14;
		Wardraft_Loading_LoadingScreen_o *__this_00;
		System_Collections_Generic_List_ValueTuple_string__float__float___o *__this_01;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fVar18;
		float fStack_7c;
		int iStack_78;
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		float fStack_68;
		float fStack_64;
		System_ValueTuple_object__float__float__o SStack_60;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar5) {
			if (__this_00.active != false) {
				fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
				pMVar10 = extraout_x1;
				Wardraft_Loading_LoadingScreen.ClearWarm(__this_00,pMVar10);
				__this_00.active = false;
				__this_00.exploding = false;
				if (__this_00.loadTuned != false) {
					iVar2 = __this_00.savedPriority;
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Application.set_backgroundLoadingPriority(iVar2);
					__this_00.loadTuned = false;
				}
				if (__this_00.quad != null) {
					UnityEngine_Renderer.set_enabled(__this_00.quad,false);
					Wardraft_Loading_LoadingScreen.Unmask(__this_00,method_00);
					Wardraft_Loading_LoadingScreen.DropLoadCam(__this_00,method_01);
					if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = Wardraft_Combat_ScreenFx.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(this,null);
					if (bVar5) {
						if (this == null) goto LAB_02859610;
						Wardraft_Combat_ScreenFx.SetFadeInstant(this,1.0);
						Wardraft_Combat_ScreenFx.FadeTo(this,0.0,0.4);
					}
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Loading_LoadingScreen.History;
					fVar18 = fVar17;
					if (0.0 <= __this_00.readyAt) {
						fVar18 = __this_00.readyAt;
					}
					SStack_60.Item1._0_4_ = 0.0;
					SStack_60.Item1._4_4_ = 0;
					SStack_60.Item2 = 0.0;
					SStack_60.Item3 = 0.0;
					System_ValueTuple<object,_float,_float>.ctor(&SStack_60,__this_00.line,fVar18 - __this_00.begunAt, fVar17 - __this_00.begunAt, Method_System_ValueTuple<string,_float,_float>__ctor__);
					pMVar10 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_Add__;
					if (__this_01 != null)
					{
						item.Item1._4_4_ = SStack_60.Item1._4_4_;
						item.Item1._0_4_ = SStack_60.Item1._0_4_;
						item.Item2 = SStack_60.Item2;
						item.Item3 = SStack_60.Item3;
						pSVar11 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar11 != null) {
							uVar4 = __this_01._size;
							if (uVar4 < (uint)pSVar11.Length) {
								__this_01._size = uVar4 + 1;
								pSVar11[(int)uVar4].Item1 = CONCAT44(SStack_60.Item1._4_4_,SStack_60.Item1._0_4_);
								pSVar11[(int)uVar4].Item2 = SStack_60.Item2;
								pSVar11[(int)uVar4].Item3 = SStack_60.Item3;
								func_0x026009b8(pSVar11.m_Items + (int)uVar4,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<object,_float,_float>>.AddWithResize(__this_01,item, *(MethodInfo_348B9F4 **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
							}
							if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar10 = Method_System_Collections_Generic_List<float>_Add__;
							pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo;
							pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
							pSVar12 = pWVar13.WorstFrames;
							if (pSVar12 != null) {
								fVar18 = __this_00.worstMs;
								pSVar14 = pSVar12._items;
								pSVar12._version = pSVar12._version + 1;
								if (pSVar14 != null) {
									uVar4 = pSVar12._size;
									if (uVar4 < (uint)pSVar14.Length) {
										pSVar12._size = uVar4 + 1;
										pSVar14[(int)uVar4] = fVar18;
									}
									else {
										System_Collections_Generic_List<float>.AddWithResize(pSVar12,fVar18, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
										pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
										pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo;
									}
									if (pWVar13.History != null) {
										if (0x40 < pWVar13.History._size) {
											if ((pWVar6._2).cctor_finished == 0) {
												func_0x02600b6c();
												pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
											}
											if (pWVar13.History == null) goto LAB_02859610;
											System_Collections_Generic_List<ValueTuple<object,_float,_float>>.RemoveAt(pWVar13.History,0,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_RemoveAt__);
											pSVar12 = Wardraft_Loading_LoadingScreen.WorstFrames;
											if (pSVar12 == null) goto LAB_02859610;
											System_Collections_Generic_List<float>.RemoveAt(pSVar12,0,  Method_System_Collections_Generic_List<float>_RemoveAt__);
										}
										if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar2 = __this_00.submitsAtBegin;
										iVar3 = Wardraft_Loading_LoadingCompositorLayer.Submits;
										if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Loading_LoadingScreen.LastCompositorSubmits = iVar3 - iVar2;
										args = func_0x02600adc(object___TypeInfo,0xc);
										if (args != null) {
											pSVar15 = __this_00.line;
											if ((pSVar15 != null) && (lVar7 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02859614:
												uVar9 = func_0x02600cac();
												FUN_02600b5c(uVar9,0);
											}
											if ((int)args.Length != 0) {
												args[0] = pSVar15;
												func_0x026009b8(args.m_Items,pSVar15);
												pSVar15 = "[Loading] '{0}': ready after {1:F2} s, world shown after {2:F2} s, worst frame {3:F1} ms, compositor layer submits {4} over {5} frames ({6}), layer frames {7} / eye-quad frames {8}, longest app frame {9:F1} ms, warm {10} {11:F2} s";
												SStack_60.Item1._0_4_ = fVar17;
												if (0.0 <= __this_00.readyAt) {
													SStack_60.Item1._0_4_ = __this_00.readyAt;
												}
												SStack_60.Item1._0_4_ = SStack_60.Item1._0_4_ - __this_00.begunAt;
												pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_60);
												if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
												if (1 < (uint)args.Length) {
													args[1] = pIVar8;
													func_0x026009b8(args.m_Items + 1,pIVar8);
													fStack_64 = fVar17 - __this_00.begunAt;
													pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_64);
													if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
													if (2 < (uint)args.Length) {
														args[2] = pIVar8;
														func_0x026009b8(args.m_Items + 2,pIVar8);
														fStack_68 = __this_00.worstMs;
														pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_68);
														if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
														if (3 < (uint)args.Length) {
															args[3] = pIVar8;
															func_0x026009b8(args.m_Items + 3,pIVar8);
															if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															iStack_6c = Wardraft_Loading_LoadingScreen. LastCompositorSubmits;
															pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_6c);
															if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
															if (4 < (uint)args.Length) {
																args[4] = pIVar8;
																func_0x026009b8(args.m_Items + 4,pIVar8);
																iStack_70 = UnityEngine_Time.get_frameCount();
																iStack_70 = iStack_70 - __this_00.startFrame;
																pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_70);
																if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																if (5 < (uint)args.Length) {
																	args[5] = pIVar8;
																	func_0x026009b8(args.m_Items + 5,pIVar8);
																	if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar16 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo. static_fields.Status;
																	if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																	if (6 < (uint)args.Length) {
																		args[6] = pSVar16;
																		func_0x026009b8(args.m_Items + 6,pSVar16);
																		iStack_74 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields .LayerFrames;
																		pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_74);
																		if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																		if (7 < (uint)args.Length) {
																			args[7] = pIVar8;
																			func_0x026009b8(args.m_Items + 7,pIVar8);
																			iStack_78 = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields.EyeQuadFrames;
																			pIVar8 =  func_0x02600b74(int_TypeInfo,&iStack_78);
																			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																			if (8 < (uint)args.Length) {
																				args[8] = pIVar8;
																				func_0x026009b8(args.m_Items + 8,pIVar8);
																				fStack_7c = __this_00.longestMs;
																				pIVar8 =  func_0x02600b74(float_TypeInfo,&fStack_7c);
																				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																				if (9 < (uint)args.Length) {
																					args[9] = pIVar8;
																					func_0x026009b8(args.m_Items + 9,pIVar8);
																					ppSVar1 = &"TIMED OUT";
																					if (Wardraft_Loading_LoadingScreen. LastWarmStable != false) {
																						ppSVar1 = &"stable";
																					}
																					pSVar16 = *ppSVar1;
																					if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
																					if (10 < (uint)args.Length) {
																						args[10] = pSVar16;
																						func_0x026009b8(args.m_Items + 10,pSVar16);
																						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						SStack_60.Item1._0_4_ = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields.LastWarmSeconds;
																						pIVar8 =  func_0x02600b74(float_TypeInfo,&SStack_60);
																						if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass). _1).element_class), lVar7 == 0)) goto LAB_02859614;
																						if (0xb < (uint)args.Length) {
																							args[0xb] = pIVar8;
																							func_0x026009b8(args.m_Items + 0xb,pIVar8);
																							pSVar15 = System_String.Format(pSVar15,args);
																							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																							}
																							UnityEngine_Debug.Log(pSVar15);
																							pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields;
																							pWVar13.LastLayerFrames = pWVar13.LayerFrames;
																							pWVar13.LastEyeQuadFrames = pWVar13.EyeQuadFrames;
																							pWVar13.LastLongestMs = __this_00.longestMs;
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
											ThrowIndexOutOfRangeException();
										}
									}
								}
							}
						}
					}
				}
		LAB_02859610:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void ForceOff()
	{
		System_String_o **ppSVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		System_ValueTuple_object__float__float__o item;
		bool bVar5;
		Wardraft_Combat_ScreenFx_o *this;
		Wardraft_Loading_LoadingScreen_c *pWVar6;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		System_ValueTuple_string__float__float__array *pSVar11;
		System_Collections_Generic_List_float__o *pSVar12;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar13;
		System_Single_array *pSVar14;
		Wardraft_Loading_LoadingScreen_o *__this_00;
		System_Collections_Generic_List_ValueTuple_string__float__float___o *__this_01;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fVar18;
		float fStack_7c;
		int iStack_78;
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		float fStack_68;
		float fStack_64;
		System_ValueTuple_object__float__float__o SStack_60;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		pWVar13.GuardOff = true;
		__this_00 = pWVar13._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar5) {
			if (__this_00.active != false) {
				fVar18 = UnityEngine_Time.get_realtimeSinceStartup();
				pMVar10 = extraout_x1_00;
				Wardraft_Loading_LoadingScreen.ClearWarm(__this_00,pMVar10);
				__this_00.active = false;
				__this_00.exploding = false;
				if (__this_00.loadTuned != false) {
					iVar2 = __this_00.savedPriority;
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Application.set_backgroundLoadingPriority(iVar2);
					__this_00.loadTuned = false;
				}
				if (__this_00.quad != null) {
					UnityEngine_Renderer.set_enabled(__this_00.quad,false);
					Wardraft_Loading_LoadingScreen.Unmask(__this_00,method_00);
					Wardraft_Loading_LoadingScreen.DropLoadCam(__this_00,method_01);
					if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = Wardraft_Combat_ScreenFx.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(this,null);
					if (bVar5) {
						if (this == null) goto LAB_02859610;
						Wardraft_Combat_ScreenFx.SetFadeInstant(this,1.0);
						Wardraft_Combat_ScreenFx.FadeTo(this,0.0,0.4);
					}
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Loading_LoadingScreen.History;
					fVar17 = fVar18;
					if (0.0 <= __this_00.readyAt) {
						fVar17 = __this_00.readyAt;
					}
					SStack_60.Item1._0_4_ = 0.0;
					SStack_60.Item1._4_4_ = 0;
					SStack_60.Item2 = 0.0;
					SStack_60.Item3 = 0.0;
					System_ValueTuple<object,_float,_float>.ctor(&SStack_60,__this_00.line,fVar17 - __this_00.begunAt, fVar18 - __this_00.begunAt, Method_System_ValueTuple<string,_float,_float>__ctor__);
					pMVar10 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_Add__;
					if (__this_01 != null)
					{
						item.Item1._4_4_ = SStack_60.Item1._4_4_;
						item.Item1._0_4_ = SStack_60.Item1._0_4_;
						item.Item2 = SStack_60.Item2;
						item.Item3 = SStack_60.Item3;
						pSVar11 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar11 != null) {
							uVar4 = __this_01._size;
							if (uVar4 < (uint)pSVar11.Length) {
								__this_01._size = uVar4 + 1;
								pSVar11[(int)uVar4].Item1 = CONCAT44(SStack_60.Item1._4_4_,SStack_60.Item1._0_4_);
								pSVar11[(int)uVar4].Item2 = SStack_60.Item2;
								pSVar11[(int)uVar4].Item3 = SStack_60.Item3;
								func_0x026009b8(pSVar11.m_Items + (int)uVar4,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<object,_float,_float>>.AddWithResize(__this_01,item, *(MethodInfo_348B9F4 **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
							}
							if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar10 = Method_System_Collections_Generic_List<float>_Add__;
							pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo;
							pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
							pSVar12 = pWVar13.WorstFrames;
							if (pSVar12 != null) {
								fVar17 = __this_00.worstMs;
								pSVar14 = pSVar12._items;
								pSVar12._version = pSVar12._version + 1;
								if (pSVar14 != null) {
									uVar4 = pSVar12._size;
									if (uVar4 < (uint)pSVar14.Length) {
										pSVar12._size = uVar4 + 1;
										pSVar14[(int)uVar4] = fVar17;
									}
									else {
										System_Collections_Generic_List<float>.AddWithResize(pSVar12,fVar17, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
										pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
										pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo;
									}
									if (pWVar13.History != null) {
										if (0x40 < pWVar13.History._size) {
											if ((pWVar6._2).cctor_finished == 0) {
												func_0x02600b6c();
												pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
											}
											if (pWVar13.History == null) goto LAB_02859610;
											System_Collections_Generic_List<ValueTuple<object,_float,_float>>.RemoveAt(pWVar13.History,0,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_RemoveAt__);
											pSVar12 = Wardraft_Loading_LoadingScreen.WorstFrames;
											if (pSVar12 == null) goto LAB_02859610;
											System_Collections_Generic_List<float>.RemoveAt(pSVar12,0,  Method_System_Collections_Generic_List<float>_RemoveAt__);
										}
										if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar2 = __this_00.submitsAtBegin;
										iVar3 = Wardraft_Loading_LoadingCompositorLayer.Submits;
										if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Loading_LoadingScreen.LastCompositorSubmits = iVar3 - iVar2;
										args = func_0x02600adc(object___TypeInfo,0xc);
										if (args != null) {
											pSVar15 = __this_00.line;
											if ((pSVar15 != null) && (lVar7 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02859614:
												uVar9 = func_0x02600cac();
												FUN_02600b5c(uVar9,0);
											}
											if ((int)args.Length != 0) {
												args[0] = pSVar15;
												func_0x026009b8(args.m_Items,pSVar15);
												pSVar15 = "[Loading] '{0}': ready after {1:F2} s, world shown after {2:F2} s, worst frame {3:F1} ms, compositor layer submits {4} over {5} frames ({6}), layer frames {7} / eye-quad frames {8}, longest app frame {9:F1} ms, warm {10} {11:F2} s";
												SStack_60.Item1._0_4_ = fVar18;
												if (0.0 <= __this_00.readyAt) {
													SStack_60.Item1._0_4_ = __this_00.readyAt;
												}
												SStack_60.Item1._0_4_ = SStack_60.Item1._0_4_ - __this_00.begunAt;
												pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_60);
												if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
												if (1 < (uint)args.Length) {
													args[1] = pIVar8;
													func_0x026009b8(args.m_Items + 1,pIVar8);
													fStack_64 = fVar18 - __this_00.begunAt;
													pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_64);
													if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
													if (2 < (uint)args.Length) {
														args[2] = pIVar8;
														func_0x026009b8(args.m_Items + 2,pIVar8);
														fStack_68 = __this_00.worstMs;
														pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_68);
														if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
														if (3 < (uint)args.Length) {
															args[3] = pIVar8;
															func_0x026009b8(args.m_Items + 3,pIVar8);
															if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															iStack_6c = Wardraft_Loading_LoadingScreen. LastCompositorSubmits;
															pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_6c);
															if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
															if (4 < (uint)args.Length) {
																args[4] = pIVar8;
																func_0x026009b8(args.m_Items + 4,pIVar8);
																iStack_70 = UnityEngine_Time.get_frameCount();
																iStack_70 = iStack_70 - __this_00.startFrame;
																pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_70);
																if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																if (5 < (uint)args.Length) {
																	args[5] = pIVar8;
																	func_0x026009b8(args.m_Items + 5,pIVar8);
																	if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar16 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo. static_fields.Status;
																	if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																	if (6 < (uint)args.Length) {
																		args[6] = pSVar16;
																		func_0x026009b8(args.m_Items + 6,pSVar16);
																		iStack_74 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields .LayerFrames;
																		pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_74);
																		if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																		if (7 < (uint)args.Length) {
																			args[7] = pIVar8;
																			func_0x026009b8(args.m_Items + 7,pIVar8);
																			iStack_78 = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields.EyeQuadFrames;
																			pIVar8 =  func_0x02600b74(int_TypeInfo,&iStack_78);
																			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																			if (8 < (uint)args.Length) {
																				args[8] = pIVar8;
																				func_0x026009b8(args.m_Items + 8,pIVar8);
																				fStack_7c = __this_00.longestMs;
																				pIVar8 =  func_0x02600b74(float_TypeInfo,&fStack_7c);
																				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02859614;
																				if (9 < (uint)args.Length) {
																					args[9] = pIVar8;
																					func_0x026009b8(args.m_Items + 9,pIVar8);
																					ppSVar1 = &"TIMED OUT";
																					if (Wardraft_Loading_LoadingScreen. LastWarmStable != false) {
																						ppSVar1 = &"stable";
																					}
																					pSVar16 = *ppSVar1;
																					if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02859614;
																					if (10 < (uint)args.Length) {
																						args[10] = pSVar16;
																						func_0x026009b8(args.m_Items + 10,pSVar16);
																						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						SStack_60.Item1._0_4_ = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields.LastWarmSeconds;
																						pIVar8 =  func_0x02600b74(float_TypeInfo,&SStack_60);
																						if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass). _1).element_class), lVar7 == 0)) goto LAB_02859614;
																						if (0xb < (uint)args.Length) {
																							args[0xb] = pIVar8;
																							func_0x026009b8(args.m_Items + 0xb,pIVar8);
																							pSVar15 = System_String.Format(pSVar15,args);
																							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																							}
																							UnityEngine_Debug.Log(pSVar15);
																							pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields;
																							pWVar13.LastLayerFrames = pWVar13.LayerFrames;
																							pWVar13.LastEyeQuadFrames = pWVar13.EyeQuadFrames;
																							pWVar13.LastLongestMs = __this_00.longestMs;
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
											ThrowIndexOutOfRangeException();
										}
									}
								}
							}
						}
					}
				}
		LAB_02859610:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static bool HeadLook(Camera head, out int mask, out CameraClearFlags clear, out Color bg)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Loading_LoadingScreen_o *x;
		UnityEngine_Camera_o *x_00;
		undefined8 uVar3;
		undefined8 uVar4;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((x.masked != false) || ((x.active != false && (x.warmPhase != 0)))) {
				x_00 = x.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,head);
				if (bVar1) {
					iVar2 = x.savedMask;
					method_00 = extraout_x1;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					iVar2 = Wardraft_Loading_LoadingScreen.FirstPersonMask(iVar2,method_00);
					*mask = iVar2;
					bVar1 = true;
					*clear = x.savedClear;
					uVar4._0_4_ = (x.savedBg).b;
					uVar4._4_4_ = (x.savedBg).a;
					uVar3._0_4_ = (x.savedBg).r;
					uVar3._4_4_ = (x.savedBg).g;
					goto LAB_02859870;
				}
			}
		}
		uVar4 = 0x3f80000000000000;
		uVar3 = 0;
		bVar1 = false;
		*mask = 0;
		*clear = 1;
		LAB_02859870:
		bg.b = (float)(int)uVar4;
		bg.a = (float)(int)((ulong)uVar4 >> 0x20);
		bg.r = (float)(int)uVar3;
		bg.g = (float)(int)((ulong)uVar3 >> 0x20);
		return bVar1;
	}

	public static int FirstPersonMask(int m)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;

		uVar1 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
		uVar2 = UnityEngine_LayerMask.NameToLayer("FirstPersonOnly");
		uVar3 = 0xffffffff;
		if (-1 < (int)uVar1) {
			uVar3 = ~(1 << (ulong)(uVar1 & 0x1f));
		}
		uVar1 = 0;
		if (-1 < (int)uVar2) {
			uVar1 = 1 << (ulong)(uVar2 & 0x1f);
		}
		return (uVar1 | uVar3 & m) & 0xa7ffffff;
	}

	private void StartScreen()
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		undefined8 uVar5;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Combat_LocalPlayerLife_o *x;
		UnityEngine_Material_o *__this_00;
		UnityEngine_ILogger_o *pUVar10;
		float fVar11;

		Wardraft_Loading_LoadingScreen.Build(this,method);
		Wardraft_Loading_LoadingScreen.ClearWarm(this,method_00);
		this.completeAsked = false;
		this.exploding = false;
		this.guardBegun = false;
		this.active = true;
		this.mapReadySince = -1.0;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		this.begunAt = fVar11;
		this.readyAt = -1.0;
		this.worstMs = 0.0;
		iVar2 = UnityEngine_Time.get_frameCount();
		this.stageAt = this.begunAt;
		this.startFrame = iVar2;
		this.shown = 0.0;
		this.target = 0.02;
		this.explodeAt = -1.0;
		this.fadeOutAt = -1.0;
		this.popPlayed = false;
		this.tau = 1.4;
		this.stage = 0;
		this.floor = 0.02;
		this.ceiling = 0.45;
		this.pinPlayed = false;
		this.whooshPlayed = false;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02858bbc;
			iVar2 = x._Respawns_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		this.respawnsAtBegin = iVar2;
		this.mapAtBegin = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(&this.mapAtBegin);
		this.sawPending = Wardraft_Maps_MapState.Pending;
		if (this.loadTuned == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_backgroundLoadingPriority();
			this.savedPriority = iVar2;
			this.loadTuned = true;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_backgroundLoadingPriority(1);
		iVar2 = UnityEngine_QualitySettings.get_asyncUploadBufferSize();
		method_01 = extraout_x1_00;
		if (iVar2 < 0x40) {
			UnityEngine_QualitySettings.set_asyncUploadBufferSize(0x40);
			UnityEngine_QualitySettings.set_asyncUploadPersistentBuffer(true);
			method_01 = extraout_x1_01;
		}
		Wardraft_Loading_LoadingScreen.Mask(this,method_01);
		this.placed = false;
		this.sliding = false;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		this.waitHeadSince = fVar11;
		__this_00 = this.mat;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (__this_00 != null) {
			UnityEngine_Material.SetFloat(__this_00,Wardraft_Loading_LoadingScreen.FadeId,1.0);
			this.fade = 1.0;
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.submitsAtBegin = Wardraft_Loading_LoadingCompositorLayer.Submits;
			pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
			pWVar6.LayerFrames = 0;
			pWVar6.EyeQuadFrames = 0;
			this.longestMs = 0.0;
			if (this.quad != null) {
				UnityEngine_Renderer.set_enabled(this.quad,false);
				Wardraft_Loading_LoadingScreen.TryPlace(this,method_02);
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_PlayerReady.SyncNow();
				pSVar3 = System_String.Concat("[Loading] up: '",this.line,"'");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_03;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = UnityEngine_Debug.s_Logger;
				lVar7 = *(long *)pUVar10;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar4)(pUVar10,3,pSVar3,puVar4[1]);
				return;
			}
		}
		LAB_02858bbc:
		ThrowNullReferenceException();
	}

	private void Build()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Transform_o **ppUVar6;

		pUVar5 = this.quad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar3) {
			return;
		}
		pUVar5 = UnityEngine_GameObject.CreatePrimitive(5);
		if (pUVar5 != null) {
			UnityEngine_Object.set_name(pUVar5,"LoadingCanvas");
			obj =  UnityEngine_GameObject.GetComponent<object>(pUVar5, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.DestroyImmediate(obj);
			UnityEngine_GameObject.set_layer(pUVar5,0x1b);
			pUVar4 = UnityEngine_GameObject.get_transform(pUVar5);
			ppUVar6 = &this.quadT;
			*ppUVar6 = pUVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void MakeClips()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *name;
		System_Func_float__float__float__o **ppSVar4;
		Wardraft_Loading_LoadingScreen___c__DisplayClass89_0_o *__this_00;
		UnityEngine_AudioClip_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		System_Func_float__float__float__o *pSVar6;
		Wardraft_Loading_LoadingScreen___c_o *object;

		__this_00 =  func_0x02600c80(Wardraft_Loading_LoadingScreen_<>c__DisplayClass89_0_TypeInfo,method);
		Wardraft_Loading_LoadingScreen_<>c__DisplayClass89_0.ctor(__this_00);
		if ((Wardraft_Loading_LoadingScreen_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		name = "LoadPin";
		pSVar6 = Wardraft_Loading_LoadingScreen_<>c.__9__89_0;
		if (pSVar6 == null) {
			if ((Wardraft_Loading_LoadingScreen_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Loading_LoadingScreen_<>c.__9;
			pSVar6 =  func_0x02600c80(System_Func<float,_float,_float>_TypeInfo);
			System_Func<float,_float,_float>.ctor(pSVar6,object, (longlong)Method_Wardraft_Loading_LoadingScreen_<>c_<MakeClips>b__89_0__, 0x0);
			ppSVar4 = &Wardraft_Loading_LoadingScreen_<>c.__9__89_0;
			*ppSVar4 = pSVar6;
		}
		else {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar5 = Wardraft_Loading_LoadingScreen.Synth(name,0.09,pSVar6,in_x2);
			ppSVar4 = (System_Func_float__float__float__o **)&this.pinClip;
			*ppSVar4 = pUVar5;
		}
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

	private static AudioClip Synth(string name, float seconds, Func<float, float, float> f)
	{
		uint lengthSamples;
		int Seed;
		System_Single_array *data;
		System_Random_o *this;
		UnityEngine_AudioClip_o *__this_00;
		ulong uVar1;
		float fVar2;
		double dVar3;
		float fVar4;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lengthSamples = 0x80000000;
		if ((float)(int)(seconds * 44100.0) != INFINITY) {
			lengthSamples = (int)(seconds * 44100.0);
		}
		data = func_0x02600adc(float___TypeInfo,lengthSamples);
		if (name != null) {
			Seed = (*(name.klass.vtable)._2_GetHashCode.methodPtr) (name,(name.klass.vtable)._2_GetHashCode.method);
			this = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(this,Seed);
			if (0 < (int)lengthSamples) {
				if (this == null) goto LAB_0285af04;
				uVar1 = 0;
				do {
					dVar3 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
					if (f == null) goto LAB_0285af04;
					fVar2 = (float)(*(code *)f.invoke_impl) ((float)(int)uVar1 / 44100.0,(float)(dVar3 + dVar3 + -1.0), f.method_code,f.method);
					fVar4 = fVar2;
					if (1.0 < fVar2) {
						fVar4 = 1.0;
					}
					if (fVar2 < -1.0) {
						fVar4 = -1.0;
					}
					if (data == null) goto LAB_0285af04;
					data[uVar1] = fVar4;
					uVar1 = uVar1 + 1;
				} while (lengthSamples != uVar1);
			}
			__this_00 = UnityEngine_AudioClip.Create(name,lengthSamples,1,0xac44,false);
			if (__this_00 != null) {
				UnityEngine_AudioClip.SetData(__this_00,data,0);
				return __this_00;
			}
		}
		LAB_0285af04:
		ThrowNullReferenceException();
	}

	private bool HeadValid()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Camera_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_XR_InputDevice_o UStack_30;
		uint uStack_18;
		bool abStack_14 [4];

		abStack_14[0] = false;
		uStack_18 = 0;
		bVar1 = UnityEngine_XR_XRSettings.get_isDeviceActive();
		if ((!bVar1) || (fVar2 = UnityEngine_Time.get_realtimeSinceStartup(), 3.0 < fVar2 - this.waitHeadSince)) {
			bVar1 = true;
		}
		else {
			UStack_30 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(3);
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_30);
			if (bVar1) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_30, (UnityEngine_XR_CommonUsages.isTracked). _name_k__BackingField,abStack_14);
				if ((!bVar1) || (abStack_14[0] != false)) {
					if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_30, (UnityEngine_XR_CommonUsages.trackingState). _name_k__BackingField,&uStack_18);
					if ((!bVar1) || (((byte)uStack_18 >> 1 & 1) != 0)) {
						x = this.cam;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							if ((this.cam != null) && (__this_00 = UnityEngine_Component.get_transform(this.cam), __this_00 != null)) {
								UVar3 = UnityEngine_Transform.get_localPosition(__this_00);
								return 1e-06 < UVar3.z * UVar3.z + UVar3.x * UVar3.x + UVar3.y * UVar3.y;
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
			bVar1 = false;
		}
		return bVar1;
	}

	private void TryPlace()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_c *method_00;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar3;
		UnityEngine_Camera_o **ppUVar4;
		UnityEngine_Camera_o *pUVar5;
		float fVar6;
		float fVar7;
		float fStack_28;
		float fStack_24;

		if (this.placed == false) {
			ppUVar4 = &this.cam;
			pUVar5 = *ppUVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (bVar1) {
				pUVar5 = UnityEngine_Camera.get_main();
				*ppUVar4 = pUVar5;
				func_0x026009b8(ppUVar4,pUVar5);
			}
			pUVar5 = *ppUVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if ((!bVar1) && (bVar1 = Wardraft_Loading_LoadingScreen.HeadValid(this,method_01), bVar1)) {
				Wardraft_Loading_LoadingScreen.Place(this,method_02);
				this.yawVel = 0.0;
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar6 = (pUVar2.zeroVector).y;
				fVar7 = (pUVar2.zeroVector).z;
				(this.headVel).x = (pUVar2.zeroVector).x;
				(this.headVel).y = fVar6;
				(this.headVel).z = fVar7;
				this.placed = true;
				this.sliding = false;
				method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				fVar6 = Wardraft_Loading_LoadingScreen.OffCentreDegrees(method_00);
				Wardraft_Loading_LoadingScreen.LastPlaceOffDeg = fVar6;
				fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
				pWVar3 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
				pWVar3.LastPlaceAfter = fVar6 - this.begunAt;
				fStack_24 = pWVar3.LastPlaceOffDeg;
				arg0 = func_0x02600b74(float_TypeInfo,&fStack_24);
				fStack_28 = Wardraft_Loading_LoadingScreen.LastPlaceAfter;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_28);
				message = System_String.Format("[Loading] placed {0:F1} deg off the head forward, {1:F2} s after it came up",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				UnityEngine_Renderer.set_enabled(this.quad,true);
			}
		}
		return;
	}

	private void HeadLocal(out Vector3 pos, out float yaw)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		if (this.quadT != null) {
			__this_00 = UnityEngine_Transform.get_parent(this.quadT);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if ((this.cam != null) && (pUVar2 = UnityEngine_Component.get_transform(this.cam), pUVar2 != null)) {
				UVar6 = UnityEngine_Transform.get_position(pUVar2);
				fVar4 = UVar6.z;
				fVar3 = UVar6.y;
				fVar5 = UVar6.x;
				if (bVar1) {
					if (__this_00 == null) goto LAB_0285b7ac;
					UVar6 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar6);
					fVar4 = UVar6.z;
					fVar3 = UVar6.y;
					fVar5 = UVar6.x;
				}
				pos.x = fVar5;
				pos.y = fVar3;
				pos.z = fVar4;
				if (this.cam != null) {
					pUVar2 = UnityEngine_Component.get_transform(this.cam);
					fVar5 = this.anchorYaw;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
					}
					fVar5 = Wardraft_Loading_LoadingScreen.YawOf(__this_00,pUVar2,fVar5,method_00);
					*yaw = fVar5;
					return;
				}
			}
		}
		LAB_0285b7ac:
		ThrowNullReferenceException();
	}

	public static float YawOf(Transform space, Transform head, float fallback)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		undefined8 in_d2;
		ulong uVar8;
		ulong uVar10;
		float fVar11;
		float fVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		undefined4 uVar9;

		uVar9 = (undefined4)((ulong)in_d2 >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(space,null);
		if (head == null) {
		LAB_0285bbac:
			ThrowNullReferenceException();
		}
		UVar17 = UnityEngine_Transform.get_forward(head);
		uVar8 = CONCAT44(uVar9,UVar17.z);
		fVar14 = UVar17.y;
		fVar5 = UVar17.x;
		if (bVar1) {
			if (space == null) goto LAB_0285bbac;
			UVar17 = UnityEngine_Transform.InverseTransformDirection(space,UVar17);
			uVar8 = CONCAT44(uVar9,UVar17.z);
			fVar14 = UVar17.y;
			fVar5 = UVar17.x;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(space,null);
		UVar17 = UnityEngine_Transform.get_up(head);
		fVar7 = UVar17.z;
		fVar3 = UVar17.x;
		if (bVar1) {
			if (space == null) goto LAB_0285bbac;
			UVar17 = UnityEngine_Transform.InverseTransformDirection(space,UVar17);
			fVar7 = UVar17.z;
			fVar3 = UVar17.x;
		}
		fVar11 = fVar5 * fVar5;
		fVar4 = (float)uVar8;
		fVar12 = fVar4 * fVar4;
		fVar15 = fVar12 + fVar11 + 0.0;
		uVar10 = (ulong)(uint)fVar5;
		if (0.12 <= fVar15) goto LAB_0285bb50;
		if (0.0 <= fVar14) {
			fVar3 = -fVar3;
			fVar7 = -fVar7;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar14 = fVar7 * fVar7 + fVar3 * fVar3 + 0.0;
		if (fVar14 <= 1e-06) goto LAB_0285bb50;
		fVar11 = SQRT(fVar15);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar14 = SQRT(fVar14);
		fVar16 = fVar11 / 0.3464;
		if (fVar14 <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar13._0_4_ = (pUVar2.zeroVector).x;
			uVar13._4_4_ = (pUVar2.zeroVector).y;
			fVar12 = (pUVar2.zeroVector).z;
		}
		else {
			fVar12 = fVar7 / fVar14;
			uVar13 = CONCAT44(0.0 / fVar14,fVar3 / fVar14);
		}
		if (fVar15 <= 1e-08) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar14 <= 1e-05) goto LAB_0285baf4;
			uVar6 = CONCAT44(0.0 / fVar14,fVar3 / fVar14);
			fVar4 = fVar7 / fVar14;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar11 <= 1e-05) {
		LAB_0285baf4:
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar6._0_4_ = (pUVar2.zeroVector).x;
				uVar6._4_4_ = (pUVar2.zeroVector).y;
				fVar4 = (pUVar2.zeroVector).z;
			}
			else {
				uVar6 = CONCAT44(0.0 / fVar11,fVar5 / fVar11);
				fVar4 = fVar4 / fVar11;
			}
		}
		fVar5 = (float)((ulong)uVar13 >> 0x20);
		fVar11 = (float)uVar13 + ((float)uVar6 - (float)uVar13) * fVar16;
		uVar10 = CONCAT44(fVar5 + ((float)((ulong)uVar6 >> 0x20) - fVar5) * fVar16,fVar11);
		fVar12 = fVar12 + fVar16 * (fVar4 - fVar12);
		uVar8 = (ulong)(uint)fVar12;
		fVar11 = fVar11 * fVar11;
		fVar12 = fVar12 * fVar12;
		LAB_0285bb50:
		fVar5 = (float)(uVar10 >> 0x20);
		if (1e-08 < fVar11 + fVar5 * fVar5 + fVar12) {
			fVar5 = (float)func_0x05699b90(uVar10,uVar8);
			fallback = fVar5 * 57.29578;
		}
		return fallback;
	}

	public static float get_StandingEyeY()
	{
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Loading_LoadingScreen.standingEyeY;
	}

	public static void ForgetStandingEye()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar4;
		UnityEngine_Transform_o **ppUVar5;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		ppUVar5 = &pWVar4.standingSpace;
		*ppUVar5 = 0x0;
		pWVar4.standingEyeY = NAN;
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

	private void LearnStandingEye()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o **ppUVar3;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar4;
		uint uVar5;
		float *pfVar6;
		Wardraft_CargoPlane_SkyDive_o *pWVar7;
		UnityEngine_Transform_o *x_00;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if ((x != null) && (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 != null)) {
			pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (bVar1) {
				return;
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (bVar1) {
				if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
				if (pWVar7 == null) goto LAB_0285bff4;
				if (pWVar7._Active_k__BackingField != false) {
					return;
				}
			}
			pUVar2 = UnityEngine_Component.get_transform(x);
			if (pUVar2 != null) {
				pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
				}
				x_00 = Wardraft_Loading_LoadingScreen.standingSpace;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,pUVar2);
				if (bVar1) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar3 = &Wardraft_Loading_LoadingScreen.standingSpace;
					*ppUVar3 = pUVar2;
					func_0x026009b8(ppUVar3,pUVar2);
					Wardraft_Loading_LoadingScreen.standingEyeY = NAN;
				}
				pUVar2 = UnityEngine_Component.get_transform(x);
				if (pUVar2 != null) {
					UVar12 = UnityEngine_Transform.get_localPosition(pUVar2);
					fVar9 = UVar12.y;
					if ((UVar12.z * UVar12.z + UVar12.x * UVar12.x + fVar9 * fVar9 < 1e-06) && (bVar1 = UnityEngine_XR_XRSettings.get_isDeviceActive(), bVar1)) {
						return;
					}
					pUVar2 = UnityEngine_Component.get_transform(x);
					if (pUVar2 != null) {
						UVar12 = UnityEngine_Transform.get_forward(pUVar2);
						if (0.6 < ABS(UVar12.y)) {
							return;
						}
						fVar8 = UnityEngine_Time.get_unscaledDeltaTime();
						uVar5 = (Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished;
						if (uVar5 == 0) {
							func_0x02600b6c();
							uVar5 = (Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished;
						}
						pWVar4 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
						fVar10 = pWVar4.standingEyeY;
						if (uVar5 == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
						}
						pfVar6 = &pWVar4.standingEyeY;
						if (0x7f800000 < (uint)ABS(fVar10)) {
							*pfVar6 = fVar9;
							return;
						}
						fVar11 = *pfVar6;
						fVar10 = 0.8;
						if (0.1 < fVar8) {
							fVar8 = 0.1;
						}
						if (fVar9 <= fVar11) {
							fVar10 = 25.0;
						}
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pfVar6 = &Wardraft_Loading_LoadingScreen.standingEyeY;
							fVar11 = *pfVar6;
						}
						fVar8 = (float)func_0x05699b80(-fVar8 / fVar10);
						*pfVar6 = fVar11 + (1.0 - fVar8) * (fVar9 - fVar11);
						return;
					}
				}
			}
		}
		LAB_0285bff4:
		ThrowNullReferenceException();
	}

	private void OnRecentered()
	{
		float fVar1;
		bool bVar2;
		Wardraft_Loading_LoadingScreen_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Camera_o *x;
		float fVar4;

		method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
		}
		Wardraft_Loading_LoadingScreen.ForgetStandingEye(method_00);
		if ((this.active != false) && (this.placed != false)) {
			x = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				Wardraft_Loading_LoadingScreen.Place(this,method_01);
				this.yawVel = 0.0;
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar1 = (pUVar3.zeroVector).y;
				fVar4 = (pUVar3.zeroVector).z;
				(this.headVel).x = (pUVar3.zeroVector).x;
				(this.headVel).y = fVar1;
				(this.headVel).z = fVar4;
				this.sliding = false;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Loading] recenter: the loading screen re-placed in front of you");
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingScreen.RePlaced = Wardraft_Loading_LoadingScreen.RePlaced + 1;
			}
		}
		return;
	}

	public static void TestRecenter()
	{
		float fVar1;
		bool bVar2;
		Wardraft_Loading_LoadingScreen_c *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Loading_LoadingScreen_o *pWVar4;
		UnityEngine_Camera_o *x;
		float fVar5;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if (pWVar4 != null) {
			method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.ForgetStandingEye(method_00);
			if ((pWVar4.active != false) && (pWVar4.placed != false)) {
				x = pWVar4.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					Wardraft_Loading_LoadingScreen.Place(pWVar4,method_01);
					pWVar4.yawVel = 0.0;
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar1 = (pUVar3.zeroVector).y;
					fVar5 = (pUVar3.zeroVector).z;
					(pWVar4.headVel).x = (pUVar3.zeroVector).x;
					(pWVar4.headVel).y = fVar1;
					(pWVar4.headVel).z = fVar5;
					pWVar4.sliding = false;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[Loading] recenter: the loading screen re-placed in front of you");
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_LoadingScreen.RePlaced = Wardraft_Loading_LoadingScreen.RePlaced + 1;
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static Transform get_ScreenTransform()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Loading_LoadingScreen_o *pWVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			pUVar2 = pWVar3.quadT;
		}
		return pUVar2;
	}

	private void Follow()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		UnityEngine_Camera_o *x;
		float fVar4;
		float fVar5;
		float current;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar9;
		UnityEngine_Vector3_o UStack_80;
		float fStack_24;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		fStack_24 = 0.0;
		if (this.placed == false) {
			Wardraft_Loading_LoadingScreen.TryPlace(this,method);
			return;
		}
		x = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		Wardraft_Loading_LoadingScreen.HeadLocal(this,&UStack_80,&fStack_24,in_x3);
		fVar5 = fStack_24;
		current = this.anchorYaw;
		fVar4 = (fStack_24 - current) + (float)(int)((fStack_24 - current) / 360.0) * -360.0;
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		fVar6 = fVar4 + -360.0;
		if (fVar4 <= 180.0) {
			fVar6 = fVar4;
		}
		if ((this.sliding != false) || (ABS(fVar6) <= 30.0)) {
			if (this.sliding != false) goto LAB_0285c4b0;
		}
		else {
			this.sliding = true;
		LAB_0285c4b0:
			fVar4 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar4 = UnityEngine_Mathf.SmoothDamp(current,current + fVar6,&this.yawVel,0.13,INFINITY,fVar4);
			this.anchorYaw = fVar4;
			UVar7 = this.anchorHead;
			UVar8.z = UStack_80.z;
			UVar8.x = UStack_80.x;
			UVar8.y = UStack_80.y;
			fVar4 = UnityEngine_Time.get_unscaledDeltaTime();
			UVar7 = UnityEngine_Vector3.SmoothDamp(UVar7,UVar8,&this.headVel,0.13,INFINITY,fVar4);
			current = this.anchorYaw;
			(this.anchorHead).x = UVar7.x;
			(this.anchorHead).y = UVar7.y;
			fVar5 = (fVar5 - current) + (float)(int)((fVar5 - current) / 360.0) * -360.0;
			if (fVar5 < 0.0) {
				fVar5 = 0.0;
			}
			fVar4 = fVar5 + -360.0;
			if (fVar5 <= 180.0) {
				fVar4 = fVar5;
			}
			(this.anchorHead).z = UVar7.z;
			if ((ABS(fVar4) < 1.0) && (fVar5 = this.yawVel, fVar5 * fVar5 < 4.0)) {
				this.sliding = false;
			}
		}
		auVar1._4_8_ = 0;
		auVar1._0_4_ = current * 0.017453292;
		UVar9 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
		UVar7 = UnityEngine_Quaternion.op_Multiply(UVar9,UnityEngine_Vector3.forwardVector);
		if (this.quadT != null) {
			pUVar3 = UnityEngine_Transform.get_parent(this.quadT);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			fVar5 = 1.0;
			if (bVar2) {
				if (pUVar3 == null) goto LAB_0285c764;
				UVar8 = UnityEngine_Transform.get_lossyScale(pUVar3);
				fVar5 = UVar8.x;
				if (fVar5 <= 0.0001) {
					fVar5 = 0.0001;
				}
			}
			if (this.quadT != null) {
				fVar5 = 2.75 / fVar5;
				value.z = UVar7.z * fVar5 + (this.anchorHead).z;
				value.y = UVar7.y * fVar5 + (this.anchorHead).y;
				value.x = UVar7.x * fVar5 + (this.anchorHead).x;
				UnityEngine_Transform.set_localPosition(this.quadT,value);
				pUVar3 = this.quadT;
				UVar9 = UnityEngine_Quaternion.LookRotation(UVar7,UnityEngine_Vector3.upVector);
				if (pUVar3 != null) {
					UnityEngine_Transform.set_localRotation(pUVar3,UVar9);
					return;
				}
			}
		}
		LAB_0285c764:
		ThrowNullReferenceException();
	}

	public static float OffCentreDegrees()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		Wardraft_Loading_LoadingScreen_o *x_00;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x_00 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (x_00 != null) {
					pUVar2 = x_00.quadT;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
					if (bVar1) {
						return 999.0;
					}
					if ((x != null) && (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 != null)) {
						UVar9 = UnityEngine_Transform.get_forward(pUVar2);
						fVar6 = UVar9.z;
						fVar3 = UVar9.x;
						if (x_00.quadT != null) {
							UVar9 = UnityEngine_Transform.get_position(x_00.quadT);
							pUVar2 = UnityEngine_Component.get_transform(x);
							if (pUVar2 != null) {
								UVar10 = UnityEngine_Transform.get_position(pUVar2);
								fVar8 = UVar9.x - UVar10.x;
								fVar7 = UVar9.z - UVar10.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar4 = SQRT((fVar6 * fVar6 + fVar3 * fVar3 + 0.0) * (fVar7 * fVar7 + fVar8 * fVar8 + 0.0));
								if (fVar4 < 1e-15) {
									return 0.0;
								}
								fVar4 = (fVar6 * fVar7 + fVar3 * fVar8 + 0.0) / fVar4;
								if (fVar4 < -1.0) {
									fVar4 = -1.0;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar5 = (double)FUN_05699c10((double)fVar4);
								return (float)dVar5 * 57.29578;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 999.0;
	}

	public static bool get_Placed()
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_o *pWVar2;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			bVar1 = pWVar2.placed != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool get_CompositorLive()
	{
		int iVar1;
		int iVar2;

		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Loading_LoadingCompositorLayer.LastSubmitFrame;
		iVar2 = UnityEngine_Time.get_frameCount();
		return iVar1 == iVar2;
	}

	private void Place()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		UnityEngine_Camera_o **ppUVar5;
		UnityEngine_Camera_o *pUVar6;
		float fVar7;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o UVar9;

		ppUVar5 = &this.cam;
		pUVar6 = *ppUVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar2) {
			pUVar6 = UnityEngine_Camera.get_main();
			*ppUVar5 = pUVar6;
			func_0x026009b8(ppUVar5,pUVar6);
		}
		pUVar6 = *ppUVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar2) {
			return;
		}
		if ((*ppUVar5 != null) && (pUVar3 = UnityEngine_Component.get_transform(*ppUVar5), pUVar3 != null)) {
			pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
			if (this.quadT != null) {
				pUVar4 = UnityEngine_Transform.get_parent(this.quadT);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,pUVar3);
				if (bVar2) {
					if (this.quadT == null) goto LAB_0285b410;
					in_x3 = 0x0;
					UnityEngine_Transform.SetParent(this.quadT,pUVar3,false);
				}
				Wardraft_Loading_LoadingScreen.HeadLocal(this,&this.anchorHead,&this.anchorYaw,in_x3);
				auVar1._4_8_ = 0;
				auVar1._0_4_ = this.anchorYaw * 0.017453292;
				UVar9 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				forward = UnityEngine_Quaternion.op_Multiply(UVar9,UnityEngine_Vector3.forwardVector);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				fVar7 = 1.0;
				if (bVar2) {
					if (pUVar3 == null) goto LAB_0285b410;
					UVar8 = UnityEngine_Transform.get_lossyScale(pUVar3);
					fVar7 = UVar8.x;
					if (UVar8.x <= 0.0001) {
						fVar7 = 0.0001;
					}
				}
				if (this.quadT != null) {
					fVar7 = 2.75 / fVar7;
					UVar8.z = forward.z * fVar7 + (this.anchorHead).z;
					UVar8.y = forward.y * fVar7 + (this.anchorHead).y;
					UVar8.x = forward.x * fVar7 + (this.anchorHead).x;
					UnityEngine_Transform.set_localPosition(this.quadT,UVar8);
					pUVar4 = this.quadT;
					UVar9 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
					if (pUVar4 != null) {
						UnityEngine_Transform.set_localRotation(pUVar4,UVar9);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar2) {
							if (pUVar3 == null) goto LAB_0285b410;
							UnityEngine_Transform.get_lossyScale(pUVar3);
						}
						else if (cRam0000000005e09063 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09063 = '\x01';
						}
						pUVar3 = this.quadT;
						if (pUVar3 != null) {
							if (pcRam0000000005e1b368 == (code *)0x0) {
								pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b368)(pUVar3,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
			}
		}
		LAB_0285b410:
		ThrowNullReferenceException();
	}

	private void Mask()
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Camera_o *pUVar4;
		MethodInfo *method_00;
		UnityEngine_Camera_o *y;
		UnityEngine_Camera_o **ppUVar5;
		UnityEngine_Object_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Color_o UVar10;

		pUVar4 = UnityEngine_Camera.get_main();
		if (this.masked == false) {
		LAB_0285a254:
			ppUVar5 = &this.cam;
			*ppUVar5 = pUVar4;
			func_0x026009b8(ppUVar5,pUVar4);
			pUVar4 = *ppUVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar1) {
				return;
			}
			if (*ppUVar5 == null) {
		LAB_0285a384:
				ThrowNullReferenceException();
			}
			iVar2 = UnityEngine_Camera.get_cullingMask(*ppUVar5);
			this.savedMask = iVar2;
			if (this.cam == null) goto LAB_0285a384;
			iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
			this.savedClear = iVar2;
			if (this.cam == null) goto LAB_0285a384;
			UVar10 = UnityEngine_Camera.get_backgroundColor(this.cam);
			fVar7 = UVar10.b;
			fVar6 = UVar10.g;
			fVar9 = UVar10.r;
			iVar2 = this.savedMask;
			(this.savedBg).r = fVar9;
			(this.savedBg).g = fVar6;
			(this.savedBg).b = fVar7;
			(this.savedBg).a = UVar10.a;
			if ((iVar2 & 1) == 0) {
				this.savedMask = 0x17ffefff;
			}
			if (this.savedClear - 3U < 2) {
		LAB_0285a30c:
				this.savedClear = 1;
			}
			else if ((this.savedClear == 2) && (fVar8 = UVar10.a + -1.0, fVar8 * fVar8 + fVar7 * fVar7 + fVar9 * fVar9 + fVar6 * fVar6 < 9.9999994e-11)) {
				if (*ppUVar5 == null) goto LAB_0285a384;
				uVar3 = UnityEngine_Camera.get_cullingMask(*ppUVar5);
				if ((uVar3 & 1) == 0) goto LAB_0285a30c;
			}
			this.masked = true;
		}
		else {
			y = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,y);
			if (!bVar1) {
				if (this.masked != false) {
					Wardraft_Loading_LoadingScreen.Unmask(this,method_00);
				}
				goto LAB_0285a254;
			}
		}
		pUVar4 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if (this.cam == null) {
		LAB_0285ca14:
			ThrowNullReferenceException();
		}
		iVar2 = UnityEngine_Camera.get_cullingMask(this.cam);
		if (iVar2 != 0x18000000) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_cullingMask(this.cam,0x18000000);
		}
		if (this.cam == null) goto LAB_0285ca14;
		iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
		if (iVar2 != 2) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_clearFlags(this.cam,2);
		}
		if (this.cam == null) goto LAB_0285ca14;
		UVar10 = UnityEngine_Camera.get_backgroundColor(this.cam);
		fVar9 = UVar10.a + -1.0;
		if (9.9999994e-11 <= fVar9 * fVar9 + UVar10.b * UVar10.b + UVar10.r * UVar10.r + UVar10.g * UVar10.g) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_backgroundColor(this.cam,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
		}
		x = this.backdrop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.backdrop == null) goto LAB_0285cc04;
			bVar1 = UnityEngine_Renderer.get_enabled(this.backdrop);
			if (!bVar1) {
				if (this.backdrop == null) goto LAB_0285cc04;
				UnityEngine_Renderer.set_enabled(this.backdrop,true);
			}
		}
		pUVar4 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		if (this.cam != null) {
			uVar3 = UnityEngine_Camera.get_cullingMask(this.cam);
			if ((uVar3 >> 0x1b & 1) != 0) {
				return;
			}
			pUVar4 = this.cam;
			if (pUVar4 != null) {
				uVar3 = UnityEngine_Camera.get_cullingMask(pUVar4);
				if (pcRam0000000005e19c28 == (code *)0x0) {
					pcRam0000000005e19c28 = (code *)func_0x026009d0(&UNK_0117ae6b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
				}
				(*pcRam0000000005e19c28)(pUVar4,uVar3 | 0x8000000);
				return;
			}
		}
		LAB_0285cc04:
		ThrowNullReferenceException();
	}

	private void Apply()
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *pUVar4;
		UnityEngine_Object_o *x;
		float fVar5;
		UnityEngine_Color_o UVar6;

		pUVar4 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if (this.cam == null) {
		LAB_0285ca14:
			ThrowNullReferenceException();
		}
		iVar2 = UnityEngine_Camera.get_cullingMask(this.cam);
		if (iVar2 != 0x18000000) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_cullingMask(this.cam,0x18000000);
		}
		if (this.cam == null) goto LAB_0285ca14;
		iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
		if (iVar2 != 2) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_clearFlags(this.cam,2);
		}
		if (this.cam == null) goto LAB_0285ca14;
		UVar6 = UnityEngine_Camera.get_backgroundColor(this.cam);
		fVar5 = UVar6.a + -1.0;
		if (9.9999994e-11 <= fVar5 * fVar5 + UVar6.b * UVar6.b + UVar6.r * UVar6.r + UVar6.g * UVar6.g) {
			if (this.cam == null) goto LAB_0285ca14;
			UnityEngine_Camera.set_backgroundColor(this.cam,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
		}
		x = this.backdrop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.backdrop == null) goto LAB_0285cc04;
			bVar1 = UnityEngine_Renderer.get_enabled(this.backdrop);
			if (!bVar1) {
				if (this.backdrop == null) goto LAB_0285cc04;
				UnityEngine_Renderer.set_enabled(this.backdrop,true);
			}
		}
		pUVar4 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		if (this.cam != null) {
			uVar3 = UnityEngine_Camera.get_cullingMask(this.cam);
			if ((uVar3 >> 0x1b & 1) != 0) {
				return;
			}
			pUVar4 = this.cam;
			if (pUVar4 != null) {
				uVar3 = UnityEngine_Camera.get_cullingMask(pUVar4);
				if (pcRam0000000005e19c28 == (code *)0x0) {
					pcRam0000000005e19c28 = (code *)func_0x026009d0(&UNK_0117ae6b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
				}
				(*pcRam0000000005e19c28)(pUVar4,uVar3 | 0x8000000);
				return;
			}
		}
		LAB_0285cc04:
		ThrowNullReferenceException();
	}

	public static Camera get_LoadCamera()
	{
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		Wardraft_Loading_LoadingScreen_o *pWVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			if (pWVar3 == null) {
		LAB_0285cd7c:
				ThrowNullReferenceException();
			}
			if (pWVar3.active == false) {
				pUVar2 = 0x0;
			}
			else {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
				if (pWVar3 == null) goto LAB_0285cd7c;
				pUVar2 = pWVar3.cam;
			}
		}
		return pUVar2;
	}

	public static Renderer get_Backdrop()
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		Wardraft_Loading_LoadingScreen_o *pWVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			pUVar2 = pWVar3.backdrop;
		}
		return pUVar2;
	}

	private void BuildBackdrop()
	{
		UnityEngine_MeshRenderer_o **ppUVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Vector3_array *value;
		System_Int32_array *value_00;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_MeshRenderer_o *pUVar5;
		UnityEngine_Material_o *__this_03;
		UnityEngine_Shader_o *shader;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		float fVar10;
		UnityEngine_Bounds_o UStack_68;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(__this_00,"LoadingBackdrop");
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,0x1b);
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				pUVar4 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(pUVar4);
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,"LoadingBackdropTri");
					value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
					if (value != null) {
						uVar2 = (uint)value.Length;
						if (uVar2 != 0) {
							uVar8 = NEON_fmov(0xbf800000,4);
							value[0].x = (float)(int)uVar8;
							value[0].y = (float)(int)((ulong)uVar8 >> 0x20);
							value[0].z = 0.0;
							if (uVar2 != 1) {
								value[1].z = 0.0;
								value[1].x = 3.0;
								value[1].y = -1.0;
								if (2 < uVar2) {
									value[2].x = -1.0;
									value[2].y = 3.0;
									value[2].z = 0.0;
									UnityEngine_Mesh.set_vertices(pUVar4,value);
									value_00 = func_0x02600adc(int___TypeInfo,3);
									if (value_00 != null) {
										uVar2 = (uint)value_00.Length;
										if ((uVar2 < 2) || (value_00[1] = 1, uVar2 == 2)) goto LAB_0285aa68;
										value_00[2] = 2;
										UnityEngine_Mesh.set_triangles(pUVar4,value_00);
										pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
										uVar8._0_4_ = (pUVar6.zeroVector).x;
										uVar8._4_4_ = (pUVar6.zeroVector).y;
										fVar10 = (pUVar6.zeroVector).z;
										if (cRam0000000005e09063 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e09063 = '\x01';
											pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
										}
										uVar7 = (pUVar6.oneVector).x;
										uVar9 = (pUVar6.oneVector).y;
										UStack_68.m_Extents.x = (float)uVar7 * 2e+06 * 0.5;
										UStack_68.m_Extents.y = (float)uVar9 * 2e+06 * 0.5;
										UStack_68.m_Extents.z = (pUVar6.oneVector).z * 2e+06 * 0.5;
										UStack_68.m_Center._0_8_ = uVar8;
										UStack_68.m_Center.z = fVar10;
										UnityEngine_Mesh.set_bounds(pUVar4,&UStack_68);
										__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
										if (__this_02 != null) {
											UnityEngine_MeshFilter.set_sharedMesh(__this_02,pUVar4);
											pUVar5 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
											ppUVar1 = &this.backdrop;
											this.backdrop = pUVar5;
											func_0x026009b8(ppUVar1,pUVar5);
											pUVar4 =  UnityEngine_Resources.Load<object>("Loading/M_LoadingBackdrop",  Method_UnityEngine_Resources_Load<Material>__);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
											if (bVar3) {
												__this_03 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
												UnityEngine_Material.ctor(__this_03,pUVar4);
											}
											else {
												shader = UnityEngine_Shader.Find("WARDRAFT/LoadingBackdrop");
												__this_03 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
												UnityEngine_Material.ctor(__this_03,shader);
											}
											if (__this_03 != null) {
												UnityEngine_Material.set_renderQueue(__this_03,5000);
												if (*ppUVar1 != null) {
													UnityEngine_Renderer.set_sharedMaterial(*ppUVar1,__this_03);
													if (*ppUVar1 != null) {
														UnityEngine_Renderer.set_sortingOrder(*ppUVar1,0x7ffe);
														if (*ppUVar1 != null) {
															UnityEngine_Renderer.set_shadowCastingMode(*ppUVar1,0);
															if (*ppUVar1 != null)
															{
																UnityEngine_Renderer.set_receiveShadows(*ppUVar1,false);
																if (*ppUVar1 != null) {
																	UnityEngine_Renderer.set_lightProbeUsage(*ppUVar1,0);
																	if (*ppUVar1 != null) {
																		UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar1,0);
																		if (*ppUVar1 != null) {
																			UnityEngine_Renderer.set_allowOcclusionWhenDynamic(*ppUVar1,false);
																			if (*ppUVar1 != null) {
																				UnityEngine_Renderer.set_enabled(*ppUVar1,false);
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
									goto LAB_0285aa64;
								}
							}
						}
		LAB_0285aa68:
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_0285aa64:
		ThrowNullReferenceException();
	}

	private void EnsureLoadCam()
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar3;

		x = this.backdrop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.backdrop == null) goto LAB_0285cc04;
			bVar1 = UnityEngine_Renderer.get_enabled(this.backdrop);
			if (!bVar1) {
				if (this.backdrop == null) goto LAB_0285cc04;
				UnityEngine_Renderer.set_enabled(this.backdrop,true);
			}
		}
		pUVar3 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		if (this.cam != null) {
			uVar2 = UnityEngine_Camera.get_cullingMask(this.cam);
			if ((uVar2 >> 0x1b & 1) != 0) {
				return;
			}
			pUVar3 = this.cam;
			if (pUVar3 != null) {
				uVar2 = UnityEngine_Camera.get_cullingMask(pUVar3);
				if (pcRam0000000005e19c28 == (code *)0x0) {
					pcRam0000000005e19c28 = (code *)func_0x026009d0(&UNK_0117ae6b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
				}
				(*pcRam0000000005e19c28)(pUVar3,uVar2 | 0x8000000);
				return;
			}
		}
		LAB_0285cc04:
		ThrowNullReferenceException();
	}

	private void DropLoadCam()
	{
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.backdrop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.backdrop;
			if (pUVar2 != null) {
				if (pcRam0000000005e1a1e8 == (code *)0x0) {
					pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1e8)(pUVar2,0);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void Unmask()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar3;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if (this.masked != false) {
			this.masked = false;
			pUVar3 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar1) {
				pUVar3 = this.cam;
				iVar2 = this.savedMask;
				method_00 = extraout_x1_00;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				iVar2 = Wardraft_Loading_LoadingScreen.FirstPersonMask(iVar2,method_00);
				if (pUVar3 != null) {
					UnityEngine_Camera.set_cullingMask(pUVar3,iVar2);
					if (this.cam != null) {
						UnityEngine_Camera.set_clearFlags(this.cam,this.savedClear);
						pUVar3 = this.cam;
						if (pUVar3 != null) {
							fStack_28 = (this.savedBg).b;
							fStack_24 = (this.savedBg).a;
							fStack_30 = (this.savedBg).r;
							fStack_2c = (this.savedBg).g;
							if (pcRam0000000005e19cd8 == (code *)0x0) {
								pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
							}
							(*pcRam0000000005e19cd8)(pUVar3,&fStack_30);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnEnable()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Loading_LoadingScreen_BeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.add_onBeforeRender(__this_00);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Loading_LoadingScreen_OnRecentered__);
		a = Wardraft_Player_XrRecenter.Recentered;
		while ((pSVar2 = System_Delegate.Combine(a,__this_01), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(Wardraft_Player_XrRecenter_TypeInfo.static_fields,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	private void OnDisable()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Loading_LoadingScreen_BeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Loading_LoadingScreen_OnRecentered__);
		source = Wardraft_Player_XrRecenter.Recentered;
		while ((pSVar2 = System_Delegate.Remove(source,__this_01), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(Wardraft_Player_XrRecenter_TypeInfo.static_fields,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	private void BeforeRender()
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Camera_o *pUVar4;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar5;
		UnityEngine_Camera_o **ppUVar6;
		UnityEngine_Object_o *x;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Color_o UVar11;

		if (this.masked == false) {
			if ((this.active == false) || (this.warmPhase == 0)) {
				return;
			}
			pUVar4 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar5 = this.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,pUVar5);
				if (bVar1) {
					this.warmPhase = 0;
					goto Wardraft_Loading_LoadingScreen__Mask;
				}
			}
		}
		else {
		Wardraft_Loading_LoadingScreen__Mask:
			pUVar4 = UnityEngine_Camera.get_main();
			if (this.masked == false) {
		LAB_0285a254:
				ppUVar6 = &this.cam;
				*ppUVar6 = pUVar4;
				func_0x026009b8(ppUVar6,pUVar4);
				pUVar4 = *ppUVar6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (bVar1) {
					return;
				}
				if (*ppUVar6 == null) {
		LAB_0285a384:
					ThrowNullReferenceException();
				}
				iVar2 = UnityEngine_Camera.get_cullingMask(*ppUVar6);
				this.savedMask = iVar2;
				if (this.cam == null) goto LAB_0285a384;
				iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
				this.savedClear = iVar2;
				if (this.cam == null) goto LAB_0285a384;
				UVar11 = UnityEngine_Camera.get_backgroundColor(this.cam);
				fVar8 = UVar11.b;
				fVar7 = UVar11.g;
				fVar10 = UVar11.r;
				iVar2 = this.savedMask;
				(this.savedBg).r = fVar10;
				(this.savedBg).g = fVar7;
				(this.savedBg).b = fVar8;
				(this.savedBg).a = UVar11.a;
				if ((iVar2 & 1) == 0) {
					this.savedMask = 0x17ffefff;
				}
				if (this.savedClear - 3U < 2) {
		LAB_0285a30c:
					this.savedClear = 1;
				}
				else if ((this.savedClear == 2) && (fVar9 = UVar11.a + -1.0, fVar9 * fVar9 + fVar8 * fVar8 + fVar10 * fVar10 + fVar7 * fVar7 < 9.9999994e-11)) {
					if (*ppUVar6 == null) goto LAB_0285a384;
					uVar3 = UnityEngine_Camera.get_cullingMask(*ppUVar6);
					if ((uVar3 & 1) == 0) goto LAB_0285a30c;
				}
				this.masked = true;
			}
			else {
				pUVar5 = this.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,pUVar5);
				if (!bVar1) {
					if (this.masked != false) {
						Wardraft_Loading_LoadingScreen.Unmask(this,method_00);
					}
					goto LAB_0285a254;
				}
			}
			pUVar4 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar1) {
				return;
			}
			if (this.cam == null) {
		LAB_0285ca14:
				ThrowNullReferenceException();
			}
			iVar2 = UnityEngine_Camera.get_cullingMask(this.cam);
			if (iVar2 != 0x18000000) {
				if (this.cam == null) goto LAB_0285ca14;
				UnityEngine_Camera.set_cullingMask(this.cam,0x18000000);
			}
			if (this.cam == null) goto LAB_0285ca14;
			iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
			if (iVar2 != 2) {
				if (this.cam == null) goto LAB_0285ca14;
				UnityEngine_Camera.set_clearFlags(this.cam,2);
			}
			if (this.cam == null) goto LAB_0285ca14;
			UVar11 = UnityEngine_Camera.get_backgroundColor(this.cam);
			fVar10 = UVar11.a + -1.0;
			if (9.9999994e-11 <= fVar10 * fVar10 + UVar11.b * UVar11.b + UVar11.r * UVar11.r + UVar11.g * UVar11.g) {
				if (this.cam == null) goto LAB_0285ca14;
				UnityEngine_Camera.set_backgroundColor(this.cam,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
			}
		}
		x = this.backdrop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.backdrop == null) goto LAB_0285cc04;
			bVar1 = UnityEngine_Renderer.get_enabled(this.backdrop);
			if (!bVar1) {
				if (this.backdrop == null) goto LAB_0285cc04;
				UnityEngine_Renderer.set_enabled(this.backdrop,true);
			}
		}
		pUVar4 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		if (this.cam != null) {
			uVar3 = UnityEngine_Camera.get_cullingMask(this.cam);
			if ((uVar3 >> 0x1b & 1) != 0) {
				return;
			}
			pUVar4 = this.cam;
			if (pUVar4 != null) {
				uVar3 = UnityEngine_Camera.get_cullingMask(pUVar4);
				if (pcRam0000000005e19c28 == (code *)0x0) {
					pcRam0000000005e19c28 = (code *)func_0x026009d0(&UNK_0117ae6b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
				}
				(*pcRam0000000005e19c28)(pUVar4,uVar3 | 0x8000000);
				return;
			}
		}
		LAB_0285cc04:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_Vector2_o sizeMeters;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		Wardraft_Loading_LoadingScreen_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *y;
		Wardraft_Loading_LoadingScreen_c *pWVar7;
		MethodInfo *method_00;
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
		MethodInfo *method_01;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *in_x3;
		System_Func_bool__o *pSVar9;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar10;
		Wardraft_Combat_LocalPlayerLife_o *x;
		Wardraft_Loading_LoadingCompositorLayer_o *__this_01;
		UnityEngine_Texture_o *canvas;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Quaternion_o localRot;

		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this.active == false) {
			Wardraft_Loading_LoadingScreen.LearnStandingEye(__this_00,method_00);
			pMVar8 = extraout_x1_05;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_06;
			}
			pSVar9 = Wardraft_Loading_LoadingScreen.GuardSuppressed;
			if (pSVar9 == null) {
				uVar5 = 0;
			}
			else {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar9 = Wardraft_Loading_LoadingScreen.GuardSuppressed;
				}
				uVar5 = (*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
				pMVar8 = extraout_x1_07;
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_18;
			}
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if (Wardraft_Loading_LoadingScreen.GuardOff != false) {
				return;
			}
			if (((uVar5 ^ 1) & 1) == 0) {
				return;
			}
			if (Wardraft_Maps_MapState.Pending == false) {
				return;
			}
			if (fVar11 - this.lastPendingCheck <= 0.1) {
				return;
			}
			this.lastPendingCheck = fVar11;
			if ((pWVar7._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_19;
			}
			Wardraft_Loading_LoadingScreen.Begin("RECONNECTING",pMVar8);
			this.guardBegun = true;
			return;
		}
		pMVar8 = method_00;
		if (this.masked != false) {
			Wardraft_Loading_LoadingScreen.Mask(this,method_00);
			pMVar8 = extraout_x1;
		}
		if (this.placed != false) {
			if (this.quadT == null) goto LAB_0285d900;
			pUVar6 = UnityEngine_Transform.get_parent(this.quadT);
			y = UnityEngine_Component.get_transform(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar6,y);
			pMVar8 = extraout_x1_00;
			if (!bVar2) {
				if (this.quadT == null) goto LAB_0285d900;
				pUVar6 = UnityEngine_Transform.get_parent(this.quadT);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
				pMVar8 = extraout_x1_01;
				if (!bVar2) goto LAB_0285d340;
			}
			this.placed = false;
		}
		LAB_0285d340:
		Wardraft_Loading_LoadingScreen.Follow(this,pMVar8);
		fVar13 = fVar11 - this.begunAt;
		iVar4 = UnityEngine_Time.get_frameCount();
		pMVar8 = extraout_x1_02;
		if (this.startFrame + 1 < iVar4) {
			fVar14 = this.worstMs;
			fVar12 = UnityEngine_Time.get_unscaledDeltaTime();
			if (fVar14 <= fVar12 * 1000.0) {
				fVar14 = fVar12 * 1000.0;
			}
			this.worstMs = fVar14;
			pMVar8 = extraout_x1_03;
		}
		Wardraft_Loading_LoadingScreen.UpdateProgress(this,fVar11,fVar13,pMVar8);
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_0285d900;
			bVar2 = this.respawnsAtBegin < x._Respawns_k__BackingField;
		}
		else {
			bVar2 = false;
		}
		pMVar8 = extraout_x1_04;
		if (Wardraft_Maps_MapState.Pending == false) {
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Loading_LoadingScreen.get_Held(pWVar7);
			pMVar8 = extraout_x1_08;
			if (bVar3) goto LAB_0285d4c4;
			fVar14 = this.mapReadySince;
			if (this.mapReadySince < 0.0) {
				this.mapReadySince = fVar11;
				fVar14 = fVar11;
			}
			bVar3 = false;
			if ((this.guardBegun != false) && (bVar3 = false, 0.0 <= fVar14)) {
				bVar3 = 1.0 < fVar11 - fVar14;
			}
		}
		else {
		LAB_0285d4c4:
			this.mapReadySince = -1.0;
			bVar3 = false;
		}
		bVar1 = false;
		if ((bool)(bVar3 | bVar2) || this.completeAsked != false) {
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Loading_LoadingScreen.get_Held(pWVar7);
			pMVar8 = extraout_x1_09;
			if (bVar2) {
				bVar1 = false;
				goto LAB_0285d520;
			}
			bVar2 = Wardraft_Maps_MapState.Pending;
			bVar1 = bVar2 == false;
			if (bVar2 != false) goto LAB_0285d520;
		LAB_0285d560:
			if (bVar1) goto LAB_0285d564;
			fVar14 = this.readyAt;
		}
		else {
		LAB_0285d520:
			if (fVar13 <= 60.0) goto LAB_0285d560;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning("[Loading] failsafe: lifting after 60 s");
			pMVar8 = extraout_x1_10;
		LAB_0285d564:
			fVar14 = this.readyAt;
			if (this.readyAt < 0.0) {
				this.readyAt = fVar11;
				fVar14 = fVar11;
			}
		}
		if (((0.0 <= fVar14) && (this.warmPhase == 0)) && (iVar4 = UnityEngine_Time.get_frameCount(), pMVar8 = method_01, this.startFrame + 2 < iVar4)) {
			Wardraft_Loading_LoadingScreen.BeginWarm(this,fVar11,method_01);
			pMVar8 = extraout_x1_11;
		}
		if (this.warmPhase == 1) {
			Wardraft_Loading_LoadingScreen.TickWarm(this,fVar11,pMVar8);
			pMVar8 = extraout_x1_12;
		}
		if (((0.0 <= this.readyAt) && (this.warmPhase == 2)) && ((1.2 <= fVar13 && ((0.999 <= this.shown && (this.explodeAt < 0.0)))))) {
			this.explodeAt = fVar11;
			this.exploding = true;
			Wardraft_Loading_LoadingScreen.SeedChunks(this,pMVar8);
			pMVar8 = extraout_x1_13;
		}
		fVar14 = this.fadeOutAt;
		if (((0.0 <= this.explodeAt) && (0.55 < fVar11 - this.explodeAt)) && (fVar14 < 0.0)) {
			this.fadeOutAt = fVar11;
			fVar14 = fVar11;
		}
		if (0.0 <= fVar14) {
			fVar14 = (fVar11 - fVar14) * 4.0;
			if (fVar14 < 0.0) {
				this.fade = 1.0;
			}
			else {
				if (fVar14 <= 1.0) {
					this.fade = 1.0 - fVar14;
					if (fVar14 < 1.0) goto LAB_0285d6e8;
				}
				else {
					this.fade = 0.0;
				}
				Wardraft_Loading_LoadingScreen.Finish(this,fVar11,pMVar8);
				pMVar8 = extraout_x1_14;
			}
		}
		LAB_0285d6e8:
		Wardraft_Loading_LoadingScreen.Sounds(this,fVar13,pMVar8);
		if (this.active == false) {
			return;
		}
		iVar4 = UnityEngine_Time.get_frameCount();
		if (iVar4 == this.lastDraw) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (0.0 <= Wardraft_Loading_LoadingScreen.TestTime) goto LAB_0285d744;
			bVar2 = false;
		}
		else {
		LAB_0285d744:
			iVar4 = UnityEngine_Time.get_frameCount();
			this.lastDraw = iVar4;
			pMVar8 = extraout_x1_15;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_16;
			}
			fVar14 = Wardraft_Loading_LoadingScreen.TestTime;
			if ((0.0 <= fVar14) && (fVar13 = fVar14, (Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0)) {
				func_0x02600b6c();
				fVar13 = Wardraft_Loading_LoadingScreen.TestTime;
				pMVar8 = extraout_x1_17;
			}
			Wardraft_Loading_LoadingScreen.Draw(this,fVar13,fVar11,pMVar8);
			bVar2 = true;
		}
		if (this.active != false) {
			if ((this.placed != false) && (__this_01 = this.layer, __this_01 != null)) {
				if (this.quadT == null) {
		LAB_0285d900:
					ThrowNullReferenceException();
				}
				canvas = this.tex;
				localPos = UnityEngine_Transform.get_localPosition(this.quadT);
				if (this.quadT == null) goto LAB_0285d900;
				localRot = UnityEngine_Transform.get_localRotation(this.quadT);
				if (this.quadT == null) goto LAB_0285d900;
				UVar15 = UnityEngine_Transform.get_localScale(this.quadT);
				if (this.quadT == null) goto LAB_0285d900;
				UVar16 = UnityEngine_Transform.get_localScale(this.quadT);
				sizeMeters.y = UVar16.y;
				sizeMeters.x = UVar15.x;
				bVar2 = Wardraft_Loading_LoadingCompositorLayer.Tick(__this_01,canvas,bVar2,localPos,localRot,sizeMeters,in_x3);
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
				}
				pWVar10 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
				if (bVar2) {
					pWVar10.LayerFrames = pWVar10.LayerFrames + 1;
				}
				else {
					pWVar10.EyeQuadFrames = pWVar10.EyeQuadFrames + 1;
				}
				if (this.quad == null) goto LAB_0285d900;
				UnityEngine_Renderer.set_enabled(this.quad,(bool)(~bVar2 & 1));
				if (this.active == false) {
					return;
				}
			}
			iVar4 = UnityEngine_Time.get_frameCount();
			if (this.startFrame + 1 < iVar4) {
				fVar11 = this.longestMs;
				fVar13 = UnityEngine_Time.get_unscaledDeltaTime();
				if (fVar11 <= fVar13 * 1000.0) {
					fVar11 = fVar13 * 1000.0;
				}
				this.longestMs = fVar11;
			}
		}
		return;
	}

	private void BeginWarm(float now)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_float__o *pSVar3;
		UnityEngine_Camera_o **ppUVar4;
		UnityEngine_Camera_o *pUVar5;

		ppUVar4 = &this.cam;
		pUVar5 = *ppUVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar1) {
			pUVar5 = UnityEngine_Camera.get_main();
			*ppUVar4 = pUVar5;
			func_0x026009b8(ppUVar4,pUVar5);
		}
		pUVar5 = *ppUVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if ((!bVar1) && (this.placed != false)) {
			Wardraft_Loading_LoadingScreen.Unmask(this,method_00);
			pUVar5 = this.cam;
			iVar2 = this.savedMask;
			method_01 = extraout_x1_00;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_01;
			}
			iVar2 = Wardraft_Loading_LoadingScreen.FirstPersonMask(iVar2,method_01);
			if (pUVar5 != null) {
				UnityEngine_Camera.set_cullingMask(pUVar5,iVar2);
				Wardraft_Loading_LoadingScreen.EnsureLoadCam(this,method_02);
				this.warmSince = now;
				this.warmStable = 0;
				this.warmFrames = 0;
				this.warmPhase = 1;
				this.warmHeld = 0;
				this.warmSlow = 0;
				this.warmMoved = 0;
				this.warmPending = 0;
				this.warmSteady = 0;
				pSVar3 = this.warmMs;
				if (pSVar3 != null) {
					pSVar3._size = 0;
					pSVar3._version = pSVar3._version + 1;
					this.steadyN = 0;
					return;
				}
			}
			ThrowNullReferenceException();
		}
		if (3.0 < now - this.readyAt) {
			this.warmPhase = 2;
		}
		return;
	}

	public static int get_WarmPhaseNow()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Loading_LoadingScreen_o *pWVar3;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			iVar2 = pWVar3.warmPhase;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	private void TickWarm(float now)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		byte bVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Loading_LoadingScreen_c *method_00;
		System_Collections_Generic_List_float__o *__this_01;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		long lVar9;
		System_String_o *pSVar10;
		Il2CppObject *arg2;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		int iVar12;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar13;
		System_String_o **ppSVar14;
		int iVar15;
		System_Single_array *pSVar16;
		UnityEngine_Camera_o *pUVar17;
		System_String_o *arg0;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined1 auVar25 [16];
		UnityEngine_Vector3_o UVar26;
		int iStack_90;
		int iStack_8c;
		int iStack_88;
		int aiStack_84 [2];
		float fStack_7c;
		float fStack_78;
		float afStack_74 [5];

		pUVar17 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar7) {
			Wardraft_Loading_LoadingScreen.EnsureLoadCam(this,method_01);
		}
		fVar18 = UnityEngine_Time.get_unscaledDeltaTime();
		pUVar17 = this.cam;
		this.warmFrames = this.warmFrames + 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar7) {
			if ((this.cam == null) || (__this_00 = UnityEngine_Component.get_transform(this.cam), __this_00 == null)) goto LAB_0285e290;
			UVar26 = UnityEngine_Transform.get_position(__this_00);
			fVar21 = UVar26.z;
			fVar20 = UVar26.y;
			fVar19 = UVar26.x;
			if ((this.warmFrames < 2) || (fVar22 = fVar19 - (this.warmLastPos).x, fVar23 = fVar20 - (this.warmLastPos).y, fVar24 = fVar21 - (this.warmLastPos).z, fVar22 * fVar22 + fVar23 * fVar23 + fVar24 * fVar24 <= 0.0625)) {
				(this.warmLastPos).x = fVar19;
				(this.warmLastPos).y = fVar20;
				(this.warmLastPos).z = fVar21;
				goto LAB_0285e00c;
			}
			iVar12 = this.warmMoved;
			bVar5 = 0;
			(this.warmLastPos).x = fVar19;
			(this.warmLastPos).y = fVar20;
			(this.warmLastPos).z = fVar21;
			this.warmMoved = iVar12 + 1;
		}
		else {
		LAB_0285e00c:
			bVar5 = 1;
		}
		if (Wardraft_Maps_MapState.Pending != false) {
			bVar5 = 0;
			this.warmPending = this.warmPending + 1;
		}
		method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar18 = fVar18 * 1000.0;
		bVar7 = Wardraft_Loading_LoadingScreen.get_Held(method_00);
		if (bVar7) {
			bVar5 = 0;
			this.warmHeld = this.warmHeld + 1;
		}
		if (13.9 <= fVar18) {
			this.warmSlow = this.warmSlow + 1;
		}
		pMVar6 = Method_System_Collections_Generic_List<float>_Add__;
		__this_01 = this.warmMs;
		if (__this_01 != null) {
			uVar2 = __this_01._size;
			if ((int)uVar2 < 4000) {
				pSVar16 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pSVar16 == null) goto LAB_0285e290;
				if (uVar2 < (uint)pSVar16.Length) {
					__this_01._size = uVar2 + 1;
					pSVar16[(int)uVar2] = fVar18;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(__this_01,fVar18, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
				}
			}
			iVar12 = this.warmFrames;
			if (2 < iVar12) {
				if ((bool)(13.9 <= fVar18 | bVar5 ^ 1)) {
					iVar15 = 0;
				}
				else {
					iVar15 = this.warmStable + 1;
				}
				this.warmStable = iVar15;
			}
			iVar15 = this.steadyN;
			pSVar16 = this.steadyRing;
			uVar2 = iVar15 + 1;
			this.steadyN = uVar2;
			if (pSVar16 != null) {
				uVar1 = (uint)pSVar16.Length;
				iVar4 = 0;
				if (uVar1 != 0) {
					iVar4 = iVar15 / (int)uVar1;
				}
				uVar3 = iVar15 - iVar4 * uVar1;
				if (uVar1 <= uVar3) {
		LAB_0285e294:
					ThrowIndexOutOfRangeException();
				}
				pSVar16[(int)uVar3] = fVar18;
				if ((int)uVar2 < 0x1e) {
					fVar19 = 22.2;
				}
				else {
					if ((int)uVar1 <= (int)uVar2) {
						uVar2 = uVar1;
					}
					System_Array.Copy(pSVar16,this.steadySort,uVar2);
					System_Array.Sort<float>(this.steadySort,0,uVar2, Method_System_Array_Sort<float>__);
					pSVar16 = this.steadySort;
					if (pSVar16 == null) goto LAB_0285e290;
					if ((int)uVar2 < 0) {
						uVar2 = uVar2 + 1;
					}
					if ((uint)pSVar16.Length <= (uint)((int)uVar2 >> 1)) goto LAB_0285e294;
					iVar12 = this.warmFrames;
					fVar19 = pSVar16[(int)uVar2 >> 1] * 1.6;
					if (fVar19 <= 22.2) {
						fVar19 = 22.2;
					}
				}
				if (2 < iVar12) {
					if ((bool)(bVar5 ^ 1 | fVar19 <= fVar18)) {
						iVar12 = 0;
					}
					else {
						iVar12 = this.warmSteady + 1;
					}
					this.warmSteady = iVar12;
				}
				if ((0x1d < this.warmStable) || ((fVar18 = now - this.warmSince, 3.0 < fVar18 && (0x2c < this.warmSteady)))) {
					bVar7 = true;
				}
				else {
					if (fVar18 <= 8.0) {
						return;
					}
					bVar7 = false;
				}
				this.warmPhase = 2;
				fVar18 = this.warmSince;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
				pWVar13.LastWarmSeconds = now - fVar18;
				iVar12 = this.warmFrames;
				pWVar13.LastWarmStable = bVar7;
				pWVar13.LastWarmFrames = iVar12;
				if (this.warmMs != null) {
					System_Collections_Generic_List<float>.Sort(this.warmMs, Method_System_Collections_Generic_List<float>_Sort__);
					auVar25 = func_0x02600adc(object___TypeInfo,8);
					args = auVar25._0_8_;
					afStack_74[0] = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,0.5,auVar25._8_8_);
					pIVar8 = func_0x02600b74(float_TypeInfo,afStack_74);
					if (args != null) {
						if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
		LAB_0285fb78:
							uVar11 = func_0x02600cac();
							FUN_02600b5c(uVar11,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pIVar8;
							func_0x026009b8(args.m_Items,pIVar8);
							fStack_78 = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,0.9,method_02);
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_78);
							if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
							if (1 < (uint)args.Length) {
								args[1] = pIVar8;
								func_0x026009b8(args.m_Items + 1,pIVar8);
								fStack_7c = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,1.0,method_03);
								pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_7c);
								if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
								if (2 < (uint)args.Length) {
									args[2] = pIVar8;
									func_0x026009b8(args.m_Items + 2,pIVar8);
									aiStack_84[1] = 0x415e6666;
									pIVar8 = func_0x02600b74(float_TypeInfo,aiStack_84 + 1);
									if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
									if (3 < (uint)args.Length) {
										args[3] = pIVar8;
										func_0x026009b8(args.m_Items + 3,pIVar8);
										aiStack_84[0] = this.warmSlow;
										pIVar8 = func_0x02600b74(int_TypeInfo,aiStack_84);
										if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
										if (4 < (uint)args.Length) {
											args[4] = pIVar8;
											func_0x026009b8(args.m_Items + 4,pIVar8);
											iStack_88 = this.warmMoved;
											pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_88);
											if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
											if (5 < (uint)args.Length) {
												args[5] = pIVar8;
												func_0x026009b8(args.m_Items + 5,pIVar8);
												iStack_8c = this.warmPending;
												pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_8c);
												if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
												if (6 < (uint)args.Length) {
													args[6] = pIVar8;
													func_0x026009b8(args.m_Items + 6,pIVar8);
													iStack_90 = this.warmHeld;
													pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_90);
													if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_0285fb78;
													if (7 < (uint)args.Length) {
														args[7] = pIVar8;
														func_0x026009b8(args.m_Items + 7,pIVar8);
														pSVar10 = System_String.Format("frame ms p50 {0:F1} / p90 {1:F1} / max {2:F1}, over {3} ms: {4}, rig moved: {5}, map pending: {6}, held: {7}",args);
														ppSVar14 = &Wardraft_Loading_LoadingScreen. LastWarmWhy;
														*ppSVar14 = pSVar10;
														func_0x026009b8(ppSVar14,pSVar10);
														pSVar10 = System_String.Concat("[Loading] warm detail: ", Wardraft_Loading_LoadingScreen_TypeInfo. static_fields.LastWarmWhy);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														UnityEngine_Debug.Log(pSVar10);
														pSVar10 = "[Loading] warm phase: {0} after {1:F2} s ({2} frames rendered behind the cover)";
														ppSVar14 = &"stable";
														if (!bVar7) {
															ppSVar14 = &"TIMED OUT";
														}
														arg0 = *ppSVar14;
														if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														afStack_74[0] = Wardraft_Loading_LoadingScreen. LastWarmSeconds;
														pIVar8 = func_0x02600b74(float_TypeInfo,afStack_74);
														fStack_78 = (float)this.warmFrames;
														arg2 = func_0x02600b74(int_TypeInfo,&fStack_78);
														pSVar10 = System_String.Format(pSVar10,arg0,pIVar8,arg2);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														UnityEngine_Debug.Log(pSVar10);
														return;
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
				}
				ThrowNullReferenceException();
			}
		}
		LAB_0285e290:
		ThrowNullReferenceException();
	}

	private void EndWarm(float now, bool stable)
	{
		int iVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		System_String_o *pSVar4;
		Il2CppObject *arg2;
		undefined8 uVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar6;
		System_String_o **ppSVar7;
		System_String_o *arg0;
		float fVar8;
		undefined1 auVar9 [16];
		int iStack_90;
		int iStack_8c;
		int iStack_88;
		int aiStack_84 [2];
		float fStack_7c;
		float fStack_78;
		float fStack_74;

		this.warmPhase = 2;
		fVar8 = this.warmSince;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		pWVar6.LastWarmSeconds = now - fVar8;
		iVar1 = this.warmFrames;
		pWVar6.LastWarmStable = stable;
		pWVar6.LastWarmFrames = iVar1;
		if (this.warmMs != null) {
			System_Collections_Generic_List<float>.Sort(this.warmMs, Method_System_Collections_Generic_List<float>_Sort__);
			auVar9 = func_0x02600adc(object___TypeInfo,8);
			args = auVar9._0_8_;
			fStack_74 = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,0.5,auVar9._8_8_);
			pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_74);
			if (args != null) {
				if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_0285fb78:
					uVar5 = func_0x02600cac();
					FUN_02600b5c(uVar5,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar2;
					func_0x026009b8(args.m_Items,pIVar2);
					fStack_78 = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,0.9,method_00);
					pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_78);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
					if (1 < (uint)args.Length) {
						args[1] = pIVar2;
						func_0x026009b8(args.m_Items + 1,pIVar2);
						fStack_7c = Wardraft_Loading_LoadingScreen.<EndWarm>g__P_175_0(this,1.0,method_01);
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_7c);
						if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
						if (2 < (uint)args.Length) {
							args[2] = pIVar2;
							func_0x026009b8(args.m_Items + 2,pIVar2);
							aiStack_84[1] = 0x415e6666;
							pIVar2 = func_0x02600b74(float_TypeInfo,aiStack_84 + 1);
							if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
							if (3 < (uint)args.Length) {
								args[3] = pIVar2;
								func_0x026009b8(args.m_Items + 3,pIVar2);
								aiStack_84[0] = this.warmSlow;
								pIVar2 = func_0x02600b74(int_TypeInfo,aiStack_84);
								if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
								if (4 < (uint)args.Length) {
									args[4] = pIVar2;
									func_0x026009b8(args.m_Items + 4,pIVar2);
									iStack_88 = this.warmMoved;
									pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_88);
									if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
									if (5 < (uint)args.Length) {
										args[5] = pIVar2;
										func_0x026009b8(args.m_Items + 5,pIVar2);
										iStack_8c = this.warmPending;
										pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_8c);
										if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
										if (6 < (uint)args.Length) {
											args[6] = pIVar2;
											func_0x026009b8(args.m_Items + 6,pIVar2);
											iStack_90 = this.warmHeld;
											pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_90);
											if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_0285fb78;
											if (7 < (uint)args.Length) {
												args[7] = pIVar2;
												func_0x026009b8(args.m_Items + 7,pIVar2);
												pSVar4 = System_String.Format("frame ms p50 {0:F1} / p90 {1:F1} / max {2:F1}, over {3} ms: {4}, rig moved: {5}, map pending: {6}, held: {7}",args);
												ppSVar7 = &Wardraft_Loading_LoadingScreen.LastWarmWhy;
												*ppSVar7 = pSVar4;
												func_0x026009b8(ppSVar7,pSVar4);
												pSVar4 = System_String.Concat("[Loading] warm detail: ", Wardraft_Loading_LoadingScreen. LastWarmWhy);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar4);
												pSVar4 = "[Loading] warm phase: {0} after {1:F2} s ({2} frames rendered behind the cover)";
												ppSVar7 = &"stable";
												if (!stable) {
													ppSVar7 = &"TIMED OUT";
												}
												arg0 = *ppSVar7;
												if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fStack_74 = Wardraft_Loading_LoadingScreen. LastWarmSeconds;
												pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_74);
												fStack_78 = (float)this.warmFrames;
												arg2 = func_0x02600b74(int_TypeInfo,&fStack_78);
												pSVar4 = System_String.Format(pSVar4,arg0,pIVar2,arg2);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar4);
												return;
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
		}
		ThrowNullReferenceException();
	}

	private void ClearWarm()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar3;

		if (this.warmPhase != 0) {
			pUVar3 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if ((bVar1) && (this.masked == false)) {
				pUVar3 = this.cam;
				iVar2 = this.savedMask;
				method_00 = extraout_x1_00;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				iVar2 = Wardraft_Loading_LoadingScreen.FirstPersonMask(iVar2,method_00);
				if (pUVar3 != null) {
					UnityEngine_Camera.set_cullingMask(pUVar3,iVar2);
					if (this.cam != null) {
						UnityEngine_Camera.set_clearFlags(this.cam,this.savedClear);
						if (this.cam != null) {
							UnityEngine_Camera.set_backgroundColor(this.cam,this.savedBg);
							goto LAB_0285a1bc;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_0285a1bc:
		this.warmPhase = 0;
		return;
	}

	private void Finish(float now)
	{
		System_String_o **ppSVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		System_ValueTuple_object__float__float__o item;
		MethodInfo *pMVar5;
		bool bVar6;
		Wardraft_Combat_ScreenFx_o *__this_00;
		Wardraft_Loading_LoadingScreen_c *pWVar7;
		System_Object_array *args;
		long lVar8;
		Il2CppObject *pIVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_ValueTuple_string__float__float__array *pSVar11;
		System_Collections_Generic_List_float__o *pSVar12;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar13;
		System_Single_array *pSVar14;
		System_Collections_Generic_List_ValueTuple_string__float__float___o *__this_01;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fStack_7c;
		int iStack_78;
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		float fStack_68;
		float fStack_64;
		System_ValueTuple_object__float__float__o SStack_60;

		Wardraft_Loading_LoadingScreen.ClearWarm(this,method);
		this.active = false;
		this.exploding = false;
		if (this.loadTuned != false) {
			iVar2 = this.savedPriority;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Application.set_backgroundLoadingPriority(iVar2);
			this.loadTuned = false;
		}
		if (this.quad != null) {
			UnityEngine_Renderer.set_enabled(this.quad,false);
			Wardraft_Loading_LoadingScreen.Unmask(this,method_00);
			Wardraft_Loading_LoadingScreen.DropLoadCam(this,method_01);
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_ScreenFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar6) {
				if (__this_00 == null) goto LAB_02859610;
				Wardraft_Combat_ScreenFx.SetFadeInstant(__this_00,1.0);
				Wardraft_Combat_ScreenFx.FadeTo(__this_00,0.0,0.4);
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Loading_LoadingScreen.History;
			fVar17 = now;
			if (0.0 <= this.readyAt) {
				fVar17 = this.readyAt;
			}
			SStack_60.Item1._0_4_ = 0.0;
			SStack_60.Item1._4_4_ = 0;
			SStack_60.Item2 = 0.0;
			SStack_60.Item3 = 0.0;
			System_ValueTuple<object,_float,_float>.ctor(&SStack_60,this.line,fVar17 - this.begunAt, now - this.begunAt, Method_System_ValueTuple<string,_float,_float>__ctor__);
			pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_Add__;
			if (__this_01 != null) {
				item.Item1._4_4_ = SStack_60.Item1._4_4_;
				item.Item1._0_4_ = SStack_60.Item1._0_4_;
				item.Item2 = SStack_60.Item2;
				item.Item3 = SStack_60.Item3;
				pSVar11 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pSVar11 != null) {
					uVar4 = __this_01._size;
					if (uVar4 < (uint)pSVar11.Length) {
						__this_01._size = uVar4 + 1;
						pSVar11[(int)uVar4].Item1 = CONCAT44(SStack_60.Item1._4_4_,SStack_60.Item1._0_4_);
						pSVar11[(int)uVar4].Item2 = SStack_60.Item2;
						pSVar11[(int)uVar4].Item3 = SStack_60.Item3;
						func_0x026009b8(pSVar11.m_Items + (int)uVar4,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_float,_float>>.AddWithResize(__this_01,item, *(MethodInfo_348B9F4 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					}
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar5 = Method_System_Collections_Generic_List<float>_Add__;
					pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo;
					pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
					pSVar12 = pWVar13.WorstFrames;
					if (pSVar12 != null) {
						fVar17 = this.worstMs;
						pSVar14 = pSVar12._items;
						pSVar12._version = pSVar12._version + 1;
						if (pSVar14 != null) {
							uVar4 = pSVar12._size;
							if (uVar4 < (uint)pSVar14.Length) {
								pSVar12._size = uVar4 + 1;
								pSVar14[(int)uVar4] = fVar17;
							}
							else {
								System_Collections_Generic_List<float>.AddWithResize(pSVar12,fVar17, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
								pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
								pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo;
							}
							if (pWVar13.History != null) {
								if (0x40 < pWVar13.History._size) {
									if ((pWVar7._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
									}
									if (pWVar13.History == null) goto LAB_02859610;
									System_Collections_Generic_List<ValueTuple<object,_float,_float>>.RemoveAt(pWVar13.History,0,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_RemoveAt__);
									pSVar12 = Wardraft_Loading_LoadingScreen.WorstFrames;
									if (pSVar12 == null) goto LAB_02859610;
									System_Collections_Generic_List<float>.RemoveAt(pSVar12,0,  Method_System_Collections_Generic_List<float>_RemoveAt__);
								}
								if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar2 = this.submitsAtBegin;
								iVar3 = Wardraft_Loading_LoadingCompositorLayer.Submits;
								if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Loading_LoadingScreen.LastCompositorSubmits = iVar3 - iVar2;
								args = func_0x02600adc(object___TypeInfo,0xc);
								if (args != null) {
									pSVar15 = this.line;
									if ((pSVar15 != null) && (lVar8 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_02859614:
										uVar10 = func_0x02600cac();
										FUN_02600b5c(uVar10,0);
									}
									if ((int)args.Length != 0) {
										args[0] = pSVar15;
										func_0x026009b8(args.m_Items,pSVar15);
										pSVar15 = "[Loading] '{0}': ready after {1:F2} s, world shown after {2:F2} s, worst frame {3:F1} ms, compositor layer submits {4} over {5} frames ({6}), layer frames {7} / eye-quad frames {8}, longest app frame {9:F1} ms, warm {10} {11:F2} s";
										SStack_60.Item1._0_4_ = now;
										if (0.0 <= this.readyAt) {
											SStack_60.Item1._0_4_ = this.readyAt;
										}
										SStack_60.Item1._0_4_ = SStack_60.Item1._0_4_ - this.begunAt;
										pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_60);
										if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02859614;
										if (1 < (uint)args.Length) {
											args[1] = pIVar9;
											func_0x026009b8(args.m_Items + 1,pIVar9);
											fStack_64 = now - this.begunAt;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_64);
											if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02859614;
											if (2 < (uint)args.Length) {
												args[2] = pIVar9;
												func_0x026009b8(args.m_Items + 2,pIVar9);
												fStack_68 = this.worstMs;
												pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_68);
												if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02859614;
												if (3 < (uint)args.Length) {
													args[3] = pIVar9;
													func_0x026009b8(args.m_Items + 3,pIVar9);
													if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													iStack_6c = Wardraft_Loading_LoadingScreen. LastCompositorSubmits;
													pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_6c);
													if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02859614;
													if (4 < (uint)args.Length) {
														args[4] = pIVar9;
														func_0x026009b8(args.m_Items + 4,pIVar9);
														iStack_70 = UnityEngine_Time.get_frameCount();
														iStack_70 = iStack_70 - this.startFrame;
														pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_70);
														if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02859614;
														if (5 < (uint)args.Length) {
															args[5] = pIVar9;
															func_0x026009b8(args.m_Items + 5,pIVar9);
															if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2). cctor_finished == 0) {
																func_0x02600b6c();
															}
															pSVar16 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo. static_fields.Status;
															if ((pSVar16 != null) && (lVar8 = func_0x02600b70(pSVar16,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
															if (6 < (uint)args.Length) {
																args[6] = pSVar16;
																func_0x026009b8(args.m_Items + 6,pSVar16);
																iStack_74 = Wardraft_Loading_LoadingScreen. LayerFrames;
																pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_74);
																if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
																if (7 < (uint)args.Length) {
																	args[7] = pIVar9;
																	func_0x026009b8(args.m_Items + 7,pIVar9);
																	iStack_78 = Wardraft_Loading_LoadingScreen. EyeQuadFrames;
																	pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_78);
																	if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
																	if (8 < (uint)args.Length) {
																		args[8] = pIVar9;
																		func_0x026009b8(args.m_Items + 8,pIVar9);
																		fStack_7c = this.longestMs;
																		pIVar9 =  func_0x02600b74(float_TypeInfo,&fStack_7c);
																		if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
																		if (9 < (uint)args.Length) {
																			args[9] = pIVar9;
																			func_0x026009b8(args.m_Items + 9,pIVar9);
																			ppSVar1 = &"TIMED OUT";
																			if (Wardraft_Loading_LoadingScreen. LastWarmStable != false) {
																				ppSVar1 = &"stable";
																			}
																			pSVar16 = *ppSVar1;
																			if ((pSVar16 != null) && (lVar8 = func_0x02600b70(pSVar16,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
																			if (10 < (uint)args.Length) {
																				args[10] = pSVar16;
																				func_0x026009b8(args.m_Items + 10,pSVar16);
																				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				SStack_60.Item1._0_4_ = Wardraft_Loading_LoadingScreen. LastWarmSeconds;
																				pIVar9 =  func_0x02600b74(float_TypeInfo,&SStack_60);
																				if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1). element_class), lVar8 == 0)) goto LAB_02859614;
																				if (0xb < (uint)args.Length) {
																					args[0xb] = pIVar9;
																					func_0x026009b8(args.m_Items + 0xb,pIVar9);
																					pSVar15 = System_String.Format(pSVar15,args);
																					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																					}
																					UnityEngine_Debug.Log(pSVar15);
																					pWVar13 = Wardraft_Loading_LoadingScreen_TypeInfo. static_fields;
																					pWVar13.LastLayerFrames = pWVar13.LayerFrames;
																					pWVar13.LastEyeQuadFrames = pWVar13.EyeQuadFrames;
																					pWVar13.LastLongestMs = this.longestMs;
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
									ThrowIndexOutOfRangeException();
								}
							}
						}
					}
				}
			}
		}
		LAB_02859610:
		ThrowNullReferenceException();
	}

	private void UpdateProgress(float now, float t)
	{
		bool bVar1;
		Wardraft_Loading_LoadingScreen_c *method_00;
		MethodInfo *extraout_x1;
		int iVar2;
		Wardraft_Maps_MapState_StaticFields *pWVar3;
		int iVar4;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Maps_MapDefinition_o *y;
		float fVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		iVar4 = this.stage;
		pWVar3 = Wardraft_Maps_MapState_TypeInfo.static_fields;
		if (pWVar3.Pending == false) {
			if (this.sawPending == false) {
				if (cRam0000000005e09714 == '\0') {
					func_0x02600a0c(&Wardraft_Maps_MapState_TypeInfo,method);
					cRam0000000005e09714 = '\x01';
					pWVar3 = Wardraft_Maps_MapState_TypeInfo.static_fields;
				}
				x = pWVar3._Current_k__BackingField;
				y = this.mapAtBegin;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,y);
				if (!bVar1) {
					if (0.3 < t) {
						method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_LoadingScreen.get_Held(method_00);
						if ((!bVar1) && (this.completeAsked != false)) goto LAB_0285db08;
					}
					iVar2 = 1;
					goto LAB_0285db0c;
				}
			}
		LAB_0285db08:
			iVar2 = 3;
		}
		else {
			this.sawPending = true;
			iVar2 = 2;
		}
		LAB_0285db0c:
		if (iVar4 <= iVar2) {
			iVar4 = iVar2;
		}
		iVar2 = iVar4;
		if (0.0 <= this.readyAt) {
			iVar2 = 4;
		}
		if (iVar2 == this.stage) {
			iVar4 = iVar2;
			fVar6 = this.stageAt;
			goto LAB_0285dbe4;
		}
		this.stage = iVar2;
		this.stageAt = now;
		fVar6 = now;
		switch(iVar2) {
		case 1:
			fVar5 = this.target;
			fVar8 = 0.05;
			uVar7 = 0x3fcccccd3ef5c28f;
			iVar4 = 1;
			goto code_r0x0285dbc4;
		case 2:
			fVar5 = this.target;
			if (fVar5 <= 0.5) {
				fVar5 = 0.5;
			}
			this.floor = fVar5;
			this.ceiling = 0.84;
			this.tau = 1.8;
			iVar4 = 2;
			break;
		case 3:
			fVar5 = this.target;
			fVar8 = 0.86;
			uVar7 = 0x3f4ccccd3f7851ec;
			iVar4 = 3;
		code_r0x0285dbc4:
			if (fVar5 <= fVar8) {
				fVar5 = fVar8;
			}
			this.ceiling = (float)(int)uVar7;
			this.tau = (float)(int)((ulong)uVar7 >> 0x20);
			this.floor = fVar5;
			break;
		case 4:
			uVar7 = NEON_fmov(0x3f800000,4);
			iVar4 = 4;
			this.floor = (float)(int)uVar7;
			this.ceiling = (float)(int)((ulong)uVar7 >> 0x20);
		}
		LAB_0285dbe4:
		fVar11 = this.ceiling;
		fVar9 = this.floor;
		fVar5 = (float)func_0x05699b80(-(now - fVar6) / this.tau);
		fVar10 = this.shown;
		fVar8 = *(float *)(&UNK_01156be0 /* constant table: float[] {0.9, 2.6, 1.08, 0.08} or int[] {1063675494, 1076258406, 1066024305, 1034147594} */ + (ulong)(iVar4 == 4) * 4);
		fVar6 = 1.0;
		if (iVar4 != 4) {
			fVar6 = fVar9 + (fVar11 - fVar9) * (1.0 - fVar5);
		}
		fVar5 = this.target;
		if (this.target <= fVar6) {
			fVar5 = fVar6;
		}
		this.target = fVar5;
		fVar9 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar11 = fVar8 * fVar9;
		fVar6 = fVar11;
		if (fVar5 - fVar10 < 0.0) {
			fVar6 = -(fVar8 * fVar9);
		}
		fVar6 = fVar10 + fVar6;
		if (ABS(fVar5 - fVar10) <= fVar11) {
			fVar6 = fVar5;
		}
		if (fVar6 <= fVar5) {
			fVar5 = fVar6;
		}
		this.shown = fVar5;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = Wardraft_Loading_LoadingScreen.TestProgress;
		if (0.0 <= fVar6) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				fVar6 = Wardraft_Loading_LoadingScreen.TestProgress;
			}
			this.shown = fVar6;
		}
		return;
	}

	public static float LoadGain()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		float fVar2;
		float afStack_28 [2];

		afStack_28[0] = 0.0;
		afStack_28[1] = 0.0;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_AudioMix.get_Mixer();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar2 = 0.0;
		if (bVar1) {
			bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(x,"WD_Master",afStack_28 + 1);
			fVar2 = afStack_28[1] + 0.0;
			if (!bVar1) {
				fVar2 = 0.0;
			}
			bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(x,"WD_UI",afStack_28);
			if (bVar1) {
				fVar2 = fVar2 + afStack_28[0];
			}
			if (fVar2 <= -79.0) {
				return 0.0;
			}
		}
		fVar2 = (float)func_0x05699ba0(0x41200000,fVar2 / 20.0);
		return fVar2;
	}

	private void Sounds(float t)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		UnityEngine_Object_o *x;
		float fVar5;
		float fVar6;
		float fVar7;
		float fStack_58;
		float fStack_54;

		x = this.sfx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			pMVar4 = extraout_x1_00;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_01;
			}
			if (Wardraft_Loading_LoadingScreen.TestTime < 0.0) {
				Wardraft_Loading_LoadingScreen.EnsureClips(this,pMVar4);
				if (this.sfx == null) {
		LAB_0285e9d4:
					ThrowNullReferenceException();
				}
				bVar1 = UnityEngine_Behaviour.get_enabled(this.sfx);
				if (!bVar1) {
					if (this.sfx == null) goto LAB_0285e9d4;
					UnityEngine_Behaviour.set_enabled(this.sfx,true);
				}
				if ((0.05 < t) && (this.pinPlayed == false)) {
					fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
					this.pinAt = fVar5;
					this.pinPk = 0.0;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_LoadingScreen.PinsStarted = Wardraft_Loading_LoadingScreen.PinsStarted + 1;
				}
				if ((0.62 < t) && (this.whooshPlayed == false)) {
					fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
					this.whooshAt = fVar5;
					this.whooshPk = 0.0;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_LoadingScreen.WhooshesStarted = Wardraft_Loading_LoadingScreen.WhooshesStarted + 1;
				}
				fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((0.0 <= this.pinAt) || (pMVar4 = method_00, 0.0 <= this.whooshAt)) {
					fVar6 = Wardraft_Loading_LoadingScreen.OutputPeak(this,method_00);
					pMVar4 = extraout_x1_02;
					if (0.0 <= this.pinAt) {
						fVar7 = this.pinPk;
						if (this.pinPk <= fVar6) {
							fVar7 = fVar6;
						}
						this.pinPk = fVar7;
						if (0.15 < fVar5 - this.pinAt) {
							fStack_54 = fVar7;
							if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								fStack_54 = this.pinPk;
							}
							Wardraft_Loading_LoadingScreen.LastPinPeak = fVar7;
							pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_54);
							pSVar3 = System_String.Format("[Loading] pin sound: output peak {0:F3}",pIVar2);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar3);
							this.pinAt = -1.0;
							pMVar4 = extraout_x1_03;
						}
					}
					if (0.0 <= this.whooshAt) {
						fVar7 = this.whooshPk;
						if (this.whooshPk <= fVar6) {
							fVar7 = fVar6;
						}
						this.whooshPk = fVar7;
						if (0.45 < fVar5 - this.whooshAt) {
							fStack_58 = fVar7;
							if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								fStack_58 = this.whooshPk;
							}
							Wardraft_Loading_LoadingScreen.LastWhooshPeak = fVar7;
							pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_58);
							pSVar3 = System_String.Format("[Loading] whoosh sound: output peak {0:F3}",pIVar2);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar3);
							this.whooshAt = -1.0;
							pMVar4 = extraout_x1_04;
						}
					}
				}
				if ((0.05 < t) && (this.pinPlayed == false)) {
					this.pinPlayed = true;
					if (this.sfx == null) goto LAB_0285e9d4;
					UnityEngine_AudioSource.PlayOneShot(this.sfx,this.pinClip,0.7);
					pMVar4 = extraout_x1_05;
				}
				if ((0.62 < t) && (this.whooshPlayed == false)) {
					this.whooshPlayed = true;
					if (this.sfx == null) goto LAB_0285e9d4;
					UnityEngine_AudioSource.PlayOneShot(this.sfx,this.whooshClip,0.8);
					pMVar4 = extraout_x1_06;
				}
				if ((this.popPlayed == false) && (0.0 <= this.explodeAt)) {
					this.popPlayed = true;
					Wardraft_Loading_LoadingScreen.StartPop(this,pMVar4);
					pMVar4 = extraout_x1_07;
				}
				Wardraft_Loading_LoadingScreen.PopWatch(this,pMVar4);
			}
		}
		return;
	}

	private float OutputPeak()
	{
		uint uVar1;
		float *pfVar2;
		float fVar3;
		ulong uVar4;
		System_Single_array *pSVar5;
		float fVar6;

		UnityEngine_AudioListener.GetOutputData(this.outBuf,0);
		pSVar5 = this.outBuf;
		uVar1 = (uint)pSVar5.Length;
		if ((long)((ulong)uVar1 << 0x20) < 1) {
			fVar6 = 0.0;
		}
		else {
			uVar4 = 0;
			fVar6 = 0.0;
			do {
				pfVar2 = pSVar5.m_Items + uVar4;
				uVar4 = uVar4 + 1;
				fVar3 = ABS(*pfVar2);
				if (ABS(*pfVar2) <= fVar6) {
					fVar3 = fVar6;
				}
				fVar6 = fVar3;
			} while ((long)uVar4 < (long)(int)uVar1);
		}
		return fVar6;
	}

	private void EnsureClips()
	{
		ulong *puVar1;
		char cVar2;
		System_String_o *name;
		bool bVar3;
		int iVar4;
		System_Func_float__float__float__o **ppSVar5;
		Wardraft_Loading_LoadingScreen___c__DisplayClass89_0_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_AudioClip_o *pUVar6;
		System_Func_float__float__float__o *pSVar7;
		Wardraft_Loading_LoadingScreen___c_o *object;

		pUVar6 = this.popClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (!bVar3) {
			iVar4 = UnityEngine_AudioClip.get_loadState(this.popClip);
			if (iVar4 != 3) {
				pUVar6 = this.pinClip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
				if (!bVar3) {
					pUVar6 = this.whooshClip;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (!bVar3) {
						return;
					}
				}
			}
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.LogWarning("[Loading] the loading sounds were gone (audio reset?): re-made");
		__this_00 =  func_0x02600c80(Wardraft_Loading_LoadingScreen_<>c__DisplayClass89_0_TypeInfo);
		Wardraft_Loading_LoadingScreen_<>c__DisplayClass89_0.ctor(__this_00);
		if ((Wardraft_Loading_LoadingScreen_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		name = "LoadPin";
		pSVar7 = Wardraft_Loading_LoadingScreen_<>c.__9__89_0;
		if (pSVar7 == null) {
			if ((Wardraft_Loading_LoadingScreen_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Loading_LoadingScreen_<>c.__9;
			pSVar7 =  func_0x02600c80(System_Func<float,_float,_float>_TypeInfo);
			System_Func<float,_float,_float>.ctor(pSVar7,object, (longlong)Method_Wardraft_Loading_LoadingScreen_<>c_<MakeClips>b__89_0__, 0x0);
			ppSVar5 = &Wardraft_Loading_LoadingScreen_<>c.__9__89_0;
			*ppSVar5 = pSVar7;
		}
		else {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar6 = Wardraft_Loading_LoadingScreen.Synth(name,0.09,pSVar7,method_00);
			ppSVar5 = (System_Func_float__float__float__o **)&this.pinClip;
			*ppSVar5 = pUVar6;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void StartPop()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		UnityEngine_AudioClip_o *x;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_Object_o *x_00;
		UnityEngine_ILogger_o *pUVar9;
		float fVar10;

		x_00 = this.popSrc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar2) {
			pUVar3 = this.sfx;
			if (pUVar3 != null) {
				x = this.popClip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(0x3f666666,pUVar3,x);
					return;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "PlayOneShot was called with a null AudioClip.";
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_01;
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
		else if (this.popSrc != null) {
			bVar2 = UnityEngine_Behaviour.get_enabled(this.popSrc);
			if (!bVar2) {
				if (this.popSrc == null) goto LAB_02860180;
				UnityEngine_Behaviour.set_enabled(this.popSrc,true);
			}
			if (this.popSrc != null) {
				UnityEngine_AudioSource.set_clip(this.popSrc,this.popClip);
				if (this.popSrc != null) {
					UnityEngine_AudioSource.set_time(this.popSrc,0.0);
					if (this.popSrc != null) {
						UnityEngine_AudioSource.Play(this.popSrc);
						fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
						this.popAt = fVar10;
						this.popPeak = 0.0;
						this.popRestarts = 0;
						*(undefined8 *)((long)&this.popRestarts + 1) = 0;
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Loading_LoadingScreen.PopsStarted = Wardraft_Loading_LoadingScreen.PopsStarted + 1;
						return;
					}
				}
			}
		}
		LAB_02860180:
		ThrowNullReferenceException();
	}

	private void PopWatch()
	{
		uint uVar1;
		Wardraft_Loading_LoadingScreen_c *pWVar2;
		bool bVar3;
		Il2CppObject *arg1;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar8;
		ulong uVar9;
		System_Single_array *pSVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_AudioClip_o *x;
		System_String_o **ppSVar12;
		System_String_o *pSVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		int iStack_64;
		float fStack_58;
		float fStack_54;

		if (0.0 <= this.popAt) {
			pUVar11 = this.popSrc;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
			if (!bVar3) {
				x = this.popClip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
					if (this.popClip != null) {
						fVar16 = this.popAt;
						fVar15 = UnityEngine_AudioClip.get_length(this.popClip);
						if (this.popSrc != null) {
							fVar14 = fVar14 - fVar16;
							bVar3 = UnityEngine_AudioSource.get_isPlaying(this.popSrc);
							if (bVar3) {
								this.popFramesPlaying = this.popFramesPlaying + 1;
								UnityEngine_AudioListener.GetOutputData(this.outBuf,0);
								pSVar10 = this.outBuf;
								uVar1 = (uint)pSVar10.Length;
								if (0 < (long)((ulong)uVar1 << 0x20)) {
									uVar9 = 0;
									do {
										if (this.popPeak < ABS(pSVar10[uVar9])) {
											this.popPeak = ABS(pSVar10[uVar9]);
										}
										uVar9 = uVar9 + 1;
									} while ((long)uVar9 < (long)(int)uVar1);
								}
							}
							else if ((fVar14 < fVar15 + -0.03) && (this.popRestarts < 4)) {
								this.popRestarts = this.popRestarts + 1;
								if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Loading_LoadingScreen.PopRestartsTotal = Wardraft_Loading_LoadingScreen.PopRestartsTotal + 1;
								if (this.popSrc == null) goto LAB_02860840;
								UnityEngine_AudioSource.set_clip(this.popSrc,this.popClip);
								if (this.popSrc == null) goto LAB_02860840;
								fVar16 = fVar15 + -0.02;
								if (fVar14 <= fVar15 + -0.02) {
									fVar16 = fVar14;
								}
								if (fVar14 < 0.0) {
									fVar16 = 0.0;
								}
								UnityEngine_AudioSource.set_time(this.popSrc,fVar16);
								if (this.popSrc == null) goto LAB_02860840;
								UnityEngine_AudioSource.Play(this.popSrc);
								fStack_54 = fVar14;
								pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_54);
								fStack_58 = (float)this.popRestarts;
								arg1 = func_0x02600b74(int_TypeInfo,&fStack_58);
								pSVar6 = System_String.Format("[Loading] explosion sound was cut at {0:F2} s: resumed (try {1})",pIVar5,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar6);
							}
							if (fVar14 <= fVar15 + 0.05) {
								return;
							}
							if (this.popLogged != false) {
								return;
							}
							this.popLogged = true;
							if (this.popFramesPlaying < 1) {
								bVar3 = false;
							}
							else {
								bVar3 = 0.005 < this.popPeak;
							}
							if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar2 = Wardraft_Loading_LoadingScreen_TypeInfo;
							pWVar8 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
							pWVar8.LastPopHeard = bVar3;
							pWVar8.LastPopPeak = this.popPeak;
							if (bVar3) {
								if ((pWVar2._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar8 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
								}
								pWVar8.PopsHeard = pWVar8.PopsHeard + 1;
								ppSVar12 = &"PLAYED";
							}
							else {
								ppSVar12 = &"NOT PLAYING";
							}
							args = func_0x02600adc(object___TypeInfo,7);
							pSVar6 = "[Loading] explosion sound: {0} ({1} frames playing, output peak {2:F3}, restarts {3}, mixer group {4}, listener vol {5:F2}, pause {6})";
							if (args != null) {
								pSVar13 = *ppSVar12;
								if ((pSVar13 != null) && (lVar4 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02860848:
									uVar7 = func_0x02600cac();
									FUN_02600b5c(uVar7,0);
								}
								if ((int)args.Length != 0) {
									args[0] = pSVar13;
									func_0x026009b8(args.m_Items,pSVar13);
									fStack_54 = (float)this.popFramesPlaying;
									pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_54);
									if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
									if (1 < (uint)args.Length) {
										args[1] = pIVar5;
										func_0x026009b8(args.m_Items + 1,pIVar5);
										fStack_58 = this.popPeak;
										pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_58);
										if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
										if (2 < (uint)args.Length) {
											args[2] = pIVar5;
											func_0x026009b8(args.m_Items + 2,pIVar5);
											iStack_64 = this.popRestarts;
											pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
											if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
											if (3 < (uint)args.Length) {
												args[3] = pIVar5;
												func_0x026009b8(args.m_Items + 3,pIVar5);
												if (this.popSrc == null) goto LAB_02860840;
												pUVar11 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(this.popSrc);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
												pSVar13 = "none";
												if (bVar3) {
													if ((this.popSrc == null) || (pUVar11 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(this.popSrc), pUVar11 == null)) goto LAB_02860840;
													pSVar13 = UnityEngine_Object.get_name(pUVar11);
												}
												if ((pSVar13 != null) && (lVar4 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
												if (4 < (uint)args.Length) {
													args[4] = pSVar13;
													func_0x026009b8(args.m_Items + 4,pSVar13);
													fStack_54 = UnityEngine_AudioListener.get_volume();
													pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_54);
													if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
													if (5 < (uint)args.Length) {
														args[5] = pIVar5;
														func_0x026009b8(args.m_Items + 5,pIVar5);
														bVar3 = UnityEngine_AudioListener.get_pause();
														fStack_58 = (float)CONCAT31(fStack_58._1_3_,bVar3);
														pIVar5 = func_0x02600b74(bool_TypeInfo,&fStack_58);
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02860848;
														if (6 < (uint)args.Length) {
															args[6] = pIVar5;
															func_0x026009b8(args.m_Items + 6,pIVar5);
															pSVar6 = System_String.Format(pSVar6,args);
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Debug_TypeInfo);
															}
															UnityEngine_Debug.Log(pSVar6);
															this.popAt = -1.0;
															return;
														}
													}
												}
											}
										}
									}
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
		LAB_02860840:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Px(int x, int y, Color32 c)
	{
		uint uVar1;
		UnityEngine_Color32_array *pUVar2;

		if (((uint)x < 200) && ((uint)y < 0x78)) {
			pUVar2 = this.px;
			uVar1 = x + y * 200;
			(&pUVar2[0].rgba)[uVar1] = c.rgba;
		}
		return;
	}

	private void Rect(int x, int y, int w, int h, Color32 c)
	{
		int x_00;
		int iVar1;
		MethodInfo *method_00;
		int iVar2;

		method_00 = (ulong)(uint)h;
		iVar1 = h + y;
		if (y < iVar1) {
			do {
				iVar2 = w;
				x_00 = x;
				if (x < w + x) {
					do {
						Wardraft_Loading_LoadingScreen.Px(this,x_00,y,(UnityEngine_Color32_o)((ulong)c & 0xffffffff),method_00);
						iVar2 = iVar2 + -1;
						x_00 = x_00 + 1;
					} while (iVar2 != 0);
				}
				y = y + 1;
			} while (y != iVar1);
		}
		return;
	}

	private Vector2 Limb(Vector2 p, float angDeg, float L, float th, Color32 c, Color32 shade)
	{
		int x;
		int y;
		UnityEngine_Color32_o UVar1;
		MethodInfo *in_x4;
		double dVar2;
		float fVar3;
		double dVar4;
		float fVar5;
		UnityEngine_Vector2_o UVar6;
		float fStack_a8;
		float fStack_a0;
		float fStack_9c;
		double dStack_98;

		func_0x05699b70(angDeg * 0.017453292,&fStack_9c,&fStack_a0);
		if (0.0 <= L) {
			fStack_a8 = 0.0;
			do {
				if (th * -0.5 <= th * 0.5) {
					fVar3 = th * -0.5;
					do {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar5 = (p.x + fStack_a0 * fStack_a8) - fStack_9c * fVar3;
						dVar4 = (double)fVar5;
						dVar2 = (double)func_0x05699b50(dVar4,&dStack_98);
						if (0.0 <= fVar5) {
							if (dVar2 == 0.5) {
								dVar2 = 1.0;
								goto LAB_02860aec;
							}
							dVar4 = (double)(long)(dVar4 + 0.5);
						}
						else if (dVar2 == -0.5) {
							dVar2 = -1.0;
		LAB_02860aec:
							dVar4 = dStack_98;
							if (((long)dStack_98 & 1U) != 0) {
								dVar4 = dStack_98 + dVar2;
							}
						}
						else {
							dVar4 = (double)(long)(dVar4 + -0.5);
						}
						x = -0x80000000;
						if (dVar4 != INFINITY) {
							x = (int)dVar4;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar5 = p.y + fStack_9c * fStack_a8 + fStack_a0 * fVar3;
						dVar4 = (double)fVar5;
						dVar2 = (double)func_0x05699b50(dVar4,&dStack_98);
						if (0.0 <= fVar5) {
							if (dVar2 == 0.5) {
								dVar2 = 1.0;
								goto LAB_02860ba0;
							}
							dVar4 = (double)(long)(dVar4 + 0.5);
						}
						else if (dVar2 == -0.5) {
							dVar2 = -1.0;
		LAB_02860ba0:
							dVar4 = dStack_98;
							if (((long)dStack_98 & 1U) != 0) {
								dVar4 = dStack_98 + dVar2;
							}
						}
						else {
							dVar4 = (double)(long)(dVar4 + -0.5);
						}
						y = -0x80000000;
						if (dVar4 != INFINITY) {
							y = (int)dVar4;
						}
						UVar1 = shade;
						if (th * -0.15 <= fVar3) {
							UVar1 = c;
						}
						Wardraft_Loading_LoadingScreen.Px(this,x,y,(UnityEngine_Color32_o)((ulong)UVar1 & 0xffffffff),in_x4);
						fVar3 = fVar3 + 0.5;
					} while (fVar3 <= th * 0.5);
				}
				fStack_a8 = fStack_a8 + 0.5;
			} while (fStack_a8 <= L);
		}
		UVar6.x = p.x + fStack_a0 * L;
		UVar6.y = p.y + fStack_9c * L;
		return UVar6;
	}

	private void Hand(Vector2 p, bool thumbUp, int dir)
	{
		uint uVar1;
		int x;
		int iVar2;
		undefined1 uVar3;
		undefined1 uVar4;
		undefined1 uVar5;
		undefined1 uVar6;
		undefined1 uVar7;
		undefined1 uVar8;
		undefined1 uVar9;
		undefined1 uVar10;
		int y;
		UnityEngine_Color32_o c;
		UnityEngine_Color32_o c_00;
		MethodInfo *method_00;
		UnityEngine_Color32_o c_01;
		MethodInfo *in_x6;
		UnityEngine_Color32_array *pUVar11;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar12;
		double dVar13;
		double dVar14;
		double dStack_68;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar14 = (double)p.x;
		dVar13 = (double)func_0x05699b50(dVar14,&dStack_68);
		if (0.0 <= p.x) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_02860d48;
			}
			dVar14 = (double)(long)(dVar14 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_02860d48:
			dVar14 = dStack_68;
			if (((long)dStack_68 & 1U) != 0) {
				dVar14 = dStack_68 + dVar13;
			}
		}
		else {
			dVar14 = (double)(long)(dVar14 + -0.5);
		}
		x = -0x80000000;
		if (dVar14 != INFINITY) {
			x = (int)dVar14;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar14 = (double)p.y;
		dVar13 = (double)func_0x05699b50(dVar14,&dStack_68);
		if (0.0 <= p.y) {
			if (dVar13 != 0.5) {
				dStack_68 = (double)(long)(dVar14 + 0.5);
				goto LAB_02860e28;
			}
			dVar13 = 1.0;
		}
		else {
			if (dVar13 != -0.5) {
				dStack_68 = (double)(long)(dVar14 + -0.5);
				goto LAB_02860e28;
			}
			dVar13 = -1.0;
		}
		if (((long)dStack_68 & 1U) != 0) {
			dStack_68 = dStack_68 + dVar13;
		}
		LAB_02860e28:
		iVar2 = -0x80000000;
		if (dStack_68 != INFINITY) {
			iVar2 = (int)dStack_68;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		y = iVar2 + -1;
		c_01.r = 0;
		c_01.g = 0;
		c_01.b = 0;
		c_01.a = 0;
		c_01.rgba = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		method_00 = 0x3;
		Wardraft_Loading_LoadingScreen.Rect(this,x + -1,y,3,3,c_01,in_x6);
		pWVar12 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar3 = (pWVar12.Jacket).r;
		uVar5 = (pWVar12.Jacket).g;
		uVar7 = (pWVar12.Jacket).b;
		uVar9 = (pWVar12.Jacket).a;
		c.rgba._3_1_ = uVar9;
		c.rgba._2_1_ = uVar7;
		c.rgba._1_1_ = uVar5;
		c.rgba._0_1_ = uVar3;
		c.r = 0;
		c.g = 0;
		c.b = 0;
		c.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,x + -1,y,c,method_00);
		pWVar12 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar4 = (pWVar12.Jacket).r;
		uVar6 = (pWVar12.Jacket).g;
		uVar8 = (pWVar12.Jacket).b;
		uVar10 = (pWVar12.Jacket).a;
		c_00.rgba._3_1_ = uVar10;
		c_00.rgba._2_1_ = uVar8;
		c_00.rgba._1_1_ = uVar6;
		c_00.rgba._0_1_ = uVar4;
		c_00.r = 0;
		c_00.g = 0;
		c_00.b = 0;
		c_00.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,x,y,c_00,method_00);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = x + dir * 2;
		if ((uVar1 < 200) && (iVar2 + (uint)thumbUp < 0x78)) {
			pUVar11 = this.px;
			uVar1 = uVar1 + (iVar2 + (uint)thumbUp) * 200;
			(&pUVar11[0].rgba)[uVar1] = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		}
		return;
	}

	private void Thrower(float t, int bx, int by, out Vector2 handPos)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		undefined1 uVar5;
		undefined1 uVar6;
		undefined1 uVar7;
		undefined1 uVar8;
		UnityEngine_Color32_o shade;
		UnityEngine_Color32_o c;
		undefined1 uVar9;
		undefined1 uVar10;
		undefined1 uVar11;
		undefined1 uVar12;
		undefined1 uVar13;
		undefined1 uVar14;
		undefined1 uVar15;
		undefined1 uVar16;
		undefined1 uVar17;
		undefined1 uVar18;
		undefined1 uVar19;
		undefined1 uVar20;
		undefined1 uVar21;
		undefined1 uVar22;
		undefined1 uVar23;
		undefined1 uVar24;
		undefined1 uVar25;
		undefined1 uVar26;
		undefined1 uVar27;
		undefined1 uVar28;
		undefined1 uVar29;
		undefined1 uVar30;
		undefined1 uVar31;
		undefined1 uVar32;
		undefined1 uVar33;
		undefined1 uVar34;
		undefined1 uVar35;
		undefined1 uVar36;
		undefined1 uVar37;
		undefined1 uVar38;
		undefined1 uVar39;
		undefined1 uVar40;
		undefined1 uVar41;
		undefined1 uVar42;
		undefined1 uVar43;
		undefined1 uVar44;
		undefined1 uVar45;
		undefined1 uVar46;
		undefined1 uVar47;
		undefined1 uVar48;
		undefined1 uVar49;
		undefined1 uVar50;
		undefined1 uVar51;
		undefined1 uVar52;
		undefined1 uVar53;
		undefined1 uVar54;
		undefined1 uVar55;
		undefined1 uVar56;
		undefined1 uVar57;
		undefined1 uVar58;
		undefined1 uVar59;
		undefined1 uVar60;
		undefined1 uVar61;
		undefined1 uVar62;
		undefined1 uVar63;
		undefined1 uVar64;
		uint uVar65;
		UnityEngine_Color32_o c_00;
		UnityEngine_Color32_o c_01;
		UnityEngine_Color32_o c_02;
		UnityEngine_Color32_o c_03;
		UnityEngine_Color32_o shade_00;
		UnityEngine_Color32_o shade_01;
		UnityEngine_Color32_o shade_02;
		UnityEngine_Color32_o c_04;
		UnityEngine_Color32_o c_05;
		UnityEngine_Color32_o c_06;
		UnityEngine_Color32_o c_07;
		UnityEngine_Color32_o c_08;
		UnityEngine_Color32_o c_09;
		MethodInfo *pMVar66;
		UnityEngine_Color32_o c_10;
		UnityEngine_Color32_o c_11;
		UnityEngine_Color32_o c_12;
		UnityEngine_Color32_o c_13;
		UnityEngine_Color32_o c_14;
		UnityEngine_Color32_o c_15;
		UnityEngine_Color32_o c_16;
		UnityEngine_Color32_o c_17;
		UnityEngine_Color32_o c_18;
		UnityEngine_Color32_o c_19;
		UnityEngine_Color32_o c_20;
		UnityEngine_Color32_o c_21;
		UnityEngine_Color32_o c_22;
		UnityEngine_Color32_o c_23;
		UnityEngine_Color32_o c_24;
		MethodInfo *in_x6;
		UnityEngine_Color32_array *pUVar67;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar68;
		float fVar69;
		float fVar70;
		double dVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		double unaff_d8;
		float fVar75;
		double dVar76;
		double dVar77;
		float fVar78;
		UnityEngine_Vector2_o UVar79;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o p_00;
		UnityEngine_Vector2_o p_01;
		double dStack_98;

		if (0.32 <= t) {
			if (0.62 <= t) {
				fVar69 = t + -0.62 + t + -0.62;
				fVar74 = fVar69;
				if (1.0 < fVar69) {
					fVar74 = 1.0;
				}
				if (fVar69 < 0.0) {
					fVar74 = 0.0;
				}
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (fVar74 <= 0.0) {
					fVar74 = 0.0;
				}
				fVar69 = fVar74 * fVar74 * (3.0 - (fVar74 + fVar74));
				fVar74 = fVar69;
				if (1.0 < fVar69) {
					fVar74 = 1.0;
				}
				if (fVar69 < 0.0) {
					fVar74 = 0.0;
				}
				fVar69 = fVar74 * -45.0 + -25.0;
				fVar78 = fVar74 * 22.0 + 8.0;
				fVar74 = 2.0 - (fVar74 + fVar74);
			}
			else {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar69 = (t + -0.32) / 0.3;
				fVar74 = fVar69;
				if (1.0 < fVar69) {
					fVar74 = 1.0;
				}
				if (fVar69 < 0.0) {
					fVar74 = 0.0;
				}
				fVar74 = fVar74 * fVar74 * (3.0 - (fVar74 + fVar74));
				if (fVar74 < 0.0) {
					fVar74 = 0.0;
				}
				fVar69 = fVar74 * 125.0 + -150.0;
				fVar78 = fVar74 * -47.0 + 55.0;
				fVar74 = fVar74 * 3.0 + -1.0;
			}
		}
		else {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar69 = t / 0.32;
			fVar74 = fVar69;
			if (1.0 < fVar69) {
				fVar74 = 1.0;
			}
			if (fVar69 < 0.0) {
				fVar74 = 0.0;
			}
			fVar74 = fVar74 * fVar74 * (3.0 - (fVar74 + fVar74));
			if (fVar74 < 0.0) {
				fVar74 = 0.0;
			}
			fVar69 = fVar74 * -55.0 + -95.0;
			fVar78 = fVar74 * 40.0 + 15.0;
			fVar74 = 0.0 - fVar74;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)fVar74;
		dVar71 = (double)func_0x05699b50(dVar76,&dStack_98);
		if (0.0 <= fVar74) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_028611b0;
			}
			dVar76 = (double)(long)(dVar76 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_028611b0:
			dVar76 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar76 = dStack_98 + dVar71;
			}
		}
		else {
			dVar76 = (double)(long)(dVar76 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dVar76 != INFINITY) {
			iVar1 = (int)dVar76;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		iVar2 = iVar1 + bx;
		uVar11 = (pWVar68.Mask1).r;
		uVar25 = (pWVar68.Mask1).g;
		uVar39 = (pWVar68.Mask1).b;
		uVar53 = (pWVar68.Mask1).a;
		c_11.rgba._3_1_ = uVar53;
		c_11.rgba._2_1_ = uVar39;
		c_11.rgba._1_1_ = uVar25;
		c_11.rgba._0_1_ = uVar11;
		c_11.r = 0;
		c_11.g = 0;
		c_11.b = 0;
		c_11.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2,by,0x10,0x14,c_11,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar12 = (pWVar68.Mask2).r;
		uVar26 = (pWVar68.Mask2).g;
		uVar40 = (pWVar68.Mask2).b;
		uVar54 = (pWVar68.Mask2).a;
		c_12.rgba._3_1_ = uVar54;
		c_12.rgba._2_1_ = uVar40;
		c_12.rgba._1_1_ = uVar26;
		c_12.rgba._0_1_ = uVar12;
		c_12.r = 0;
		c_12.g = 0;
		c_12.b = 0;
		c_12.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2,by,3,0x14,c_12,in_x6);
		c_13.r = 0;
		c_13.g = 0;
		c_13.b = 0;
		c_13.a = 0;
		c_13.rgba = (Wardraft_Loading_LoadingScreen.Mask2).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 0xc,by + 2,3,0x11,c_13,in_x6);
		c_14.r = 0;
		c_14.g = 0;
		c_14.b = 0;
		c_14.a = 0;
		c_14.rgba = (Wardraft_Loading_LoadingScreen.Skin).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 7,by,1,0x12,c_14,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar13 = (pWVar68.Mask2).r;
		uVar27 = (pWVar68.Mask2).g;
		uVar41 = (pWVar68.Mask2).b;
		uVar55 = (pWVar68.Mask2).a;
		c_15.rgba._3_1_ = uVar55;
		c_15.rgba._2_1_ = uVar41;
		c_15.rgba._1_1_ = uVar27;
		c_15.rgba._0_1_ = uVar13;
		c_15.r = 0;
		c_15.g = 0;
		c_15.b = 0;
		c_15.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2,by,0x10,2,c_15,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar14 = (pWVar68.Mask2).r;
		uVar28 = (pWVar68.Mask2).g;
		uVar42 = (pWVar68.Mask2).b;
		uVar56 = (pWVar68.Mask2).a;
		c_16.rgba._3_1_ = uVar56;
		c_16.rgba._2_1_ = uVar42;
		c_16.rgba._1_1_ = uVar28;
		c_16.rgba._0_1_ = uVar14;
		c_16.r = 0;
		c_16.g = 0;
		c_16.b = 0;
		c_16.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 3,by + 0x12,10,3,c_16,in_x6);
		iVar3 = bx + iVar1 * 2;
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar15 = (pWVar68.White).r;
		uVar29 = (pWVar68.White).g;
		uVar43 = (pWVar68.White).b;
		uVar57 = (pWVar68.White).a;
		c_17.rgba._3_1_ = uVar57;
		c_17.rgba._2_1_ = uVar43;
		c_17.rgba._1_1_ = uVar29;
		c_17.rgba._0_1_ = uVar15;
		c_17.r = 0;
		c_17.g = 0;
		c_17.b = 0;
		c_17.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar3 + 2,by + 0x15,0xc,0xd,c_17,in_x6);
		c_18.r = 0;
		c_18.g = 0;
		c_18.b = 0;
		c_18.a = 0;
		c_18.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar3 + 2,by + 0x15,3,0xd,c_18,in_x6);
		iVar1 = iVar3 + 5;
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar16 = (pWVar68.Grey).r;
		uVar30 = (pWVar68.Grey).g;
		uVar44 = (pWVar68.Grey).b;
		uVar58 = (pWVar68.Grey).a;
		c_19.rgba._3_1_ = uVar58;
		c_19.rgba._2_1_ = uVar44;
		c_19.rgba._1_1_ = uVar30;
		c_19.rgba._0_1_ = uVar16;
		c_19.r = 0;
		c_19.g = 0;
		c_19.b = 0;
		c_19.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,by + 0x1b,9,4,c_19,in_x6);
		pMVar66 = 0x1;
		c_20.r = 0;
		c_20.g = 0;
		c_20.b = 0;
		c_20.a = 0;
		c_20.rgba = (Wardraft_Loading_LoadingScreen.Mask1).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,by + 0x1b,9,1,c_20,in_x6);
		c_06.r = 0;
		c_06.g = 0;
		c_06.b = 0;
		c_06.a = 0;
		c_06.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar3 + 9,by + 0x1d,c_06,pMVar66);
		c_07.r = 0;
		c_07.g = 0;
		c_07.b = 0;
		c_07.a = 0;
		c_07.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar3 + 9,by + 0x1c,c_07,pMVar66);
		c_08.r = 0;
		c_08.g = 0;
		c_08.b = 0;
		c_08.a = 0;
		c_08.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar3 + 0xc,by + 0x1d,c_08,pMVar66);
		c_09.r = 0;
		c_09.g = 0;
		c_09.b = 0;
		c_09.a = 0;
		c_09.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar3 + 0xc,by + 0x1c,c_09,pMVar66);
		pMVar66 = 0x9;
		c_21.r = 0;
		c_21.g = 0;
		c_21.b = 0;
		c_21.a = 0;
		c_21.rgba = (Wardraft_Loading_LoadingScreen.Grey).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,by + 0x21,9,1,c_21,in_x6);
		iVar1 = by + 0x10;
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		UVar79.x = (float)(iVar2 + 4);
		uVar17 = (pWVar68.Mask2).r;
		uVar31 = (pWVar68.Mask2).g;
		uVar45 = (pWVar68.Mask2).b;
		uVar59 = (pWVar68.Mask2).a;
		c_00.rgba._3_1_ = uVar59;
		c_00.rgba._2_1_ = uVar45;
		c_00.rgba._1_1_ = uVar31;
		c_00.rgba._0_1_ = uVar17;
		c_00.r = 0;
		c_00.g = 0;
		c_00.b = 0;
		c_00.a = 0;
		shade_00.r = 0;
		shade_00.g = 0;
		shade_00.b = 0;
		shade_00.a = 0;
		shade_00.rgba = (pWVar68.Black).rgba;
		UVar79.y = (float)iVar1;
		UVar79 = Wardraft_Loading_LoadingScreen.Limb(this,UVar79,-100.0,8.0,4.0,c_00,shade_00,pMVar66);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar18 = (pWVar68.Mask1).r;
		uVar32 = (pWVar68.Mask1).g;
		uVar46 = (pWVar68.Mask1).b;
		uVar60 = (pWVar68.Mask1).a;
		c_01.rgba._3_1_ = uVar60;
		c_01.rgba._2_1_ = uVar46;
		c_01.rgba._1_1_ = uVar32;
		c_01.rgba._0_1_ = uVar18;
		c_01.r = 0;
		c_01.g = 0;
		c_01.b = 0;
		c_01.a = 0;
		uVar19 = (pWVar68.Mask2).r;
		uVar33 = (pWVar68.Mask2).g;
		uVar47 = (pWVar68.Mask2).b;
		uVar61 = (pWVar68.Mask2).a;
		shade_01.rgba._3_1_ = uVar61;
		shade_01.rgba._2_1_ = uVar47;
		shade_01.rgba._1_1_ = uVar33;
		shade_01.rgba._0_1_ = uVar19;
		shade_01.r = 0;
		shade_01.g = 0;
		shade_01.b = 0;
		shade_01.a = 0;
		UVar79 = Wardraft_Loading_LoadingScreen.Limb(this,UVar79,-20.0,7.0,3.5,c_01,shade_01,pMVar66);
		fVar75 = UVar79.y;
		fVar74 = UVar79.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)fVar74;
		dVar71 = (double)func_0x05699b50(dVar76,&dStack_98);
		if (0.0 <= fVar74) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_028614fc;
			}
			dVar76 = (double)(long)(dVar76 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_028614fc:
			dVar76 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar76 = dStack_98 + dVar71;
			}
		}
		else {
			dVar76 = (double)(long)(dVar76 + -0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar77 = (double)fVar75;
		dVar71 = (double)func_0x05699b50(dVar77,&dStack_98);
		if (0.0 <= fVar75) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_02861598;
			}
			dVar77 = (double)(long)(dVar77 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_02861598:
			dVar77 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar77 = dStack_98 + dVar71;
			}
		}
		else {
			dVar77 = (double)(long)(dVar77 + -0.5);
		}
		c_22.r = 0;
		c_22.g = 0;
		c_22.b = 0;
		c_22.a = 0;
		c_22.rgba = (Wardraft_Loading_LoadingScreen.Mask2).rgba;
		iVar3 = 0x7fffffff;
		if (dVar76 != INFINITY) {
			iVar3 = (int)dVar76 + -1;
		}
		iVar4 = 0x7fffffff;
		if (dVar77 != INFINITY) {
			iVar4 = (int)dVar77 + -1;
		}
		pMVar66 = 0x2;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar3,iVar4,2,3,c_22,in_x6);
		p.x = fVar74 + 1.5;
		p.y = fVar75 + 0.0;
		Wardraft_Loading_LoadingScreen.Hand(this,p,false,1,pMVar66);
		iVar2 = iVar2 + 0xb;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)iVar2;
		dVar71 = (double)func_0x05699b50(dVar76,&dStack_98);
		if (iVar2 < 0) {
			if (dVar71 == -0.5) {
				dVar71 = -1.0;
				goto LAB_02861698;
			}
			dVar76 = (double)(long)(dVar76 + -0.5);
		}
		else if (dVar71 == 0.5) {
			dVar71 = 1.0;
		LAB_02861698:
			dVar76 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar76 = dStack_98 + dVar71;
			}
		}
		else {
			dVar76 = (double)(long)(dVar76 + 0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar77 = (double)iVar1;
		dVar71 = (double)func_0x05699b50(dVar77,&dStack_98);
		if (iVar1 < 0) {
			if (dVar71 == -0.5) {
				dVar71 = -1.0;
				goto LAB_02861730;
			}
			dVar77 = (double)(long)(dVar77 + -0.5);
		}
		else if (dVar71 == 0.5) {
			dVar71 = 1.0;
		LAB_02861730:
			dVar77 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar77 = dStack_98 + dVar71;
			}
		}
		else {
			dVar77 = (double)(long)(dVar77 + 0.5);
		}
		c_23.r = 0;
		c_23.g = 0;
		c_23.b = 0;
		c_23.a = 0;
		c_23.rgba = (Wardraft_Loading_LoadingScreen.Mask2).rgba;
		iVar3 = 0x7ffffffe;
		if (dVar76 != INFINITY) {
			iVar3 = (int)dVar76 + -2;
		}
		iVar4 = 0x7ffffffe;
		if (dVar77 != INFINITY) {
			iVar4 = (int)dVar77 + -2;
		}
		pMVar66 = 0x5;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar3,iVar4,5,5,c_23,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar5 = (pWVar68.Mask1).r;
		uVar6 = (pWVar68.Mask1).g;
		uVar7 = (pWVar68.Mask1).b;
		uVar8 = (pWVar68.Mask1).a;
		shade.rgba._3_1_ = uVar8;
		shade.rgba._2_1_ = uVar7;
		shade.rgba._1_1_ = uVar6;
		shade.rgba._0_1_ = uVar5;
		shade.r = 0;
		shade.g = 0;
		shade.b = 0;
		shade.a = 0;
		c.r = 0;
		c.g = 0;
		c.b = 0;
		c.a = 0;
		c.rgba = (pWVar68.Mask2).rgba;
		p_00.y = (float)iVar1;
		p_00.x = (float)iVar2;
		UVar79 = Wardraft_Loading_LoadingScreen.Limb(this,p_00,fVar69,9.0,4.5,c,shade,pMVar66);
		fVar75 = UVar79.y;
		fVar74 = UVar79.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)fVar74;
		dVar71 = (double)func_0x05699b50(dVar76,&dStack_98);
		if (0.0 <= fVar74) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_0286183c;
			}
			dVar76 = (double)(long)(dVar76 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_0286183c:
			dVar76 = dStack_98;
			if (((long)dStack_98 & 1U) != 0) {
				dVar76 = dStack_98 + dVar71;
			}
		}
		else {
			dVar76 = (double)(long)(dVar76 + -0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar77 = (double)fVar75;
		dVar71 = (double)func_0x05699b50(dVar77,&dStack_98);
		if (0.0 <= fVar75) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_028618d8;
			}
			dStack_98 = (double)(long)(dVar77 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_028618d8:
			if (((long)dStack_98 & 1U) != 0) {
				dStack_98 = dStack_98 + dVar71;
			}
		}
		else {
			dStack_98 = (double)(long)(dVar77 + -0.5);
		}
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar20 = (pWVar68.Mask1).r;
		uVar34 = (pWVar68.Mask1).g;
		uVar48 = (pWVar68.Mask1).b;
		uVar62 = (pWVar68.Mask1).a;
		c_24.rgba._3_1_ = uVar62;
		c_24.rgba._2_1_ = uVar48;
		c_24.rgba._1_1_ = uVar34;
		c_24.rgba._0_1_ = uVar20;
		c_24.r = 0;
		c_24.g = 0;
		c_24.b = 0;
		c_24.a = 0;
		iVar1 = 0x7fffffff;
		if (dVar76 != INFINITY) {
			iVar1 = (int)dVar76 + -1;
		}
		iVar2 = 0x7fffffff;
		if (dStack_98 != INFINITY) {
			iVar2 = (int)dStack_98 + -1;
		}
		pMVar66 = 0x3;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,iVar2,3,3,c_24,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar21 = (pWVar68.Mask1).r;
		uVar35 = (pWVar68.Mask1).g;
		uVar49 = (pWVar68.Mask1).b;
		uVar63 = (pWVar68.Mask1).a;
		c_02.rgba._3_1_ = uVar63;
		c_02.rgba._2_1_ = uVar49;
		c_02.rgba._1_1_ = uVar35;
		c_02.rgba._0_1_ = uVar21;
		c_02.r = 0;
		c_02.g = 0;
		c_02.b = 0;
		c_02.a = 0;
		uVar22 = (pWVar68.Mask2).r;
		uVar36 = (pWVar68.Mask2).g;
		uVar50 = (pWVar68.Mask2).b;
		uVar64 = (pWVar68.Mask2).a;
		shade_02.rgba._3_1_ = uVar64;
		shade_02.rgba._2_1_ = uVar50;
		shade_02.rgba._1_1_ = uVar36;
		shade_02.rgba._0_1_ = uVar22;
		shade_02.r = 0;
		shade_02.g = 0;
		shade_02.b = 0;
		shade_02.a = 0;
		UVar79 = Wardraft_Loading_LoadingScreen.Limb(this,UVar79,fVar78 + fVar69,8.0,4.0,c_02,shade_02,pMVar66);
		fVar73 = UVar79.y;
		fVar70 = UVar79.x;
		fVar74 = fVar70 - fVar74;
		fVar75 = fVar73 - fVar75;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar72 = SQRT(fVar74 * fVar74 + fVar75 * fVar75);
		if (fVar72 <= 1e-05) {
			fVar74 = (UnityEngine_Vector2.zeroVector).x;
			fVar75 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar74 = fVar74 / fVar72;
			fVar75 = fVar75 / fVar72;
		}
		p_01.x = fVar70 - fVar74 * 1.5;
		p_01.y = fVar73 - fVar75 * 1.5;
		c_03.r = 0;
		c_03.g = 0;
		c_03.b = 0;
		c_03.a = 0;
		c_03.rgba = (Wardraft_Loading_LoadingScreen.Mask2).rgba;
		Wardraft_Loading_LoadingScreen.Limb(this,p_01,fVar78 + fVar69,2.0,4.5,c_03,c_03,pMVar66);
		fVar70 = fVar70 + fVar74 * 1.5;
		fVar73 = fVar73 + fVar75 * 1.5;
		handPos.x = fVar70;
		handPos.y = fVar73;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)fVar70;
		dVar71 = (double)func_0x05699b50(dVar76,&stack0xffffffffffffff98);
		if (0.0 <= fVar70) {
			if (dVar71 == 0.5) {
				dVar71 = 1.0;
				goto LAB_02860d48;
			}
			dVar76 = (double)(long)(dVar76 + 0.5);
		}
		else if (dVar71 == -0.5) {
			dVar71 = -1.0;
		LAB_02860d48:
			dVar76 = unaff_d8;
			if (((long)unaff_d8 & 1U) != 0) {
				dVar76 = unaff_d8 + dVar71;
			}
		}
		else {
			dVar76 = (double)(long)(dVar76 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dVar76 != INFINITY) {
			iVar1 = (int)dVar76;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar76 = (double)fVar73;
		dVar71 = (double)func_0x05699b50(dVar76,&stack0xffffffffffffff98);
		if (0.0 <= fVar73) {
			if (dVar71 != 0.5) {
				unaff_d8 = (double)(long)(dVar76 + 0.5);
				goto LAB_02860e28;
			}
			dVar71 = 1.0;
		}
		else {
			if (dVar71 != -0.5) {
				unaff_d8 = (double)(long)(dVar76 + -0.5);
				goto LAB_02860e28;
			}
			dVar71 = -1.0;
		}
		if (((long)unaff_d8 & 1U) != 0) {
			unaff_d8 = unaff_d8 + dVar71;
		}
		LAB_02860e28:
		iVar2 = -0x80000000;
		if (unaff_d8 != INFINITY) {
			iVar2 = (int)unaff_d8;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = iVar2 + -1;
		c_10.r = 0;
		c_10.g = 0;
		c_10.b = 0;
		c_10.a = 0;
		c_10.rgba = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		pMVar66 = 0x3;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1 + -1,iVar3,3,3,c_10,in_x6);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar9 = (pWVar68.Jacket).r;
		uVar23 = (pWVar68.Jacket).g;
		uVar37 = (pWVar68.Jacket).b;
		uVar51 = (pWVar68.Jacket).a;
		c_04.rgba._3_1_ = uVar51;
		c_04.rgba._2_1_ = uVar37;
		c_04.rgba._1_1_ = uVar23;
		c_04.rgba._0_1_ = uVar9;
		c_04.r = 0;
		c_04.g = 0;
		c_04.b = 0;
		c_04.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,iVar1 + -1,iVar3,c_04,pMVar66);
		pWVar68 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar10 = (pWVar68.Jacket).r;
		uVar24 = (pWVar68.Jacket).g;
		uVar38 = (pWVar68.Jacket).b;
		uVar52 = (pWVar68.Jacket).a;
		c_05.rgba._3_1_ = uVar52;
		c_05.rgba._2_1_ = uVar38;
		c_05.rgba._1_1_ = uVar24;
		c_05.rgba._0_1_ = uVar10;
		c_05.r = 0;
		c_05.g = 0;
		c_05.b = 0;
		c_05.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,iVar1,iVar3,c_05,pMVar66);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((iVar1 + 2U < 200) && (iVar2 + 1U < 0x78)) {
			pUVar67 = this.px;
			uVar65 = iVar1 + 2U + (iVar2 + 1U) * 200;
			(&pUVar67[0].rgba)[uVar65] = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		}
		return;
	}

	private void Enemy(float t, float prog, int bx, int by)
	{
		int iVar1;
		int x;
		int x_00;
		int y;
		int iVar2;
		int iVar3;
		undefined1 uVar4;
		undefined1 uVar5;
		undefined1 uVar6;
		undefined1 uVar7;
		UnityEngine_Color32_o c;
		UnityEngine_Color32_o shade;
		undefined1 uVar8;
		undefined1 uVar9;
		undefined1 uVar10;
		undefined1 uVar11;
		UnityEngine_Color32_o shade_00;
		UnityEngine_Color32_o c_00;
		undefined1 uVar12;
		undefined1 uVar13;
		undefined1 uVar14;
		undefined1 uVar15;
		undefined1 uVar16;
		undefined1 uVar17;
		undefined1 uVar18;
		undefined1 uVar19;
		undefined1 uVar20;
		undefined1 uVar21;
		undefined1 uVar22;
		undefined1 uVar23;
		undefined1 uVar24;
		undefined1 uVar25;
		undefined1 uVar26;
		undefined1 uVar27;
		undefined1 uVar28;
		undefined1 uVar29;
		undefined1 uVar30;
		undefined1 uVar31;
		undefined1 uVar32;
		undefined1 uVar33;
		undefined1 uVar34;
		undefined1 uVar35;
		undefined1 uVar36;
		undefined1 uVar37;
		undefined1 uVar38;
		undefined1 uVar39;
		undefined1 uVar40;
		undefined1 uVar41;
		undefined1 uVar42;
		undefined1 uVar43;
		undefined1 uVar44;
		undefined1 uVar45;
		undefined1 uVar46;
		undefined1 uVar47;
		undefined1 uVar48;
		undefined1 uVar49;
		undefined1 uVar50;
		undefined1 uVar51;
		undefined1 uVar52;
		undefined1 uVar53;
		undefined1 uVar54;
		undefined1 uVar55;
		undefined1 uVar56;
		undefined1 uVar57;
		undefined1 uVar58;
		undefined1 uVar59;
		undefined1 uVar60;
		undefined1 uVar61;
		undefined1 uVar62;
		undefined1 uVar63;
		undefined1 uVar64;
		undefined1 uVar65;
		undefined1 uVar66;
		undefined1 uVar67;
		undefined1 uVar68;
		undefined1 uVar69;
		undefined1 uVar70;
		undefined1 uVar71;
		uint uVar72;
		UnityEngine_Color32_o c_01;
		UnityEngine_Color32_o c_02;
		UnityEngine_Color32_o shade_01;
		UnityEngine_Color32_o shade_02;
		UnityEngine_Color32_o c_03;
		UnityEngine_Color32_o c_04;
		UnityEngine_Color32_o c_05;
		UnityEngine_Color32_o c_06;
		UnityEngine_Color32_o c_07;
		UnityEngine_Color32_o c_08;
		UnityEngine_Color32_o c_09;
		UnityEngine_Color32_o c_10;
		UnityEngine_Color32_o c_11;
		UnityEngine_Color32_o c_12;
		UnityEngine_Color32_o c_13;
		MethodInfo *pMVar73;
		UnityEngine_Color32_o c_14;
		UnityEngine_Color32_o c_15;
		UnityEngine_Color32_o c_16;
		UnityEngine_Color32_o c_17;
		UnityEngine_Color32_o c_18;
		UnityEngine_Color32_o c_19;
		UnityEngine_Color32_o c_20;
		UnityEngine_Color32_o c_21;
		UnityEngine_Color32_o c_22;
		UnityEngine_Color32_o c_23;
		UnityEngine_Color32_o c_24;
		UnityEngine_Color32_o c_25;
		UnityEngine_Color32_o c_26;
		MethodInfo *in_x6;
		UnityEngine_Color32_array *pUVar74;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar75;
		float fVar76;
		double dVar77;
		float fVar78;
		double unaff_d8;
		double dVar79;
		float fVar80;
		UnityEngine_Vector2_o UVar81;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o p_00;
		UnityEngine_Vector2_o p_01;
		UnityEngine_Vector2_o p_02;
		double dStack_88;

		fVar76 = prog * prog;
		if (1.0 < fVar76) {
			fVar76 = 1.0;
		}
		fVar78 = prog * 20.0 + 14.0;
		if (prog < 0.0) {
			fVar78 = 14.0;
		}
		fVar80 = fVar76 * 1.9000001 + 0.3;
		fVar76 = (float)func_0x05699af0(fVar78 * t);
		fVar76 = fVar80 * fVar76;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar79 = (double)fVar76;
		dVar77 = (double)func_0x05699b50(dVar79,&dStack_88);
		if (0.0 <= fVar76) {
			if (dVar77 == 0.5) {
				dVar77 = 1.0;
				goto LAB_02861bec;
			}
			dVar79 = (double)(long)(dVar79 + 0.5);
		}
		else if (dVar77 == -0.5) {
			dVar77 = -1.0;
		LAB_02861bec:
			dVar79 = dStack_88;
			if (((long)dStack_88 & 1U) != 0) {
				dVar79 = dStack_88 + dVar77;
			}
		}
		else {
			dVar79 = (double)(long)(dVar79 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dVar79 != INFINITY) {
			iVar2 = (int)dVar79;
		}
		fVar76 = (float)func_0x05699af0(fVar78 * t * 1.37 + 1.1);
		fVar76 = fVar80 * fVar76 * 0.5;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar79 = (double)fVar76;
		dVar77 = (double)func_0x05699b50(dVar79,&dStack_88);
		if (0.0 <= fVar76) {
			if (dVar77 == 0.5) {
				dVar77 = 1.0;
				goto LAB_02861ccc;
			}
			dStack_88 = (double)(long)(dVar79 + 0.5);
		}
		else if (dVar77 == -0.5) {
			dVar77 = -1.0;
		LAB_02861ccc:
			if (((long)dStack_88 & 1U) != 0) {
				dStack_88 = dStack_88 + dVar77;
			}
		}
		else {
			dStack_88 = (double)(long)(dVar79 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_88 != INFINITY) {
			iVar3 = (int)dStack_88;
		}
		iVar2 = iVar2 + bx;
		iVar3 = iVar3 + by;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar14 = (pWVar75.Skin).r;
		uVar29 = (pWVar75.Skin).g;
		uVar44 = (pWVar75.Skin).b;
		uVar59 = (pWVar75.Skin).a;
		c_15.rgba._3_1_ = uVar59;
		c_15.rgba._2_1_ = uVar44;
		c_15.rgba._1_1_ = uVar29;
		c_15.rgba._0_1_ = uVar14;
		c_15.r = 0;
		c_15.g = 0;
		c_15.b = 0;
		c_15.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2,iVar3,0x10,0x14,c_15,in_x6);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar15 = (pWVar75.SkinDk).r;
		uVar30 = (pWVar75.SkinDk).g;
		uVar45 = (pWVar75.SkinDk).b;
		uVar60 = (pWVar75.SkinDk).a;
		c_16.rgba._3_1_ = uVar60;
		c_16.rgba._2_1_ = uVar45;
		c_16.rgba._1_1_ = uVar30;
		c_16.rgba._0_1_ = uVar15;
		c_16.r = 0;
		c_16.g = 0;
		c_16.b = 0;
		c_16.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 0xd,iVar3,3,0x14,c_16,in_x6);
		c_17.r = 0;
		c_17.g = 0;
		c_17.b = 0;
		c_17.a = 0;
		c_17.rgba = (Wardraft_Loading_LoadingScreen.SkinDk).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 1,iVar3 + 2,3,0x11,c_17,in_x6);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar16 = (pWVar75.SkinDk).r;
		uVar31 = (pWVar75.SkinDk).g;
		uVar46 = (pWVar75.SkinDk).b;
		uVar61 = (pWVar75.SkinDk).a;
		c_18.rgba._3_1_ = uVar61;
		c_18.rgba._2_1_ = uVar46;
		c_18.rgba._1_1_ = uVar31;
		c_18.rgba._0_1_ = uVar16;
		c_18.r = 0;
		c_18.g = 0;
		c_18.b = 0;
		c_18.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 8,iVar3,1,0x12,c_18,in_x6);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar17 = (pWVar75.SkinDk).r;
		uVar32 = (pWVar75.SkinDk).g;
		uVar47 = (pWVar75.SkinDk).b;
		uVar62 = (pWVar75.SkinDk).a;
		c_19.rgba._3_1_ = uVar62;
		c_19.rgba._2_1_ = uVar47;
		c_19.rgba._1_1_ = uVar32;
		c_19.rgba._0_1_ = uVar17;
		c_19.r = 0;
		c_19.g = 0;
		c_19.b = 0;
		c_19.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2,iVar3,0x10,2,c_19,in_x6);
		iVar1 = iVar2 + 3;
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar18 = (pWVar75.SkinDk).r;
		uVar33 = (pWVar75.SkinDk).g;
		uVar48 = (pWVar75.SkinDk).b;
		uVar63 = (pWVar75.SkinDk).a;
		c_20.rgba._3_1_ = uVar63;
		c_20.rgba._2_1_ = uVar48;
		c_20.rgba._1_1_ = uVar33;
		c_20.rgba._0_1_ = uVar18;
		c_20.r = 0;
		c_20.g = 0;
		c_20.b = 0;
		c_20.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,iVar3 + 0x12,10,3,c_20,in_x6);
		x = iVar2 + 2;
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar19 = (pWVar75.White).r;
		uVar34 = (pWVar75.White).g;
		uVar49 = (pWVar75.White).b;
		uVar64 = (pWVar75.White).a;
		c_21.rgba._3_1_ = uVar64;
		c_21.rgba._2_1_ = uVar49;
		c_21.rgba._1_1_ = uVar34;
		c_21.rgba._0_1_ = uVar19;
		c_21.r = 0;
		c_21.g = 0;
		c_21.b = 0;
		c_21.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,x,iVar3 + 0x15,0xc,0xd,c_21,in_x6);
		c_22.r = 0;
		c_22.g = 0;
		c_22.b = 0;
		c_22.a = 0;
		c_22.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + 0xb,iVar3 + 0x15,3,0xd,c_22,in_x6);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar20 = (pWVar75.Grey).r;
		uVar35 = (pWVar75.Grey).g;
		uVar50 = (pWVar75.Grey).b;
		uVar65 = (pWVar75.Grey).a;
		c_23.rgba._3_1_ = uVar65;
		c_23.rgba._2_1_ = uVar50;
		c_23.rgba._1_1_ = uVar35;
		c_23.rgba._0_1_ = uVar20;
		c_23.r = 0;
		c_23.g = 0;
		c_23.b = 0;
		c_23.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,x,iVar3 + 0x1a,10,5,c_23,in_x6);
		pMVar73 = 0x3;
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar21 = (pWVar75.Black).r;
		uVar36 = (pWVar75.Black).g;
		uVar51 = (pWVar75.Black).b;
		uVar66 = (pWVar75.Black).a;
		c_24.rgba._3_1_ = uVar66;
		c_24.rgba._2_1_ = uVar51;
		c_24.rgba._1_1_ = uVar36;
		c_24.rgba._0_1_ = uVar21;
		c_24.r = 0;
		c_24.g = 0;
		c_24.b = 0;
		c_24.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar1,iVar3 + 0x1b,3,3,c_24,in_x6);
		c_05.r = 0;
		c_05.g = 0;
		c_05.b = 0;
		c_05.a = 0;
		c_05.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar1,iVar3 + 0x1c,c_05,pMVar73);
		x_00 = iVar2 + 7;
		pMVar73 = 0x3;
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar22 = (pWVar75.Black).r;
		uVar37 = (pWVar75.Black).g;
		uVar52 = (pWVar75.Black).b;
		uVar67 = (pWVar75.Black).a;
		c_25.rgba._3_1_ = uVar67;
		c_25.rgba._2_1_ = uVar52;
		c_25.rgba._1_1_ = uVar37;
		c_25.rgba._0_1_ = uVar22;
		c_25.r = 0;
		c_25.g = 0;
		c_25.b = 0;
		c_25.a = 0;
		Wardraft_Loading_LoadingScreen.Rect(this,x_00,iVar3 + 0x1b,3,3,c_25,in_x6);
		c_06.r = 0;
		c_06.g = 0;
		c_06.b = 0;
		c_06.a = 0;
		c_06.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,x_00,iVar3 + 0x1c,c_06,pMVar73);
		y = iVar3 + 0x20;
		c_07.r = 0;
		c_07.g = 0;
		c_07.b = 0;
		c_07.a = 0;
		c_07.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar1,y,c_07,pMVar73);
		c_08.r = 0;
		c_08.g = 0;
		c_08.b = 0;
		c_08.a = 0;
		c_08.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2 + 4,y,c_08,pMVar73);
		c_09.r = 0;
		c_09.g = 0;
		c_09.b = 0;
		c_09.a = 0;
		c_09.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2 + 5,iVar3 + 0x1f,c_09,pMVar73);
		c_10.r = 0;
		c_10.g = 0;
		c_10.b = 0;
		c_10.a = 0;
		c_10.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,x_00,iVar3 + 0x1f,c_10,pMVar73);
		c_11.r = 0;
		c_11.g = 0;
		c_11.b = 0;
		c_11.a = 0;
		c_11.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2 + 8,y,c_11,pMVar73);
		c_12.r = 0;
		c_12.g = 0;
		c_12.b = 0;
		c_12.a = 0;
		c_12.rgba = (Wardraft_Loading_LoadingScreen.Black).rgba;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2 + 9,y,c_12,pMVar73);
		fVar76 = (float)FUN_05699b10(t * 6.0,0x40800000);
		c_13.r = 0;
		c_13.g = 0;
		c_13.b = 0;
		c_13.a = 0;
		c_13.rgba = (Wardraft_Loading_LoadingScreen.JacketHi).rgba;
		iVar1 = -0x7fffffe2;
		if (fVar76 != INFINITY) {
			iVar1 = 0x1e - (int)fVar76;
		}
		Wardraft_Loading_LoadingScreen.Px(this,iVar2,iVar1 + iVar3 + 2,c_13,pMVar73);
		pMVar73 = 0x2;
		c_26.r = 0;
		c_26.g = 0;
		c_26.b = 0;
		c_26.a = 0;
		c_26.rgba = (Wardraft_Loading_LoadingScreen.JacketHi).rgba;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + -1,iVar1 + iVar3,2,2,c_26,in_x6);
		UVar81.x = (float)x;
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		c.r = 0;
		c.g = 0;
		c.b = 0;
		c.a = 0;
		c.rgba = (pWVar75.SkinDk).rgba;
		uVar8 = (pWVar75.SkinDk).r;
		uVar9 = (pWVar75.SkinDk).g;
		uVar10 = (pWVar75.SkinDk).b;
		uVar11 = (pWVar75.SkinDk).a;
		shade_00.rgba._3_1_ = uVar11;
		shade_00.rgba._2_1_ = uVar10;
		shade_00.rgba._1_1_ = uVar9;
		shade_00.rgba._0_1_ = uVar8;
		shade_00.r = 0;
		shade_00.g = 0;
		shade_00.b = 0;
		shade_00.a = 0;
		UVar81.y = (float)(iVar3 + 0x10);
		UVar81 = Wardraft_Loading_LoadingScreen.Limb(this,UVar81,205.0,8.0,4.0,c,shade_00,pMVar73);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar23 = (pWVar75.Skin).r;
		uVar38 = (pWVar75.Skin).g;
		uVar53 = (pWVar75.Skin).b;
		uVar68 = (pWVar75.Skin).a;
		c_01.rgba._3_1_ = uVar68;
		c_01.rgba._2_1_ = uVar53;
		c_01.rgba._1_1_ = uVar38;
		c_01.rgba._0_1_ = uVar23;
		c_01.r = 0;
		c_01.g = 0;
		c_01.b = 0;
		c_01.a = 0;
		uVar24 = (pWVar75.SkinDk).r;
		uVar39 = (pWVar75.SkinDk).g;
		uVar54 = (pWVar75.SkinDk).b;
		uVar69 = (pWVar75.SkinDk).a;
		shade_01.rgba._3_1_ = uVar69;
		shade_01.rgba._2_1_ = uVar54;
		shade_01.rgba._1_1_ = uVar39;
		shade_01.rgba._0_1_ = uVar24;
		shade_01.r = 0;
		shade_01.g = 0;
		shade_01.b = 0;
		shade_01.a = 0;
		p.x = UVar81.x;
		p.y = (float)((ulong)UVar81 >> 0x20);
		UVar81 = Wardraft_Loading_LoadingScreen.Limb(this,p,95.0,9.0,3.5,c_01,shade_01,pMVar73);
		p_00.x = UVar81.x + 0.0;
		p_00.y = UVar81.y + 1.5;
		Wardraft_Loading_LoadingScreen.Hand(this,p_00,true,-1,pMVar73);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar25 = (pWVar75.Skin).r;
		uVar40 = (pWVar75.Skin).g;
		uVar55 = (pWVar75.Skin).b;
		uVar70 = (pWVar75.Skin).a;
		c_02.rgba._3_1_ = uVar70;
		c_02.rgba._2_1_ = uVar55;
		c_02.rgba._1_1_ = uVar40;
		c_02.rgba._0_1_ = uVar25;
		c_02.r = 0;
		c_02.g = 0;
		c_02.b = 0;
		c_02.a = 0;
		uVar26 = (pWVar75.SkinDk).r;
		uVar41 = (pWVar75.SkinDk).g;
		uVar56 = (pWVar75.SkinDk).b;
		uVar71 = (pWVar75.SkinDk).a;
		shade_02.rgba._3_1_ = uVar71;
		shade_02.rgba._2_1_ = uVar56;
		shade_02.rgba._1_1_ = uVar41;
		shade_02.rgba._0_1_ = uVar26;
		shade_02.r = 0;
		shade_02.g = 0;
		shade_02.b = 0;
		shade_02.a = 0;
		p_01.y = (float)(iVar3 + 0x10);
		p_01.x = (float)(iVar2 + 0xd);
		UVar81 = Wardraft_Loading_LoadingScreen.Limb(this,p_01,-25.0,8.0,4.0,c_02,shade_02,pMVar73);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar4 = (pWVar75.Skin).r;
		uVar5 = (pWVar75.Skin).g;
		uVar6 = (pWVar75.Skin).b;
		uVar7 = (pWVar75.Skin).a;
		shade.rgba._3_1_ = uVar7;
		shade.rgba._2_1_ = uVar6;
		shade.rgba._1_1_ = uVar5;
		shade.rgba._0_1_ = uVar4;
		shade.r = 0;
		shade.g = 0;
		shade.b = 0;
		shade.a = 0;
		c_00.r = 0;
		c_00.g = 0;
		c_00.b = 0;
		c_00.a = 0;
		c_00.rgba = (pWVar75.SkinDk).rgba;
		p_02.x = UVar81.x;
		p_02.y = (float)((ulong)UVar81 >> 0x20);
		UVar81 = Wardraft_Loading_LoadingScreen.Limb(this,p_02,85.0,9.0,3.5,c_00,shade,pMVar73);
		fVar76 = UVar81.x + 0.0;
		fVar78 = UVar81.y + 1.5;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar79 = (double)fVar76;
		dVar77 = (double)func_0x05699b50(dVar79,&stack0xffffffffffffff98);
		if (0.0 <= fVar76) {
			if (dVar77 == 0.5) {
				dVar77 = 1.0;
				goto LAB_02860d48;
			}
			dVar79 = (double)(long)(dVar79 + 0.5);
		}
		else if (dVar77 == -0.5) {
			dVar77 = -1.0;
		LAB_02860d48:
			dVar79 = unaff_d8;
			if (((long)unaff_d8 & 1U) != 0) {
				dVar79 = unaff_d8 + dVar77;
			}
		}
		else {
			dVar79 = (double)(long)(dVar79 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dVar79 != INFINITY) {
			iVar2 = (int)dVar79;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar79 = (double)fVar78;
		dVar77 = (double)func_0x05699b50(dVar79,&stack0xffffffffffffff98);
		if (0.0 <= fVar78) {
			if (dVar77 != 0.5) {
				unaff_d8 = (double)(long)(dVar79 + 0.5);
				goto LAB_02860e28;
			}
			dVar77 = 1.0;
		}
		else {
			if (dVar77 != -0.5) {
				unaff_d8 = (double)(long)(dVar79 + -0.5);
				goto LAB_02860e28;
			}
			dVar77 = -1.0;
		}
		if (((long)unaff_d8 & 1U) != 0) {
			unaff_d8 = unaff_d8 + dVar77;
		}
		LAB_02860e28:
		iVar3 = -0x80000000;
		if (unaff_d8 != INFINITY) {
			iVar3 = (int)unaff_d8;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = iVar3 + -1;
		c_14.r = 0;
		c_14.g = 0;
		c_14.b = 0;
		c_14.a = 0;
		c_14.rgba = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		pMVar73 = 0x3;
		Wardraft_Loading_LoadingScreen.Rect(this,iVar2 + -1,iVar1,3,3,c_14,in_x6);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar12 = (pWVar75.Jacket).r;
		uVar27 = (pWVar75.Jacket).g;
		uVar42 = (pWVar75.Jacket).b;
		uVar57 = (pWVar75.Jacket).a;
		c_03.rgba._3_1_ = uVar57;
		c_03.rgba._2_1_ = uVar42;
		c_03.rgba._1_1_ = uVar27;
		c_03.rgba._0_1_ = uVar12;
		c_03.r = 0;
		c_03.g = 0;
		c_03.b = 0;
		c_03.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2 + -1,iVar1,c_03,pMVar73);
		pWVar75 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar13 = (pWVar75.Jacket).r;
		uVar28 = (pWVar75.Jacket).g;
		uVar43 = (pWVar75.Jacket).b;
		uVar58 = (pWVar75.Jacket).a;
		c_04.rgba._3_1_ = uVar58;
		c_04.rgba._2_1_ = uVar43;
		c_04.rgba._1_1_ = uVar28;
		c_04.rgba._0_1_ = uVar13;
		c_04.r = 0;
		c_04.g = 0;
		c_04.b = 0;
		c_04.a = 0;
		Wardraft_Loading_LoadingScreen.Px(this,iVar2,iVar1,c_04,pMVar73);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((iVar2 + 2U < 200) && (iVar3 + 1U < 0x78)) {
			pUVar74 = this.px;
			uVar72 = iVar2 + 2U + (iVar3 + 1U) * 200;
			(&pUVar74[0].rgba)[uVar72] = (Wardraft_Loading_LoadingScreen.Jacket).rgba;
		}
		return;
	}

	private void Grenade(Vector2 c, int rot)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		ushort uVar7;
		System_String_o *__this_00;
		MethodInfo *in_x4;
		uint uVar8;
		ulong uVar9;
		long lVar10;
		UnityEngine_Color32_o UVar11;
		int iVar12;
		int index;
		ulong uVar13;
		int iVar14;
		int iVar15;
		double dVar16;
		double dVar17;
		double dVar18;
		double dVar19;
		double dStack_a8;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar11 = Wardraft_Loading_LoadingScreen.OliveHi;
		if (UVar11 != (UnityEngine_Color32_o)0x0) {
			uVar9 = *(ulong *)((long)UVar11 + 0x18);
			uVar8 = (uint)uVar9;
			if (uVar8 == 0) {
		LAB_0286258c:
				ThrowIndexOutOfRangeException();
			}
			if (*(long *)((long)UVar11 + 0x20) != 0) {
				if (0 < (int)uVar8) {
					iVar5 = *(int *)(*(long *)((long)UVar11 + 0x20) + 0x10);
					uVar2 = rot & 3;
					dVar18 = (double)c.x;
					dVar19 = (double)c.y;
					iVar3 = iVar5;
					if (iVar5 < 0) {
						iVar3 = iVar5 + 1;
					}
					uVar13 = 0;
					do {
						if (0 < iVar5) {
							index = 0;
							iVar6 = (uVar8 >> 1) - (int)uVar13;
							iVar14 = iVar3 >> 1;
							do {
								if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar11 = Wardraft_Loading_LoadingScreen.OliveHi;
								if (UVar11 == (UnityEngine_Color32_o)0x0) goto LAB_02862588;
								if (*(uint *)((long)UVar11 + 0x18) <= uVar13) goto LAB_0286258c;
								__this_00 = *(System_String_o **)((long)UVar11 + uVar13 * 8 + 0x20);
								if (__this_00 == null) goto LAB_02862588;
								uVar7 = System_String.get_Chars(__this_00,index);
								if (uVar7 < 100) {
									if (uVar7 != 0x2e) {
										if (uVar7 != 0x4f) {
											if (uVar7 != 0x54) goto LAB_02862390;
											goto LAB_0286233c;
										}
										if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										lVar10 = 0xd8;
										goto LAB_028623a8;
									}
								}
								else {
									if (uVar7 < 0x73) {
										if (uVar7 == 100) {
											if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											lVar10 = 0xf4;
										}
										else if (uVar7 == 0x6f) {
											if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											lVar10 = 0xf0;
										}
										else {
		LAB_02862390:
											if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											lVar10 = 0x100;
										}
									}
									else if (uVar7 == 0x73) {
		LAB_0286233c:
										if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										lVar10 = 0xf8;
									}
									else {
										if (uVar7 != 0x74) goto LAB_02862390;
										if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										lVar10 = 0xfc;
									}
		LAB_028623a8:
									UVar11.r = 0;
									UVar11.g = 0;
									UVar11.b = 0;
									UVar11.a = 0;
									UVar11.rgba = *(uint *)((long)&Wardraft_Loading_LoadingScreen_TypeInfo. static_fields._Instance_k__BackingField + lVar10);
									iVar1 = index - (iVar3 >> 1);
									iVar15 = iVar6;
									iVar12 = iVar1;
									if (((uVar2 != 0) && (iVar15 = -iVar6, iVar12 = iVar14, uVar2 != 2)) && (iVar15 = iVar14, iVar12 = iVar6, uVar2 != 1)) {
										iVar15 = iVar1;
										iVar12 = -iVar6;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar16 = (double)func_0x05699b50(dVar18,&dStack_a8);
									if (0.0 <= c.x) {
										dVar17 = (double)(long)(dVar18 + 0.5);
										if (dVar16 == 0.5) {
											dVar16 = 1.0;
											goto LAB_02862460;
										}
									}
									else {
										dVar17 = (double)(long)(dVar18 + -0.5);
										if (dVar16 == -0.5) {
											dVar16 = -1.0;
		LAB_02862460:
											dVar17 = dStack_a8;
											if (((long)dStack_a8 & 1U) != 0) {
												dVar17 = dStack_a8 + dVar16;
											}
										}
									}
									iVar1 = -0x80000000;
									if (dVar17 != INFINITY) {
										iVar1 = (int)dVar17;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar16 = (double)func_0x05699b50(dVar19,&dStack_a8);
									if (0.0 <= c.y) {
										dVar17 = (double)(long)(dVar19 + 0.5);
										if (dVar16 == 0.5) {
											dVar16 = 1.0;
											goto LAB_028624f8;
										}
									}
									else {
										dVar17 = (double)(long)(dVar19 + -0.5);
										if (dVar16 == -0.5) {
											dVar16 = -1.0;
		LAB_028624f8:
											dVar17 = dStack_a8;
											if (((long)dStack_a8 & 1U) != 0) {
												dVar17 = dStack_a8 + dVar16;
											}
										}
									}
									iVar4 = -0x80000000;
									if (dVar17 != INFINITY) {
										iVar4 = (int)dVar17;
									}
									Wardraft_Loading_LoadingScreen.Px(this,iVar1 + iVar12,iVar4 + iVar15,UVar11,in_x4);
								}
								index = index + 1;
								iVar14 = iVar14 + -1;
							} while (iVar5 != index);
						}
						uVar13 = uVar13 + 1;
					} while (uVar13 != (uVar9 & 0xffffffff));
				}
				return;
			}
		}
		LAB_02862588:
		ThrowNullReferenceException();
	}

	private void SeedChunks()
	{
		int iVar1;
		uint uVar2;
		undefined4 uVar3;
		System_Random_o *__this_00;
		uint uVar4;
		Wardraft_Loading_LoadingScreen_Chunk_array *pWVar5;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		double dVar11;
		double dVar12;
		float fVar13;
		float fStack_a8;
		float fStack_a4;

		iVar1 = UnityEngine_Time.get_frameCount();
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,iVar1 + 0x460);
		pWVar5 = this.chunks;
		if (pWVar5 != null) {
			lVar7 = 0;
			uVar8 = 0;
			do {
				if ((long)(int)pWVar5.Length <= (long)uVar8) {
					return;
				}
				if (__this_00 == null) break;
				dVar11 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
				fVar9 = (float)dVar11;
				fVar13 = fVar9;
				if (1.0 < fVar9) {
					fVar13 = 1.0;
				}
				fVar13 = (fVar13 * 140.0 + 20.0) * 0.017453292;
				if (fVar9 < 0.0) {
					fVar13 = 0.34906584;
				}
				dVar11 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
				fVar10 = (float)dVar11;
				fVar9 = fVar10;
				if (1.0 < fVar10) {
					fVar9 = 1.0;
				}
				uVar4 = (int)uVar8 + (int)((uVar8 & 0xffffffff) / 0xc) * -0xc;
				fVar9 = fVar9 * 55.0 + 30.0;
				if (fVar10 < 0.0) {
					fVar9 = 30.0;
				}
				if (uVar4 < 7) {
					uVar4 = (*(__this_00.klass.vtable)._6_Next.methodPtr) (__this_00,0x96,0xd7,(__this_00.klass.vtable)._6_Next.method);
					uVar2 = (*(__this_00.klass.vtable)._6_Next.methodPtr) (__this_00,0,0x14,(__this_00.klass.vtable)._6_Next.method);
					iVar1 = (*(__this_00.klass.vtable)._6_Next.methodPtr) (__this_00,0,0x12,(__this_00.klass.vtable)._6_Next.method);
					uVar4 = uVar4 & 0xff | (uVar2 & 0xff) << 8 | iVar1 << 0x10 | 0xff000000;
				}
				else if (uVar4 < 9) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
					uVar4._0_1_ = (pWVar6.White).r;
					uVar4._1_1_ = (pWVar6.White).g;
					uVar4._2_1_ = (pWVar6.White).b;
					uVar4._3_1_ = (pWVar6.White).a;
				}
				else if (uVar4 == 9) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
					uVar4._0_1_ = (pWVar6.Grey).r;
					uVar4._1_1_ = (pWVar6.Grey).g;
					uVar4._2_1_ = (pWVar6.Grey).b;
					uVar4._3_1_ = (pWVar6.Grey).a;
				}
				else if (uVar4 < 0xb) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
					uVar4._0_1_ = (pWVar6.Skin).r;
					uVar4._1_1_ = (pWVar6.Skin).g;
					uVar4._2_1_ = (pWVar6.Skin).b;
					uVar4._3_1_ = (pWVar6.Skin).a;
				}
				else {
					uVar4 = 0xff06086e;
				}
				pWVar5 = this.chunks;
				dVar11 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
				dVar12 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
				func_0x05699b70(fVar13,&fStack_a4,&fStack_a8);
				fVar10 = fStack_a4;
				fVar13 = fStack_a8;
				uVar3 = (*(__this_00.klass.vtable)._6_Next.methodPtr) (__this_00,1,4,(__this_00.klass.vtable)._6_Next.method);
				if (pWVar5 == null) break;
				*(uint *)((long)&pWVar5[0].c.rgba + lVar7) = uVar4;
				*(undefined4 *)(&pWVar5[0].c.r + lVar7) = uVar3;
				*(float *)((long)&pWVar5[0].v.x + lVar7) = fVar13 * fVar9;
				*(float *)((long)&pWVar5[0].v.y + lVar7) = fVar10 * fVar9;
				*(ulong *)((long)&pWVar5[0].p.x + lVar7) = CONCAT44((float)dVar12 * 10.0 + 58.0 + -5.0,(float)dVar11 * 8.0 + 182.0 + -4.0);
				pWVar5 = this.chunks;
				uVar8 = uVar8 + 1;
				lVar7 = lVar7 + 0x18;
			} while (pWVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void Draw(float t, float now)
	{
		UnityEngine_Color32_o c;
		undefined1 uVar1;
		undefined1 uVar2;
		undefined1 uVar3;
		undefined1 uVar4;
		undefined1 uVar5;
		undefined1 uVar6;
		undefined1 uVar7;
		undefined1 uVar8;
		undefined1 uVar9;
		undefined1 uVar10;
		undefined1 uVar11;
		undefined1 uVar12;
		undefined1 uVar13;
		undefined1 uVar14;
		undefined1 uVar15;
		undefined1 uVar16;
		undefined1 uVar17;
		undefined1 uVar18;
		undefined1 uVar19;
		undefined1 uVar20;
		undefined1 uVar21;
		undefined1 uVar22;
		undefined1 uVar23;
		undefined1 uVar24;
		undefined1 uVar25;
		undefined1 uVar26;
		undefined1 uVar27;
		undefined1 uVar28;
		undefined1 uVar29;
		undefined1 uVar30;
		undefined1 uVar31;
		undefined1 uVar32;
		int iVar33;
		bool bVar34;
		int iVar35;
		uint uVar36;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x2;
		System_String_array *pSVar37;
		UnityEngine_Vector2_o *handPos;
		UnityEngine_Color32_o c_00;
		MethodInfo *pMVar38;
		UnityEngine_Color32_o c_01;
		UnityEngine_Color32_o c_02;
		UnityEngine_Color32_o c_03;
		MethodInfo *method_00;
		uint uVar39;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar40;
		System_String_array *pSVar41;
		Wardraft_Loading_LoadingScreen_Chunk_array *pWVar42;
		UnityEngine_Color32_o c_04;
		UnityEngine_Color32_o c_05;
		UnityEngine_Color32_o c_06;
		UnityEngine_Color32_o c_07;
		UnityEngine_RenderTexture_o *pUVar43;
		UnityEngine_Texture_o *source;
		System_String_o *pSVar44;
		UnityEngine_Color32_o c_08;
		UnityEngine_Color32_array *pUVar45;
		int iVar46;
		ulong uVar47;
		long lVar48;
		int iVar49;
		double dVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		double dVar55;
		float fVar56;
		UnityEngine_Vector2_o c_09;
		int iStack_bc;
		UnityEngine_Vector2_o UStack_b8;
		Wardraft_Loading_LoadingScreen_Painter_o WStack_b0;
		double dStack_a8;

		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		iStack_bc = 0;
		pUVar45 = this.px;
		if (pUVar45 != null) {
			uVar47 = 0;
			do {
				uVar36 = (uint)pUVar45.Length;
				if ((long)(int)uVar36 <= (long)uVar47) {
					WStack_b0.s = this;
					func_0x026009b8(&WStack_b0,this);
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar35 = Wardraft_Loading_LoadingScreen.PixelFontWidth("WARDRAFT",3,in_x2);
					pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
					pMVar38 = 0x3;
					uVar1 = (pWVar40.Black).r;
					uVar9 = (pWVar40.Black).g;
					uVar17 = (pWVar40.Black).b;
					uVar25 = (pWVar40.Black).a;
					c_01.rgba._3_1_ = uVar25;
					c_01.rgba._2_1_ = uVar17;
					c_01.rgba._1_1_ = uVar9;
					c_01.rgba._0_1_ = uVar1;
					c_01.r = 0;
					c_01.g = 0;
					c_01.b = 0;
					c_01.a = 0;
					if (iVar35 < 0) {
						iVar35 = iVar35 + 1;
					}
					pSVar44 = "WARDRAFT";
					Wardraft_Loading_LoadingScreen_Painter.Text(&WStack_b0,100 - (iVar35 >> 1),0x72,"WARDRAFT",3,c_01);
					pSVar37 = this.wrapped;
					uVar36 = Wardraft_Loading_LoadingScreen.WrapLine(this,this.line,pSVar37,pSVar44);
					if ((int)uVar36 < 1) goto LAB_0285ec08;
					uVar47 = 0;
					uVar39 = 0x58;
					if (uVar36 != 1) {
						uVar39 = 0x59;
					}
					goto LAB_0285eb60;
				}
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
					uVar36 = (uint)pUVar45.Length;
					method = extraout_x1_00;
				}
				if (uVar36 <= uVar47) goto LAB_0285f52c;
				(&pUVar45[0].rgba)[uVar47] = (Wardraft_Loading_LoadingScreen.Black).rgba;
				pUVar45 = this.px;
				uVar47 = uVar47 + 1;
			} while (pUVar45 != null);
		}
		goto LAB_0285f528;
		while( true ) {
			if ((uint)pSVar41.Length <= uVar47) goto LAB_0285f52c;
			pSVar44 = pSVar41[uVar47];
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar35 = Wardraft_Loading_LoadingScreen.PixelFontWidth(pSVar44,1,pSVar37);
			pSVar37 = this.wrapped;
			if (iVar35 < 0) {
				iVar35 = iVar35 + 1;
			}
			if (pSVar37 == null) goto LAB_0285f528;
			if ((uint)pSVar37.Length <= uVar47) goto LAB_0285f52c;
			pSVar44 = pSVar37[uVar47];
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar38 = 0x1;
			c_02.r = 0;
			c_02.g = 0;
			c_02.b = 0;
			c_02.a = 0;
			c_02.rgba = (Wardraft_Loading_LoadingScreen.White).rgba;
			pSVar37 = (ulong)uVar39;
			Wardraft_Loading_LoadingScreen_Painter.Text(&WStack_b0,100 - (iVar35 >> 1),uVar39,pSVar44,1,c_02);
			uVar47 = uVar47 + 1;
			uVar39 = uVar39 - 9;
			if (uVar36 == uVar47) break;
		LAB_0285eb60:
			pSVar41 = this.wrapped;
			if (pSVar41 == null) goto LAB_0285f528;
		}
		LAB_0285ec08:
		fVar51 = this.shown;
		if (this.shown < 0.0) {
			fVar51 = 0.0;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		iVar35 = 0x14;
		uVar2 = (pWVar40.Black).r;
		uVar10 = (pWVar40.Black).g;
		uVar18 = (pWVar40.Black).b;
		uVar26 = (pWVar40.Black).a;
		c_04.rgba._3_1_ = uVar26;
		c_04.rgba._2_1_ = uVar18;
		c_04.rgba._1_1_ = uVar10;
		c_04.rgba._0_1_ = uVar2;
		c_04.r = 0;
		c_04.g = 0;
		c_04.b = 0;
		c_04.a = 0;
		do {
			Wardraft_Loading_LoadingScreen.Px(this,iVar35,0x1a,c_04,pMVar38);
			iVar35 = iVar35 + 1;
		} while (iVar35 != 0xb4);
		iVar35 = 0x14;
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar3 = (pWVar40.Black).r;
		uVar11 = (pWVar40.Black).g;
		uVar19 = (pWVar40.Black).b;
		uVar27 = (pWVar40.Black).a;
		c_05.rgba._3_1_ = uVar27;
		c_05.rgba._2_1_ = uVar19;
		c_05.rgba._1_1_ = uVar11;
		c_05.rgba._0_1_ = uVar3;
		c_05.r = 0;
		c_05.g = 0;
		c_05.b = 0;
		c_05.a = 0;
		do {
			Wardraft_Loading_LoadingScreen.Px(this,iVar35,0x21,c_05,pMVar38);
			iVar35 = iVar35 + 1;
		} while (iVar35 != 0xb4);
		iVar35 = 0x1a;
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar4 = (pWVar40.Black).r;
		uVar12 = (pWVar40.Black).g;
		uVar20 = (pWVar40.Black).b;
		uVar28 = (pWVar40.Black).a;
		c_06.rgba._3_1_ = uVar28;
		c_06.rgba._2_1_ = uVar20;
		c_06.rgba._1_1_ = uVar12;
		c_06.rgba._0_1_ = uVar4;
		c_06.r = 0;
		c_06.g = 0;
		c_06.b = 0;
		c_06.a = 0;
		do {
			Wardraft_Loading_LoadingScreen.Px(this,0x14,iVar35,c_06,pMVar38);
			iVar35 = iVar35 + 1;
		} while (iVar35 != 0x22);
		iVar35 = 0x1a;
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		uVar5 = (pWVar40.Black).r;
		uVar13 = (pWVar40.Black).g;
		uVar21 = (pWVar40.Black).b;
		uVar29 = (pWVar40.Black).a;
		c_07.rgba._3_1_ = uVar29;
		c_07.rgba._2_1_ = uVar21;
		c_07.rgba._1_1_ = uVar13;
		c_07.rgba._0_1_ = uVar5;
		c_07.r = 0;
		c_07.g = 0;
		c_07.b = 0;
		c_07.a = 0;
		do {
			Wardraft_Loading_LoadingScreen.Px(this,0xb3,iVar35,c_07,pMVar38);
			iVar35 = iVar35 + 1;
		} while (iVar35 != 0x22);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar55 = (double)(fVar51 * 156.0);
		dVar50 = (double)func_0x05699b50(dVar55,&dStack_a8);
		if (0.0 <= fVar51 * 156.0) {
			if (dVar50 == 0.5) {
				dVar50 = 1.0;
				goto LAB_0285ed78;
			}
			dVar55 = (double)(long)(dVar55 + 0.5);
		}
		else if (dVar50 == -0.5) {
			dVar50 = -1.0;
		LAB_0285ed78:
			dVar55 = dStack_a8;
			if (((long)dStack_a8 & 1U) != 0) {
				dVar55 = dStack_a8 + dVar50;
			}
		}
		else {
			dVar55 = (double)(long)(dVar55 + -0.5);
		}
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		iVar35 = 0x1c;
		uVar6 = (pWVar40.Black).r;
		uVar14 = (pWVar40.Black).g;
		uVar22 = (pWVar40.Black).b;
		uVar30 = (pWVar40.Black).a;
		c_08.rgba._3_1_ = uVar30;
		c_08.rgba._2_1_ = uVar22;
		c_08.rgba._1_1_ = uVar14;
		c_08.rgba._0_1_ = uVar6;
		c_08.r = 0;
		c_08.g = 0;
		c_08.b = 0;
		c_08.a = 0;
		iVar33 = -0x7fffffea;
		if (dVar55 != INFINITY) {
			iVar33 = (int)dVar55 + 0x16;
		}
		do {
			if (0x16 < iVar33) {
				iVar46 = 0x16;
				do {
					Wardraft_Loading_LoadingScreen.Px(this,iVar46,iVar35,c_08,pMVar38);
					iVar46 = iVar46 + 1;
				} while (iVar33 != iVar46);
			}
			iVar35 = iVar35 + 1;
		} while (iVar35 != 0x20);
		fVar53 = fVar51 * 100.0 + 0.0001;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_bc = -0x80000000;
		if ((float)(int)fVar53 != INFINITY) {
			iStack_bc = (int)fVar53;
		}
		pSVar44 = System_Int32.ToString((int)&iStack_bc);
		pMVar38 = 0x0;
		pSVar44 = System_String.Concat(pSVar44,"%");
		iVar35 = Wardraft_Loading_LoadingScreen.PixelFontWidth(pSVar44,2,pMVar38);
		pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
		pMVar38 = 0x2;
		method_00 = 0x0;
		uVar7 = (pWVar40.Black).r;
		uVar15 = (pWVar40.Black).g;
		uVar23 = (pWVar40.Black).b;
		uVar31 = (pWVar40.Black).a;
		c_03.rgba._3_1_ = uVar31;
		c_03.rgba._2_1_ = uVar23;
		c_03.rgba._1_1_ = uVar15;
		c_03.rgba._0_1_ = uVar7;
		c_03.r = 0;
		c_03.g = 0;
		c_03.b = 0;
		c_03.a = 0;
		if (iVar35 < 0) {
			iVar35 = iVar35 + 1;
		}
		Wardraft_Loading_LoadingScreen_Painter.Text(&WStack_b0,100 - (iVar35 >> 1),0x16,pSVar44,2,c_03);
		handPos = &UStack_b8;
		Wardraft_Loading_LoadingScreen.Thrower(this,t,0xc,0x24,handPos,pMVar38);
		fVar53 = now - this.explodeAt;
		if (0.0 <= this.explodeAt) {
			if (fVar53 < 0.18) {
				fVar51 = (fVar53 / 0.18) * 17.0 + 5.0;
				if (fVar53 / 0.18 < 0.0) {
					fVar51 = 5.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar55 = (double)fVar51;
				dVar50 = (double)func_0x05699b50(dVar55,&dStack_a8);
				if (0.0 <= fVar51) {
					if (dVar50 == 0.5) {
						dVar50 = 1.0;
						goto LAB_0285f10c;
					}
					dVar55 = (double)(long)(dVar55 + 0.5);
				}
				else if (dVar50 == -0.5) {
					dVar50 = -1.0;
		LAB_0285f10c:
					dVar55 = dStack_a8;
					if (((long)dStack_a8 & 1U) != 0) {
						dVar55 = dStack_a8 + dVar50;
					}
				}
				else {
					dVar55 = (double)(long)(dVar55 + -0.5);
				}
				iVar35 = -0x80000000;
				if (dVar55 != INFINITY) {
					iVar35 = (int)dVar55;
				}
				iVar33 = -iVar35;
				if (iVar35 * 2 < 0 == SBORROW4(iVar35,iVar33)) {
					iVar46 = iVar33;
					do {
						iVar49 = iVar33;
						do {
							if (iVar46 * iVar46 + iVar49 * iVar49 <= iVar35 * iVar35) {
								if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar40 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
								uVar8 = (pWVar40.JacketHi).r;
								uVar16 = (pWVar40.JacketHi).g;
								uVar24 = (pWVar40.JacketHi).b;
								uVar32 = (pWVar40.JacketHi).a;
								c_00.rgba._3_1_ = uVar32;
								c_00.rgba._2_1_ = uVar24;
								c_00.rgba._1_1_ = uVar16;
								c_00.rgba._0_1_ = uVar8;
								c_00.r = 0;
								c_00.g = 0;
								c_00.b = 0;
								c_00.a = 0;
								Wardraft_Loading_LoadingScreen.Px(this,iVar49 + 0xb6,iVar46 + 0x38,c_00,pMVar38);
							}
							iVar49 = iVar49 + 1;
						} while (iVar49 <= iVar35);
						iVar46 = iVar46 + 1;
					} while (iVar46 <= iVar35);
				}
			}
			pWVar42 = this.chunks;
			if (pWVar42 != null) {
				lVar48 = 0;
				uVar47 = 0;
				do {
					uVar36 = (uint)pWVar42.Length;
					if ((long)(int)uVar36 <= (long)uVar47) goto LAB_0285f04c;
					if (uVar36 <= uVar47) goto LAB_0285f52c;
					fVar51 = *(float *)((long)&pWVar42[0].p.x + lVar48);
					fVar54 = *(float *)((long)&pWVar42[0].p.y + lVar48);
					fVar52 = *(float *)((long)&pWVar42[0].v.x + lVar48);
					fVar56 = *(float *)((long)&pWVar42[0].v.y + lVar48);
					c.r = 0;
					c.g = 0;
					c.b = 0;
					c.a = 0;
					c.rgba = *(uint *)((long)&pWVar42[0].c.rgba + lVar48);
					iVar35 = *(int *)(&pWVar42[0].c.r + lVar48);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar51 = fVar53 * fVar53 * 0.0 + fVar51 + fVar53 * fVar52;
					dVar55 = (double)fVar51;
					dVar50 = (double)func_0x05699b50(dVar55,&dStack_a8);
					if (0.0 <= fVar51) {
						if (dVar50 == 0.5) {
							dVar50 = 1.0;
							goto LAB_0285f40c;
						}
						dVar55 = (double)(long)(dVar55 + 0.5);
					}
					else if (dVar50 == -0.5) {
						dVar50 = -1.0;
		LAB_0285f40c:
						dVar55 = dStack_a8;
						if (((long)dStack_a8 & 1U) != 0) {
							dVar55 = dStack_a8 + dVar50;
						}
					}
					else {
						dVar55 = (double)(long)(dVar55 + -0.5);
					}
					iVar33 = -0x80000000;
					if (dVar55 != INFINITY) {
						iVar33 = (int)dVar55;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar51 = (fVar54 + fVar53 * fVar56) - fVar53 * fVar53 * 95.0;
					if (fVar51 <= 35.0) {
						fVar51 = 35.0;
					}
					dVar55 = (double)fVar51;
					dVar50 = (double)func_0x05699b50(dVar55,&dStack_a8);
					if (0.0 <= fVar51) {
						if (dVar50 == 0.5) {
							dVar50 = 1.0;
							goto LAB_0285f4c4;
						}
						dVar55 = (double)(long)(dVar55 + 0.5);
					}
					else if (dVar50 == -0.5) {
						dVar50 = -1.0;
		LAB_0285f4c4:
						dVar55 = dStack_a8;
						if (((long)dStack_a8 & 1U) != 0) {
							dVar55 = dStack_a8 + dVar50;
						}
					}
					else {
						dVar55 = (double)(long)(dVar55 + -0.5);
					}
					iVar46 = -0x80000000;
					if (dVar55 != INFINITY) {
						iVar46 = (int)dVar55;
					}
					uVar47 = uVar47 + 1;
					lVar48 = lVar48 + 0x18;
					Wardraft_Loading_LoadingScreen.Rect(this,iVar33,iVar46,iVar35,iVar35,c,method_00);
					pWVar42 = this.chunks;
				} while (pWVar42 != null);
			}
			goto LAB_0285f528;
		}
		pMVar38 = 0x24;
		Wardraft_Loading_LoadingScreen.Enemy(this,t,fVar51,0xae,0x24,handPos);
		fVar53 = UStack_b8.x + 2.0;
		fVar52 = UStack_b8.y + 3.0;
		if (0.62 <= t) {
			fVar53 = fVar53 + fVar51 * (170.0 - fVar53);
			fVar52 = fVar51 * 72.0 * (1.0 - fVar51) + fVar52 + fVar51 * (56.0 - fVar52);
			fVar51 = (t + -0.62) * 10.0;
			iVar35 = -0x80000000;
			if (fVar51 != INFINITY) {
				iVar35 = (int)fVar51;
			}
		}
		else {
			iVar35 = 0;
		}
		c_09.y = fVar52;
		c_09.x = fVar53;
		Wardraft_Loading_LoadingScreen.Grenade(this,c_09,iVar35,pMVar38);
		LAB_0285f04c:
		fVar51 = this.fade;
		if (0.999 <= fVar51) {
		LAB_0285f1c4:
			if (this.tex != null) {
				UnityEngine_Texture2D.SetPixels32(this.tex,this.px);
				if (this.tex != null) {
					UnityEngine_Texture2D.Apply(this.tex,false,false);
					pUVar43 = this.sharp;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar34 = UnityEngine_Object.op_Inequality(pUVar43,null);
					if (bVar34) {
						if (this.sharp == null) goto LAB_0285f528;
						bVar34 = UnityEngine_RenderTexture.IsCreated(this.sharp);
						if (!bVar34) {
							if (this.sharp == null) goto LAB_0285f528;
							UnityEngine_RenderTexture.Create(this.sharp);
						}
						source = this.tex;
						pUVar43 = this.sharp;
						if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Graphics.Blit(source,pUVar43);
					}
					return;
				}
			}
			goto LAB_0285f528;
		}
		fVar51 = fVar51 * 256.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar55 = (double)fVar51;
		dVar50 = (double)func_0x05699b50(dVar55,&dStack_a8);
		if (0.0 <= fVar51) {
			if (dVar50 == 0.5) {
				dVar50 = 1.0;
				goto LAB_0285f0e4;
			}
			dStack_a8 = (double)(long)(dVar55 + 0.5);
		}
		else if (dVar50 == -0.5) {
			dVar50 = -1.0;
		LAB_0285f0e4:
			if (((long)dStack_a8 & 1U) != 0) {
				dStack_a8 = dStack_a8 + dVar50;
			}
		}
		else {
			dStack_a8 = (double)(long)(dVar55 + -0.5);
		}
		pUVar45 = this.px;
		uVar36 = 0x80000000;
		if (dStack_a8 != INFINITY) {
			uVar36 = (int)dStack_a8;
		}
		if (0xff < (int)uVar36) {
			uVar36 = 0x100;
		}
		if (pUVar45 != null) {
			uVar36 = uVar36 & ((int)uVar36 >> 0x1f ^ 0xffffffffU);
			uVar47 = 0;
			do {
				uVar39 = (uint)pUVar45.Length;
				if ((long)(int)uVar39 <= (long)uVar47) goto LAB_0285f1c4;
				if (uVar39 <= uVar47) {
		LAB_0285f52c:
					ThrowIndexOutOfRangeException();
				}
				uVar39 = (&pUVar45[0].rgba)[uVar47];
				(&pUVar45[0].rgba)[uVar47] = uVar36 * 0x100 * (uVar39 >> 0x10 & 0xff) & 0xff0000 | (uVar39 >> 8 & 0xff) * uVar36 & 0xff00 | (uVar39 & 0xff) * uVar36 >> 8 & 0xff | 0xff000000;
				pUVar45 = this.px;
				uVar47 = uVar47 + 1;
			} while (pUVar45 != null);
		}
		LAB_0285f528:
		ThrowNullReferenceException();
	}

	private static int PixelFontWidth(string s, int scale)
	{
		int iVar1;

		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (s != null) {
			iVar1 = 0;
			if (s._stringLength != 0) {
				iVar1 = (s._stringLength * 6 + -1) * scale;
			}
			return iVar1;
		}
		ThrowNullReferenceException(0,scale,0);
	}

	private int WrapLine(string s, string[] outRows)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;

		method_00 = 0x0;
		bVar1 = System_String.op_Equality(s,this.wrapSrc);
		if (bVar1) {
			iVar2 = this.wrapRows;
		}
		else {
			this.wrapSrc = s;
			func_0x026009b8(&this.wrapSrc,s);
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Loading_LoadingScreen.Wrap(s,outRows,method_00);
			this.wrapRows = iVar2;
		}
		return iVar2;
	}

	public static int Wrap(string s, string[] outRows)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;

		pSVar3 = "";
		if (s != null) {
			pSVar3 = s;
		}
		if ((pSVar3 != null) && (pSVar3 = System_String.Trim(pSVar3), pSVar3 != null)) {
			if (pSVar3._stringLength < 0x21) {
				if (outRows != null) {
					if ((int)outRows.Length != 0) {
						outRows[0] = pSVar3;
						func_0x026009b8(outRows.m_Items,pSVar3);
						return 1;
					}
					goto LAB_02862998;
				}
				goto LAB_02862994;
			}
			iVar2 = System_String.IndexOf(pSVar3,"  -  ",4);
			if (0 < iVar2) {
				pSVar4 = System_String.Substring(pSVar3,0,iVar2);
				if (pSVar4 == null) goto LAB_02862994;
				pSVar4 = System_String.Trim(pSVar4);
				pSVar5 = System_String.Substring(pSVar3,iVar2 + 5);
				if ((pSVar5 == null) || (pSVar5 = System_String.Trim(pSVar5), pSVar4 == null)) goto LAB_02862994;
				if (pSVar4._stringLength < 0x21) {
					if (pSVar5 == null) goto LAB_02862994;
					if (pSVar5._stringLength < 0x21) {
						if (outRows == null) goto LAB_02862994;
						if ((int)outRows.Length == 0) goto LAB_02862998;
						outRows[0] = pSVar4;
						func_0x026009b8(outRows.m_Items,pSVar4);
						if ((uint)outRows.Length < 2) goto LAB_02862998;
						outRows[1] = pSVar5;
						goto LAB_0286291c;
					}
				}
			}
			pSVar3 = System_String.Replace(pSVar3,"  -  "," - ");
			if (pSVar3 != null) {
				iVar2 = pSVar3._stringLength;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = System_Math.Min(0x20,iVar2 + -1);
				iVar2 = System_String.LastIndexOf(pSVar3,0x20,iVar2);
				if (iVar2 < 1) {
					iVar2 = 0x20;
				}
				pSVar4 = System_String.Substring(pSVar3,0,iVar2);
				if (pSVar4 != null) {
					pSVar4 = System_String.TrimEnd(pSVar4);
					pSVar3 = System_String.Substring(pSVar3,iVar2);
					if (((pSVar3 != null) && (pSVar5 = System_String.Trim(pSVar3), pSVar5 != null)) && ((bVar1 = System_String.StartsWith(pSVar5,"- "), !bVar1 || (pSVar5 = System_String.Substring(pSVar5,2), pSVar5 != null)))) {
						if (0x20 < pSVar5._stringLength) {
							pSVar3 = System_String.Substring(pSVar5,0,0x1e);
							pSVar5 = System_String.Concat(pSVar3,"..");
						}
						if (outRows != null) {
							if ((int)outRows.Length != 0) {
								outRows[0] = pSVar4;
								func_0x026009b8(outRows.m_Items,pSVar4);
								if (1 < (uint)outRows.Length) {
									outRows[1] = pSVar5;
		LAB_0286291c:
									func_0x026009b8(outRows.m_Items + 1,pSVar5);
									return 2;
								}
							}
		LAB_02862998:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02862994:
		ThrowNullReferenceException();
	}

	private static float Smooth(float k)
	{
		bool bVar1;

		bVar1 = k < 0.0;
		if (1.0 < k) {
			k = 1.0;
		}
		if (bVar1) {
			k = 0.0;
		}
		return k * k * (3.0 - (k + k));
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Loading_LoadingScreen_o *x;

		Wardraft_Loading_LoadingScreen.Unmask(this,method);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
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

	public void .ctor()
	{
		Wardraft_Loading_LoadingScreen_Chunk_array *pWVar1;
		System_Single_array *pSVar2;
		System_Collections_Generic_List_float__o *__this_00;
		System_String_array *pSVar3;
		undefined8 uVar4;

		this.line = "";
		func_0x026009b8();
		uVar4 = NEON_fmov(0xbf800000,4);
		this.readyAt = (float)(int)uVar4;
		this.explodeAt = (float)(int)((ulong)uVar4 >> 0x20);
		this.fadeOutAt = -1.0;
		this.lastDraw = -1;
		this.ceiling = 0.45;
		this.tau = 1.4;
		this.fade = 1.0;
		pWVar1 =  func_0x02600adc(Wardraft_Loading_LoadingScreen_Chunk___TypeInfo,0x30);
		this.chunks = pWVar1;
		func_0x026009b8(&this.chunks);
		this.mapReadySince = -1.0;
		pSVar2 = func_0x02600adc(float___TypeInfo,0x5a);
		this.steadyRing = pSVar2;
		func_0x026009b8(&this.steadyRing);
		pSVar2 = func_0x02600adc(float___TypeInfo,0x5a);
		this.steadySort = pSVar2;
		func_0x026009b8(&this.steadySort);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
		System_Collections_Generic_List<float>.ctor(__this_00,0x1000, Method_System_Collections_Generic_List<float>__ctor__);
		this.warmMs = __this_00;
		func_0x026009b8(&this.warmMs,__this_00);
		this.pinAt = (float)(int)uVar4;
		this.whooshAt = (float)(int)((ulong)uVar4 >> 0x20);
		this.popAt = -1.0;
		pSVar2 = func_0x02600adc(float___TypeInfo,0x100);
		this.outBuf = pSVar2;
		func_0x026009b8(&this.outBuf);
		pSVar3 = func_0x02600adc(string___TypeInfo,2);
		this.wrapped = pSVar3;
		func_0x026009b8(&this.wrapped);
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
		System_Collections_Generic_List_ValueTuple_string__float__float___o *this;
		System_Collections_Generic_List_ValueTuple_string__float__float___o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_float,_float>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_float,_float>>.ctor(this,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>__ctor__);
		ppSVar4 = &Wardraft_Loading_LoadingScreen.History;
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

	[CompilerGenerated]
	private float <EndWarm>g__P|175_0(float q)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		System_Collections_Generic_List_float__o *pSVar4;
		MethodInfo *extraout_x1;
		System_Single_array *pSVar5;

		pSVar4 = this.warmMs;
		if (pSVar4 == null) {
			ThrowNullReferenceException(0,method);
		}
		if (pSVar4._size == 0) {
			return 0.0;
		}
		uVar3 = pSVar4._size - 1;
		uVar1 = 0x80000000;
		if ((float)(int)uVar3 * q != INFINITY) {
			uVar1 = (int)((float)(int)uVar3 * q);
		}
		if ((int)uVar1 <= (int)uVar3) {
			uVar3 = uVar1;
		}
		uVar2 = 0;
		if (-1 < (int)uVar1) {
			uVar2 = uVar3;
		}
		if ((uint)pSVar4._size <= uVar2) {
			FUN_04b71db8(0,uVar2,Method_System_Collections_Generic_List<float>_get_Item__);
		}
		pSVar5 = pSVar4._items;
		if (pSVar5 != null) {
			if (uVar2 < (uint)pSVar5.Length) {
				return pSVar5[(int)uVar2];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

