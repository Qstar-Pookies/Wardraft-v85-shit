// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TabletUi.Tab // TypeDefIndex: 367
{
	// Fields
	public int value__; // 0x0
	public const TabletUi.Tab Profile = 0;
	public const TabletUi.Tab Modes = 1;
	public const TabletUi.Tab Ranked = 2;
	public const TabletUi.Tab Code = 3;
	public const TabletUi.Tab Settings = 4;
	public const TabletUi.Tab Credits = 5;
}

// Namespace: 
public struct TabletUi.Hit // TypeDefIndex: 368
{
	// Fields
	public Rect r; // 0x0
	public int id; // 0x10
}

// Namespace: 
private enum TabletUi.Tone // TypeDefIndex: 369
{
	// Fields
	public int value__; // 0x0
	public const TabletUi.Tone Green = 0;
	public const TabletUi.Tone GreenIdle = 1;
	public const TabletUi.Tone Amber = 2;
	public const TabletUi.Tone Red = 3;
	public const TabletUi.Tone Neutral = 4;
}

// Namespace: Wardraft.CargoPlane
public sealed class TabletUi // TypeDefIndex: 370
{
	// Fields
	public const int W = 1024;
	public const int H = 640;
	public const int UiLayer = 30;
	private const int TabCount = 6;
	public static readonly bool ShowCreditsTab; // 0x0
	public const int HitTab0 = 1;
	public const int HitCardDm = 10;
	public const int HitCardDz = 11;
	public const int HitLocked = 12;
	public const int HitRamp = 20;
	public const int HitBack = 21;
	public const int HitLeave = 22;
	public const int HitSlider0 = 70;
	public const int HitMic = 80;
	public const int HitGore = 81;
	public const int HitSoundboard = 82;
	public const int HitMusicOn = 83;
	public const int HitMySoundboard = 84;
	public const int HitTurnOn = 85;
	public const int HitEditName = 90;
	public const int HitBusy = 99;
	public const int HitKey0 = 100;
	public const int HitClear = 140;
	public const int HitBackspace = 141;
	public const int HitSpace = 142;
	public const int HitAction = 143;
	public const int HitCancel = 144;
	public const int HitCredits = 150;
	public const int HitRejoinYes = 160;
	public const int HitRejoinNo = 161;
	public const int HitFindPub = 162;
	public const int HitRejoinLast = 163;
	private static readonly Color Bg; // 0x4
	private static readonly Color Cyan; // 0x14
	private static readonly Color CyanDim; // 0x24
	private static readonly Color Line; // 0x34
	private static readonly Color Panel; // 0x44
	private static readonly Color PanelHi; // 0x54
	private static readonly Color Press; // 0x64
	private static readonly Color Action; // 0x74
	private static readonly Color TextC; // 0x84
	private static readonly Color TextDim; // 0x94
	private static readonly Color Amber; // 0xA4
	private static readonly Color Red; // 0xB4
	private static readonly Color Gold; // 0xC4
	public static TabletUi.Tab LastTab; // 0xD4
	public readonly RenderTexture Rt; // 0x10
	[CompilerGenerated]
	private TabletUi.Tab <Current>k__BackingField; // 0x18
	[CompilerGenerated]
	private float <TransitionAt>k__BackingField; // 0x1C
	[CompilerGenerated]
	private Rect <FocusRect>k__BackingField; // 0x20
	public readonly Rect PulseRect; // 0x30
	[CompilerGenerated]
	private Rect <LastHitRect>k__BackingField; // 0x40
	[CompilerGenerated]
	private Rect <CursorRect>k__BackingField; // 0x50
	[CompilerGenerated]
	private Rect <LiveDotRect>k__BackingField; // 0x60
	private readonly GameObject root; // 0x70
	private readonly Camera cam; // 0x78
	private readonly Mesh mesh; // 0x80
	private readonly MeshRenderer meshR; // 0x88
	private readonly TMP_FontAsset font; // 0x90
	private readonly Material textMat; // 0x98
	private readonly List<Vector3> vs; // 0xA0
	private readonly List<Color> cs; // 0xA8
	private readonly List<Vector2> uvs; // 0xB0
	private readonly List<int> ts; // 0xB8
	private readonly List<TextMeshPro> texts; // 0xC0
	private readonly List<MeshRenderer> textR; // 0xC8
	private readonly List<bool> textUsed; // 0xD0
	private int textCount; // 0xD8
	private readonly StringBuilder sb; // 0xE0
	private readonly Vector2[] poly; // 0xE8
	private readonly List<TabletUi.Hit> hits; // 0xF0
	private bool dirty; // 0xF8
	private int signature; // 0xFC
	private float nextPoll; // 0x100
	private int pageKind; // 0x104
	private readonly TabletKeyboard codeKb; // 0x108
	private readonly TabletKeyboard nameKb; // 0x110
	private bool editingName; // 0x118
	private string message; // 0x120
	private Color messageColor; // 0x128
	private TabletUi.Tab messageTab; // 0x138
	private float messageUntil; // 0x13C
	private float shownErrorTime; // 0x140
	private int dragSlider; // 0x144
	private float creditsScroll; // 0x148
	private float creditsDragY; // 0x14C
	private float creditsDragStart; // 0x150
	private float creditsMax; // 0x154
	private bool dragCredits; // 0x158
	private readonly List<float> creditsRowTops; // 0x160
	private float pressedAt; // 0x168
	private int pressedId; // 0x16C
	private static readonly string[] TabNames; // 0xD8
	private static readonly string[] StatNames; // 0xE0
	private static readonly Color[] ToneFill; // 0xE8
	private static readonly Color[] ToneEdge; // 0xF0
	private static readonly string[] charStrings; // 0xF8
	private const float SliderX0 = 440;
	private const float SliderX1 = 880;
	private const float MusicSliderX1 = 720;
	private static readonly string[] SliderNames; // 0x100
	private static readonly string[] Percent; // 0x108
	private const float RowH = 62;
	private const int TurnRow = 7;
	private const int TurnSlider = 4;
	private static readonly string[] turnTexts; // 0x110
	private const float TurnSliderX1 = 650;
	private static readonly Vector2 Solid; // 0x118
	private int polyN; // 0x170

	// Properties
	private static int VisibleTabs { get; }
	public TabletUi.Tab Current { get; set; }
	public float TransitionAt { get; set; }
	public Rect FocusRect { get; set; }
	public float ContentX0 { get; }
	public Rect LastHitRect { get; set; }
	public Rect CursorRect { get; set; }
	public Rect LiveDotRect { get; set; }
	private string Message { get; }
	public static bool RejoinButtonShown { get; }

	// Methods

	private static int get_VisibleTabs()
	{
		int iVar1;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = 5;
		if (Wardraft_CargoPlane_TabletUi.ShowCreditsTab != false) {
			iVar1 = 6;
		}
		return iVar1;
	}

	private static bool TabAllowed(TabletUi.Tab t)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if (t == 5) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
			}
			bVar1 = Wardraft_CargoPlane_TabletUi.ShowCreditsTab != false;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public TabletUi.Tab get_Current()
	{
		return this._Current_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Current(TabletUi.Tab value)
	{
		this._Current_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_TransitionAt()
	{
		return this._TransitionAt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TransitionAt(float value)
	{
		this._TransitionAt_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Rect get_FocusRect()
	{
		return this._FocusRect_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FocusRect(Rect value)
	{
		(this._FocusRect_k__BackingField).m_XMin = value.m_XMin;
		(this._FocusRect_k__BackingField).m_YMin = value.m_YMin;
		(this._FocusRect_k__BackingField).m_Width = value.m_Width;
		(this._FocusRect_k__BackingField).m_Height = value.m_Height;
		return;
	}

	public float get_ContentX0()
	{
		return 0.20117188;
	}

	[CompilerGenerated]
	public Rect get_LastHitRect()
	{
		return this._LastHitRect_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastHitRect(Rect value)
	{
		(this._LastHitRect_k__BackingField).m_XMin = value.m_XMin;
		(this._LastHitRect_k__BackingField).m_YMin = value.m_YMin;
		(this._LastHitRect_k__BackingField).m_Width = value.m_Width;
		(this._LastHitRect_k__BackingField).m_Height = value.m_Height;
		return;
	}

	[CompilerGenerated]
	public Rect get_CursorRect()
	{
		return this._CursorRect_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CursorRect(Rect value)
	{
		(this._CursorRect_k__BackingField).m_XMin = value.m_XMin;
		(this._CursorRect_k__BackingField).m_YMin = value.m_YMin;
		(this._CursorRect_k__BackingField).m_Width = value.m_Width;
		(this._CursorRect_k__BackingField).m_Height = value.m_Height;
		return;
	}

	[CompilerGenerated]
	public Rect get_LiveDotRect()
	{
		return this._LiveDotRect_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LiveDotRect(Rect value)
	{
		(this._LiveDotRect_k__BackingField).m_XMin = value.m_XMin;
		(this._LiveDotRect_k__BackingField).m_YMin = value.m_YMin;
		(this._LiveDotRect_k__BackingField).m_Width = value.m_Width;
		(this._LiveDotRect_k__BackingField).m_Height = value.m_Height;
		return;
	}

	public void .ctor(TMP_FontAsset font, Material uiMaterial, Material textMaterial, Vector3 farAway)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		bool bVar4;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Collections_Generic_List_Vector2__o *__this_02;
		System_Collections_Generic_List_int__o *__this_03;
		System_Collections_Generic_List_TextMeshPro__o *__this_04;
		System_Collections_Generic_List_MeshRenderer__o *__this_05;
		System_Collections_Generic_List_bool__o *__this_06;
		System_Text_StringBuilder_o *__this_07;
		UnityEngine_Vector2_array *pUVar5;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_08;
		Wardraft_CargoPlane_TabletKeyboard_o *pWVar6;
		System_Collections_Generic_List_float__o *__this_09;
		UnityEngine_Texture_o *__this_10;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Camera_o *pUVar10;
		UnityEngine_MeshFilter_o *__this_11;
		UnityEngine_MeshRenderer_o *pUVar11;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar12;
		UnityEngine_GameObject_o **ppUVar13;
		UnityEngine_MeshRenderer_o **ppUVar14;
		UnityEngine_RenderTexture_o **ppUVar15;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_Camera_o **ppUVar17;
		UnityEngine_Mesh_o **ppUVar18;

		this._Current_k__BackingField = 1;
		this._TransitionAt_k__BackingField = -10.0;
		(this.PulseRect).m_Width = 92.0;
		(this.PulseRect).m_Height = 28.0;
		(this.PulseRect).m_XMin = 910.0;
		(this.PulseRect).m_YMin = 20.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,6000, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.vs = __this_00;
		func_0x026009b8(&this.vs,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,6000, Method_System_Collections_Generic_List<Color>__ctor__);
		this.cs = __this_01;
		func_0x026009b8(&this.cs,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_02,6000, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uvs = __this_02;
		func_0x026009b8(&this.uvs,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_03,12000, Method_System_Collections_Generic_List<int>__ctor__);
		this.ts = __this_03;
		func_0x026009b8(&this.ts,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_List<TextMeshPro>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_04,0x50, Method_System_Collections_Generic_List<TextMeshPro>__ctor__);
		this.texts = __this_04;
		func_0x026009b8(&this.texts,__this_04);
		__this_05 =  func_0x02600c80(System_Collections_Generic_List<MeshRenderer>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_05,0x50, Method_System_Collections_Generic_List<MeshRenderer>__ctor__);
		this.textR = __this_05;
		func_0x026009b8(&this.textR,__this_05);
		__this_06 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
		System_Collections_Generic_List<bool>.ctor(__this_06,0x50, Method_System_Collections_Generic_List<bool>__ctor__);
		this.textUsed = __this_06;
		func_0x026009b8(&this.textUsed,__this_06);
		__this_07 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_07,0x40);
		this.sb = __this_07;
		func_0x026009b8(&this.sb,__this_07);
		pUVar5 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,0x10);
		this.poly = pUVar5;
		func_0x026009b8();
		__this_08 =  func_0x02600c80(System_Collections_Generic_List<TabletUi_Hit>_TypeInfo);
		method_01 = Method_System_Collections_Generic_List<TabletUi_Hit>__ctor__;
		System_Collections_Generic_List<TabletUi_Hit>.ctor(__this_08,0x60, Method_System_Collections_Generic_List<TabletUi_Hit>__ctor__);
		this.hits = __this_08;
		func_0x026009b8(&this.hits,__this_08);
		this.dirty = true;
		this.signature = -0x80000000;
		this.pageKind = -1;
		pWVar6 =  func_0x02600c80(Wardraft_CargoPlane_TabletKeyboard_TypeInfo);
		Wardraft_CargoPlane_TabletKeyboard.ctor(pWVar6,0,method_01);
		this.codeKb = pWVar6;
		func_0x026009b8(&this.codeKb,pWVar6);
		pWVar6 =  func_0x02600c80(Wardraft_CargoPlane_TabletKeyboard_TypeInfo);
		Wardraft_CargoPlane_TabletKeyboard.ctor(pWVar6,1,method_01);
		this.nameKb = pWVar6;
		func_0x026009b8(&this.nameKb,pWVar6);
		this.message = "";
		func_0x026009b8(&this.message);
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		fVar1 = (pWVar12.Amber).a;
		fVar2 = (pWVar12.Amber).r;
		fVar3 = (pWVar12.Amber).g;
		(this.messageColor).b = (pWVar12.Amber).b;
		(this.messageColor).a = fVar1;
		(this.messageColor).r = fVar2;
		(this.messageColor).g = fVar3;
		this.messageUntil = -1.0;
		this.shownErrorTime = -100.0;
		this.dragSlider = -1;
		__this_09 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
		System_Collections_Generic_List<float>.ctor(__this_09,0x40, Method_System_Collections_Generic_List<float>__ctor__);
		this.creditsRowTops = __this_09;
		func_0x026009b8(&this.creditsRowTops,__this_09);
		this.pressedAt = -10.0;
		this.pressedId = -1;
		System_Object.ctor(this);
		this.font = font;
		func_0x026009b8(&this.font,font);
		this.textMat = textMaterial;
		func_0x026009b8(&this.textMat,textMaterial);
		__this_10 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(__this_10,0x400,0x280,0,0,0);
		if (__this_10 != null) {
			UnityEngine_Object.set_name(__this_10,"TabletScreen");
			UnityEngine_RenderTexture.set_useMipMap(__this_10,true);
			UnityEngine_RenderTexture.set_autoGenerateMips(__this_10,true);
			UnityEngine_RenderTexture.set_antiAliasing(__this_10,1);
			UnityEngine_Texture.set_filterMode(__this_10,2);
			UnityEngine_Texture.set_anisoLevel(__this_10,4);
			UnityEngine_Texture.set_wrapMode(__this_10,1);
			ppUVar15 = &this.Rt;
			*ppUVar15 = __this_10;
			func_0x026009b8(ppUVar15,__this_10);
			if (*ppUVar15 != null) {
				UnityEngine_RenderTexture.Create(*ppUVar15);
				pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar7,"[TabletUi]");
				ppUVar13 = &this.root;
				*ppUVar13 = pUVar7;
				func_0x026009b8(ppUVar13,pUVar7);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Application.get_isPlaying();
				if (bVar4) {
					pUVar16 = *ppUVar13;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DontDestroyOnLoad(pUVar16);
				}
				if (*ppUVar13 != null) {
					UnityEngine_Object.set_hideFlags(*ppUVar13,0x34);
					if (*ppUVar13 != null) {
						UnityEngine_GameObject.set_layer(*ppUVar13,0x1e);
						if ((*ppUVar13 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(*ppUVar13), pUVar8 != null)) {
							UnityEngine_Transform.set_position(pUVar8,farAway);
							pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar7,"UiCamera");
							if (pUVar7 != null) {
								UnityEngine_GameObject.set_layer(pUVar7,0x1e);
								pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
								if ((*ppUVar13 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(*ppUVar13), pUVar8 != null)) {
									UnityEngine_Transform.SetParent(pUVar8,pUVar9,false);
									pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
									if (pUVar8 != null) {
										UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(ZEXT412(0xc2c80000) << 0x40));
										pUVar10 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<Camera>__);
										ppUVar17 = &this.cam;
										*ppUVar17 = pUVar10;
										func_0x026009b8(ppUVar17,pUVar10);
										if (*ppUVar17 != null) {
											UnityEngine_Behaviour.set_enabled(*ppUVar17,false);
											if (*ppUVar17 != null) {
												UnityEngine_Camera.set_orthographic(*ppUVar17,true);
												if (*ppUVar17 != null) {
													UnityEngine_Camera.set_orthographicSize(*ppUVar17,320.0);
													if (*ppUVar17 != null) {
														UnityEngine_Camera.set_aspect(*ppUVar17,1.6);
														if (*ppUVar17 != null) {
															UnityEngine_Camera.set_nearClipPlane(*ppUVar17,1.0);
															if (*ppUVar17 != null) {
																UnityEngine_Camera.set_farClipPlane(*ppUVar17,200.0);
																if (*ppUVar17 != null) {
																	UnityEngine_Camera.set_cullingMask(*ppUVar17,0x40000000);
																	if (*ppUVar17 != null) {
																		UnityEngine_Camera.set_clearFlags(*ppUVar17,2);
																		pUVar10 = *ppUVar17;
																		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		if (pUVar10 != null) {
																			UnityEngine_Camera.set_backgroundColor(pUVar10,Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields.Bg);
																			if (*ppUVar17 != null) {
																				UnityEngine_Camera.set_targetTexture(*ppUVar17,*ppUVar15);
																				if (*ppUVar17 != null) {
																					UnityEngine_Camera.set_stereoTargetEye(*ppUVar17,0);
																					if (*ppUVar17 != null) {
																						UnityEngine_Camera.set_allowHDR(*ppUVar17,false);
																						if (*ppUVar17 != null) {
																							UnityEngine_Camera.set_allowMSAA(*ppUVar17,false);
																							if (*ppUVar17 != null) {
																								UnityEngine_Camera.set_useOcclusionCulling(*ppUVar17,false);
																								if (*ppUVar17 != null) {
																									UnityEngine_Camera.set_renderingPath(*ppUVar17,1);
																									pUVar7 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																									UnityEngine_GameObject.ctor(pUVar7,"UiMesh");
																									if (pUVar7 != null) {
																										UnityEngine_GameObject.set_layer(pUVar7,0x1e);
																										pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
																										if ((*ppUVar13 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(*ppUVar13), pUVar8 != null)) {
																											UnityEngine_Transform.SetParent(pUVar8,pUVar9,false);
																											pUVar16 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
																										UnityEngine_Mesh.ctor(pUVar16);
																										if (pUVar16 != null) {
																											UnityEngine_Object.set_name(pUVar16,"TabletUi");
																											ppUVar18 = &this.mesh;
																											*ppUVar18 = pUVar16;
																											func_0x026009b8(ppUVar18,pUVar16);
																											if (*ppUVar18 != null) {
																												UnityEngine_Mesh.MarkDynamic(*ppUVar18);
																												__this_11 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar7,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
																										if (__this_11 != null)
																										{
																											UnityEngine_MeshFilter.set_sharedMesh(__this_11,this.mesh);
																											pUVar11 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar7,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																										ppUVar14 = &this.meshR;
																										*ppUVar14 = pUVar11;
																										func_0x026009b8(ppUVar14,pUVar11);
																										if (*ppUVar14 != null) {
																											UnityEngine_Renderer.set_sharedMaterial(*ppUVar14, uiMaterial);
																											Wardraft_CargoPlane_TabletUi.Plain(*ppUVar14, method_00);
																											if (*ppUVar14 != null) {
																												UnityEngine_Renderer.set_forceRenderingOff(*ppUVar14,true);
																												this._Current_k__BackingField = 1;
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

	public void Dispose()
	{
		bool bVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_RenderTexture_o *pUVar3;
		UnityEngine_Object_o *pUVar4;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		pUVar4 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (bVar2) {
				pUVar4 = this.root;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar4);
			}
			pUVar4 = this.mesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar4 = this.mesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar4);
			}
			pUVar3 = this.Rt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
				return;
			}
			if (this.Rt != null) {
				UnityEngine_RenderTexture.Release(this.Rt);
				pUVar3 = this.Rt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af70 == (code *)0x0) {
					pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af70)(0,pUVar3);
				return;
			}
		}
		else {
			if (bVar2) {
				pUVar4 = this.root;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar4);
			}
			pUVar4 = this.mesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar4 = this.mesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar4);
			}
			pUVar3 = this.Rt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
				return;
			}
			if (this.Rt != null) {
				UnityEngine_RenderTexture.Release(this.Rt);
				pUVar3 = this.Rt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af80 == (code *)0x0) {
					pcRam0000000005e1af80 = (code *)func_0x026009d0(&UNK_0115c6b2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af80)(pUVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Plain(Renderer r)
	{
		if (r != null) {
			UnityEngine_Renderer.set_shadowCastingMode(r,0);
			UnityEngine_Renderer.set_receiveShadows(r,false);
			UnityEngine_Renderer.set_lightProbeUsage(r,0);
			UnityEngine_Renderer.set_reflectionProbeUsage(r,0);
			if (pcRam0000000005e1a278 == (code *)0x0) {
				pcRam0000000005e1a278 = (code *)func_0x026009d0(&UNK_0116fd3f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a278)(r,0);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Tick()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		Wardraft_CargoPlane_TabletUi_o *__this_00;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		UnityEngine_Renderer_o *pUVar5;
		Il2CppObject *pIVar6;
		System_Collections_Generic_List_MeshRenderer__o *__this_01;
		MethodInfo *extraout_x1;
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
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Collections_Generic_List_TextMeshPro__o *pSVar9;
		int iVar10;
		System_String_o *text;
		UnityEngine_Mesh_o *__this_02;
		float fVar11;
		float fVar12;
		UnityEngine_Bounds_o UStack_58;

		fVar11 = UnityEngine_Time.get_unscaledTime();
		method_01 = extraout_x1;
		if (this.nextPoll <= fVar11) {
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.nextPoll = fVar11 + 0.2;
			iVar3 = Wardraft_CargoPlane_TabletUi.Signature(__this_00,method_00);
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
			iVar10 = 2;
			if (!bVar2) {
				iVar10 = 0;
			}
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			iVar10 = iVar10 + iVar3 * 0x1f + (uint)bVar2;
			if (iVar10 != this.signature) {
				this.signature = iVar10;
				this.dirty = true;
			}
			method_01 = extraout_x1_00;
			if ((0.0 < this.messageUntil) && (fVar11 = UnityEngine_Time.get_unscaledTime(), method_01 = extraout_x1_01, this.messageUntil < fVar11)) {
				this.messageUntil = -1.0;
				this.message = "";
				func_0x026009b8(&this.message);
				this.dirty = true;
				method_01 = extraout_x1_02;
			}
			if ((-1 < this.pressedId) && (fVar11 = UnityEngine_Time.get_unscaledTime(), method_01 = extraout_x1_03, 0.2 < fVar11 - this.pressedAt)) {
				this.pressedId = -1;
				this.dirty = true;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_04;
			}
			pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			if (pWVar7.LastJoinError != 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					method_01 = extraout_x1_05;
				}
				if (pWVar7.LastJoinErrorTime != this.shownErrorTime) {
					fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
					method_01 = extraout_x1_06;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_01 = extraout_x1_07;
					}
					fVar12 = Wardraft_CargoPlane_Destinations.LastJoinErrorTime;
					if (fVar11 - fVar12 < 20.0) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							fVar12 = Wardraft_CargoPlane_Destinations.LastJoinErrorTime;
						}
						pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
						this.shownErrorTime = fVar12;
						if (this._Current_k__BackingField != 3) {
							Wardraft_CargoPlane_TabletUi.SetTab(this,3,in_x2);
							pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
						}
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
						}
						ppSVar1 = &"CODE FULL";
						if (pWVar4.static_fields.LastJoinError != 2) {
							ppSVar1 = &"COULD NOT JOIN - TRY AGAIN";
						}
						text = *ppSVar1;
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_TabletUi.Say(this,text,Wardraft_CargoPlane_TabletUi.Red,8.0,in_x2);
						method_01 = extraout_x1_08;
					}
				}
			}
		}
		if (this.dirty == false) {
			return;
		}
		this.dirty = false;
		Wardraft_CargoPlane_TabletUi.Rebuild(this,method_01);
		if (this.mesh != null) {
			UnityEngine_Mesh.Clear(this.mesh,false);
			if (this.mesh != null) {
				UnityEngine_Mesh.SetVertices(this.mesh,this.vs);
				if (this.mesh != null) {
					UnityEngine_Mesh.SetColors(this.mesh,this.cs);
					if (this.mesh != null) {
						UnityEngine_Mesh.SetUVs(this.mesh,0,this.uvs);
						if (this.mesh != null) {
							UnityEngine_Mesh.SetTriangles(this.mesh,this.ts,0,false);
							__this_02 = this.mesh;
							if (__this_02 != null) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								UStack_58.m_Center.x = (pUVar8.zeroVector).x;
								UStack_58.m_Center.y = (pUVar8.zeroVector).y;
								UStack_58.m_Center.z = (pUVar8.zeroVector).z;
								UStack_58.m_Extents.x = 1024.0;
								UStack_58.m_Extents.y = 640.0;
								UStack_58.m_Extents.z = 5.0;
								UnityEngine_Mesh.set_bounds(__this_02,&UStack_58);
								pSVar9 = this.texts;
								if (pSVar9 != null) {
									iVar10 = 0;
									while (iVar10 < pSVar9._size) {
										if (iVar10 < this.textCount) {
											if (this.textUsed == null) goto LAB_0270771c;
											bVar2 = System_Collections_Generic_List<bool>.get_Item(this.textUsed,iVar10,  Method_System_Collections_Generic_List<bool>_get_Item__);
										}
										else {
											bVar2 = false;
										}
										if ((this.textR == null) || (pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.textR,iVar10, Method_System_Collections_Generic_List<MeshRenderer>_get_Item__), pUVar5 == null)) goto LAB_0270771c;
										UnityEngine_Renderer.set_forceRenderingOff(pUVar5,bVar2 == false);
										if (bVar2 != false) {
											if ((this.texts == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item( this.texts,iVar10,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), pIVar6 == null)) goto LAB_0270771c;
											(*pIVar6.klass.vtable[0x6a].methodPtr) (pIVar6,0,0,pIVar6.klass.vtable[0x6a].method);
										}
										pSVar9 = this.texts;
										iVar10 = iVar10 + 1;
										if (pSVar9 == null) goto LAB_0270771c;
									}
									if (this.meshR != null) {
										UnityEngine_Renderer.set_forceRenderingOff(this.meshR,false);
										if (this.cam != null) {
											UnityEngine_Camera.Render(this.cam);
											if (this.meshR != null) {
												UnityEngine_Renderer.set_forceRenderingOff(this.meshR,true);
												__this_01 = this.textR;
												if (__this_01 != null) {
													iVar10 = 0;
													goto LAB_027076e8;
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
		goto LAB_0270771c;
		while( true ) {
			UnityEngine_Renderer.set_forceRenderingOff(pUVar5,true);
			__this_01 = this.textR;
			iVar10 = iVar10 + 1;
			if (__this_01 == null) break;
		LAB_027076e8:
			if (__this_01._size <= iVar10) {
				return;
			}
			pUVar5 =  System_Collections_Generic_List<object>.get_Item(__this_01,iVar10,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
			if (pUVar5 == null) break;
		}
		LAB_0270771c:
		ThrowNullReferenceException();
	}

	public void MarkDirty()
	{
		this.dirty = true;
		return;
	}

	private int Signature()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		char cVar5;
		bool bVar6;
		bool bVar7;
		byte bVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		bool bVar12;
		bool bVar13;
		int iVar14;
		int iVar15;
		int iVar17;
		int iVar18;
		int iVar19;
		int iVar20;
		int iVar21;
		MethodInfo *method_00;
		System_String_o *pSVar22;
		Wardraft_CargoPlane_TabletUi_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		uint uVar23;
		int iVar24;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar25;
		System_String_o *pSVar26;
		int iVar27;
		int iVar28;
		Wardraft_CargoPlane_PlaneParty_o *__this_00;
		Wardraft_CargoPlane_RampDoor_o *__this_01;
		float fVar29;
		float fVar30;
		uint uVar16;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar7) {
			if (__this_00 == null) goto LAB_02707024;
			iVar14 = Wardraft_CargoPlane_PlaneParty.get_Version(__this_00);
			iVar14 = iVar14 * 0x1f + 0x3fd1;
		}
		else {
			iVar14 = 0x3fd1;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar7) {
			if (__this_00 == null) goto LAB_02707024;
			iVar15 = Wardraft_CargoPlane_PlaneParty.get_LeaderActor(__this_00);
		}
		else {
			iVar15 = 0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar7) {
			if (__this_00 == null) goto LAB_02707024;
			bVar8 = Wardraft_CargoPlane_PlaneParty.get_Mode(__this_00);
			uVar16 = (uint)bVar8;
		}
		else {
			uVar16 = 0;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo);
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar9) {
			uVar23 = 7;
		}
		else {
			if (__this_01 == null) goto LAB_02707024;
			bVar9 = __this_01.open;
			bVar10 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_01);
			uVar23 = 2;
			if (!bVar10) {
				uVar23 = 0;
			}
			uVar23 = uVar23 | bVar9;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar17 = Wardraft_CargoPlane_Destinations.get_Current();
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
		}
		bVar9 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			pWVar25 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			cVar5 = pWVar25.Connecting;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar25 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
		}
		else {
			pWVar25 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			cVar5 = pWVar25.Connecting;
		}
		pSVar22 = "";
		if (pWVar25.SwitchLabel != null) {
			pSVar22 = pWVar25.SwitchLabel;
		}
		if (pSVar22 != null) {
			method_00 =  (*(pSVar22.klass.vtable)._2_GetHashCode.methodPtr) (pSVar22,(pSVar22.klass.vtable)._2_GetHashCode.method);
			iVar18 = (int)method_00;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			}
			bVar10 = Wardraft_CargoPlane_TabletSettings.get_MicOn(method_00);
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
			}
			bVar11 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting();
			bVar12 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo);
			}
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_CodeRoster._Version_k__BackingField;
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_PlayerProfile_TypeInfo);
			}
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Player_PlayerProfile._StatsVersion_k__BackingField;
			pSVar22 = Wardraft_Player_PlayerProfile.get_Name();
			if (pSVar22 != null) {
				iVar19 = (*(pSVar22.klass.vtable)._2_GetHashCode.methodPtr) (pSVar22,(pSVar22.klass.vtable)._2_GetHashCode.method);
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo);
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				pSVar26 = Wardraft_CargoPlane_Destinations.PubTargetCode;
				pSVar22 = "";
				if (pSVar26 != null) {
					pSVar22 = pSVar26;
				}
				if (pSVar22 != null) {
					iVar20 = (*(pSVar22.klass.vtable)._2_GetHashCode.methodPtr) (pSVar22,(pSVar22.klass.vtable)._2_GetHashCode.method);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					}
					pSVar26 = Wardraft_CargoPlane_Destinations.LastPubCode;
					pSVar22 = "";
					if (pSVar26 != null) {
						pSVar22 = pSVar26;
					}
					if (pSVar22 != null) {
						iVar21 = (*(pSVar22.klass.vtable)._2_GetHashCode.methodPtr) (pSVar22,(pSVar22.klass.vtable)._2_GetHashCode.method);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
						}
						bVar6 = Wardraft_CargoPlane_Destinations.LastPubOffer;
						method_01 = Wardraft_CargoPlane_TabletUi_TypeInfo;
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							method_01 = func_0x02600b6c();
						}
						bVar13 = Wardraft_CargoPlane_TabletUi.get_RejoinButtonShown(method_01);
						if (bVar13) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar30 = Wardraft_CargoPlane_Destinations.RejoinDeadline;
							fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
							fVar30 = fVar30 - fVar29;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar24 = -0x7fffffff;
							if ((float)(int)fVar30 != INFINITY) {
								iVar24 = (int)fVar30 + 1;
							}
						}
						else {
							iVar24 = 0;
						}
						iVar27 = 0;
						if (bVar6 != false) {
							iVar27 = 3;
						}
						iVar28 = 2;
						if (!bVar11) {
							iVar28 = 0;
						}
						return iVar24 + (iVar20 + (iVar4 + (iVar19 + (iVar3 + (iVar2 + (iVar1 + ((((iVar17 + (uVar23 + ((uVar16 + (iVar14 + iVar15) * 0x1f) * 0x1f + (uint)bVar7) * 0x1f) * 0x1f) * 0x1f + (uint)bVar9 + (uint)(cVar5 != '\0') * 2 + iVar18 * 3) * 0x1f + (uint)bVar10 + iVar28) * 0x1f + (uint)bVar12) * 0x1f) * 0x1f) * 0x1f) * 0x1f) * 0x1f) * 0x1f + (iVar21 * 8 - iVar21) + iVar27) * 0x1f;
					}
				}
			}
		}
		LAB_02707024:
		ThrowNullReferenceException();
	}

	public int HitAt(Vector2 px)
	{
		int index;
		Wardraft_CargoPlane_TabletUi_Hit_o WStack_48;

		if (this.hits != null) {
			index = this.hits._size;
			do {
				index = index + -1;
				if (index < 0) {
					return -1;
				}
				if (this.hits == null) goto LAB_027078dc;
				System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_48,this.hits,index,  Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
			} while ((((WStack_48.r.m_YMin + WStack_48.r.m_Height <= px.y) || (px.y < WStack_48.r.m_YMin)) || (px.x < WStack_48.r.m_XMin)) || (WStack_48.r.m_XMin + WStack_48.r.m_Width <= px.x));
			if (this.hits != null) {
				System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_48,this.hits,index,  Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
				return WStack_48.id;
			}
		}
		LAB_027078dc:
		ThrowNullReferenceException();
	}

	public bool Tap(Vector2 px)
	{
		long lVar1;
		bool bVar2;
		bool bVar3;
		ushort c;
		int iVar4;
		Wardraft_CargoPlane_TabletUi_c *method_00;
		Wardraft_CargoPlane_TabletSettings_c *pWVar5;
		System_String_o *s;
		byte mode;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar6;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar7;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar8;
		System_String_o **ppSVar9;
		Wardraft_CargoPlane_TabletKeyboard_o *pWVar10;
		Wardraft_CargoPlane_PlaneParty_o *__this_00;
		Wardraft_CargoPlane_RampDoor_o *__this_01;
		float fVar11;
		Wardraft_CargoPlane_TabletUi_Hit_o WStack_60;
		byte abStack_44 [4];

		fVar11 = px.y;
		abStack_44[0] = 0;
		if (this.hits == null) {
		LAB_0270838c:
			ThrowNullReferenceException();
		}
		iVar4 = this.hits._size;
		do {
			iVar4 = iVar4 + -1;
			if (iVar4 < 0) {
				return false;
			}
			if (this.hits == null) goto LAB_0270838c;
			System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_60,this.hits,iVar4, Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
		} while ((((WStack_60.r.m_YMin + WStack_60.r.m_Height <= fVar11) || (fVar11 < WStack_60.r.m_YMin)) || (px.x < WStack_60.r.m_XMin)) || (WStack_60.r.m_XMin + WStack_60.r.m_Width <= px.x));
		if (this.hits == null) goto LAB_0270838c;
		System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_60,this.hits,iVar4, Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
		if (this.hits == null) goto LAB_0270838c;
		pMVar6 = Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__;
		System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_60,this.hits,iVar4, Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
		(this._LastHitRect_k__BackingField).m_Width = WStack_60.r.m_Width;
		(this._LastHitRect_k__BackingField).m_Height = WStack_60.r.m_Height;
		(this._LastHitRect_k__BackingField).m_XMin = WStack_60.r.m_XMin;
		(this._LastHitRect_k__BackingField).m_YMin = WStack_60.r.m_YMin;
		if (WStack_60.id < 0) {
			return false;
		}
		this.dirty = true;
		method_01 = extraout_x1;
		if (WStack_60.id != 0) {
			method_00 = Wardraft_CargoPlane_TabletUi_TypeInfo;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_TabletUi.get_VisibleTabs(method_00);
			method_01 = extraout_x1_00;
			if (WStack_60.id < iVar4 + 1) {
				Wardraft_CargoPlane_TabletUi.SetTab(this,WStack_60.id - 1,pMVar6);
				return true;
			}
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_03;
		}
		lVar1 = 0x110;
		if (this._Current_k__BackingField != 0) {
			lVar1 = 0x108;
		}
		pWVar10 = *(Wardraft_CargoPlane_TabletKeyboard_o **)((long)&this.klass + lVar1);
		if (WStack_60.id - 100U < 0x24) {
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_04;
			}
			c = Wardraft_CargoPlane_TabletKeyboard.KeyChar(WStack_60.id - 100U,method_01);
			if (pWVar10 != null) {
		code_r0x02707bcc:
				Wardraft_CargoPlane_TabletKeyboard.Type(pWVar10,c,pMVar6);
				return true;
			}
			goto LAB_0270838c;
		}
		if (WStack_60.id < 0x17) {
			__this_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
			if ((WStack_60.id & 0xfffffffeU) == 10) {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
				mode = 1;
				if (!bVar2) {
					return true;
				}
				if (WStack_60.id != 10) {
					mode = 2;
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
				if (!bVar2) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
					if (iVar4 == 0) {
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_PubJoinFlow.TapMode(mode);
						if (bVar2) {
							return true;
						}
					}
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
				if (bVar2) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar6 = 0x0;
					bVar2 = Wardraft_CargoPlane_Party.ModeLocked(mode,abStack_44);
					if (bVar2) {
		LAB_02707f88:
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						ppSVar9 = &"YOUR PARTY IS IN A MATCH - THEY MUST COME BACK FIRST";
						fVar11 = 5.0;
		LAB_02707fb4:
						Wardraft_CargoPlane_TabletUi.Say(this,*ppSVar9,pWVar8.Red,fVar11,pMVar6);
						return true;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				if (pWVar7.PubTarget != null) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					if (pWVar7.PubTargetMode != mode) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_Destinations.ClearPubTarget();
					}
				}
				if (__this_00 == null) {
					return true;
				}
			}
			else {
				if (WStack_60.id == 0x14) {
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pMVar6 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
					if (bVar2) {
						return true;
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
					if (!bVar2) {
						return true;
					}
					if (__this_01 == null) goto LAB_0270838c;
					bVar3 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_01);
					bVar2 = __this_01.open;
					if (bVar3) {
						if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = bVar2 == false;
					}
					else {
						if (bVar2 == false) {
							bVar2 = true;
						}
						else {
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_CargoPlane_PlaneParty.get_PartyPlaying();
							if (bVar2) {
								if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
								ppSVar9 = &"YOUR PARTY IS PLAYING - THE RAMP STAYS OPEN";
								fVar11 = 4.0;
								goto LAB_02707fb4;
							}
							bVar2 = __this_01.open == false;
						}
						if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					Wardraft_CargoPlane_RampDoor.RequestSet(bVar2);
					return true;
				}
				if (WStack_60.id != 0x15) {
					if (WStack_60.id != 0x16) {
						return true;
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
					if (iVar4 != 3) {
						return true;
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (bVar2) {
						return true;
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.LeaveParty();
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.Travel(0);
					return true;
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
				if (bVar2) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar6 = 0x0;
					bVar2 = Wardraft_CargoPlane_Party.ModeLocked(0,abStack_44);
					if (bVar2) goto LAB_02707f88;
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
				if (!bVar2) {
					return true;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.ClearPubTarget();
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PubJoinFlow.Dismiss();
				if (__this_00 == null) {
					return true;
				}
				mode = 0;
			}
			Wardraft_CargoPlane_PlaneParty.Pick(__this_00,mode);
			return true;
		}
		switch(WStack_60.id) {
		case 0x50:
			pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_TabletSettings.get_MicOn(pWVar5);
			Wardraft_CargoPlane_TabletSettings.set_MicOn((bool)(~bVar2 & 1),method_02);
			break;
		case 0x51:
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
			if (!bVar2) {
				return true;
			}
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			Wardraft_Arsenal_GorePackEntitlement.set_SwitchOn((bool)(~bVar2 & 1));
			goto code_r0x027081a4;
		case 0x52:
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Soundboard_Soundboard.get_HearOthers();
			Wardraft_Soundboard_Soundboard.set_HearOthers((bool)(~bVar2 & 1));
			goto code_r0x027081a4;
		case 0x53:
			pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_TabletSettings.get_MusicOn(pWVar5);
			Wardraft_CargoPlane_TabletSettings.set_MusicOn((bool)(~bVar2 & 1),method_03);
			goto code_r0x027081a4;
		case 0x54:
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Soundboard_Soundboard.get_Owned();
			if (bVar2) {
				if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Soundboard_Soundboard.get_MineOn();
				Wardraft_Soundboard_Soundboard.set_MineOn((bool)(~bVar2 & 1));
				goto code_r0x027081a4;
			}
			break;
		case 0x55:
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Player_SmoothTurn.get_Enabled();
			Wardraft_Player_SmoothTurn.set_Enabled((bool)(~bVar2 & 1));
		code_r0x027081a4:
			this.dirty = true;
			return true;
		case 0x56:
		case 0x57:
		case 0x58:
		case 0x59:
		LAB_02708040:
			if (WStack_60.id - 0x46U < 5) {
				this.dragSlider = WStack_60.id - 0x46U;
				Wardraft_CargoPlane_TabletUi.Drag(this,px,method_01);
			}
			else if (WStack_60.id == 0x96) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_TabletUi.ShowCreditsTab != false) {
					this.dragCredits = true;
					this.creditsDragY = fVar11;
					this.creditsDragStart = this.creditsScroll;
					return true;
				}
				return true;
			}
			break;
		case 0x5a:
			this.editingName = true;
			pWVar10 = this.nameKb;
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			s = Wardraft_Player_PlayerProfile.get_Name();
			if (pWVar10 == null) goto LAB_0270838c;
			Wardraft_CargoPlane_TabletKeyboard.Set(pWVar10,s,pMVar6);
		code_r0x0270822c:
			this.message = "";
			func_0x026009b8(&this.message);
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this._TransitionAt_k__BackingField = fVar11;
			break;
		default:
			switch(WStack_60.id) {
			case 0x8c:
				if (pWVar10 == null) goto LAB_0270838c;
				pWVar10._Length_k__BackingField = 0;
				pWVar10._Version_k__BackingField = pWVar10._Version_k__BackingField + 1;
				break;
			case 0x8d:
				if (pWVar10 == null) goto LAB_0270838c;
				if (0 < pWVar10._Length_k__BackingField) {
					pWVar10._Length_k__BackingField = pWVar10._Length_k__BackingField + -1;
					pWVar10._Version_k__BackingField = pWVar10._Version_k__BackingField + 1;
				}
				break;
			case 0x8e:
				if (pWVar10 != null) {
					c = 0x20;
					goto code_r0x02707bcc;
				}
				goto LAB_0270838c;
			case 0x8f:
				if (this._Current_k__BackingField == 0) {
					Wardraft_CargoPlane_TabletUi.SaveName(this,method_01);
				}
				else {
					Wardraft_CargoPlane_TabletUi.Join(this,method_01);
				}
				break;
			case 0x90:
				this.editingName = false;
				goto code_r0x0270822c;
			default:
				switch(WStack_60.id) {
				case 0xa0:
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PubJoinFlow.AcceptRejoin();
					break;
				case 0xa1:
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PubJoinFlow.DeclineRejoin();
					break;
				case 0xa2:
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PubJoinFlow.AcceptMatchmake();
					Wardraft_CargoPlane_TabletUi.SetTab(this,1,pMVar6);
					return true;
				case 0xa3:
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
					if (bVar2) {
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_PubJoinFlow.StartRejoin();
					}
					break;
				default:
					goto LAB_02708040;
				}
			}
		}
		return true;
	}

	public void Drag(Vector2 px)
	{
		int iVar1;
		int c;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		float fVar2;
		float fVar3;

		if (this.dragCredits == false) {
			iVar1 = this.dragSlider;
			if (iVar1 < 0) {
				return;
			}
			if (iVar1 == 4) {
				fVar3 = (px.x + -440.0) / 210.0;
				if (fVar3 < 0.0) {
					fVar3 = 0.0;
				}
				if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar2 = Wardraft_Player_SmoothTurn.get_Speed();
				Wardraft_Player_SmoothTurn.set_Speed01(fVar3);
				fVar3 = Wardraft_Player_SmoothTurn.get_Speed();
				if (fVar3 == fVar2) {
					return;
				}
			}
			else {
				c = iVar1;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					c = this.dragSlider;
					method = extraout_x1_00;
				}
				fVar3 = 280.0;
				if (iVar1 != 3) {
					fVar3 = 440.0;
				}
				fVar3 = (px.x + -440.0) / fVar3;
				if (fVar3 < 0.0) {
					fVar3 = 0.0;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				fVar2 = Wardraft_CargoPlane_TabletSettings.Get(c,method);
				if (ABS(fVar2 - fVar3) < 0.004) {
					return;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.Set(c,fVar3,false,in_x2);
			}
		}
		else {
			fVar2 = this.creditsDragStart - (px.y - this.creditsDragY);
			fVar3 = this.creditsMax;
			if (fVar2 <= this.creditsMax) {
				fVar3 = fVar2;
			}
			if (fVar2 < 0.0) {
				fVar3 = 0.0;
			}
			if (ABS(fVar3 - this.creditsScroll) < 1.0) {
				return;
			}
			this.creditsScroll = fVar3;
		}
		this.dirty = true;
		return;
	}

	public void Release()
	{
		bool bVar1;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		undefined1 auStack_60 [16];
		undefined8 uStack_50;

		auStack_60._0_8_ = 0x0;
		auStack_60._8_4_ = 0;
		auStack_60._12_4_ = 0;
		uStack_50._0_4_ = 0.0;
		uStack_50._4_4_ = 0;
		if (-1 < this.dragSlider) {
			if (this.dragSlider == 4) {
				if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
				}
				Wardraft_Player_SmoothTurn.SaveNow();
			}
			else {
				method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
				}
				Wardraft_CargoPlane_TabletSettings.Save(method_00);
			}
			this.dragSlider = -1;
			this.dirty = true;
		}
		if (this.dragCredits != false) {
			fVar4 = this.creditsScroll;
			System_Collections_Generic_List<float>.GetEnumerator(&SStack_78,this.creditsRowTops, Method_System_Collections_Generic_List<float>_GetEnumerator__);
			auStack_60._8_4_ = SStack_78._index;
			auStack_60._12_4_ = SStack_78._version;
			auStack_60._0_8_ = SStack_78._list;
			uStack_50 = SStack_78._current;
			fVar2 = 3.4028235e+38;
			while (bVar1 = System_Collections_Generic_List_Enumerator<float>.MoveNext(auStack_60,  Method_System_Collections_Generic_List_Enumerator<float>_MoveNext__), bVar1) {
				fVar5 = (float)uStack_50;
				if (this.creditsMax <= (float)uStack_50) {
					fVar5 = this.creditsMax;
				}
				fVar3 = ABS(fVar5 - this.creditsScroll);
				if (fVar3 < fVar2) {
					fVar4 = fVar5;
					fVar2 = fVar3;
				}
			}
			System_Collections_Generic_List_Enumerator<float>.Dispose(auStack_60,  Method_System_Collections_Generic_List_Enumerator<float>_Dispose__);
			if (fVar4 != this.creditsScroll) {
				this.creditsScroll = fVar4;
				this.dirty = true;
			}
		}
		this.dragCredits = false;
		return;
	}

	private void SetTab(TabletUi.Tab t)
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fVar2;

		method_00 = (ulong)(uint)t;
		if (this._Current_k__BackingField != t) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			bVar1 = Wardraft_CargoPlane_TabletUi.TabAllowed(t,method_00);
			if (bVar1) {
				this._Current_k__BackingField = t;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletUi.LastTab = t;
				this.editingName = false;
				fVar2 = UnityEngine_Time.get_unscaledTime();
				this._TransitionAt_k__BackingField = fVar2;
				this.dirty = true;
			}
		}
		return;
	}

	private void Say(string text, Color c, float seconds)
	{
		int iVar1;
		float fVar2;

		this.message = text;
		func_0x026009b8(&this.message);
		iVar1 = this._Current_k__BackingField;
		(this.messageColor).r = c.r;
		(this.messageColor).g = c.g;
		(this.messageColor).b = c.b;
		(this.messageColor).a = c.a;
		this.messageTab = iVar1;
		fVar2 = UnityEngine_Time.get_unscaledTime();
		this.messageUntil = fVar2 + seconds;
		this.dirty = true;
		return;
	}

	private string get_Message()
	{
		System_String_o **ppSVar1;

		ppSVar1 = &this.message;
		if (this.messageTab != this._Current_k__BackingField) {
			ppSVar1 = &"";
		}
		return *ppSVar1;
	}

	private void Join()
	{
		int iVar1;
		bool bVar2;
		Wardraft_CargoPlane_TabletKeyboard_o *pWVar3;
		System_String_o *c;
		System_String_o *pSVar4;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar5;
		System_String_o **ppSVar6;
		Wardraft_CargoPlane_Destinations_c *pWVar7;
		Wardraft_CargoPlane_PubJoinFlow_c *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		System_String_o *msg;
		System_Collections_IEnumerator_o *pSVar8;
		ulong uVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		undefined8 uVar11;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar12;
		Wardraft_Maps_MapDefinition_o *pWVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if (bVar2) {
			return;
		}
		pWVar3 = this.codeKb;
		if (pWVar3 != null) {
			if (pWVar3._Length_k__BackingField == 0) {
				return;
			}
			c = Wardraft_CargoPlane_TabletKeyboard.get_Text(pWVar3,method_01);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			bVar2 = Wardraft_CargoPlane_Destinations.IsValidCode(c);
			if (!bVar2) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				fVar14 = (pWVar12.Red).r;
				fVar15 = (pWVar12.Red).g;
				fVar16 = (pWVar12.Red).b;
				fVar17 = (pWVar12.Red).a;
				this.message = "LETTERS AND NUMBERS ONLY";
				func_0x026009b8(&this.message);
				iVar1 = this._Current_k__BackingField;
				(this.messageColor).r = fVar14;
				(this.messageColor).g = fVar15;
				(this.messageColor).b = fVar16;
				(this.messageColor).a = fVar17;
				this.messageTab = iVar1;
				fVar14 = UnityEngine_Time.get_unscaledTime();
				this.messageUntil = fVar14 + 3.0;
				this.dirty = true;
				return;
			}
			if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_PubCodes.IsPubFormat(c);
			if (bVar2) {
				pWVar3 = this.codeKb;
				if (pWVar3 != null) {
					pWVar3._Length_k__BackingField = 0;
					pWVar3._Version_k__BackingField = pWVar3._Version_k__BackingField + 1;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.LastJoinError = 0;
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar11 = 0;
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar11 = extraout_x1_03;
					}
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 1) {
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 4)
						{
							method_00 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
							if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							__this_00 =  Wardraft_CargoPlane_PubJoinFlow.Get(method_00);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
							}
							Wardraft_CargoPlane_Destinations.ClearPubTarget();
							pSVar4 = "...";
							msg = System_String.Concat("CHECKING PUB ",c,"...");
							Wardraft_CargoPlane_PubJoinFlow.Set(1,msg,pSVar4);
							pSVar8 = Wardraft_CargoPlane_PubJoinFlow.Lookup(__this_00, 0x0,c,false,false,in_x5);
		UnityEngine_MonoBehaviour__StartCoroutine:
							if (pSVar8 == null) {
								func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
								uVar10 = func_0x02600c80();
								uVar11 = func_0x02600a20(&"routine is null");
								FUN_04b526d4(uVar10,uVar11,0);
							}
							else {
								if (pcRam0000000005e1aed0 == (code *)0x0) {
									pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								uVar9 = (*pcRam0000000005e1aed0)(__this_00);
								if ((uVar9 & 1) != 0) {
									if (pcRam0000000005e1aee0 == (code *)0x0) {
										pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
									}
									(*pcRam0000000005e1aee0)(__this_00,pSVar8);
									return;
								}
								func_0x02600a20(&System_ArgumentException_TypeInfo);
								uVar10 = func_0x02600c80();
								uVar11 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
								FUN_04aa56bc(uVar10,uVar11,0);
							}
							uVar11 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
							FUN_02600b5c(uVar10,uVar11);
						}
					}
					return;
				}
			}
			else {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_CargoPlane_Destinations.get_CurrentCode();
				bVar2 = System_String.op_Equality(c,pSVar4);
				if (bVar2) {
					pWVar3 = this.codeKb;
					if (pWVar3 != null) {
						pWVar3._Length_k__BackingField = 0;
						pWVar3._Version_k__BackingField = pWVar3._Version_k__BackingField + 1;
						return;
					}
				}
				else {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					pWVar5.LastJoinError = 0;
					pWVar3 = this.codeKb;
					if (pWVar3 != null) {
						pWVar3._Length_k__BackingField = 0;
						pWVar3._Version_k__BackingField = pWVar3._Version_k__BackingField + 1;
						ppSVar6 = &pWVar5.JoinCode;
						*ppSVar6 = c;
						func_0x026009b8(ppSVar6,c);
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar11 = 0;
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							uVar11 = extraout_x1_01;
						}
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = Wardraft_CargoPlane_PlaneFlow. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						method_02 = 0x0;
						bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar2) {
							if (__this_00 == null) {
		LAB_02cc02d4:
								ThrowNullReferenceException();
							}
							if (__this_00.travelling == false) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_CargoPlane_Destinations.Switcher != null) {
									pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo;
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										pWVar7 = func_0x02600b6c();
									}
									Wardraft_CargoPlane_Destinations.get_Current(pWVar7);
								}
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_CargoPlane_Destinations.Switcher != null) {
									pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo;
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										pWVar7 = func_0x02600b6c();
									}
									bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar7);
									if (bVar2) {
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar13 = Wardraft_Maps_MapState._Current_k__BackingField;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										method_02 = 0x0;
										bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
										if (bVar2) {
											pWVar13 = Wardraft_Maps_MapState. _Current_k__BackingField;
											if (pWVar13 == null) goto LAB_02cc02d4;
											if ((pWVar13.noDamage != false) && (__this_00.waitingForPlace == false)) {
												pSVar8 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,3,false,in_x3);
												goto UnityEngine_MonoBehaviour__StartCoroutine;
											}
										}
									}
								}
								pSVar8 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,3,method_02);
								goto UnityEngine_MonoBehaviour__StartCoroutine;
							}
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SaveName()
	{
		int iVar1;
		System_String_o *raw;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar2;
		System_String_o **ppSVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		raw = Wardraft_CargoPlane_TabletKeyboard.get_Text(this.nameKb,method);
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_PlayerProfile_TypeInfo);
		}
		iVar1 = Wardraft_Player_PlayerProfile.TrySetName(raw);
		if (iVar1 != 4) {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar2 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					ppSVar3 = &"LETTERS, NUMBERS AND SPACES ONLY";
					fVar4 = 3.0;
					goto Wardraft_CargoPlane_TabletUi__Say;
				}
				this.editingName = false;
				this.message = "";
				func_0x026009b8(&this.message);
				fVar4 = UnityEngine_Time.get_unscaledTime();
				this._TransitionAt_k__BackingField = fVar4;
			}
			return;
		}
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		ppSVar3 = &"NAME NOT ALLOWED";
		fVar4 = 4.0;
		Wardraft_CargoPlane_TabletUi__Say:
		fVar5 = (pWVar2.Red).r;
		fVar6 = (pWVar2.Red).g;
		fVar7 = (pWVar2.Red).b;
		fVar8 = (pWVar2.Red).a;
		this.message = *ppSVar3;
		func_0x026009b8(&this.message);
		iVar1 = this._Current_k__BackingField;
		(this.messageColor).r = fVar5;
		(this.messageColor).g = fVar6;
		(this.messageColor).b = fVar7;
		(this.messageColor).a = fVar8;
		this.messageTab = iVar1;
		fVar5 = UnityEngine_Time.get_unscaledTime();
		this.messageUntil = fVar5 + fVar4;
		this.dirty = true;
		return;
	}

	private void Render()
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		Il2CppObject *pIVar3;
		System_Collections_Generic_List_MeshRenderer__o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
		System_Collections_Generic_List_TextMeshPro__o *pSVar5;
		int iVar6;
		UnityEngine_Mesh_o *__this_01;
		UnityEngine_Bounds_o UStack_58;

		if (this.mesh != null) {
			UnityEngine_Mesh.Clear(this.mesh,false);
			if (this.mesh != null) {
				UnityEngine_Mesh.SetVertices(this.mesh,this.vs);
				if (this.mesh != null) {
					UnityEngine_Mesh.SetColors(this.mesh,this.cs);
					if (this.mesh != null) {
						UnityEngine_Mesh.SetUVs(this.mesh,0,this.uvs);
						if (this.mesh != null) {
							UnityEngine_Mesh.SetTriangles(this.mesh,this.ts,0,false);
							__this_01 = this.mesh;
							if (__this_01 != null) {
								pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
								UStack_58.m_Center.x = (pUVar4.zeroVector).x;
								UStack_58.m_Center.y = (pUVar4.zeroVector).y;
								UStack_58.m_Center.z = (pUVar4.zeroVector).z;
								UStack_58.m_Extents.x = 1024.0;
								UStack_58.m_Extents.y = 640.0;
								UStack_58.m_Extents.z = 5.0;
								UnityEngine_Mesh.set_bounds(__this_01,&UStack_58);
								pSVar5 = this.texts;
								if (pSVar5 != null) {
									iVar6 = 0;
									while (iVar6 < pSVar5._size) {
										if (iVar6 < this.textCount) {
											if (this.textUsed == null) goto LAB_0270771c;
											bVar1 = System_Collections_Generic_List<bool>.get_Item(this.textUsed,iVar6,  Method_System_Collections_Generic_List<bool>_get_Item__);
										}
										else {
											bVar1 = false;
										}
										if ((this.textR == null) || (pUVar2 =  System_Collections_Generic_List<object>.get_Item(this.textR,iVar6, Method_System_Collections_Generic_List<MeshRenderer>_get_Item__), pUVar2 == null)) goto LAB_0270771c;
										UnityEngine_Renderer.set_forceRenderingOff(pUVar2,bVar1 == false);
										if (bVar1 != false) {
											if ((this.texts == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item( this.texts,iVar6,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), pIVar3 == null)) goto LAB_0270771c;
											(*pIVar3.klass.vtable[0x6a].methodPtr) (pIVar3,0,0,pIVar3.klass.vtable[0x6a].method);
										}
										pSVar5 = this.texts;
										iVar6 = iVar6 + 1;
										if (pSVar5 == null) goto LAB_0270771c;
									}
									if (this.meshR != null) {
										UnityEngine_Renderer.set_forceRenderingOff(this.meshR,false);
										if (this.cam != null) {
											UnityEngine_Camera.Render(this.cam);
											if (this.meshR != null) {
												UnityEngine_Renderer.set_forceRenderingOff(this.meshR,true);
												__this_00 = this.textR;
												if (__this_00 != null) {
													iVar6 = 0;
													goto LAB_027076e8;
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
		goto LAB_0270771c;
		while( true ) {
			UnityEngine_Renderer.set_forceRenderingOff(pUVar2,true);
			__this_00 = this.textR;
			iVar6 = iVar6 + 1;
			if (__this_00 == null) break;
		LAB_027076e8:
			if (__this_00._size <= iVar6) {
				return;
			}
			pUVar2 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar6,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
			if (pUVar2 == null) break;
		}
		LAB_0270771c:
		ThrowNullReferenceException();
	}

	private void Rebuild()
	{
		uint uVar1;
		UnityEngine_Color_o bottom;
		bool bVar2;
		System_Collections_Generic_List_bool__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar3;
		int iVar4;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		System_Collections_Generic_List_Color__o *pSVar6;
		System_Collections_Generic_List_Vector2__o *pSVar7;
		System_Collections_Generic_List_int__o *pSVar8;
		System_Collections_Generic_List_TabletUi_Hit__o *pSVar9;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar10;
		UnityEngine_Rect_o *pUVar11;
		float fVar12;
		UnityEngine_Color_o top;
		Wardraft_CargoPlane_TabletUi_Hit_o WStackY_58;

		pSVar5 = this.vs;
		if (pSVar5 != null) {
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			pSVar6 = this.cs;
			if (pSVar6 != null) {
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				pSVar7 = this.uvs;
				if (pSVar7 != null) {
					pSVar7._size = 0;
					pSVar7._version = pSVar7._version + 1;
					pSVar8 = this.ts;
					if (pSVar8 != null) {
						pSVar8._size = 0;
						pSVar8._version = pSVar8._version + 1;
						pSVar9 = this.hits;
						if (pSVar9 != null) {
							pSVar9._size = 0;
							pSVar9._version = pSVar9._version + 1;
							pUVar11 = &this._CursorRect_k__BackingField;
							(this._CursorRect_k__BackingField).m_Width = 0.0;
							(this._CursorRect_k__BackingField).m_Height = 0.0;
							pUVar11.m_XMin = 0.0;
							pUVar11.m_YMin = 0.0;
							__this_00 = this.textUsed;
							(this._LiveDotRect_k__BackingField).m_Width = 0.0;
							(this._LiveDotRect_k__BackingField).m_Height = 0.0;
							(this._LiveDotRect_k__BackingField).m_XMin = 0.0;
							(this._LiveDotRect_k__BackingField).m_YMin = 0.0;
							if (__this_00 != null) {
								iVar4 = 0;
								do {
									if (__this_00._size <= iVar4) {
										this.textCount = 0;
										bottom.b = 0.55;
										bottom.a = 0.0;
										bottom.r = 0.1;
										bottom.g = 0.35;
										top.b = 0.55;
										top.a = 0.08;
										top.r = 0.1;
										top.g = 0.35;
										Wardraft_CargoPlane_TabletUi.Gradient(this,0.0,0.0,1024.0,120.0,top,bottom,method);
										Wardraft_CargoPlane_TabletUi.LeftColumn(this,method_00);
										Wardraft_CargoPlane_TabletUi.TopBar(this,method_01);
										switch(this._Current_k__BackingField) {
										case 0:
											if (this.editingName == false) {
												Wardraft_CargoPlane_TabletUi.ProfilePage(this,method_02);
												iVar4 = 0;
											}
											else {
												Wardraft_CargoPlane_TabletUi.ProfileEdit(this,method_02);
												iVar4 = 1;
											}
											break;
										case 1:
											bVar2 = Wardraft_CargoPlane_TabletUi.ModesPage(this,method_02);
											iVar4 = 6;
											if (!bVar2) {
												iVar4 = 4;
											}
											break;
										case 2:
											Wardraft_CargoPlane_TabletUi.RankedPage(this,method_02);
											iVar4 = 8;
											break;
										case 3:
											Wardraft_CargoPlane_TabletUi.CodePage(this,method_02);
											iVar4 = 0xc;
											break;
										case 4:
											Wardraft_CargoPlane_TabletUi.SettingsPage(this,method_02);
											iVar4 = 0x10;
											break;
										case 5:
											pMVar3 = method_02;
											if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar3 = extraout_x1_01;
											}
											if (Wardraft_CargoPlane_TabletUi.ShowCreditsTab == false) {
												Wardraft_CargoPlane_TabletUi.ModesPage(this,pMVar3);
											}
											else {
												Wardraft_CargoPlane_TabletUi.CreditsPage(this,pMVar3);
											}
											iVar4 = 0x14;
											break;
										default:
											iVar4 = this._Current_k__BackingField << 2;
										}
										if (iVar4 != this.pageKind) {
											this.pageKind = iVar4;
											fVar12 = UnityEngine_Time.get_unscaledTime();
											this._TransitionAt_k__BackingField = fVar12;
										}
										if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
										if (!bVar2) {
											if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = Wardraft_CargoPlane_Destinations.get_Switching();
											if (!bVar2) {
												return;
											}
										}
										pUVar11.m_XMin = 0.0;
										pUVar11.m_YMin = 0.0;
										(this._CursorRect_k__BackingField).m_Width = 0.0;
										(this._CursorRect_k__BackingField).m_Height = 0.0;
										pMVar3 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
										pSVar9 = this.hits;
										if (pSVar9 != null) {
											pWVar10 = pSVar9._items;
											pSVar9._version = pSVar9._version + 1;
											if (pWVar10 != null) {
												uVar1 = pSVar9._size;
												if (uVar1 < (uint)pWVar10.Length) {
													pSVar9._size = uVar1 + 1;
													pWVar10[(int)uVar1].r.m_XMin = 0.0;
													pWVar10[(int)uVar1].r.m_YMin = 0.0;
													pWVar10[(int)uVar1].r.m_Width = 1024.0;
													pWVar10[(int)uVar1].r.m_Height = 640.0;
													pWVar10[(int)uVar1].id = 99;
												}
												else {
													WStackY_58.r.m_XMin = 0.0;
													WStackY_58.r.m_YMin = 0.0;
													WStackY_58.r.m_Width = 1024.0;
													WStackY_58.r.m_Height = 640.0;
													WStackY_58.id = 99;
													System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(pSVar9,&WStackY_58, *(MethodInfo_3686B50 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
												return;
											}
										}
										ThrowNullReferenceException();
									}
									System_Collections_Generic_List<bool>.set_Item(__this_00,iVar4,false,  Method_System_Collections_Generic_List<bool>_set_Item__);
									__this_00 = this.textUsed;
									iVar4 = iVar4 + 1;
									method = extraout_x1_00;
								} while (__this_00 != null);
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LeftColumn()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		UnityEngine_Color_o UVar6;
		UnityEngine_Color_o inner;
		UnityEngine_Color_o *pUVar7;
		UnityEngine_Color_o *pUVar8;
		UnityEngine_Color_o *pUVar9;
		bool bVar10;
		int iVar11;
		Wardraft_CargoPlane_TabletUi_c *method_00;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar12;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		UnityEngine_Color_o *pUVar13;
		System_Int32_array *pSVar14;
		System_String_array *pSVar15;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar16;
		System_String_o *s;
		int iVar17;
		ulong uVar18;
		ulong uVar19;
		float fVar20;
		float fVar21;
		float y0;
		float y1;
		float fVar22;
		float fVar23;
		float cy;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o UVar24;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o UVar25;
		UnityEngine_Color_o c_03;
		UnityEngine_Color_o UVar26;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		fStack_b4 = 0.76;
		iVar17 = 0x10;
		fStack_b8 = 0.9;
		fStack_a4 = 0.55;
		fStack_a8 = 0.05;
		fStack_ac = 0.14;
		fStack_b0 = 0.21;
		uVar18 = 0;
		do {
			method_00 = Wardraft_CargoPlane_TabletUi_TypeInfo;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar11 = Wardraft_CargoPlane_TabletUi.get_VisibleTabs(method_00);
			if ((long)iVar11 <= (long)uVar18) {
				pMVar12 = extraout_x1;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_07;
				}
				pUVar13 = &Wardraft_CargoPlane_TabletUi.Line;
				UVar24 = *pUVar13;
				UVar26 = *pUVar13;
				UVar25 = *pUVar13;
				UVar6 = *pUVar13;
				iVar17 = this.vs._size;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_09;
				}
				Wardraft_CargoPlane_TabletUi.V(this,203.0,16.0,UVar6,Wardraft_CargoPlane_TabletUi.Solid,pMVar12);
				Wardraft_CargoPlane_TabletUi.V(this,204.0,16.0,UVar25, Wardraft_CargoPlane_TabletUi.Solid,method_01);
				Wardraft_CargoPlane_TabletUi.V(this,204.0,624.0,UVar26, Wardraft_CargoPlane_TabletUi.Solid,method_02);
				Wardraft_CargoPlane_TabletUi.V(this,203.0,624.0,UVar24, Wardraft_CargoPlane_TabletUi.Solid,method_03);
				iVar11 = iVar17 + 2;
				pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
				__this_00 = this.ts;
				if (__this_00 != null) {
					pSVar14 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar14 != null) {
						uVar5 = __this_00._size;
						if (uVar5 < (uint)pSVar14.Length) {
							__this_00._size = uVar5 + 1;
							pSVar14[(int)uVar5] = iVar17;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar17, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar14 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar14 != null) {
							uVar5 = __this_00._size;
							if (uVar5 < (uint)pSVar14.Length) {
								__this_00._size = uVar5 + 1;
								pSVar14[(int)uVar5] = iVar17 + 1;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar17 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar14 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar14 != null) {
								uVar5 = __this_00._size;
								if (uVar5 < (uint)pSVar14.Length) {
									__this_00._size = uVar5 + 1;
									pSVar14[(int)uVar5] = iVar11;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar11, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar14 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar14 != null) {
									uVar5 = __this_00._size;
									if (uVar5 < (uint)pSVar14.Length) {
										__this_00._size = uVar5 + 1;
										pSVar14[(int)uVar5] = iVar17;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar17, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
										__this_00 = this.ts;
										if (__this_00 == null) goto LAB_027132e0;
									}
									pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar14 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar14 != null) {
										uVar5 = __this_00._size;
										if (uVar5 < (uint)pSVar14.Length) {
											__this_00._size = uVar5 + 1;
											pSVar14[(int)uVar5] = iVar11;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar11, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											__this_00 = this.ts;
											if (__this_00 == null) goto LAB_027132e0;
										}
										pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar14 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										if (pSVar14 != null) {
											uVar5 = __this_00._size;
											if (uVar5 < (uint)pSVar14.Length) {
												__this_00._size = uVar5 + 1;
												pSVar14[(int)uVar5] = iVar17 + 3;
												return;
											}
											uVar5 = __this_00._size;
											FUN_035f38b4(__this_00,uVar5 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
											pSVar14 = __this_00._items;
											__this_00._size = uVar5 + 1;
											if (pSVar14 != null) {
												if (uVar5 < (uint)pSVar14.Length) {
													pSVar14[(int)uVar5] = iVar17 + 3;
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
		LAB_027132e0:
				ThrowNullReferenceException();
			}
			uVar19 = (ulong)(uint)this._Current_k__BackingField;
			y0 = (float)iVar17;
			y1 = y0 + 92.0;
			pMVar12 = extraout_x1;
			if (uVar18 == uVar19) {
				(this._FocusRect_k__BackingField).m_XMin = 16.0;
				(this._FocusRect_k__BackingField).m_YMin = y0;
				(this._FocusRect_k__BackingField).m_Width = 174.0;
				(this._FocusRect_k__BackingField).m_Height = y1 - y0;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_00;
				}
				pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				pUVar13 = &pWVar16.PanelHi;
				pUVar7 = &pWVar16.PanelHi;
				pUVar8 = &pWVar16.PanelHi;
				pUVar9 = &pWVar16.PanelHi;
		LAB_02708eec:
				fVar20 = pUVar8.b;
				fVar21 = pUVar13.r;
				fVar22 = pUVar7.g;
				fVar23 = pUVar9.a;
			}
			else {
				fVar20 = fStack_b0;
				fVar21 = fStack_a8;
				fVar22 = fStack_ac;
				fVar23 = 0.95;
				if (uVar18 + 1 != (ulong)(uint)this.pressedId) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar12 = extraout_x1_01;
					}
					pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					pUVar13 = &pWVar16.Panel;
					pUVar7 = &pWVar16.Panel;
					pUVar8 = &pWVar16.Panel;
					pUVar9 = &pWVar16.Panel;
					goto LAB_02708eec;
				}
			}
			UVar6.g = fVar22;
			UVar6.r = fVar21;
			UVar6.b = fVar20;
			UVar6.a = fVar23;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,16.0,y0,190.0,y1,12.0,UVar6,pMVar12);
			pMVar12 = extraout_x1_02;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar12 = extraout_x1_03;
			}
			pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			if (uVar18 == uVar19) {
				pUVar13 = &pWVar16.Cyan;
				pUVar7 = &pWVar16.Cyan;
				pUVar8 = &pWVar16.Cyan;
				fVar20 = (pWVar16.Cyan).a;
			}
			else {
				pUVar13 = &pWVar16.CyanDim;
				pUVar7 = &pWVar16.CyanDim;
				pUVar8 = &pWVar16.CyanDim;
				fVar20 = fStack_a4;
			}
			if (this == null) {
		LAB_027092a8:
				ThrowNullReferenceException();
			}
			UVar25.r = pUVar13.r;
			UVar25.g = pUVar7.g;
			UVar25.b = pUVar8.b;
			UVar25.a = fVar20;
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,UVar25,pMVar12);
			pMVar12 = extraout_x1_04;
			if (uVar18 == uVar19) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_05;
				}
				pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				fVar23 = (pWVar16.Cyan).r;
				fVar22 = (pWVar16.Cyan).a;
				fVar20 = (pWVar16.Cyan).b;
				fVar21 = (pWVar16.Cyan).g;
			}
			else {
				fVar23 = 0.5;
				fVar22 = 1.0;
				fVar20 = fStack_b8;
				fVar21 = fStack_b4;
			}
			if ((uint)uVar18 < 6) {
				cy = y0 + 34.0;
				switch(uVar18 & 0xffffffff) {
				case 0:
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar12 = extraout_x1_06;
					}
					bVar10 = uVar18 != uVar19;
					pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					lVar1 = 0x54;
					if (bVar10) {
						lVar1 = 0x44;
					}
					lVar2 = 0x58;
					if (bVar10) {
						lVar2 = 0x48;
					}
					lVar3 = 0x5c;
					if (bVar10) {
						lVar3 = 0x4c;
					}
					lVar4 = 0x60;
					if (bVar10) {
						lVar4 = 0x50;
					}
					inner.g = (float)*(undefined4 *)(&pWVar16.ShowCreditsTab + lVar2);
					inner.r = (float)*(undefined4 *)(&pWVar16.ShowCreditsTab + lVar1);
					inner.b = (float)*(undefined4 *)(&pWVar16.ShowCreditsTab + lVar3);
					inner.a = *(float *)(&pWVar16.ShowCreditsTab + lVar4);
					c.g = fVar21;
					c.r = fVar23;
					c.a = fVar22;
					c.b = fVar20;
					Wardraft_CargoPlane_TabletUi.Avatar(this,103.0,cy,22.0,c,inner,pMVar12);
					break;
				case 1:
					c_01.g = fVar21;
					c_01.r = fVar23;
					c_01.a = fVar22;
					c_01.b = fVar20;
					Wardraft_CargoPlane_TabletUi.Icon(this,0,75.0,cy + -21.0,131.0,cy + 21.0,c_01,in_x2);
					break;
				case 2:
					c_00.g = fVar21;
					c_00.r = fVar23;
					c_00.a = fVar22;
					c_00.b = fVar20;
					Wardraft_CargoPlane_TabletUi.Chevrons(this,103.0,cy,20.0,c_00,pMVar12);
					break;
				case 3:
					c_03.g = fVar21;
					c_03.r = fVar23;
					c_03.a = fVar22;
					c_03.b = fVar20;
					Wardraft_CargoPlane_TabletUi.People(this,103.0,cy,c_03,pMVar12);
					break;
				case 4:
					UVar24.g = fVar21;
					UVar24.r = fVar23;
					UVar24.a = fVar22;
					UVar24.b = fVar20;
					Wardraft_CargoPlane_TabletUi.Gear(this,103.0,cy,19.0,UVar24,pMVar12);
					break;
				case 5:
					UVar26.g = fVar21;
					UVar26.r = fVar23;
					UVar26.a = fVar22;
					UVar26.b = fVar20;
					Wardraft_CargoPlane_TabletUi.Sheet(this,103.0,cy,UVar26,pMVar12);
				}
			}
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			pSVar15 = pWVar16.TabNames;
			if (pSVar15 == null) goto LAB_027092a8;
			s = pSVar15[uVar18];
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar16 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			}
			bVar10 = uVar18 != uVar19;
			lVar1 = 0x84;
			if (bVar10) {
				lVar1 = 0x94;
			}
			lVar2 = 0x88;
			if (bVar10) {
				lVar2 = 0x98;
			}
			lVar3 = 0x8c;
			if (bVar10) {
				lVar3 = 0x9c;
			}
			lVar4 = 0x90;
			if (bVar10) {
				lVar4 = 0xa0;
			}
			c_02.a = *(undefined4 *)(&pWVar16.ShowCreditsTab + lVar4);
			c_02.b = *(undefined4 *)(&pWVar16.ShowCreditsTab + lVar3);
			c_02.g = *(undefined4 *)(&pWVar16.ShowCreditsTab + lVar2);
			c_02.r = *(undefined4 *)(&pWVar16.ShowCreditsTab + lVar1);
			in_x2 = 0x202;
			Wardraft_CargoPlane_TabletUi.Text(this,s,22.0,y0 + 60.0,184.0,y0 + 84.0,c_02,0x202,in_x3);
			Wardraft_CargoPlane_TabletUi.AddHit(this,16.0,y0,190.0,y1,(uint)uVar18 + 1,in_x2);
			iVar17 = iVar17 + 0x66;
			uVar18 = uVar18 + 1;
		} while( true );
	}

	private void TopBar()
	{
		UnityEngine_Color_o *pUVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		bool bVar6;
		System_String_o *s;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar7;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar8;
		System_Int32_array *pSVar9;
		System_String_array *pSVar10;
		uint uVar11;
		uint uVar12;
		int iVar13;
		int iVar14;
		UnityEngine_Color_o UVar15;
		UnityEngine_Color_o UVar16;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
		}
		pSVar10 = Wardraft_CargoPlane_TabletUi.TabNames;
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar10[this._Current_k__BackingField],222.0,16.0,520.0,52.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
		Wardraft_CargoPlane_TabletUi.Rect(this,222.0,60.0,1004.0,61.0, Wardraft_CargoPlane_TabletUi.Line,method_00);
		Wardraft_CargoPlane_TabletUi.Rect(this,222.0,59.0,300.0,62.0,Wardraft_CargoPlane_TabletUi.Cyan,method_01);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		s = Wardraft_CargoPlane_Destinations.get_PlaneLabel();
		bVar6 = Wardraft_CargoPlane_Destinations.get_Switching();
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
		}
		pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		lVar2 = 0x14;
		if (!bVar6) {
			lVar2 = 0x94;
		}
		lVar3 = 0x18;
		if (!bVar6) {
			lVar3 = 0x98;
		}
		lVar4 = 0x1c;
		if (!bVar6) {
			lVar4 = 0x9c;
		}
		lVar5 = 0x20;
		if (!bVar6) {
			lVar5 = 0xa0;
		}
		UVar15.a = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar5);
		UVar15.b = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar4);
		UVar15.g = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar3);
		UVar15.r = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar2);
		Wardraft_CargoPlane_TabletUi.Text(this,s,540.0,22.0,892.0,50.0,UVar15,0x204,in_x3);
		uVar12 = 0;
		iVar14 = 0x390;
		iVar13 = 0x28;
		do {
			bVar6 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			uVar11 = 4;
			if (!bVar6) {
				uVar11 = 2;
			}
			pMVar7 = extraout_x1_00;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
				pMVar7 = extraout_x1_01;
			}
			pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			bVar6 = uVar11 <= uVar12;
			lVar2 = 0x18;
			if (bVar6) {
				lVar2 = 0x28;
			}
			lVar3 = 0x14;
			if (bVar6) {
				lVar3 = 0x24;
			}
			lVar4 = 0x1c;
			if (bVar6) {
				lVar4 = 0x2c;
			}
			lVar5 = 0x20;
			if (bVar6) {
				lVar5 = 0x30;
			}
			UVar16.a = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar5);
			UVar16.b = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar4);
			UVar16.g = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar2);
			UVar16.r = *(undefined4 *)(&pWVar8.ShowCreditsTab + lVar3);
			Wardraft_CargoPlane_TabletUi.Rect(this,(float)iVar14,(float)iVar13,(float)(iVar14 + 6),46.0,UVar16,pMVar7);
			iVar13 = iVar13 + -5;
			uVar12 = uVar12 + 1;
			iVar14 = iVar14 + 9;
		} while (iVar13 != 0x14);
		pMVar7 = extraout_x1_02;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar7 = extraout_x1_03;
		}
		Wardraft_CargoPlane_TabletUi.Frame(this,956.0,26.0,994.0,46.0,2.0, Wardraft_CargoPlane_TabletUi.Cyan,pMVar7);
		Wardraft_CargoPlane_TabletUi.Rect(this,994.0,31.0,998.0,41.0,Wardraft_CargoPlane_TabletUi.Cyan,method_02);
		pUVar1 = &Wardraft_CargoPlane_TabletUi.Cyan;
		c_00 = *pUVar1;
		c = *pUVar1;
		UVar16 = *pUVar1;
		UVar15 = *pUVar1;
		pMVar7 = extraout_x1_04;
		iVar14 = this.vs._size;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar7 = extraout_x1_06;
		}
		Wardraft_CargoPlane_TabletUi.V(this,960.0,30.0,UVar15,Wardraft_CargoPlane_TabletUi.Solid, pMVar7);
		Wardraft_CargoPlane_TabletUi.V(this,986.0,30.0,UVar16,Wardraft_CargoPlane_TabletUi.Solid, method_03);
		Wardraft_CargoPlane_TabletUi.V(this,986.0,42.0,c,Wardraft_CargoPlane_TabletUi.Solid, method_04);
		Wardraft_CargoPlane_TabletUi.V(this,960.0,42.0,c_00,Wardraft_CargoPlane_TabletUi.Solid, method_05);
		iVar13 = iVar14 + 2;
		pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar9 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar9 != null) {
				uVar12 = __this_00._size;
				if (uVar12 < (uint)pSVar9.Length) {
					__this_00._size = uVar12 + 1;
					pSVar9[(int)uVar12] = iVar14;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar9 != null) {
					uVar12 = __this_00._size;
					if (uVar12 < (uint)pSVar9.Length) {
						__this_00._size = uVar12 + 1;
						pSVar9[(int)uVar12] = iVar14 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar9 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar9 != null) {
						uVar12 = __this_00._size;
						if (uVar12 < (uint)pSVar9.Length) {
							__this_00._size = uVar12 + 1;
							pSVar9[(int)uVar12] = iVar13;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar13, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar9 != null) {
							uVar12 = __this_00._size;
							if (uVar12 < (uint)pSVar9.Length) {
								__this_00._size = uVar12 + 1;
								pSVar9[(int)uVar12] = iVar14;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar9 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar9 != null) {
								uVar12 = __this_00._size;
								if (uVar12 < (uint)pSVar9.Length) {
									__this_00._size = uVar12 + 1;
									pSVar9[(int)uVar12] = iVar13;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar9 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar9 != null) {
									uVar12 = __this_00._size;
									if (uVar12 < (uint)pSVar9.Length) {
										__this_00._size = uVar12 + 1;
										pSVar9[(int)uVar12] = iVar14 + 3;
										return;
									}
									uVar12 = __this_00._size;
									FUN_035f38b4(__this_00,uVar12 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar9 = __this_00._items;
									__this_00._size = uVar12 + 1;
									if (pSVar9 != null) {
										if (uVar12 < (uint)pSVar9.Length) {
											pSVar9[(int)uVar12] = iVar14 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void ProfilePage()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		System_String_o **ppSVar5;
		uint uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o inner;
		UnityEngine_Color_o fill_00;
		UnityEngine_Color_o fill_01;
		UnityEngine_Color_o fill_02;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		bool bVar17;
		int iVar18;
		int iVar19;
		int v;
		System_String_o *pSVar20;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_05;
		MethodInfo *pMVar21;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar22;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar23;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		System_String_array *pSVar24;
		ulong uVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;

		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_PlayerProfile_TypeInfo,method);
		}
		pSVar20 = Wardraft_Player_PlayerProfile.get_Name();
		pMVar21 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			pMVar21 = extraout_x1_01;
		}
		pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar25 = (pWVar22.Panel).b;
		uVar11 = (pWVar22.Panel).r;
		uVar12 = (pWVar22.Panel).g;
		fill.g = (float)uVar12;
		fill.r = (float)uVar11;
		fill.b = (float)uVar25;
		fill.a = (pWVar22.Panel).a;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,76.0,1004.0,290.0,16.0,fill,pMVar21);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Line,method_00);
		pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar26 = (pWVar22.Panel).b;
		uVar13 = (pWVar22.Panel).r;
		uVar14 = (pWVar22.Panel).g;
		inner.g = (float)uVar14;
		inner.r = (float)uVar13;
		inner.b = (float)uVar26;
		inner.a = (pWVar22.Panel).a;
		Wardraft_CargoPlane_TabletUi.Avatar(this,330.0,183.0,82.0,pWVar22.Cyan,inner,method_01);
		Wardraft_CargoPlane_TabletUi.Text(this,"NAME",450.0,98.0,980.0,126.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
		if (pSVar20 != null) {
			iVar18 = pSVar20._stringLength;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			if (iVar18 < 1) {
				fVar29 = (pWVar22.TextDim).r;
				fVar30 = (pWVar22.TextDim).g;
				fVar31 = (pWVar22.TextDim).b;
				fVar32 = (pWVar22.TextDim).a;
				pSVar20 = "NO NAME SET";
			}
			else {
				fVar29 = (pWVar22.TextC).r;
				fVar30 = (pWVar22.TextC).g;
				fVar31 = (pWVar22.TextC).b;
				fVar32 = (pWVar22.TextC).a;
			}
			c.g = fVar30;
			c.r = fVar29;
			c.a = fVar32;
			c.b = fVar31;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar20,450.0,126.0,984.0,186.0,c,0x201,in_x3);
			iVar18 = this.pressedId;
			pMVar21 = extraout_x1_02;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_03;
			}
			pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			bVar17 = iVar18 != 0x5a;
			lVar1 = 100;
			if (bVar17) {
				lVar1 = 0x74;
			}
			lVar2 = 0x68;
			if (bVar17) {
				lVar2 = 0x78;
			}
			lVar3 = 0x6c;
			if (bVar17) {
				lVar3 = 0x7c;
			}
			lVar4 = 0x70;
			if (bVar17) {
				lVar4 = 0x80;
			}
			fill_00.g = (float)*(undefined4 *)(&pWVar22.ShowCreditsTab + lVar2);
			fill_00.r = (float)*(undefined4 *)(&pWVar22.ShowCreditsTab + lVar1);
			fill_00.b = (float)*(undefined4 *)(&pWVar22.ShowCreditsTab + lVar3);
			fill_00.a = *(float *)(&pWVar22.ShowCreditsTab + lVar4);
			Wardraft_CargoPlane_TabletUi.Chamfer(this,450.0,204.0,690.0,266.0,12.0,fill_00,pMVar21);
			pMVar21 = extraout_x1_04;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_05;
			}
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Cyan,pMVar21);
			pMVar21 = 0x202;
			Wardraft_CargoPlane_TabletUi.Text(this,"EDIT NAME",460.0,216.0,680.0,254.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
			Wardraft_CargoPlane_TabletUi.AddHit(this,450.0,204.0,690.0,266.0,0x5a,pMVar21);
			ppSVar5 = &this.message;
			if (this.messageTab != this._Current_k__BackingField) {
				ppSVar5 = &"";
			}
			pSVar20 = *ppSVar5;
			if (pSVar20 != null) {
				if (0 < pSVar20._stringLength) {
					Wardraft_CargoPlane_TabletUi.Text(this,pSVar20,706.0,216.0,990.0,254.0,this.messageColor,0x201,in_x3);
				}
				if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar18 = Wardraft_Player_PlayerProfile.get_Kills();
				iVar19 = Wardraft_Player_PlayerProfile.get_Deaths();
				fVar29 = (float)iVar18;
				if (0 < iVar19) {
					fVar29 = fVar29 / (float)iVar19;
				}
				uVar28 = 0;
				pMVar21 = extraout_x1_06;
				while( true ) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_07;
					}
					pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					uVar27 = (pWVar22.Panel).b;
					uVar15 = (pWVar22.Panel).r;
					uVar16 = (pWVar22.Panel).g;
					fill_01.g = (float)uVar16;
					fill_01.r = (float)uVar15;
					fVar30 = (float)(int)uVar28 * 158.8 + 222.0;
					fill_01.b = (float)uVar27;
					fill_01.a = (pWVar22.Panel).a;
					Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar30,306.0,fVar30 + 146.8,438.0,10.0,fill_01,pMVar21);
					pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					uVar7 = (pWVar22.CyanDim).r;
					uVar8 = (pWVar22.CyanDim).g;
					c_01.g = (float)uVar8;
					c_01.r = (float)uVar7;
					c_01.b = (pWVar22.CyanDim).b;
					c_01.a = 0.55;
					Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_01,method_02);
					pSVar24 = Wardraft_CargoPlane_TabletUi.StatNames;
					if (pSVar24 == null) break;
					fVar31 = fVar30 + 146.8 + -8.0;
					pMVar21 = 0x202;
					Wardraft_CargoPlane_TabletUi.Text(this,pSVar24[uVar28],fVar30 + 8.0,322.0,fVar31,348.0, Wardraft_CargoPlane_TabletUi.TextDim,0x202,in_x3);
					switch(uVar28 & 0xffffffff) {
					case 0:
						v = iVar18;
						break;
					case 1:
						v = iVar19;
						break;
					case 2:
						pSVar20 = Wardraft_CargoPlane_TabletUi.KdString(this,fVar29,method_03);
						goto code_r0x02709e20;
					case 3:
						if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						v = Wardraft_Player_PlayerProfile.get_Matches();
						break;
					default:
						if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						v = Wardraft_Player_PlayerProfile.get_Wins();
					}
					pSVar20 = Wardraft_CargoPlane_TabletUi.Num(this,v,pMVar21);
		code_r0x02709e20:
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					bVar17 = uVar28 != 2;
					lVar1 = 0x14;
					if (bVar17) {
						lVar1 = 0x84;
					}
					lVar2 = 0x18;
					if (bVar17) {
						lVar2 = 0x88;
					}
					lVar3 = 0x1c;
					if (bVar17) {
						lVar3 = 0x8c;
					}
					lVar4 = 0x20;
					if (bVar17) {
						lVar4 = 0x90;
					}
					c_00.a = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar4);
					c_00.b = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar3);
					c_00.g = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar2);
					c_00.r = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar1);
					Wardraft_CargoPlane_TabletUi.Text(this,pSVar20,fVar30 + 8.0,362.0,fVar31,418.0,c_00,0x202,in_x3);
					uVar28 = uVar28 + 1;
					pMVar21 = method_04;
					if (uVar28 == 5) {
						fill_02.b = 0.055;
						fill_02.r = 0.015;
						fill_02.g = 0.035;
						fill_02.a = 1.0;
						Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,454.0,620.0,612.0,14.0,fill_02,method_04);
						pMVar21 = extraout_x1_08;
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar21 = extraout_x1_09;
						}
						pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						uVar9 = (pWVar22.CyanDim).r;
						uVar10 = (pWVar22.CyanDim).g;
						c_02.g = (float)uVar10;
						c_02.r = (float)uVar9;
						c_02.b = (pWVar22.CyanDim).b;
						c_02.a = 0.7;
						Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_02,pMVar21);
						Wardraft_CargoPlane_TabletUi.Lock(this,282.0,520.0,1.6, Wardraft_CargoPlane_TabletUi.TextDim,method_05);
						Wardraft_CargoPlane_TabletUi.Text(this,"CUSTOMIZATION",330.0,494.0,604.0,534.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
						Wardraft_CargoPlane_TabletUi.Text(this,"COMING SOON",330.0,538.0,604.0,568.0, Wardraft_CargoPlane_TabletUi.Amber,0x201,in_x3);
						pMVar21 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
						__this_00 = this.hits;
						if (__this_00 != null) {
							pWVar23 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pWVar23 != null) {
								uVar6 = __this_00._size;
								if (uVar6 < (uint)pWVar23.Length) {
									__this_00._size = uVar6 + 1;
									pWVar23[(int)uVar6].r.m_XMin = 222.0;
									pWVar23[(int)uVar6].r.m_YMin = 454.0;
									pWVar23[(int)uVar6].r.m_Width = 398.0;
									pWVar23[(int)uVar6].r.m_Height = 158.0;
									pWVar23[(int)uVar6].id = 0xc;
								}
								else {
									System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **) (*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
								}
								return;
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private string Num(int v)
	{
		System_Text_StringBuilder_o *pSVar1;
		System_String_o *pSVar2;

		if ((this.sb != null) && (pSVar1 = System_Text_StringBuilder.Clear(this.sb), pSVar1 != null)) {
			System_Text_StringBuilder.Append(pSVar1,v);
			pSVar1 = this.sb;
			if (pSVar1 != null) {
				pSVar2 =  (*(pSVar1.klass.vtable)._3_ToString.methodPtr) (pSVar1,(pSVar1.klass.vtable)._3_ToString.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private string KdString(float v)
	{
		System_Text_StringBuilder_o *pSVar1;
		System_String_o *pSVar2;
		float __this_00;
		float fStack_14;

		fStack_14 = v;
		if (this.sb != null) {
			pSVar1 = System_Text_StringBuilder.Clear(this.sb);
			pSVar2 = System_Single.ToString(__this_00,&fStack_14,"0.00");
			if (pSVar1 != null) {
				System_Text_StringBuilder.Append(pSVar1,pSVar2);
				pSVar1 = this.sb;
				if (pSVar1 != null) {
					pSVar2 =  (*(pSVar1.klass.vtable)._3_ToString.methodPtr) (pSVar1,(pSVar1.klass.vtable)._3_ToString.method);
					return pSVar2;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ProfileEdit()
	{
		System_String_o **ppSVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		ushort c;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		System_String_o *label;
		MethodInfo *extraout_x1;
		System_String_o *pSVar6;
		Wardraft_CargoPlane_TabletKeyboard_o *pWVar7;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		int iVar9;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar10;
		System_String_array *pSVar11;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar12;
		System_String_o *__this_01;
		int index;
		uint uVar13;
		int iVar14;
		float fVar15;
		float y0;
		float y1;
		float x0;
		UnityEngine_Color_o c_00;
		undefined8 uStack_58;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
		}
		pMVar8 = 0x201;
		Wardraft_CargoPlane_TabletUi.Text(this,"NAME YOUR DRAFTER",222.0,74.0,700.0,100.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
		Wardraft_CargoPlane_TabletUi.EntryField(this,this.nameKb,222.0,104.0,1004.0,170.0,pMVar8);
		ppSVar1 = &this.message;
		if (this.messageTab != this._Current_k__BackingField) {
			ppSVar1 = &"";
		}
		pSVar6 = *ppSVar1;
		if (0 < pSVar6._stringLength) {
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar6,222.0,176.0,1004.0,204.0,this.messageColor,0x201,in_x3);
		}
		pSVar6 = "SAVE";
		pWVar7 = this.nameKb;
		uVar13 = 0;
		iVar14 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_CargoPlane_TabletKeyboard.Rows;
			if (pSVar11 == null) goto LAB_0270e510;
			if ((int)pSVar11.Length <= (int)uVar13) break;
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar11 = Wardraft_CargoPlane_TabletKeyboard.Rows;
				if (pSVar11 == null) goto LAB_0270e510;
			}
			__this_01 = pSVar11[(int)uVar13];
			if (__this_01 == null) goto LAB_0270e510;
			y0 = (float)(int)uVar13 * 80.8 + 212.0;
			iVar9 = __this_01._stringLength;
			fVar15 = 39.1;
			if ((uVar13 & 0xfffffffe) != 2) {
				fVar15 = 0.0;
			}
			y1 = y0 + 80.8 + -6.0;
			if (0 < iVar9) {
				index = 0;
				do {
					c = System_String.get_Chars(__this_01,index);
					pMVar8 = extraout_x1_00;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
						pMVar8 = extraout_x1_01;
					}
					x0 = fVar15 + 222.0 + (float)index * 78.2;
					label = Wardraft_CargoPlane_TabletUi.CharString(c,pMVar8);
					Wardraft_CargoPlane_TabletUi.Key(this,x0,y0,x0 + 78.2 + -6.0,y1,label,iVar14 + index + 100,false,in_x4);
					iVar9 = __this_01._stringLength;
					index = index + 1;
				} while (index < iVar9);
				iVar14 = iVar14 + index;
			}
			if (uVar13 == 3) {
				Wardraft_CargoPlane_TabletUi.Key(this,fVar15 + 222.0 + (float)iVar9 * 78.2,y0,1004.0,y1,"",0x8d,true,in_x4);
			}
			uVar13 = uVar13 + 1;
		}
		Wardraft_CargoPlane_TabletUi.Key(this,222.0,535.2,372.4,610.0,"CLEAR",0x8c,false,in_x4);
		Wardraft_CargoPlane_TabletUi.Key(this,378.4,535.2,685.19995,610.0,"SPACE",0x8e,false,in_x4);
		pMVar8 = 0x0;
		Wardraft_CargoPlane_TabletUi.Key(this,691.19995,535.2,841.6,610.0,"CANCEL",0x90,false,in_x4);
		if (pWVar7 != null) {
			iVar14 = pWVar7._Length_k__BackingField;
			method_00 = (ulong)(0 < iVar14);
			Wardraft_CargoPlane_TabletUi.ToneButton(this,847.6,535.2,1004.0,610.0,10.0,(uint)(byte)~(0 < iVar14),method_00);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			lVar2 = 0x84;
			if (iVar14 < 1) {
				lVar2 = 0x94;
			}
			lVar3 = 0x88;
			if (iVar14 < 1) {
				lVar3 = 0x98;
			}
			lVar4 = 0x8c;
			if (iVar14 < 1) {
				lVar4 = 0x9c;
			}
			lVar5 = 0x90;
			if (iVar14 < 1) {
				lVar5 = 0xa0;
			}
			c_00.r = *(undefined4 *)(&pWVar12.ShowCreditsTab + lVar2);
			c_00.g = *(undefined4 *)(&pWVar12.ShowCreditsTab + lVar3);
			c_00.b = *(undefined4 *)(&pWVar12.ShowCreditsTab + lVar4);
			c_00.a = *(undefined4 *)(&pWVar12.ShowCreditsTab + lVar5);
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar6,853.6,550.16003,998.0,595.04,c_00,0x202,pMVar8);
			pMVar8 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
			__this_00 = this.hits;
			if (__this_00 != null) {
				pWVar10 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pWVar10 != null) {
					uVar13 = __this_00._size;
					if (uVar13 < (uint)pWVar10.Length) {
						__this_00._size = uVar13 + 1;
						pWVar10[(int)uVar13].r.m_XMin = 847.6;
						pWVar10[(int)uVar13].r.m_YMin = 535.2;
						pWVar10[(int)uVar13].r.m_Width = 156.40002;
						pWVar10[(int)uVar13].r.m_Height = 74.79999;
						pWVar10[(int)uVar13].id = 0x8f;
					}
					else {
						uStack_58._0_4_ = 847.6;
						uStack_58._4_4_ = 535.2;
						System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&uStack_58, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_0270e510:
		ThrowNullReferenceException();
	}

	private void EntryField(TabletKeyboard kb, float x0, float y0, float x1, float y1)
	{
		ushort uVar1;
		System_String_o *s;
		TMPro_TextMeshPro_o *__this_00;
		Wardraft_CargoPlane_TabletKeyboard_o *extraout_x1;
		Wardraft_CargoPlane_TabletKeyboard_o *extraout_x1_00;
		Wardraft_CargoPlane_TabletKeyboard_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		System_Text_StringBuilder_o *__this_01;
		int i;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Bounds_o UStack_78;

		method_00 = kb;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,12.0,Wardraft_CargoPlane_TabletUi.PanelHi, method_00);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Cyan,method_01);
		if (kb != null) {
			fVar3 = x0 + 20.0;
			if (kb._Length_k__BackingField < 1) {
		LAB_0270e0e8:
				fVar2 = (y1 - y0) * 0.22;
				fVar4 = fVar3 + 4.0;
				if (x1 + -16.0 <= fVar3 + 4.0) {
					fVar4 = x1 + -16.0;
				}
				fVar3 = fVar2 + y0;
				(this._CursorRect_k__BackingField).m_XMin = fVar4;
				(this._CursorRect_k__BackingField).m_YMin = fVar3;
				(this._CursorRect_k__BackingField).m_Width = 4.0;
				(this._CursorRect_k__BackingField).m_Height = (y1 - fVar2) - fVar3;
				return;
			}
			if (this.sb != null) {
				System_Text_StringBuilder.Clear(this.sb);
				__this_01 = this.sb;
				if (0 < kb._Length_k__BackingField) {
					i = 0;
					do {
						uVar1 = Wardraft_CargoPlane_TabletKeyboard.get_Item(kb,i,method);
						if (__this_01 == null) goto LAB_0270e14c;
						method = 0x0;
						System_Text_StringBuilder.Append(__this_01,uVar1);
						__this_01 = this.sb;
						i = i + 1;
					} while (i < kb._Length_k__BackingField);
				}
				if (__this_01 != null) {
					s =  (*(__this_01.klass.vtable)._3_ToString.methodPtr) (__this_01,(__this_01.klass.vtable)._3_ToString.method);
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
					}
					__this_00 = Wardraft_CargoPlane_TabletUi.Text(this,s,fVar3,y0 + 10.0,x1 + -20.0,y1 + -10.0, Wardraft_CargoPlane_TabletUi.TextC,0x201, in_x3);
					if (__this_00 != null) {
						method_02 = 0x0;
						(*(__this_00.klass.vtable)._106_ForceMeshUpdate.methodPtr) (__this_00,0,0,(__this_00.klass.vtable)._106_ForceMeshUpdate.method);
						TMPro_TMP_Text.get_textBounds(&UStack_78,__this_00);
						fVar4 = (fVar3 + x1 + -20.0) * 0.5 + UStack_78.m_Center.x + UStack_78.m_Extents.x;
						uVar1 = Wardraft_CargoPlane_TabletKeyboard.get_Item(kb,kb._Length_k__BackingField + -1,method_02);
						fVar3 = fVar4 + 12.0;
						if (uVar1 != 0x20) {
							fVar3 = fVar4;
						}
						goto LAB_0270e0e8;
					}
				}
			}
		}
		LAB_0270e14c:
		ThrowNullReferenceException();
	}

	private void Keyboard(TabletKeyboard kb, float x0, float y0, float x1, float y1, string action, bool names)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		ushort c;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		System_String_o *label;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		int iVar6;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar7;
		System_String_array *pSVar8;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar9;
		System_String_o *__this_01;
		int index;
		uint uVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float x0_00;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o c_00;

		fVar15 = (x1 - x0) / 10.0;
		uVar10 = 0;
		iVar11 = 0;
		fVar16 = (y1 - y0) / 5.0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_CargoPlane_TabletKeyboard.Rows;
			if (pSVar8 == null) goto LAB_0270e510;
			if ((int)pSVar8.Length <= (int)uVar10) break;
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar8 = Wardraft_CargoPlane_TabletKeyboard.Rows;
				if (pSVar8 == null) goto LAB_0270e510;
			}
			__this_01 = pSVar8[(int)uVar10];
			if (__this_01 == null) goto LAB_0270e510;
			fVar13 = fVar16 * (float)(int)uVar10 + y0;
			iVar6 = __this_01._stringLength;
			fVar12 = fVar15 * 0.5;
			if ((uVar10 & 0xfffffffe) != 2) {
				fVar12 = 0.0;
			}
			fVar14 = fVar16 + fVar13 + -6.0;
			if (0 < iVar6) {
				index = 0;
				do {
					c = System_String.get_Chars(__this_01,index);
					pMVar5 = extraout_x1;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
						pMVar5 = extraout_x1_00;
					}
					x0_00 = fVar12 + x0 + fVar15 * (float)index;
					label = Wardraft_CargoPlane_TabletUi.CharString(c,pMVar5);
					Wardraft_CargoPlane_TabletUi.Key(this,x0_00,fVar13,fVar15 + x0_00 + -6.0,fVar14,label,iVar11 + index + 100,false,method);
					iVar6 = __this_01._stringLength;
					index = index + 1;
				} while (index < iVar6);
				iVar11 = iVar11 + index;
			}
			if (uVar10 == 3) {
				Wardraft_CargoPlane_TabletUi.Key(this,fVar12 + x0 + fVar15 * (float)iVar6,fVar13,x1,fVar14,"", 0x8d,true,method);
			}
			uVar10 = uVar10 + 1;
		}
		fVar12 = fVar16 * 4.0 + y0;
		if (names) {
			fVar13 = fVar15 + fVar15 + x0;
			fVar16 = fVar16 + fVar12 + -6.0;
			Wardraft_CargoPlane_TabletUi.Key(this,x0,fVar12,fVar13 + -6.0,fVar16,"CLEAR",0x8c,false,method);
			fVar14 = fVar15 * 6.0 + x0;
			Wardraft_CargoPlane_TabletUi.Key(this,fVar13,fVar12,fVar14 + -6.0,fVar16,"SPACE",0x8e,false,method);
			fVar15 = fVar15 * 8.0 + x0;
			pMVar5 = 0x0;
			Wardraft_CargoPlane_TabletUi.Key(this,fVar14,fVar12,fVar15 + -6.0,fVar16,"CANCEL",0x90,false,method);
			if (kb != null) {
				iVar11 = kb._Length_k__BackingField;
		LAB_0270e4c8:
				method_00 = (ulong)(0 < iVar11);
				if (this != null) {
					Wardraft_CargoPlane_TabletUi.ToneButton(this,fVar15,fVar12,x1,fVar16,10.0,(uint)(byte)~(0 < iVar11),method_00);
					fVar13 = (fVar16 - fVar12) * 0.2;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					lVar1 = 0x84;
					if (iVar11 < 1) {
						lVar1 = 0x94;
					}
					lVar2 = 0x88;
					if (iVar11 < 1) {
						lVar2 = 0x98;
					}
					lVar3 = 0x8c;
					if (iVar11 < 1) {
						lVar3 = 0x9c;
					}
					lVar4 = 0x90;
					if (iVar11 < 1) {
						lVar4 = 0xa0;
					}
					c_00.r = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar1);
					c_00.g = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar2);
					c_00.b = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar3);
					c_00.a = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar4);
					Wardraft_CargoPlane_TabletUi.Text(this,action,fVar15 + 6.0,fVar13 + fVar12,x1 + -6.0,fVar16 - fVar13,c_00,0x202, pMVar5);
					pMVar5 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
					__this_00 = this.hits;
					if (__this_00 != null) {
						pWVar7 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pWVar7 != null) {
							uVar10 = __this_00._size;
							if (uVar10 < (uint)pWVar7.Length) {
								__this_00._size = uVar10 + 1;
								pWVar7[(int)uVar10].r.m_XMin = fVar15;
								pWVar7[(int)uVar10].r.m_YMin = fVar12;
								pWVar7[(int)uVar10].r.m_Width = x1 - fVar15;
								pWVar7[(int)uVar10].r.m_Height = fVar16 - fVar12;
								pWVar7[(int)uVar10].id = 0x8f;
							}
							else {
								System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
							}
							return;
						}
					}
					ThrowNullReferenceException();
				}
				ThrowNullReferenceException();
			}
		}
		else {
			fVar15 = fVar15 * 3.0 + x0;
			fVar16 = fVar16 + fVar12 + -6.0;
			pMVar5 = 0x0;
			Wardraft_CargoPlane_TabletUi.Key(this,x0,fVar12,fVar15 + -6.0,fVar16,"CLEAR",0x8c,false,method);
			if (kb != null) {
				iVar11 = kb._Length_k__BackingField;
				goto LAB_0270e4c8;
			}
		}
		LAB_0270e510:
		ThrowNullReferenceException();
	}

	private void Key(float x0, float y0, float x1, float y1, string label, int hit, bool backspace)
	{
		UnityEngine_Color_o *pUVar1;
		uint uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		UnityEngine_Color_o fill;
		undefined4 uVar5;
		undefined4 uVar6;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		System_String_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_String_o *extraout_x1_01;
		System_String_o *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *method_02;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar8;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar9;
		undefined4 uVar10;
		float fVar11;
		UnityEngine_Color_o c;

		method_02 = (ulong)backspace;
		pMVar7 = (ulong)(uint)hit;
		method_00 = label;
		if ((hit == 0x90) || (hit == 0x8c)) {
			Wardraft_CargoPlane_TabletUi.ToneButton(this,x0,y0,x1,y1,8.0,3,pMVar7);
			pMVar7 = extraout_x1_00;
		}
		else {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			pWVar9 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			uVar10 = (pWVar9.Panel).b;
			uVar5 = (pWVar9.Panel).r;
			uVar6 = (pWVar9.Panel).g;
			fill.g = (float)uVar6;
			fill.r = (float)uVar5;
			fill.b = (float)uVar10;
			fill.a = (pWVar9.Panel).a;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,8.0,fill,method_00);
			pWVar9 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			uVar3 = (pWVar9.CyanDim).r;
			uVar4 = (pWVar9.CyanDim).g;
			c.g = (float)uVar4;
			c.r = (float)uVar3;
			c.b = (pWVar9.CyanDim).b;
			c.a = 0.65;
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c,method_01);
			pMVar7 = extraout_x1_02;
		}
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar7 = extraout_x1_03;
		}
		pUVar1 = &Wardraft_CargoPlane_TabletUi.TextC;
		if (backspace) {
			Wardraft_CargoPlane_TabletUi.BackspaceIcon(this,(x0 + x1) * 0.5,(y0 + y1) * 0.5,*pUVar1,pMVar7);
		}
		else {
			fVar11 = (y1 - y0) * 0.22;
			Wardraft_CargoPlane_TabletUi.Text(this,label,x0 + 4.0,fVar11 + y0,x1 + -4.0,y1 - fVar11,*pUVar1,0x202,method_02);
		}
		pMVar7 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
		__this_00 = this.hits;
		if (__this_00 != null) {
			pWVar8 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pWVar8 != null) {
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pWVar8.Length) {
					__this_00._size = uVar2 + 1;
					pWVar8[(int)uVar2].r.m_XMin = x0;
					pWVar8[(int)uVar2].r.m_YMin = y0;
					pWVar8[(int)uVar2].r.m_Width = x1 - x0;
					pWVar8[(int)uVar2].r.m_Height = y1 - y0;
					pWVar8[(int)uVar2].id = hit;
				}
				else {
					System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void ActionKey(float x0, float y0, float x1, float y1, string label, bool ready)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		bool bVar6;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		MethodInfo *pMVar7;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar8;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar9;
		float fVar10;
		UnityEngine_Color_o c;
		float fStack_58;
		float fStack_54;

		pMVar7 = (ulong)ready;
		if (this != null) {
			Wardraft_CargoPlane_TabletUi.ToneButton(this,x0,y0,x1,y1,10.0,~(uint)ready & 1,pMVar7);
			fVar10 = (y1 - y0) * 0.2;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			bVar6 = ready == 0;
			lVar1 = 0x84;
			if (bVar6) {
				lVar1 = 0x94;
			}
			lVar2 = 0x88;
			if (bVar6) {
				lVar2 = 0x98;
			}
			lVar3 = 0x8c;
			if (bVar6) {
				lVar3 = 0x9c;
			}
			lVar4 = 0x90;
			if (bVar6) {
				lVar4 = 0xa0;
			}
			c.r = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar1);
			c.g = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar2);
			c.b = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar3);
			c.a = *(undefined4 *)(&pWVar9.ShowCreditsTab + lVar4);
			Wardraft_CargoPlane_TabletUi.Text(this,label,x0 + 6.0,fVar10 + y0,x1 + -6.0,y1 - fVar10,c,0x202,method);
			pMVar7 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
			__this_00 = this.hits;
			if (__this_00 != null) {
				pWVar8 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pWVar8 != null) {
					uVar5 = __this_00._size;
					if (uVar5 < (uint)pWVar8.Length) {
						__this_00._size = uVar5 + 1;
						pWVar8[(int)uVar5].r.m_XMin = x0;
						pWVar8[(int)uVar5].r.m_YMin = y0;
						pWVar8[(int)uVar5].r.m_Width = x1 - x0;
						pWVar8[(int)uVar5].r.m_Height = y1 - y0;
						pWVar8[(int)uVar5].id = 0x8f;
					}
					else {
						fStack_58 = x0;
						fStack_54 = y0;
						System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&fStack_58, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void ToneButton(float x0, float y0, float x1, float y1, float cut, TabletUi.Tone tone)
	{
		UnityEngine_Color_o *pUVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		UnityEngine_Vector2_o *pUVar6;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o fill_00;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar13;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *in_x5;
		int iVar14;
		ulong uVar15;
		UnityEngine_Color_array *pUVar16;
		ulong uVar17;
		undefined4 uVar18;
		UnityEngine_Vector2_array *pUVar19;
		long lVar20;
		float fVar21;
		UnityEngine_Vector2_o UVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;

		pMVar13 = (ulong)(uint)tone;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar13 = extraout_x1_07;
		}
		pUVar16 = Wardraft_CargoPlane_TabletUi.ToneEdge;
		if (pUVar16 == null) {
		LAB_0270eac8:
			ThrowNullReferenceException();
		}
		if ((uint)tone < (uint)pUVar16.Length) {
			pUVar1 = pUVar16.m_Items + tone;
			uVar9 = pUVar1.r;
			uVar10 = pUVar1.g;
			uVar11 = pUVar1.b;
			fill.b = (float)uVar11;
			fill.g = (float)uVar10;
			fill.r = (float)uVar9;
			c_02 = *pUVar1;
			c_01 = *pUVar1;
			c_00 = *pUVar1;
			c = *pUVar1;
			if ((tone != 1) && (tone != 4)) {
				fill.a = 0.14;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,x0 + -3.0,y0 + -3.0,x1 + 3.0,y1 + 3.0,cut + 2.0,fill,pMVar13);
				pMVar13 = extraout_x1_08;
			}
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_09;
			}
			pUVar16 = Wardraft_CargoPlane_TabletUi.ToneFill;
			if (pUVar16 == null) goto LAB_0270eac8;
			if ((uint)tone < (uint)pUVar16.Length) {
				uVar18 = pUVar16[tone].b;
				uVar7 = pUVar16[tone].r;
				uVar8 = pUVar16[tone].g;
				fill_00.g = (float)uVar8;
				fill_00.r = (float)uVar7;
				fill_00.b = (float)uVar18;
				fill_00.a = pUVar16[tone].a;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,cut,fill_00,pMVar13);
				pMVar13 = extraout_x1_10;
				uVar2 = this.polyN;
				uVar15 = (ulong)uVar2;
				if (0 < (int)uVar2) {
					pUVar19 = this.poly;
					if (pUVar19 == null) {
		LAB_0270cee0:
						ThrowNullReferenceException();
					}
					uVar17 = 0;
					UVar22 = UnityEngine_Vector2.zeroVector;
					do {
						if ((uint)pUVar19.Length <= uVar17) goto LAB_0270cedc;
						pUVar6 = pUVar19.m_Items + uVar17;
						uVar17 = uVar17 + 1;
						fVar25 = UVar22.y;
						UVar22.x = UVar22.x + (*pUVar6).x;
						UVar22.y = fVar25 + (*pUVar6).y;
					} while ((long)uVar17 < (long)(int)uVar2);
					if (0 < (int)uVar2) {
						lVar20 = 0;
						uVar17 = 0;
						do {
							pUVar19 = this.poly;
							if (pUVar19 == null) goto LAB_0270cee0;
							uVar3 = (uint)pUVar19.Length;
							if (uVar3 <= uVar17) {
		LAB_0270cedc:
								ThrowIndexOutOfRangeException();
							}
							uVar17 = uVar17 + 1;
							iVar5 = 0;
							iVar14 = (int)uVar15;
							if (iVar14 != 0) {
								iVar5 = (int)uVar17 / iVar14;
							}
							uVar4 = (int)uVar17 - iVar5 * iVar14;
							if (uVar3 <= uVar4) goto LAB_0270cedc;
							fVar27 = *(float *)((long)&pUVar19[0].x + lVar20);
							fVar26 = *(float *)((long)&pUVar19[0].y + lVar20);
							fVar28 = pUVar19[(int)uVar4].x;
							fVar25 = pUVar19[(int)uVar4].y;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar13 = extraout_x1_02;
							}
							fVar21 = fVar28 - fVar27;
							fVar23 = fVar25 - fVar26;
							fVar24 = SQRT(fVar21 * fVar21 + fVar23 * fVar23);
							if (fVar24 <= 1e-05) {
								fVar21 = (UnityEngine_Vector2.zeroVector).x;
								fVar23 = (UnityEngine_Vector2.zeroVector).y;
							}
							else {
								fVar21 = fVar21 / fVar24;
								fVar23 = fVar23 / fVar24;
							}
							fVar24 = fVar23;
							fVar12 = -fVar21;
							if (0.0 <= (UVar22.y / (float)(int)uVar2 - fVar26) * fVar21 - (UVar22.x / (float)(int)uVar2 - fVar27) * fVar23) {
								fVar24 = -fVar23;
								fVar12 = fVar21;
							}
							if (this.vs == null) goto LAB_0270cee0;
							iVar5 = this.vs._size;
							if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar13 = extraout_x1_04;
							}
							fVar21 = fVar21 * 2.5 * 0.4;
							fVar23 = fVar23 * 2.5 * 0.4;
							Wardraft_CargoPlane_TabletUi.V(this,fVar27 - fVar21,fVar26 - fVar23,c, Wardraft_CargoPlane_TabletUi.Solid,pMVar13);
							Wardraft_CargoPlane_TabletUi.V(this,fVar28 + fVar21,fVar25 + fVar23,c_00, Wardraft_CargoPlane_TabletUi.Solid,method_00);
							Wardraft_CargoPlane_TabletUi.V(this,fVar21 + fVar28 + fVar24 * 2.5,fVar23 + fVar25 + fVar12 * 2.5,c_01, Wardraft_CargoPlane_TabletUi.Solid,method_01);
							Wardraft_CargoPlane_TabletUi.V(this,(fVar27 + fVar24 * 2.5) - fVar21,(fVar26 + fVar12 * 2.5) - fVar23,c_02,Wardraft_CargoPlane_TabletUi.Solid,method_02);
							Wardraft_CargoPlane_TabletUi.QuadV(this,iVar5,iVar5 + 1,iVar5 + 2,iVar5 + 3,in_x5);
							uVar15 = (ulong)this.polyN;
							lVar20 = lVar20 + 8;
							pMVar13 = extraout_x1_05;
						} while ((long)uVar17 < (long)uVar15);
					}
				}
				return;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static string ModeName(PartyMode m)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		ppSVar1 = &"DEATHMATCH";
		if (m != 1) {
			ppSVar1 = &"";
		}
		ppSVar2 = &"DRAFT ZONE";
		if (m != 2) {
			ppSVar2 = ppSVar1;
		}
		return *ppSVar2;
	}

	private bool ModesPage()
	{
		bool bVar1;
		byte mode;
		bool bVar2;
		System_String_o *__this_00;
		Wardraft_CargoPlane_TabletUi_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		Wardraft_CargoPlane_PlaneParty_o *__this_01;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_01 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) goto LAB_0270a3e0;
			mode = Wardraft_CargoPlane_PlaneParty.get_Mode(__this_01);
		}
		else {
			mode = 0;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader();
		method_01 = extraout_x1_03;
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo);
			method_01 = extraout_x1_04;
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_06;
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField == 2) {
		LAB_0270a1d8:
			Wardraft_CargoPlane_TabletUi.RejoinPage(this,method_01);
		}
		else {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField == 1) {
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
				if (__this_00 == null) {
		LAB_0270a3e0:
					ThrowNullReferenceException();
				}
				bVar2 = System_String.StartsWith(__this_00,"CHECKING LAST");
				method_01 = extraout_x1_07;
				if (bVar2) goto LAB_0270a1d8;
			}
			if (mode == 0) {
				Wardraft_CargoPlane_TabletUi.LeaderLine(this,222.0,76.0,1004.0,124.0,__this_01,bVar1,in_x3);
				Wardraft_CargoPlane_TabletUi.Card(this,222.0,136.0,606.0,476.0,0,"DEATHMATCH",10,(bool)(~bVar1 & 1U),in_x5);
				Wardraft_CargoPlane_TabletUi.Card(this,620.0,136.0,1004.0,476.0,1,"DRAFT ZONE",0xb,(bool)(~bVar1 & 1U), in_x5);
				method_00 = Wardraft_CargoPlane_TabletUi_TypeInfo;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_TabletUi.get_RejoinButtonShown(method_00);
				if (bVar1) {
					Wardraft_CargoPlane_TabletUi.RejoinLastButton(this,method_02);
				}
				else {
					Wardraft_CargoPlane_TabletUi.LockedCard(this,222.0,492.0,1004.0,612.0,method_02);
				}
				return false;
			}
			Wardraft_CargoPlane_TabletUi.ConfirmPage(this,mode,bVar1,in_x3);
		}
		return true;
	}

	public static bool get_RejoinButtonShown()
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar3;
		float fVar4;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 != 0) {
				return false;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			if (pWVar3.LastPubOffer != false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				if (pWVar3.LastPubMode == 2) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					bVar1 = System_String.IsNullOrEmpty(pWVar3.LastPubSession);
					if (!bVar1) {
						fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						return fVar4 < Wardraft_CargoPlane_Destinations.RejoinDeadline;
					}
				}
			}
			return false;
		}
		return false;
	}

	private void RejoinLastButton()
	{
		uint uVar1;
		bool bVar2;
		System_Text_StringBuilder_o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		float fVar5;
		float fVar6;
		uint uStack_34;

		uStack_34 = 0;
		Wardraft_CargoPlane_TabletUi.ToneButton(this,222.0,492.0,1004.0,612.0,16.0,0,in_x2);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = Wardraft_CargoPlane_Destinations.RejoinDeadline;
		fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
		fVar6 = fVar6 - fVar5;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = 0x80000000;
		if ((float)(int)fVar6 != INFINITY) {
			uVar1 = (int)fVar6;
		}
		if ((this.sb == null) || (pSVar3 = System_Text_StringBuilder.Clear(this.sb), pSVar3 == null)) goto LAB_02710870;
		System_Text_StringBuilder.Append(pSVar3,"REJOIN LAST GAME  -  DRAFT ZONE");
		bVar2 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.LastPubCode);
		if (!bVar2) {
			if (this.sb == null) goto LAB_02710870;
			pSVar3 = System_Text_StringBuilder.Append(this.sb,"  PUB: ");
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if (pSVar3 == null) goto LAB_02710870;
			System_Text_StringBuilder.Append(pSVar3,Wardraft_CargoPlane_Destinations.LastPubCode);
		}
		pSVar3 = this.sb;
		if (pSVar3 != null) {
			pSVar4 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar4,240.0,508.0,986.0,560.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
			if (((this.sb != null) && (pSVar3 = System_Text_StringBuilder.Clear(this.sb), pSVar3 != null)) && (pSVar3 = System_Text_StringBuilder.Append(pSVar3,"CLOSES IN "), pSVar3 != null)) {
				uVar1 = uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
				pSVar3 = System_Text_StringBuilder.Append(pSVar3,uVar1 / 0x3c);
				if (pSVar3 != null) {
					pSVar3 = System_Text_StringBuilder.Append(pSVar3,0x3a);
					uStack_34 = uVar1 % 0x3c;
					pSVar4 = System_Int32.ToString((int)&uStack_34,"00");
					if ((pSVar3 != null) && (pSVar3 = System_Text_StringBuilder.Append(pSVar3,pSVar4), pSVar3 != null)) {
						pSVar4 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						method_00 = 0x202;
						Wardraft_CargoPlane_TabletUi.Text(this,pSVar4,240.0,560.0,986.0,600.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
						Wardraft_CargoPlane_TabletUi.AddHit(this,222.0,492.0,1004.0,612.0,0xa3,method_00);
						return;
					}
				}
			}
		}
		LAB_02710870:
		ThrowNullReferenceException();
	}

	private void RejoinPage()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		UnityEngine_Color_o fill;
		bool bVar3;
		int iVar4;
		TMPro_TMP_Text_o *__this_00;
		System_String_o *pSVar5;
		UnityEngine_RectTransform_o *__this_01;
		System_Text_StringBuilder_o *pSVar6;
		System_String_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar8;
		System_String_o **ppSVar9;
		System_String_o *pSVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector2_o UVar20;
		UnityEngine_Color_o c;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_03;
		}
		iVar4 = Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField;
		fill.b = 0.055;
		fill.a = 1.0;
		fill.r = 0.015;
		fill.g = 0.035;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,76.0,1004.0,612.0,18.0,fill,method);
		pMVar7 = extraout_x1_04;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar7 = extraout_x1_05;
		}
		pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar1 = (pWVar8.CyanDim).r;
		uVar2 = (pWVar8.CyanDim).g;
		c.g = (float)uVar2;
		c.r = (float)uVar1;
		c.b = (pWVar8.CyanDim).b;
		c.a = 0.7;
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c,pMVar7);
		if (iVar4 == 2) {
			ppSVar9 = &"REJOIN LAST GAME?";
		}
		else {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar9 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
		}
		pSVar10 = *ppSVar9;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this != null) {
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar10,262.0,150.0,964.0,230.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
			if (this.sb != null) {
				pSVar6 = System_Text_StringBuilder.Clear(this.sb);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				pSVar10 = Wardraft_CargoPlane_PartyRules.ModeName(Wardraft_CargoPlane_Destinations.LastPubMode);
				if (pSVar6 != null) {
					System_Text_StringBuilder.Append(pSVar6,pSVar10);
					bVar3 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.LastPubCode);
					if (!bVar3) {
						if (this.sb == null) goto LAB_0270f19c;
						pSVar6 = System_Text_StringBuilder.Append(this.sb,"   PUB: ");
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
						}
						if (pSVar6 == null) goto LAB_0270f19c;
						System_Text_StringBuilder.Append(pSVar6,Wardraft_CargoPlane_Destinations.LastPubCode);
					}
					pSVar6 = this.sb;
					if (pSVar6 != null) {
						pSVar10 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
						}
						pMVar7 = 0x202;
						Wardraft_CargoPlane_TabletUi.Text(this,pSVar10,262.0,236.0,964.0,280.0, Wardraft_CargoPlane_TabletUi.TextDim,0x202,in_x3);
						if (iVar4 != 2) {
							return;
						}
						Wardraft_CargoPlane_TabletUi.ToneButton(this,282.0,340.0,594.0,470.0,16.0,0,pMVar7);
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar7 = 0x202;
						Wardraft_CargoPlane_TabletUi.Text(this,"YES",290.0,380.0,586.0,430.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
						Wardraft_CargoPlane_TabletUi.AddHit(this,282.0,340.0,594.0,470.0,0xa0,pMVar7);
						Wardraft_CargoPlane_TabletUi.ToneButton(this,632.0,340.0,944.0,470.0,16.0,3,pMVar7);
						pMVar7 = 0x202;
						Wardraft_CargoPlane_TabletUi.Text(this,"NO",640.0,380.0,936.0,430.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
						Wardraft_CargoPlane_TabletUi.AddHit(this,632.0,340.0,944.0,470.0,0xa1,pMVar7);
						pSVar10 = "NO = FIND A NEW GAME";
						pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						fVar15 = (pWVar8.TextDim).r;
						fVar16 = (pWVar8.TextDim).g;
						fVar17 = (pWVar8.TextDim).b;
						fVar18 = (pWVar8.TextDim).a;
						fVar12 = 500.0;
						fVar13 = 964.0;
						fVar14 = 536.0;
						pSVar5 = "NO = FIND A NEW GAME";
						if (this.texts != null) {
							iVar4 = this.textCount;
							if (this.texts._size <= iVar4) {
								Wardraft_CargoPlane_TabletUi.NewText(this,pSVar5);
								iVar4 = this.textCount;
							}
							this.textCount = iVar4 + 1;
							if (this.textUsed != null) {
								System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar4,true,  Method_System_Collections_Generic_List<bool>_set_Item__);
								if ((this.texts != null) && (__this_00 =  System_Collections_Generic_List<object>.get_Item(this.texts, iVar4, Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_00 != null)) {
									pSVar5 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
									if (pSVar5 != pSVar10) {
										pSVar5 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
										bVar3 = System_String.op_Inequality(pSVar5,pSVar10);
										if (bVar3) {
											(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,pSVar10,(__this_00.klass.vtable)._66_set_text.method);
										}
									}
									fVar11 = (float)(*(__this_00.klass.vtable)._22_get_color.methodPtr) (__this_00,(__this_00.klass.vtable)._22_get_color.method);
									fVar11 = fVar11 - fVar15;
									fVar12 = fVar12 - fVar16;
									fVar13 = fVar13 - fVar17;
									fVar14 = fVar14 - fVar18;
									if (9.9999994e-11 <= fVar14 * fVar14 + fVar13 * fVar13 + fVar11 * fVar11 + fVar12 * fVar12) {
										(*(__this_00.klass.vtable)._23_set_color.methodPtr) (fVar15,fVar16,fVar17,fVar18,__this_00, (__this_00.klass.vtable)._23_set_color.method);
									}
									iVar4 = TMPro_TMP_Text.get_alignment(__this_00);
									if (iVar4 != 0x202) {
										TMPro_TMP_Text.set_alignment(__this_00,0x202);
									}
									__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
									if (__this_01 != null) {
										UVar20 = UnityEngine_RectTransform.get_sizeDelta(__this_01);
										fVar12 = UVar20.x - 702.0;
										fVar13 = UVar20.y - 79.200005;
										if (9.9999994e-11 <= fVar12 * fVar12 + fVar13 * fVar13) {
											UnityEngine_RectTransform.set_sizeDelta(__this_01,(UnityEngine_Vector2_o)0x429e6667442f8000);
										}
										UVar19 = UnityEngine_Transform.get_localPosition(__this_01);
										fVar12 = UVar19.x - 101.0;
										fVar13 = UVar19.y - -198.0;
										fVar14 = UVar19.z + 1.0;
										if (9.9999994e-11 <= fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13) {
											UVar19.z = -1.0;
											UVar19.x = 101.0;
											UVar19.y = -198.0;
											UnityEngine_Transform.set_localPosition(__this_01,UVar19);
										}
										fVar13 = (float)NEON_fminnm(0x42100000,0x42380000);
										fVar13 = fVar13 * 1.05;
										TMPro_TMP_Text.set_fontSize(__this_00,fVar13);
										UVar20 = TMPro_TMP_Text.GetPreferredValues(__this_00,pSVar10,99999.0,99999.0);
										fVar12 = UVar20.x;
										if ((687.96 < fVar12) && (0.01 < fVar12)) {
											fVar14 = fVar13 * (687.96 / fVar12);
											fVar12 = fVar13 * 0.6;
											if (fVar13 * 0.6 <= fVar14) {
												fVar12 = fVar14;
											}
											TMPro_TMP_Text.set_fontSize(__this_00,fVar12);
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
		LAB_0270f19c:
		ThrowNullReferenceException();
	}

	private void LeaderLine(float x0, float y0, float x1, float y1, PlaneParty party, bool leader)
	{
		bool bVar1;
		int iVar2;
		TMPro_TMP_Text_o *__this_00;
		System_String_o *pSVar3;
		UnityEngine_RectTransform_o *__this_01;
		System_Text_StringBuilder_o *pSVar4;
		Wardraft_CargoPlane_PartyMember_o *pWVar5;
		System_String_o *extraout_x1;
		Wardraft_CargoPlane_PlaneParty_o *extraout_x1_00;
		Wardraft_CargoPlane_PlaneParty_o *method_00;
		System_String_o *pSVar6;
		System_String_o **ppSVar7;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar8;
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
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector2_o UVar20;

		method_00 = party;
		Wardraft_CargoPlane_TabletUi.Crown(this,x0 + 16.0,(y0 + y1) * 0.5 + 1.0,1.0,method_00);
		if ((this.sb == null) || (pSVar4 = System_Text_StringBuilder.Clear(this.sb), pSVar4 == null)) goto LAB_0270ff18;
		System_Text_StringBuilder.Append(pSVar4,"LEADER: ");
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_CargoPlane_Party.get_Leader();
			if (leader) {
		LAB_0270fdb4:
				pSVar4 = this.sb;
				if (pSVar4 == null) goto LAB_0270ff18;
				ppSVar7 = &"YOU";
				goto LAB_0270fe84;
			}
			if (pWVar5 == null) goto LAB_0270fdc8;
			pSVar4 = this.sb;
			if (pSVar4 == null) goto LAB_0270ff18;
			pSVar6 = pWVar5.name;
		}
		else {
			if (leader) goto LAB_0270fdb4;
		LAB_0270fdc8:
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
			if (!bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(party,null);
				if (!bVar1) {
					if (party == null) goto LAB_0270ff18;
					iVar2 = Wardraft_CargoPlane_PlaneParty.get_LeaderActor(party);
					if (0 < iVar2) {
						pSVar4 = this.sb;
						iVar2 = Wardraft_CargoPlane_PlaneParty.get_LeaderActor(party);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar6 = Wardraft_Combat_PlayerNames.Of(iVar2);
						if (pSVar4 == null) goto LAB_0270ff18;
						goto LAB_0270fe88;
					}
				}
			}
			pSVar4 = this.sb;
			if (pSVar4 == null) goto LAB_0270ff18;
			ppSVar7 = &"CONNECTING";
		LAB_0270fe84:
			pSVar6 = *ppSVar7;
		}
		LAB_0270fe88:
		System_Text_StringBuilder.Append(pSVar4,pSVar6);
		pSVar4 = this.sb;
		if (pSVar4 != null) {
			pSVar6 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			pWVar8 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			fVar14 = y1 + -8.0;
			fVar15 = (pWVar8.Gold).r;
			fVar16 = (pWVar8.Gold).g;
			fVar17 = (pWVar8.Gold).b;
			fVar18 = (pWVar8.Gold).a;
			fVar11 = y0 + 8.0;
			pSVar3 = pSVar6;
			fVar10 = fVar11;
			fVar13 = fVar14;
			fVar12 = x1;
			if (this.texts != null) {
				iVar2 = this.textCount;
				if (this.texts._size <= iVar2) {
					Wardraft_CargoPlane_TabletUi.NewText(this,pSVar3);
					iVar2 = this.textCount;
				}
				this.textCount = iVar2 + 1;
				if (this.textUsed != null) {
					System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar2,true, Method_System_Collections_Generic_List<bool>_set_Item__);
					if ((this.texts != null) && (__this_00 =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar2,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_00 != null)) {
						pSVar3 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
						if (pSVar3 != pSVar6) {
							pSVar3 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
							bVar1 = System_String.op_Inequality(pSVar3,pSVar6);
							if (bVar1) {
								(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,pSVar6,(__this_00.klass.vtable)._66_set_text.method);
							}
						}
						fVar9 = (float)(*(__this_00.klass.vtable)._22_get_color.methodPtr) (__this_00,(__this_00.klass.vtable)._22_get_color.method);
						fVar9 = fVar9 - fVar15;
						fVar10 = fVar10 - fVar16;
						fVar12 = fVar12 - fVar17;
						fVar13 = fVar13 - fVar18;
						if (9.9999994e-11 <= fVar13 * fVar13 + fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10)
						{
							(*(__this_00.klass.vtable)._23_set_color.methodPtr) (fVar15,fVar16,fVar17,fVar18,__this_00, (__this_00.klass.vtable)._23_set_color.method);
						}
						iVar2 = TMPro_TMP_Text.get_alignment(__this_00);
						if (iVar2 != 0x201) {
							TMPro_TMP_Text.set_alignment(__this_00,0x201);
						}
						__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
						if (__this_01 != null) {
							fVar12 = x1 - (x0 + 36.0);
							fVar15 = (fVar14 - fVar11) * 2.2;
							UVar20 = UnityEngine_RectTransform.get_sizeDelta(__this_01);
							fVar10 = UVar20.x - fVar12;
							fVar13 = UVar20.y - fVar15;
							if (9.9999994e-11 <= fVar10 * fVar10 + fVar13 * fVar13) {
								UVar20.y = fVar15;
								UVar20.x = fVar12;
								UnityEngine_RectTransform.set_sizeDelta(__this_01,UVar20);
							}
							fVar16 = (x0 + 36.0 + x1) * 0.5 + -512.0;
							fVar17 = 320.0 - (fVar11 + fVar14) * 0.5;
							UVar19 = UnityEngine_Transform.get_localPosition(__this_01);
							fVar10 = UVar19.x - fVar16;
							fVar13 = UVar19.y - fVar17;
							fVar15 = UVar19.z + 1.0;
							if (9.9999994e-11 <= fVar15 * fVar15 + fVar10 * fVar10 + fVar13 * fVar13) {
								UVar19.y = fVar17;
								UVar19.x = fVar16;
								UVar19.z = -1.0;
								UnityEngine_Transform.set_localPosition(__this_01,UVar19);
							}
							fVar13 = (float)NEON_fminnm(fVar14 - fVar11,0x42380000);
							fVar13 = fVar13 * 1.05;
							TMPro_TMP_Text.set_fontSize(__this_00,fVar13);
							UVar20 = TMPro_TMP_Text.GetPreferredValues(__this_00,pSVar6,99999.0,99999.0);
							fVar10 = UVar20.x;
							if ((fVar12 * 0.98 < fVar10) && (0.01 < fVar10)) {
								fVar12 = fVar13 * ((fVar12 * 0.98) / fVar10);
								fVar10 = fVar13 * 0.6;
								if (fVar13 * 0.6 <= fVar12) {
									fVar10 = fVar12;
								}
								TMPro_TMP_Text.set_fontSize(__this_00,fVar10);
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_0270ff18:
		ThrowNullReferenceException();
	}

	private void Card(float x0, float y0, float x1, float y1, int image, string name, int hit, bool waitForLeader)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o fill_00;
		UnityEngine_Color_o fill_01;
		UnityEngine_Color_o fill_02;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o fill_03;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		bool bVar8;
		int iVar9;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		TMPro_TMP_Text_o *__this_01;
		System_String_o *pSVar10;
		UnityEngine_RectTransform_o *__this_02;
		System_String_o *pSVar11;
		System_String_o *extraout_x1;
		MethodInfo *pMVar12;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar13;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar14;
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
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector2_o UVar27;
		UnityEngine_Color_o top;
		UnityEngine_Color_o c;

		method_05 = (ulong)(uint)hit;
		pMVar12 = (ulong)(uint)image;
		pSVar11 = name;
		if (!waitForLeader) {
			fVar16 = 1.0;
			if (this.pressedId == hit) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_03;
				}
				pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar5 = (pWVar14.Cyan).r;
				uVar6 = (pWVar14.Cyan).g;
				uVar7 = (pWVar14.Cyan).b;
				fill_01.b = (float)uVar7;
				fill_01.g = (float)uVar6;
				fill_01.r = (float)uVar5;
				fill_01.a = 0.25;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,x0 + -5.0,y0 + -5.0,x1 + 5.0,y1 + 5.0,20.0,fill_01,pMVar12);
				fVar16 = 1.2;
				pMVar12 = extraout_x1_04;
			}
			fill_02.b = 0.08;
			fill_02.r = 0.02;
			fill_02.g = 0.05;
			fill_02.a = 1.0;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,16.0,fill_02,pMVar12);
			Wardraft_CargoPlane_TabletUi.CardImage(this,x0 + 3.0,y0 + 3.0,x1 + -3.0,y1 + -3.0,image,fVar16,pSVar11);
			bottom.b = 0.05;
			bottom.r = 0.01;
			bottom.g = 0.03;
			bottom.a = 0.9;
			top.b = 0.05;
			top.r = 0.01;
			top.g = 0.03;
			top.a = 0.0;
			Wardraft_CargoPlane_TabletUi.Gradient(this,x0 + 3.0,y1 + -96.0,x1 + -3.0,y1 + -3.0,top,bottom,method_02);
			Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,16.0,(UnityEngine_Color_o)(ZEXT816(0) << 0x40),method_03);
			pMVar12 = extraout_x1_05;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar12 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Cyan,pMVar12);
			Wardraft_CargoPlane_TabletUi.Icon(this,0,x0 + 20.0,y1 + -58.0,x0 + 62.0,y1 + -16.0, Wardraft_CargoPlane_TabletUi.TextC,pSVar11);
			Wardraft_CargoPlane_TabletUi.Text(this,name,x0 + 74.0,y1 + -60.0,x1 + -20.0,y1 + -14.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,method_05);
			fill_03.b = 0.05;
			fill_03.r = 0.01;
			fill_03.g = 0.03;
			fill_03.a = 0.75;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,x1 + -150.0,y0 + 12.0,x1 + -14.0,y0 + 52.0,8.0,fill_03,method_04);
			pSVar11 = Wardraft_Maps_MapNames.get_Match();
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar11,x1 + -146.0,y0 + 14.0,x1 + -22.0,y0 + 50.0, Wardraft_CargoPlane_TabletUi.TextC,0x204,method_05);
			pMVar12 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
			__this_00 = this.hits;
			if (__this_00 != null) {
				pWVar13 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pWVar13 != null) {
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pWVar13.Length) {
						__this_00._size = uVar2 + 1;
						pWVar13[(int)uVar2].r.m_XMin = x0;
						pWVar13[(int)uVar2].r.m_YMin = y0;
						pWVar13[(int)uVar2].r.m_Width = x1 - x0;
						pWVar13[(int)uVar2].r.m_Height = y1 - y0;
						pWVar13[(int)uVar2].id = hit;
					}
					else {
						System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		fill.b = 0.04;
		fill.r = 0.02;
		fill.g = 0.03;
		fill.a = 1.0;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,16.0,fill,pMVar12);
		Wardraft_CargoPlane_TabletUi.CardImage(this,x0 + 3.0,y0 + 3.0,x1 + -3.0,y1 + -3.0,image,0.3,pSVar11);
		fill_00.b = 0.05;
		fill_00.r = 0.03;
		fill_00.g = 0.04;
		fill_00.a = 0.55;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0 + 3.0,y0 + 3.0,x1 + -3.0,y1 + -3.0,14.0,fill_00,method_00);
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,16.0,(UnityEngine_Color_o)(ZEXT816(0) << 0x40),method_01);
		pMVar12 = extraout_x1_01;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar12 = extraout_x1_02;
		}
		pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar3 = (pWVar14.TextDim).r;
		uVar4 = (pWVar14.TextDim).g;
		c.g = (float)uVar4;
		c.r = (float)uVar3;
		c.b = (pWVar14.TextDim).b;
		c.a = 0.6;
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c,pMVar12);
		Wardraft_CargoPlane_TabletUi.Text(this,name,x0 + 24.0,y1 + -60.0,x1 + -20.0,y1 + -14.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,method_05);
		pSVar11 = Wardraft_Maps_MapNames.get_Match();
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar11,x1 + -200.0,y0 + 12.0,x1 + -20.0,y0 + 50.0, Wardraft_CargoPlane_TabletUi.TextDim,0x204,method_05);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting();
		ppSVar1 = &"RECONNECTING TO PARTY";
		if (!bVar8) {
			ppSVar1 = &"WAIT FOR LEADER";
		}
		pSVar11 = *ppSVar1;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this != null) {
			pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			fVar25 = (y0 + y1) * 0.5;
			fVar23 = (pWVar14.Amber).b;
			fVar24 = (pWVar14.Amber).a;
			fVar21 = (pWVar14.Amber).r;
			fVar22 = (pWVar14.Amber).g;
			fVar19 = x1 + -16.0;
			fVar17 = fVar25 + -22.0;
			fVar25 = fVar25 + 22.0;
			pSVar10 = pSVar11;
			fVar16 = fVar17;
			fVar18 = fVar19;
			fVar20 = fVar25;
			if (this.texts != null) {
				iVar9 = this.textCount;
				if (this.texts._size <= iVar9) {
					Wardraft_CargoPlane_TabletUi.NewText(this,pSVar10);
					iVar9 = this.textCount;
				}
				this.textCount = iVar9 + 1;
				if (this.textUsed != null) {
					System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar9,true, Method_System_Collections_Generic_List<bool>_set_Item__);
					if ((this.texts != null) && (__this_01 =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar9,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_01 != null)) {
						pSVar10 =  (*(__this_01.klass.vtable)._65_get_text.methodPtr) (__this_01,(__this_01.klass.vtable)._65_get_text.method);
						if (pSVar10 != pSVar11) {
							pSVar10 =  (*(__this_01.klass.vtable)._65_get_text.methodPtr) (__this_01,(__this_01.klass.vtable)._65_get_text.method);
							bVar8 = System_String.op_Inequality(pSVar10,pSVar11);
							if (bVar8) {
								(*(__this_01.klass.vtable)._66_set_text.methodPtr) (__this_01,pSVar11,(__this_01.klass.vtable)._66_set_text.method);
							}
						}
						fVar15 = (float)(*(__this_01.klass.vtable)._22_get_color.methodPtr) (__this_01,(__this_01.klass.vtable)._22_get_color.method);
						fVar15 = fVar15 - fVar21;
						fVar16 = fVar16 - fVar22;
						fVar18 = fVar18 - fVar23;
						fVar20 = fVar20 - fVar24;
						if (9.9999994e-11 <= fVar20 * fVar20 + fVar18 * fVar18 + fVar15 * fVar15 + fVar16 * fVar16) {
							(*(__this_01.klass.vtable)._23_set_color.methodPtr) (fVar21,fVar22,fVar23,fVar24,__this_01, (__this_01.klass.vtable)._23_set_color.method);
						}
						iVar9 = TMPro_TMP_Text.get_alignment(__this_01);
						if (iVar9 != 0x202) {
							TMPro_TMP_Text.set_alignment(__this_01,0x202);
						}
						__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
						if (__this_02 != null) {
							fVar20 = fVar19 - (x0 + 16.0);
							fVar21 = (fVar25 - fVar17) * 2.2;
							UVar27 = UnityEngine_RectTransform.get_sizeDelta(__this_02);
							fVar16 = UVar27.x - fVar20;
							fVar18 = UVar27.y - fVar21;
							if (9.9999994e-11 <= fVar16 * fVar16 + fVar18 * fVar18) {
								UVar27.y = fVar21;
								UVar27.x = fVar20;
								UnityEngine_RectTransform.set_sizeDelta(__this_02,UVar27);
							}
							fVar21 = (x0 + 16.0 + fVar19) * 0.5 + -512.0;
							fVar22 = 320.0 - (fVar17 + fVar25) * 0.5;
							UVar26 = UnityEngine_Transform.get_localPosition(__this_02);
							fVar16 = UVar26.x - fVar21;
							fVar18 = UVar26.y - fVar22;
							fVar19 = UVar26.z + 1.0;
							if (9.9999994e-11 <= fVar19 * fVar19 + fVar16 * fVar16 + fVar18 * fVar18) {
								UVar26.y = fVar22;
								UVar26.x = fVar21;
								UVar26.z = -1.0;
								UnityEngine_Transform.set_localPosition(__this_02,UVar26);
							}
							fVar18 = (float)NEON_fminnm(fVar25 - fVar17,0x42380000);
							fVar18 = fVar18 * 1.05;
							TMPro_TMP_Text.set_fontSize(__this_01,fVar18);
							UVar27 = TMPro_TMP_Text.GetPreferredValues(__this_01,pSVar11,99999.0,99999.0);
							fVar16 = UVar27.x;
							if ((fVar20 * 0.98 < fVar16) && (0.01 < fVar16)) {
								fVar20 = fVar18 * ((fVar20 * 0.98) / fVar16);
								fVar16 = fVar18 * 0.6;
								if (fVar18 * 0.6 <= fVar20) {
									fVar16 = fVar20;
								}
								TMPro_TMP_Text.set_fontSize(__this_01,fVar16);
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void LockedCard(float x0, float y0, float x1, float y1)
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		UnityEngine_Color_o fill;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar5;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar6;
		float cy;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;

		fill.b = 0.055;
		fill.r = 0.015;
		fill.g = 0.035;
		fill.a = 1.0;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,14.0,fill,method);
		pMVar4 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar2 = (pWVar6.CyanDim).r;
		uVar3 = (pWVar6.CyanDim).g;
		c_00.g = (float)uVar3;
		c_00.r = (float)uVar2;
		c_00.b = (pWVar6.CyanDim).b;
		c_00.a = 0.7;
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_00,pMVar4);
		cy = (y0 + y1) * 0.5;
		c.b = 0.24;
		c.a = 1.0;
		c.r = 0.08;
		c.g = 0.17;
		Wardraft_CargoPlane_TabletUi.Icon(this,0,x0 + 24.0,cy + -44.0,x0 + 132.0,cy + 44.0,c,in_x2);
		Wardraft_CargoPlane_TabletUi.Lock(this,x0 + 186.0,cy,1.1,Wardraft_CargoPlane_TabletUi.TextDim, method_00);
		Wardraft_CargoPlane_TabletUi.Text(this,"COMING SOON",x0 + 214.0,cy + -20.0,x1 + -24.0,cy + 20.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
		pMVar4 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
		__this_00 = this.hits;
		if (__this_00 != null) {
			pWVar5 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pWVar5 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pWVar5.Length) {
					__this_00._size = uVar1 + 1;
					pWVar5[(int)uVar1].r.m_XMin = x0;
					pWVar5[(int)uVar1].r.m_YMin = y0;
					pWVar5[(int)uVar1].r.m_Width = x1 - x0;
					pWVar5[(int)uVar1].r.m_Height = y1 - y0;
					pWVar5[(int)uVar1].id = 0xc;
				}
				else {
					System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void ConfirmPage(PartyMode mode, bool leader)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o fill_00;
		UnityEngine_Color_o fill_01;
		bool bVar5;
		bool bVar6;
		int iVar7;
		TMPro_TMP_Text_o *__this_00;
		System_String_o *pSVar8;
		UnityEngine_RectTransform_o *__this_01;
		System_String_o *pSVar9;
		System_Text_StringBuilder_o *pSVar10;
		System_String_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_03;
		MethodInfo *pMVar11;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar12;
		System_String_o **ppSVar13;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar14;
		System_String_o **ppSVar15;
		Wardraft_CargoPlane_RampDoor_o *__this_02;
		char cVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector2_o UVar26;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_TabletUi.Text(this,"YOU'RE ABOUT TO PLAY",222.0,74.0,700.0,100.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,method);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PubTarget);
		if (bVar5) {
		LAB_0270f398:
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = Wardraft_CargoPlane_PartyRules.ModeName(mode);
			pMVar11 = 0x201;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar9,222.0,102.0,700.0,156.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,method);
			fill.b = 0.08;
			fill.a = 1.0;
			fill.r = 0.02;
			fill.g = 0.05;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,172.0,700.0,612.0,18.0,fill,method_00);
			if (this == null) goto LAB_0270fc58;
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			if (pWVar12.PubTargetMode != mode) goto LAB_0270f398;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar12 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			bVar5 = System_String.IsNullOrEmpty(pWVar12.PubTargetCode);
			if (bVar5) goto LAB_0270f398;
			if (this.sb == null) goto LAB_0270fc58;
			pSVar10 = System_Text_StringBuilder.Clear(this.sb);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			pSVar9 = Wardraft_CargoPlane_PartyRules.ModeName(mode);
			if ((pSVar10 == null) || (pSVar10 = System_Text_StringBuilder.Append(pSVar10,pSVar9), pSVar10 == null)) goto LAB_0270fc58;
			pSVar10 = System_Text_StringBuilder.Append(pSVar10,"  PUB: ");
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if ((pSVar10 == null) || (pSVar10 = System_Text_StringBuilder.Append(pSVar10,Wardraft_CargoPlane_Destinations. PubTargetCode), pSVar10 == null)) goto LAB_0270fc58;
			pSVar9 =  (*(pSVar10.klass.vtable)._3_ToString.methodPtr) (pSVar10,(pSVar10.klass.vtable)._3_ToString.method);
			pMVar11 = 0x201;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar9,222.0,102.0,700.0,156.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,method);
			fill_01.b = 0.08;
			fill_01.a = 1.0;
			fill_01.r = 0.02;
			fill_01.g = 0.05;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,172.0,700.0,612.0,18.0,fill_01,method_03);
		}
		Wardraft_CargoPlane_TabletUi.CardImage(this,225.0,175.0,697.0,609.0,(uint)(mode != 1),1.0,pMVar11);
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,172.0,700.0,612.0,18.0,(UnityEngine_Color_o)ZEXT816(0),method_01);
		pMVar11 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar11 = extraout_x1_01;
		}
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Cyan,pMVar11);
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar5) {
			if (__this_02 == null) goto LAB_0270fc58;
			cVar16 = __this_02.open;
		}
		else {
			cVar16 = '\0';
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x0;
		bVar5 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar5) {
			if (__this_02 == null) goto LAB_0270fc58;
			bVar5 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_02);
			method_02 = extraout_x1_03;
			if (leader) goto LAB_0270f678;
		LAB_0270f5a8:
			fill_00.b = 0.1;
			fill_00.a = 0.95;
			fill_00.r = 0.05;
			fill_00.g = 0.08;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,720.0,172.0,1004.0,292.0,14.0,fill_00,method_02);
			pMVar11 = extraout_x1_04;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar11 = extraout_x1_05;
			}
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Amber,pMVar11);
			pMVar11 = 0x202;
			Wardraft_CargoPlane_TabletUi.Text(this,"WAITING FOR LEADER",732.0,212.0,992.0,252.0, Wardraft_CargoPlane_TabletUi.Amber,0x202,method);
		}
		else {
			bVar5 = false;
			method_02 = extraout_x1_02;
			if (!leader) goto LAB_0270f5a8;
		LAB_0270f678:
			if (bVar5 == false) {
				if (this == null) goto LAB_0270fc58;
				ppSVar15 = &"OPEN RAMP";
				if (cVar16 != '\0') {
					ppSVar15 = &"CLOSE RAMP";
				}
				Wardraft_CargoPlane_TabletUi.ToneButton(this,720.0,172.0,1004.0,292.0,14.0,(uint)(cVar16 != '\0') << 1,pMVar11);
			}
			else {
				Wardraft_CargoPlane_TabletUi.ToneButton(this,720.0,172.0,1004.0,292.0,14.0,4,pMVar11);
				ppSVar15 = &"CLOSING...";
				if (cVar16 != '\0') {
					ppSVar15 = &"OPENING...";
				}
			}
			pSVar9 = *ppSVar15;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			bVar6 = bVar5 != false;
			lVar1 = 0x84;
			if (bVar6) {
				lVar1 = 0x94;
			}
			lVar2 = 0x88;
			if (bVar6) {
				lVar2 = 0x98;
			}
			lVar3 = 0x8c;
			if (bVar6) {
				lVar3 = 0x9c;
			}
			lVar4 = 0x90;
			if (bVar6) {
				lVar4 = 0xa0;
			}
			c.a = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar4);
			c.b = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar3);
			c.g = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar2);
			c.r = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar1);
			pMVar11 = 0x202;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar9,732.0,208.0,992.0,256.0,c,0x202,method);
			Wardraft_CargoPlane_TabletUi.AddHit(this,720.0,172.0,1004.0,292.0,0x14,pMVar11);
		}
		Wardraft_CargoPlane_TabletUi.ToneButton(this,720.0,308.0,1004.0,384.0,14.0,3,pMVar11);
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x202;
		Wardraft_CargoPlane_TabletUi.Text(this,"BACK",732.0,328.0,992.0,364.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,method);
		Wardraft_CargoPlane_TabletUi.AddHit(this,720.0,308.0,1004.0,384.0,0x15,pMVar11);
		Wardraft_CargoPlane_TabletUi.Text(this,"RAMP",724.0,420.0,1004.0,446.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Equality(__this_02,null);
		if (bVar6) {
			ppSVar15 = &"UNAVAILABLE";
		}
		else {
			if (bVar5 == false) {
				ppSVar13 = &"OPEN";
				ppSVar15 = &"CLOSED";
			}
			else {
				ppSVar13 = &"OPENING";
				ppSVar15 = &"CLOSING";
			}
			if (cVar16 != '\0') {
				ppSVar15 = ppSVar13;
			}
		}
		pSVar9 = *ppSVar15;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		bVar5 = cVar16 != '\0';
		lVar1 = 0x84;
		if (bVar5) {
			lVar1 = 0xa4;
		}
		lVar2 = 0x88;
		if (bVar5) {
			lVar2 = 0xa8;
		}
		lVar3 = 0x8c;
		if (bVar5) {
			lVar3 = 0xac;
		}
		lVar4 = 0x90;
		if (bVar5) {
			lVar4 = 0xb0;
		}
		c_00.a = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar4);
		c_00.b = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar3);
		c_00.g = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar2);
		c_00.r = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar1);
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar9,724.0,448.0,1004.0,488.0,c_00,0x201,method);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_TabletUi.LeaderLine(this,720.0,516.0,1004.0,560.0, Wardraft_CargoPlane_PlaneParty._Main_k__BackingField,leader, method);
		ppSVar15 = &this.message;
		if (this.messageTab != this._Current_k__BackingField) {
			ppSVar15 = &"";
		}
		pSVar9 = *ppSVar15;
		if (pSVar9 != null) {
			if (pSVar9._stringLength < 1) {
				return;
			}
			fVar21 = (this.messageColor).r;
			fVar22 = (this.messageColor).g;
			fVar23 = (this.messageColor).b;
			fVar24 = (this.messageColor).a;
			fVar18 = 570.0;
			fVar19 = 1004.0;
			fVar20 = 600.0;
			pSVar8 = pSVar9;
			if (this.texts != null) {
				iVar7 = this.textCount;
				if (this.texts._size <= iVar7) {
					Wardraft_CargoPlane_TabletUi.NewText(this,pSVar8);
					iVar7 = this.textCount;
				}
				this.textCount = iVar7 + 1;
				if (this.textUsed != null) {
					System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar7,true, Method_System_Collections_Generic_List<bool>_set_Item__);
					if ((this.texts != null) && (__this_00 =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar7,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_00 != null)) {
						pSVar8 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
						if (pSVar8 != pSVar9) {
							pSVar8 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
							bVar5 = System_String.op_Inequality(pSVar8,pSVar9);
							if (bVar5) {
								(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,pSVar9,(__this_00.klass.vtable)._66_set_text.method);
							}
						}
						fVar17 = (float)(*(__this_00.klass.vtable)._22_get_color.methodPtr) (__this_00,(__this_00.klass.vtable)._22_get_color.method);
						fVar17 = fVar17 - fVar21;
						fVar18 = fVar18 - fVar22;
						fVar19 = fVar19 - fVar23;
						fVar20 = fVar20 - fVar24;
						if (9.9999994e-11 <= fVar20 * fVar20 + fVar19 * fVar19 + fVar17 * fVar17 + fVar18 * fVar18) {
							(*(__this_00.klass.vtable)._23_set_color.methodPtr) (fVar21,fVar22,fVar23,fVar24,__this_00, (__this_00.klass.vtable)._23_set_color.method);
						}
						iVar7 = TMPro_TMP_Text.get_alignment(__this_00);
						if (iVar7 != 0x201) {
							TMPro_TMP_Text.set_alignment(__this_00,0x201);
						}
						__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
						if (__this_01 != null) {
							UVar26 = UnityEngine_RectTransform.get_sizeDelta(__this_01);
							fVar18 = UVar26.x - 280.0;
							fVar19 = UVar26.y - 66.0;
							if (9.9999994e-11 <= fVar18 * fVar18 + fVar19 * fVar19) {
								UnityEngine_RectTransform.set_sizeDelta(__this_01,(UnityEngine_Vector2_o)0x42840000438c0000);
							}
							UVar25 = UnityEngine_Transform.get_localPosition(__this_01);
							fVar18 = UVar25.x - 352.0;
							fVar19 = UVar25.y - -265.0;
							fVar20 = UVar25.z + 1.0;
							if (9.9999994e-11 <= fVar20 * fVar20 + fVar18 * fVar18 + fVar19 * fVar19) {
								UVar25.z = -1.0;
								UVar25.x = 352.0;
								UVar25.y = -265.0;
								UnityEngine_Transform.set_localPosition(__this_01,UVar25);
							}
							fVar19 = (float)NEON_fminnm(0x41f00000,0x42380000);
							fVar19 = fVar19 * 1.05;
							TMPro_TMP_Text.set_fontSize(__this_00,fVar19);
							UVar26 = TMPro_TMP_Text.GetPreferredValues(__this_00,pSVar9,99999.0,99999.0);
							fVar18 = UVar26.x;
							if ((274.4 < fVar18) && (0.01 < fVar18)) {
								fVar20 = fVar19 * (274.4 / fVar18);
								fVar18 = fVar19 * 0.6;
								if (fVar19 * 0.6 <= fVar20) {
									fVar18 = fVar20;
								}
								TMPro_TMP_Text.set_fontSize(__this_00,fVar18);
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_0270fc58:
		ThrowNullReferenceException();
	}

	private void RankedPage()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		UnityEngine_Color_o fill;
		System_String_o *b;
		bool bVar3;
		int iVar4;
		TMPro_TMP_Text_o *__this_00;
		System_String_o *pSVar5;
		UnityEngine_RectTransform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_String_o *extraout_x1_02;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector2_o UVar16;
		UnityEngine_Color_o c;

		fill.b = 0.055;
		fill.a = 1.0;
		fill.r = 0.015;
		fill.g = 0.035;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,76.0,1004.0,612.0,18.0,fill,method);
		method_00 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar1 = (pWVar6.CyanDim).r;
		uVar2 = (pWVar6.CyanDim).g;
		c.g = (float)uVar2;
		c.r = (float)uVar1;
		c.b = (pWVar6.CyanDim).b;
		c.a = 0.7;
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c,method_00);
		Wardraft_CargoPlane_TabletUi.Lock(this,613.0,264.0,2.4,Wardraft_CargoPlane_TabletUi.TextDim, method_01);
		fVar9 = 904.0;
		Wardraft_CargoPlane_TabletUi.Text(this,"RANKED",322.0,340.0,904.0,400.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
		b = "COMING SOON";
		pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		fVar11 = (pWVar6.Amber).r;
		fVar12 = (pWVar6.Amber).g;
		fVar13 = (pWVar6.Amber).b;
		fVar14 = (pWVar6.Amber).a;
		fVar8 = 410.0;
		fVar10 = 446.0;
		pSVar5 = "COMING SOON";
		if (this.texts != null) {
			iVar4 = this.textCount;
			if (this.texts._size <= iVar4) {
				Wardraft_CargoPlane_TabletUi.NewText(this,pSVar5);
				iVar4 = this.textCount;
			}
			this.textCount = iVar4 + 1;
			if (this.textUsed != null) {
				System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar4,true, Method_System_Collections_Generic_List<bool>_set_Item__);
				if ((this.texts != null) && (__this_00 =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar4,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_00 != null)) {
					pSVar5 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
					if (pSVar5 != b) {
						pSVar5 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
						bVar3 = System_String.op_Inequality(pSVar5,b);
						if (bVar3) {
							(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,b,(__this_00.klass.vtable)._66_set_text.method);
						}
					}
					fVar7 = (float)(*(__this_00.klass.vtable)._22_get_color.methodPtr) (__this_00,(__this_00.klass.vtable)._22_get_color.method);
					fVar7 = fVar7 - fVar11;
					fVar8 = fVar8 - fVar12;
					fVar9 = fVar9 - fVar13;
					fVar10 = fVar10 - fVar14;
					if (9.9999994e-11 <= fVar10 * fVar10 + fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8) {
						(*(__this_00.klass.vtable)._23_set_color.methodPtr) (fVar11,fVar12,fVar13,fVar14,__this_00, (__this_00.klass.vtable)._23_set_color.method);
					}
					iVar4 = TMPro_TMP_Text.get_alignment(__this_00);
					if (iVar4 != 0x202) {
						TMPro_TMP_Text.set_alignment(__this_00,0x202);
					}
					__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
					if (__this_01 != null) {
						UVar16 = UnityEngine_RectTransform.get_sizeDelta(__this_01);
						fVar8 = UVar16.x - 582.0;
						fVar9 = UVar16.y - 79.200005;
						if (9.9999994e-11 <= fVar8 * fVar8 + fVar9 * fVar9) {
							UnityEngine_RectTransform.set_sizeDelta(__this_01,(UnityEngine_Vector2_o)0x429e666744118000);
						}
						UVar15 = UnityEngine_Transform.get_localPosition(__this_01);
						fVar8 = UVar15.x - 101.0;
						fVar9 = UVar15.y - -108.0;
						fVar10 = UVar15.z + 1.0;
						if (9.9999994e-11 <= fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9) {
							UVar15.z = -1.0;
							UVar15.x = 101.0;
							UVar15.y = -108.0;
							UnityEngine_Transform.set_localPosition(__this_01,UVar15);
						}
						fVar9 = (float)NEON_fminnm(0x42100000,0x42380000);
						fVar9 = fVar9 * 1.05;
						TMPro_TMP_Text.set_fontSize(__this_00,fVar9);
						UVar16 = TMPro_TMP_Text.GetPreferredValues(__this_00,b,99999.0,99999.0);
						fVar8 = UVar16.x;
						if ((570.36 < fVar8) && (0.01 < fVar8)) {
							fVar10 = fVar9 * (570.36 / fVar8);
							fVar8 = fVar9 * 0.6;
							if (fVar9 * 0.6 <= fVar10) {
								fVar8 = fVar10;
							}
							TMPro_TMP_Text.set_fontSize(__this_00,fVar8);
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void CodePage()
	{
		System_String_o **ppSVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		UnityEngine_Color_o fill;
		undefined4 uVar6;
		undefined4 uVar7;
		bool bVar8;
		ushort c;
		int iVar9;
		System_Text_StringBuilder_o *pSVar10;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		System_String_o *label;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		System_String_o *extraout_x1_02;
		System_String_o *extraout_x1_03;
		Wardraft_CargoPlane_TabletKeyboard_o *pWVar11;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar12;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		int iVar13;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar14;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar15;
		System_String_array *pSVar16;
		undefined4 uVar17;
		System_String_o *pSVar18;
		System_String_o *__this_01;
		int index;
		uint uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		undefined8 uStack_58;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar9 = Wardraft_CargoPlane_Destinations.get_Current();
		pMVar12 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			pMVar12 = extraout_x1_01;
		}
		pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar17 = (pWVar14.Panel).b;
		uVar6 = (pWVar14.Panel).r;
		uVar7 = (pWVar14.Panel).g;
		fill.g = (float)uVar7;
		fill.r = (float)uVar6;
		fill.b = (float)uVar17;
		fill.a = (pWVar14.Panel).a;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,76.0,640.0,158.0,14.0,fill,pMVar12);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Line,method_00);
		bVar8 = System_String.op_Equality(Wardraft_CargoPlane_Destinations.SwitchLabel, "JOINING...");
		if (bVar8) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			fVar20 = (pWVar14.Cyan).r;
			fVar22 = (pWVar14.Cyan).g;
			fVar23 = (pWVar14.Cyan).b;
			fVar24 = (pWVar14.Cyan).a;
			fVar21 = 96.0;
			fVar25 = 138.0;
			pSVar18 = "JOINING...";
		LAB_0270a9c8:
			pMVar12 = 0x201;
			c_00.g = fVar22;
			c_00.r = fVar20;
			c_00.a = fVar24;
			c_00.b = fVar23;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar18,240.0,fVar21,620.0,fVar25,c_00,0x201,in_x3);
		}
		else if (iVar9 == 3) {
			if ((this.sb == null) || (pSVar10 = System_Text_StringBuilder.Clear(this.sb), pSVar10 == null)) goto LAB_0270adb4;
			pSVar10 = System_Text_StringBuilder.Append(pSVar10,"IN CODE: ");
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if (pSVar10 == null) goto LAB_0270adb4;
			System_Text_StringBuilder.Append(pSVar10,Wardraft_CargoPlane_Destinations.JoinCode);
			pSVar10 = this.sb;
			if (pSVar10 == null) goto LAB_0270adb4;
			pSVar18 =  (*(pSVar10.klass.vtable)._3_ToString.methodPtr) (pSVar10,(pSVar10.klass.vtable)._3_ToString.method);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			pMVar12 = 0x201;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar18,240.0,96.0,492.0,138.0, Wardraft_CargoPlane_TabletUi.Cyan,0x201,in_x3);
			Wardraft_CargoPlane_TabletUi.ToneButton(this,500.0,88.0,628.0,146.0,10.0,3,pMVar12);
			pMVar12 = 0x202;
			Wardraft_CargoPlane_TabletUi.Text(this,"LEAVE CODE",508.0,102.0,620.0,132.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
			Wardraft_CargoPlane_TabletUi.AddHit(this,500.0,88.0,628.0,146.0,0x16,pMVar12);
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = Wardraft_CargoPlane_Destinations.get_PlanePubCode();
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			pMVar12 = 0x201;
			Wardraft_CargoPlane_TabletUi.Text(this,"NOT IN A CODE",240.0,90.0,620.0,122.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
			bVar8 = System_String.IsNullOrEmpty(pSVar18);
			if (!bVar8) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_CargoPlane_Destinations.PubLabel(pSVar18);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
				}
				pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				fVar20 = (pWVar14.TextDim).r;
				fVar22 = (pWVar14.TextDim).g;
				fVar23 = (pWVar14.TextDim).b;
				fVar24 = (pWVar14.TextDim).a;
				fVar21 = 122.0;
				fVar25 = 150.0;
				goto LAB_0270a9c8;
			}
		}
		Wardraft_CargoPlane_TabletUi.EntryField(this,this.codeKb,222.0,170.0,640.0,236.0,pMVar12);
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar9 = Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField;
		if ((iVar9 == 1) || (iVar9 == 4)) {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
			if (pSVar18 == null) goto LAB_0270adb4;
			bVar8 = System_String.StartsWith(pSVar18,"CHECKING LAST");
			if (bVar8) goto LAB_0270ac0c;
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			fVar21 = (pWVar14.Cyan).r;
			fVar25 = (pWVar14.Cyan).g;
			fVar20 = (pWVar14.Cyan).b;
			fVar22 = (pWVar14.Cyan).a;
		}
		else {
			if (iVar9 == 3) {
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
				}
				pMVar12 = 0x201;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar18,222.0,242.0,470.0,270.0, Wardraft_CargoPlane_TabletUi.Red,0x201,in_x3);
				Wardraft_CargoPlane_TabletUi.ToneButton(this,478.0,240.0,640.0,274.0,8.0,0,pMVar12);
				pMVar12 = 0x202;
				Wardraft_CargoPlane_TabletUi.Text(this,"FIND A PUB",484.0,244.0,634.0,270.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,478.0,240.0,640.0,274.0,0xa2,pMVar12);
				pSVar18 = extraout_x1_02;
				goto LAB_0270ad34;
			}
		LAB_0270ac0c:
			ppSVar1 = &this.message;
			if (this.messageTab != this._Current_k__BackingField) {
				ppSVar1 = &"";
			}
			pSVar18 = *ppSVar1;
			if (pSVar18 == null) {
		LAB_0270adb4:
				ThrowNullReferenceException();
			}
			if (pSVar18._stringLength < 1) goto LAB_0270ad34;
			fVar21 = (this.messageColor).r;
			fVar25 = (this.messageColor).g;
			fVar20 = (this.messageColor).b;
			fVar22 = (this.messageColor).a;
		}
		c_01.g = fVar25;
		c_01.r = fVar21;
		c_01.a = fVar22;
		c_01.b = fVar20;
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar18,222.0,242.0,640.0,270.0,c_01,0x201,in_x3);
		pSVar18 = extraout_x1_03;
		LAB_0270ad34:
		Wardraft_CargoPlane_TabletUi.MembersPanel(this,656.0,76.0,1004.0,270.0,pSVar18);
		pSVar18 = "JOIN";
		pWVar11 = this.codeKb;
		uVar19 = 0;
		iVar9 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar16 = Wardraft_CargoPlane_TabletKeyboard.Rows;
			if (pSVar16 == null) goto LAB_0270e510;
			if ((int)pSVar16.Length <= (int)uVar19) break;
			if ((Wardraft_CargoPlane_TabletKeyboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar16 = Wardraft_CargoPlane_TabletKeyboard.Rows;
				if (pSVar16 == null) goto LAB_0270e510;
			}
			__this_01 = pSVar16[(int)uVar19];
			if (__this_01 == null) goto LAB_0270e510;
			fVar25 = (float)(int)uVar19 * 66.8 + 282.0;
			iVar13 = __this_01._stringLength;
			fVar21 = 39.1;
			if ((uVar19 & 0xfffffffe) != 2) {
				fVar21 = 0.0;
			}
			fVar20 = fVar25 + 66.8 + -6.0;
			if (0 < iVar13) {
				index = 0;
				do {
					c = System_String.get_Chars(__this_01,index);
					pMVar12 = extraout_x1_04;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
						pMVar12 = extraout_x1_05;
					}
					fVar22 = fVar21 + 222.0 + (float)index * 78.2;
					label = Wardraft_CargoPlane_TabletUi.CharString(c,pMVar12);
					Wardraft_CargoPlane_TabletUi.Key(this,fVar22,fVar25,fVar22 + 78.2 + -6.0,fVar20,label,iVar9 + index + 100,false, in_x4);
					iVar13 = __this_01._stringLength;
					index = index + 1;
				} while (index < iVar13);
				iVar9 = iVar9 + index;
			}
			if (uVar19 == 3) {
				Wardraft_CargoPlane_TabletUi.Key(this,fVar21 + 222.0 + (float)iVar13 * 78.2,fVar25,1004.0,fVar20, "",0x8d,true,in_x4);
			}
			uVar19 = uVar19 + 1;
		}
		pMVar12 = 0x0;
		Wardraft_CargoPlane_TabletUi.Key(this,222.0,549.2,450.59998,610.0,"CLEAR",0x8c,false,in_x4);
		if (pWVar11 != null) {
			iVar9 = pWVar11._Length_k__BackingField;
			method_01 = (ulong)(0 < iVar9);
			Wardraft_CargoPlane_TabletUi.ToneButton(this,456.59998,549.2,1004.0,610.0,10.0,(uint)(byte)~(0 < iVar9),method_01);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			lVar2 = 0x84;
			if (iVar9 < 1) {
				lVar2 = 0x94;
			}
			lVar3 = 0x88;
			if (iVar9 < 1) {
				lVar3 = 0x98;
			}
			lVar4 = 0x8c;
			if (iVar9 < 1) {
				lVar4 = 0x9c;
			}
			lVar5 = 0x90;
			if (iVar9 < 1) {
				lVar5 = 0xa0;
			}
			c_02.r = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar2);
			c_02.g = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar3);
			c_02.b = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar4);
			c_02.a = *(undefined4 *)(&pWVar14.ShowCreditsTab + lVar5);
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar18,462.59998,561.36,998.0,597.84,c_02,0x202,pMVar12);
			pMVar12 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
			__this_00 = this.hits;
			if (__this_00 != null) {
				pWVar15 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pWVar15 != null) {
					uVar19 = __this_00._size;
					if (uVar19 < (uint)pWVar15.Length) {
						__this_00._size = uVar19 + 1;
						pWVar15[(int)uVar19].r.m_XMin = 456.59998;
						pWVar15[(int)uVar19].r.m_YMin = 549.2;
						pWVar15[(int)uVar19].r.m_Width = 547.4;
						pWVar15[(int)uVar19].r.m_Height = 60.799988;
						pWVar15[(int)uVar19].id = 0x8f;
					}
					else {
						uStack_58._0_4_ = 456.59998;
						uStack_58._4_4_ = 549.2;
						System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&uStack_58, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_0270e510:
		ThrowNullReferenceException();
	}

	private static string WhereTag(PartyMember m)
	{
		byte bVar1;
		System_String_o **ppSVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = m;
		if (m == null) {
			ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
		}
		bVar1 = m.status;
		if (bVar1 - 3 < 4) {
			ppSVar2 = &"DZ";
			if (m.mode != 2) {
				ppSVar2 = &"DM";
			}
		}
		else if (bVar1 == 1) {
			ppSVar2 = &"PLANE";
		}
		else if (bVar1 == 2) {
			ppSVar2 = &"...";
		}
		else {
			ppSVar2 = &"";
		}
		return *ppSVar2;
	}

	private void MembersPanel(float x0, float y0, float x1, float y1)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		byte bVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		bool bVar11;
		int iVar12;
		int actor;
		uint uVar13;
		int iVar14;
		int iVar15;
		System_Text_StringBuilder_o *pSVar16;
		System_String_o *pSVar17;
		System_String_o *pSVar18;
		Wardraft_CargoPlane_PartyMember_o *m;
		System_String_o *s;
		System_String_o *s_00;
		System_Collections_Generic_List_int__o *pSVar19;
		VirtualInvokeData *pVVar20;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		System_Collections_Generic_List_PartyMember__o *pSVar21;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar22;
		System_Collections_Generic_List_string__c *pSVar23;
		ulong uVar24;
		int *piVar25;
		Wardraft_CargoPlane_PlaneParty_o *__this_00;
		System_Collections_Generic_List_string__o *pSVar26;
		float x1_00;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.Chamfer(this,x0,y0,x1,y1,14.0,Wardraft_CargoPlane_TabletUi.Panel, method);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Line,method_00);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		bVar11 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		if (bVar11) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = Wardraft_CargoPlane_Party.get_Synced();
			if (bVar11) {
				if ((this.sb != null) && (pSVar16 = System_Text_StringBuilder.Clear(this.sb), pSVar16 != null)) {
					pSVar16 = System_Text_StringBuilder.Append(pSVar16,"MEMBERS ");
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					pSVar21 = Wardraft_CargoPlane_Party.Members;
					if ((((pSVar21 != null) && (pSVar16 != null)) && (pSVar16 = System_Text_StringBuilder.Append(pSVar16,pSVar21._size), pSVar16 != null)) && (pSVar16 = System_Text_StringBuilder.Append(pSVar16,0x2f), pSVar16 != null)) {
						System_Text_StringBuilder.Append(pSVar16,10);
						pSVar16 = this.sb;
						if (pSVar16 != null) {
							pSVar17 =  (*(pSVar16.klass.vtable)._3_ToString.methodPtr) (pSVar16,(pSVar16.klass.vtable)._3_ToString.method);
							if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
							}
							Wardraft_CargoPlane_TabletUi.Text(this,pSVar17,x0 + 14.0,y0 + 8.0,x1 + -14.0,y0 + 32.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
							fVar27 = ((x1 - x0) + -24.0) * 0.5;
							pSVar17 = Wardraft_CargoPlane_Party.get_LeaderUid();
							pSVar18 = Wardraft_CargoPlane_Party.get_LocalUid();
							uVar13 = 0;
							while( true ) {
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar21 = Wardraft_CargoPlane_Party.Members;
								if (pSVar21 == null) break;
								if (9 < uVar13) {
									return;
								}
								if (pSVar21._size <= (int)uVar13) {
									return;
								}
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar21 = Wardraft_CargoPlane_Party.Members;
									if (pSVar21 == null) break;
								}
								m =  System_Collections_Generic_List<object>.get_Item(pSVar21,uVar13,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
								if (m == null) break;
								fVar30 = x0 + 12.0 + fVar27 * (float)((ulong)(uVar13 & 0xff) / 5);
								fVar29 = y0 + 38.0 + (float)((uVar13 & 0xff) % 5) * 30.0;
								bVar11 = System_String.op_Equality(m.uid,pSVar17);
								method_02 = method_01;
								if (bVar11) {
									Wardraft_CargoPlane_TabletUi.Crown(this,fVar30 + 9.0,fVar29 + 15.0,0.7,method_01);
									method_02 = extraout_x1_01;
								}
								if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									method_02 = extraout_x1_02;
								}
								s = Wardraft_CargoPlane_TabletUi.WhereTag(m,method_02);
								bVar11 = System_String.op_Equality(m.uid,pSVar18);
								if (bVar11) {
									if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									s_00 = Wardraft_Combat_PlayerNames.Local();
								}
								else {
									s_00 = m.name;
								}
								bVar11 = System_String.op_Equality(m.uid,pSVar18);
								if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
								}
								pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
								lVar1 = 0x84;
								if (!bVar11) {
									lVar1 = 0x94;
								}
								lVar2 = 0x88;
								if (!bVar11) {
									lVar2 = 0x98;
								}
								lVar3 = 0x8c;
								if (!bVar11) {
									lVar3 = 0x9c;
								}
								lVar4 = 0x90;
								if (!bVar11) {
									lVar4 = 0xa0;
								}
								fVar28 = fVar27 + fVar30;
								c.a = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar4);
								c.b = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar3);
								c.g = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar2);
								c.r = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar1);
								x1_00 = fVar28 + -50.0;
								Wardraft_CargoPlane_TabletUi.Text(this,s_00,fVar30 + 22.0,fVar29 + 5.0,x1_00,fVar29 + 30.0 + -5.0,c,0x201, in_x3);
								if (s == null) break;
								if (0 < s._stringLength) {
									bVar5 = m.status;
									if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
									bVar11 = bVar5 != 1;
									lVar1 = 0x94;
									if (bVar11) {
										lVar1 = 0x84;
									}
									lVar2 = 0x98;
									if (bVar11) {
										lVar2 = 0x88;
									}
									lVar3 = 0x9c;
									if (bVar11) {
										lVar3 = 0x8c;
									}
									lVar4 = 0xa0;
									if (bVar11) {
										lVar4 = 0x90;
									}
									c_00.a = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar4);
									c_00.b = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar3);
									c_00.g = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar2);
									c_00.r = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar1);
									Wardraft_CargoPlane_TabletUi.Text(this,s,x1_00,fVar29 + 8.0,fVar28 + -4.0,fVar29 + 30.0 + -8.0,c_00,0x204,in_x3);
								}
								uVar13 = uVar13 + 1;
							}
						}
					}
				}
				goto LAB_02711a58;
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar12 = Wardraft_CargoPlane_Destinations.get_Current();
		pSVar26 = 0x0;
		if (iVar12 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = Wardraft_CargoPlane_Destinations.JoinCode;
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo);
			}
			bVar11 = Wardraft_CargoPlane_CodeRoster.IsFor(pSVar17);
			pSVar26 = 0x0;
			if (bVar11) {
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar26 = Wardraft_CargoPlane_CodeRoster.away;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar11) {
			if ((__this_00 == null) || (__this_00.Members == null)) goto LAB_02711a58;
			iVar12 = __this_00.Members._size;
		}
		else {
			iVar12 = 1;
		}
		if (pSVar26 != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar11) {
				iVar14 = 0;
				do {
					pSVar23 = pSVar26.klass;
					uVar6._0_1_ = (pSVar23._2).rank;
					uVar6._1_1_ = (pSVar23._2).minimumAlignment;
					uVar24 = (ulong)uVar6;
					if (uVar24 != 0) {
						piVar25 = &((pSVar23._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<string>_TypeInfo) {
								pVVar20 = &(pSVar23.vtable)._0_Equals + *piVar25;
								goto LAB_0271167c;
							}
							uVar24 = uVar24 - 1;
							piVar25 = piVar25 + 4;
						} while (uVar24 != 0);
					}
					pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar26, System_Collections_Generic_IReadOnlyCollection<string>_TypeInfo,0);
		LAB_0271167c:
					iVar15 = (*pVVar20.methodPtr)(pSVar26,pVVar20.method);
					if (iVar15 <= iVar14) break;
					if ((__this_00 == null) || (pSVar19 = __this_00.Members, pSVar19 == null)) goto LAB_02711a58;
					iVar15 = 0;
					uVar13 = 0;
					while ((uVar13 == 0 && (iVar15 < pSVar19._size))) {
						actor = System_Collections_Generic_List<int>.get_Item(pSVar19,iVar15,  Method_System_Collections_Generic_List<int>_get_Item__);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar17 = Wardraft_Combat_PlayerNames.Of(actor);
						pSVar23 = pSVar26.klass;
						uVar7._0_1_ = (pSVar23._2).rank;
						uVar7._1_1_ = (pSVar23._2).minimumAlignment;
						uVar24 = (ulong)uVar7;
						if (uVar24 != 0) {
							piVar25 = &((pSVar23._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<string>_TypeInfo) {
									pVVar20 = &(pSVar23.vtable)._0_Equals + *piVar25;
									goto LAB_02711734;
								}
								uVar24 = uVar24 - 1;
								piVar25 = piVar25 + 4;
							} while (uVar24 != 0);
						}
						pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar26, System_Collections_Generic_IReadOnlyList<string>_TypeInfo,0);
		LAB_02711734:
						pSVar18 = (*pVVar20.methodPtr)(pSVar26,iVar14,pVVar20.method);
						bVar11 = System_String.op_Equality(pSVar17,pSVar18);
						uVar13 = (uint)bVar11;
						pSVar19 = __this_00.Members;
						iVar15 = iVar15 + 1;
						if (pSVar19 == null) goto LAB_02711a58;
					}
					iVar12 = iVar12 + (~uVar13 & 1);
					iVar14 = iVar14 + 1;
				} while( true );
			}
		}
		if ((((this.sb != null) && (pSVar16 = System_Text_StringBuilder.Clear(this.sb), pSVar16 != null)) && (pSVar16 = System_Text_StringBuilder.Append(pSVar16,"MEMBERS "), pSVar16 != null)) && ((pSVar16 = System_Text_StringBuilder.Append(pSVar16,iVar12), pSVar16 != 0x0 && (pSVar16 = System_Text_StringBuilder.Append(pSVar16,0x2f), pSVar16 != null)))) {
			System_Text_StringBuilder.Append(pSVar16,10);
			pSVar16 = this.sb;
			if (pSVar16 != null) {
				pSVar17 =  (*(pSVar16.klass.vtable)._3_ToString.methodPtr) (pSVar16,(pSVar16.klass.vtable)._3_ToString.method);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
				}
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar17,x0 + 14.0,y0 + 8.0,x1 + -14.0,y0 + 32.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(__this_00,null);
				if (bVar11) {
					return;
				}
				iVar12 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
				if ((__this_00 != null) && (pSVar19 = __this_00.Members, pSVar19 != null)) {
					uVar13 = 0;
					fVar27 = ((x1 - x0) + -24.0) * 0.5;
					do {
						if ((9 < uVar13) || (pSVar19._size <= (int)uVar13)) {
							if (pSVar26 == null) {
								return;
							}
							iVar12 = 0;
							goto LAB_02711a90;
						}
						iVar14 = System_Collections_Generic_List<int>.get_Item(pSVar19,uVar13,  Method_System_Collections_Generic_List<int>_get_Item__);
						fVar29 = x0 + 12.0 + fVar27 * (float)((ulong)(uVar13 & 0xff) / 5);
						fVar30 = y0 + 38.0 + (float)((uVar13 & 0xff) % 5) * 30.0;
						iVar15 = Wardraft_CargoPlane_PlaneParty.get_LeaderActor(__this_00);
						if (iVar14 == iVar15) {
							Wardraft_CargoPlane_TabletUi.Crown(this,fVar29 + 9.0,fVar30 + 15.0,0.7,method_03);
						}
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (iVar14 == iVar12 || iVar14 < 1) {
							pSVar17 = Wardraft_Combat_PlayerNames.Local();
						}
						else {
							pSVar17 = Wardraft_Combat_PlayerNames.Of(iVar14);
						}
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar22 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						bVar11 = iVar14 != iVar12;
						lVar1 = 0x84;
						if (bVar11) {
							lVar1 = 0x94;
						}
						lVar2 = 0x88;
						if (bVar11) {
							lVar2 = 0x98;
						}
						lVar3 = 0x8c;
						if (bVar11) {
							lVar3 = 0x9c;
						}
						lVar4 = 0x90;
						if (bVar11) {
							lVar4 = 0xa0;
						}
						c_01.a = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar4);
						c_01.b = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar3);
						c_01.g = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar2);
						c_01.r = *(undefined4 *)(&pWVar22.ShowCreditsTab + lVar1);
						Wardraft_CargoPlane_TabletUi.Text(this,pSVar17,fVar29 + 22.0,fVar30 + 5.0,fVar27 + fVar29 + -4.0, fVar30 + 30.0 + -5.0,c_01,0x201,in_x3);
						pSVar19 = __this_00.Members;
						uVar13 = uVar13 + 1;
					} while (pSVar19 != null);
				}
			}
		}
		LAB_02711a58:
		ThrowNullReferenceException();
		LAB_02711a90:
		pSVar23 = pSVar26.klass;
		uVar8._0_1_ = (pSVar23._2).rank;
		uVar8._1_1_ = (pSVar23._2).minimumAlignment;
		uVar24 = (ulong)uVar8;
		if (uVar24 != 0) {
			piVar25 = &((pSVar23._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<string>_TypeInfo) {
					pVVar20 = &(pSVar23.vtable)._0_Equals + *piVar25;
					goto LAB_02711adc;
				}
				uVar24 = uVar24 - 1;
				piVar25 = piVar25 + 4;
			} while (uVar24 != 0);
		}
		pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar26,System_Collections_Generic_IReadOnlyCollection<string>_TypeInfo, 0);
		LAB_02711adc:
		iVar14 = (*pVVar20.methodPtr)(pSVar26,pVVar20.method);
		if (9 < (int)uVar13) {
			return;
		}
		if (iVar14 <= iVar12) {
			return;
		}
		pSVar19 = __this_00.Members;
		if (pSVar19 == null) goto LAB_02711a58;
		bVar11 = false;
		iVar14 = 0;
		while ((bVar11 == false && (iVar14 < pSVar19._size))) {
			iVar15 = System_Collections_Generic_List<int>.get_Item(pSVar19,iVar14, Method_System_Collections_Generic_List<int>_get_Item__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
			}
			pSVar17 = Wardraft_Combat_PlayerNames.Of(iVar15);
			pSVar23 = pSVar26.klass;
			uVar9._0_1_ = (pSVar23._2).rank;
			uVar9._1_1_ = (pSVar23._2).minimumAlignment;
			uVar24 = (ulong)uVar9;
			if (uVar24 != 0) {
				piVar25 = &((pSVar23._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<string>_TypeInfo) {
						pVVar20 = &(pSVar23.vtable)._0_Equals + *piVar25;
						goto LAB_02711b98;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar26,System_Collections_Generic_IReadOnlyList<string>_TypeInfo,0);
		LAB_02711b98:
			pSVar18 = (*pVVar20.methodPtr)(pSVar26,iVar12,pVVar20.method);
			bVar11 = System_String.op_Equality(pSVar17,pSVar18);
			pSVar19 = __this_00.Members;
			iVar14 = iVar14 + 1;
			if (pSVar19 == null) goto LAB_02711a58;
		}
		if (bVar11 == false) {
			pSVar23 = pSVar26.klass;
			uVar10._0_1_ = (pSVar23._2).rank;
			uVar10._1_1_ = (pSVar23._2).minimumAlignment;
			uVar24 = (ulong)uVar10;
			if (uVar24 != 0) {
				piVar25 = &((pSVar23._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<string>_TypeInfo) {
						pVVar20 = &(pSVar23.vtable)._0_Equals + *piVar25;
						goto LAB_02711c28;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar26,System_Collections_Generic_IReadOnlyList<string>_TypeInfo,0);
		LAB_02711c28:
			pSVar17 = (*pVVar20.methodPtr)(pSVar26,iVar12,pVVar20.method);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
			}
			fVar29 = x0 + 12.0 + fVar27 * (float)((int)uVar13 / 5);
			fVar30 = y0 + 38.0 + (float)((int)uVar13 % 5) * 30.0;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar17,fVar29 + 22.0,fVar30 + 5.0,fVar27 + fVar29 + -4.0,fVar30 + 30.0 + -5.0,Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
			uVar13 = uVar13 + 1;
		}
		iVar12 = iVar12 + 1;
		goto LAB_02711a90;
	}

	private static string CharString(char c)
	{
		uint uVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_String_o *pSVar2;
		System_String_array *pSVar3;
		ushort auStack_34 [2];

		auStack_34[0] = c;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar3 = Wardraft_CargoPlane_TabletUi.charStrings;
		if (pSVar3 != null) {
			uVar1 = c & 0x7f;
			if ((uint)pSVar3.Length <= uVar1) {
		LAB_0270e620:
				ThrowIndexOutOfRangeException();
			}
			pSVar2 = pSVar3[uVar1];
			if (pSVar2 == null) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
					pSVar3 = Wardraft_CargoPlane_TabletUi.charStrings;
					method = extraout_x1_01;
				}
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(char_TypeInfo,method);
				}
				pSVar2 = System_Char.ToString((ushort)auStack_34);
				if (pSVar3 == null) goto LAB_0270e61c;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_0270e620;
				pSVar3[uVar1] = pSVar2;
				func_0x026009b8(pSVar3.m_Items + uVar1,pSVar2);
			}
			return pSVar2;
		}
		LAB_0270e61c:
		ThrowNullReferenceException();
	}

	private static float SliderEnd(int row)
	{
		float fVar1;

		fVar1 = 720.0;
		if (row != 3) {
			fVar1 = 880.0;
		}
		return fVar1;
	}

	private static string[] BuildPercent()
	{
		uint uVar1;
		System_String_array *pSVar2;
		System_String_o *pSVar3;
		uint uStack_24;

		pSVar2 = func_0x02600adc(string___TypeInfo,0x65);
		uStack_24 = 0;
		while( true ) {
			uVar1 = uStack_24;
			pSVar3 = System_Int32.ToString((int)&uStack_24);
			pSVar3 = System_String.Concat(pSVar3,"%");
			if ((uint)pSVar2.Length <= uVar1) break;
			pSVar2[(int)uVar1] = pSVar3;
			func_0x026009b8();
			uStack_24 = uStack_24 + 1;
			if (100 < (int)uStack_24) {
				return pSVar2;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void CreditsPage()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		uint uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		byte bVar9;
		long lVar10;
		int iVar11;
		System_Collections_Generic_IReadOnlyList_TabletCredits_Row__o *pSVar12;
		VirtualInvokeData *pVVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar14;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		System_Collections_Generic_List_float__o *pSVar15;
		System_Collections_Generic_IReadOnlyList_TabletCredits_Row__c *pSVar16;
		System_Single_array *pSVar17;
		ulong uVar18;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar19;
		ulong uVar20;
		int *piVar21;
		int iVar22;
		System_String_o *pSVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Color_o c;
		byte abStack_b8 [8];
		System_String_o *pSStack_b0;
		long lStack_a8;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,76.0,1004.0,612.0,16.0, Wardraft_CargoPlane_TabletUi.Panel,method);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,Wardraft_CargoPlane_TabletUi.Line,method_00);
		pSVar12 = Wardraft_CargoPlane_TabletCredits.get_Rows();
		pSVar15 = this.creditsRowTops;
		if (pSVar15 != null) {
			pSVar15._size = 0;
			pSVar15._version = pSVar15._version + 1;
			if (pSVar12 != null) {
				iVar22 = 0;
				fVar26 = 0.0;
				fVar25 = 0.0;
				do {
					pSVar16 = pSVar12.klass;
					uVar1._0_1_ = (pSVar16._2).rank;
					uVar1._1_1_ = (pSVar16._2).minimumAlignment;
					uVar20 = (ulong)uVar1;
					if (uVar20 != 0) {
						piVar21 = &((pSVar16._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<TabletCredits_Row>_TypeInfo) {
								pVVar13 = pSVar16.vtable + *piVar21;
								goto LAB_0270c2cc;
							}
							uVar20 = uVar20 - 1;
							piVar21 = piVar21 + 4;
						} while (uVar20 != 0);
					}
					in_x2 = 0x0;
					pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pSVar12);
		LAB_0270c2cc:
					iVar11 = (*pVVar13.methodPtr)(pSVar12,pVVar13.method);
					pMVar14 = Method_System_Collections_Generic_List<float>_Add__;
					if (iVar11 <= iVar22) {
						fVar24 = this.creditsScroll;
						fVar25 = fVar26 + -508.0;
						if (fVar25 <= 0.0) {
							fVar25 = 0.0;
						}
						this.creditsMax = fVar25;
						if (fVar24 <= fVar25) {
							fVar25 = fVar24;
						}
						if (fVar24 < 0.0) {
							fVar25 = 0.0;
						}
						iVar22 = 0;
						this.creditsScroll = fVar25;
						fVar25 = 90.0 - fVar25;
						goto LAB_0270c49c;
					}
					pSVar15 = this.creditsRowTops;
					if (pSVar15 == null) break;
					pSVar17 = pSVar15._items;
					pSVar15._version = pSVar15._version + 1;
					if (pSVar17 == null) break;
					uVar6 = pSVar15._size;
					if (uVar6 < (uint)pSVar17.Length) {
						pSVar15._size = uVar6 + 1;
						pSVar17[(int)uVar6] = fVar26;
					}
					else {
						System_Collections_Generic_List<float>.AddWithResize(pSVar15,fVar26, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
					}
					pSVar16 = pSVar12.klass;
					uVar2._0_1_ = (pSVar16._2).rank;
					uVar2._1_1_ = (pSVar16._2).minimumAlignment;
					uVar20 = (ulong)uVar2;
					if (uVar20 != 0) {
						piVar21 = &((pSVar16._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo)
							{
								pVVar13 = pSVar16.vtable + *piVar21;
								goto LAB_0270c384;
							}
							uVar20 = uVar20 - 1;
							piVar21 = piVar21 + 4;
						} while (uVar20 != 0);
					}
					pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar12, System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo,0);
		LAB_0270c384:
					in_x2 = pVVar13.method;
					(*pVVar13.methodPtr)(abStack_b8,pSVar12,iVar22);
					fVar24 = fVar26;
					if ((abStack_b8[0] & 1) != 0) {
						fVar24 = fVar25;
					}
					fVar25 = fVar24;
					if ((abStack_b8[0] & 1) == 0) {
						pSVar16 = pSVar12.klass;
						uVar3._0_1_ = (pSVar16._2).rank;
						uVar3._1_1_ = (pSVar16._2).minimumAlignment;
						uVar20 = (ulong)uVar3;
						if (uVar20 != 0) {
							piVar21 = &((pSVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo) {
									pVVar13 = pSVar16.vtable + *piVar21;
									goto LAB_0270c400;
								}
								uVar20 = uVar20 - 1;
								piVar21 = piVar21 + 4;
							} while (uVar20 != 0);
						}
						pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar12, System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo,0);
		LAB_0270c400:
						in_x2 = pVVar13.method;
						(*pVVar13.methodPtr)(abStack_b8,pSVar12,iVar22);
						if (lStack_a8 == 0) break;
						fVar24 = (float)*(int *)(lStack_a8 + 0x18) * 24.0 + 30.0 + 12.0;
						fVar26 = fVar25;
					}
					else {
						fVar24 = 44.0;
					}
					fVar26 = fVar26 + fVar24;
					iVar22 = iVar22 + 1;
				} while( true );
			}
		}
		LAB_0270c848:
		ThrowNullReferenceException();
		LAB_0270c49c:
		pSVar16 = pSVar12.klass;
		uVar4._0_1_ = (pSVar16._2).rank;
		uVar4._1_1_ = (pSVar16._2).minimumAlignment;
		uVar20 = (ulong)uVar4;
		if (uVar20 != 0) {
			piVar21 = &((pSVar16._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<TabletCredits_Row>_TypeInfo)
				{
					pVVar13 = pSVar16.vtable + *piVar21;
					goto LAB_0270c4ec;
				}
				uVar20 = uVar20 - 1;
				piVar21 = piVar21 + 4;
			} while (uVar20 != 0);
		}
		in_x2 = 0x0;
		pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pSVar12);
		LAB_0270c4ec:
		iVar11 = (*pVVar13.methodPtr)(pSVar12,pVVar13.method);
		if (iVar11 <= iVar22) {
			if (0.0 < this.creditsMax) {
				pMVar14 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar14 = extraout_x1_02;
				}
				pWVar19 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar7 = (pWVar19.CyanDim).r;
				uVar8 = (pWVar19.CyanDim).g;
				c.g = (float)uVar8;
				c.r = (float)uVar7;
				c.b = (pWVar19.CyanDim).b;
				c.a = 0.35;
				Wardraft_CargoPlane_TabletUi.Rect(this,974.0,90.0,982.0,598.0,c,pMVar14);
				fVar26 = 258064.0 / fVar26;
				if (fVar26 <= 40.0) {
					fVar26 = 40.0;
				}
				fVar25 = (508.0 - fVar26) * (this.creditsScroll / this.creditsMax) + 90.0;
				Wardraft_CargoPlane_TabletUi.Rect(this,974.0,fVar25,982.0,fVar26 + fVar25, Wardraft_CargoPlane_TabletUi.Cyan,method_02);
			}
			Wardraft_CargoPlane_TabletUi.AddHit(this,222.0,76.0,1004.0,612.0,0x96,in_x2);
			return;
		}
		pSVar16 = pSVar12.klass;
		uVar5._0_1_ = (pSVar16._2).rank;
		uVar5._1_1_ = (pSVar16._2).minimumAlignment;
		uVar20 = (ulong)uVar5;
		if (uVar20 != 0) {
			piVar21 = &((pSVar16._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo) {
					pVVar13 = pSVar16.vtable + *piVar21;
					goto LAB_0270c54c;
				}
				uVar20 = uVar20 - 1;
				piVar21 = piVar21 + 4;
			} while (uVar20 != 0);
		}
		pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar12, System_Collections_Generic_IReadOnlyList<TabletCredits_Row>_TypeInfo,0);
		LAB_0270c54c:
		in_x2 = pVVar13.method;
		(*pVVar13.methodPtr)(abStack_b8,pSVar12,iVar22);
		lVar10 = lStack_a8;
		pSVar23 = pSStack_b0;
		bVar9 = abStack_b8[0];
		if ((abStack_b8[0] & 1) == 0) {
			if (lStack_a8 == 0) goto LAB_0270c848;
			fVar24 = (float)*(int *)(lStack_a8 + 0x18) * 24.0 + 30.0 + 12.0;
		}
		else {
			fVar24 = 44.0;
		}
		if ((89.5 <= fVar25) && (fVar25 + fVar24 <= 598.5)) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((bVar9 & 1) == 0) {
				in_x2 = 0x201;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar23,258.0,fVar25 + 4.0,944.0,fVar25 + 4.0 + 30.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
				if (lVar10 == 0) goto LAB_0270c848;
				if (0 < (int)*(ulong *)(lVar10 + 0x18)) {
					uVar20 = 0;
					uVar18 = *(ulong *)(lVar10 + 0x18) & 0xffffffff;
					fVar27 = fVar25 + 6.0 + 30.0;
					do {
						pSVar23 = *(System_String_o **)(lVar10 + 0x20 + uVar20 * 8);
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar11 = (int)uVar20;
						uVar20 = uVar20 + 1;
						in_x2 = 0x201;
						Wardraft_CargoPlane_TabletUi.Text(this,pSVar23,274.0,fVar27 + (float)iVar11 * 24.0,944.0, fVar27 + (float)(int)uVar20 * 24.0 + -2.0, Wardraft_CargoPlane_TabletUi.TextDim,0x201,in_x3);
						uVar18 = (ulong)*(uint *)(lVar10 + 0x18);
					} while ((long)uVar20 < (long)(int)*(uint *)(lVar10 + 0x18));
				}
			}
			else {
				in_x2 = 0x201;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar23,246.0,fVar25 + 8.0,944.0,fVar25 + 38.0, Wardraft_CargoPlane_TabletUi.Cyan,0x201,in_x3);
				Wardraft_CargoPlane_TabletUi.Rect(this,246.0,fVar25 + 44.0 + -3.0,944.0,fVar25 + 44.0 + -2.0, Wardraft_CargoPlane_TabletUi.Line,method_01);
			}
		}
		iVar22 = iVar22 + 1;
		fVar25 = fVar25 + fVar24;
		goto LAB_0270c49c;
	}

	private void Sheet(float cx, float cy, Color c)
	{
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		int iVar1;
		float fVar2;
		float fVar3;

		Wardraft_CargoPlane_TabletUi.Frame(this,cx + -15.0,cy + -20.0,cx + 15.0,cy + 20.0,2.5,c,method);
		if (this != null) {
			iVar1 = 0;
			method_00 = extraout_x1;
			do {
				fVar2 = 21.0;
				if (iVar1 != 0x15) {
					fVar2 = (float)iVar1;
				}
				fVar3 = 3.0;
				if (iVar1 != 0x15) {
					fVar3 = 9.0;
				}
				Wardraft_CargoPlane_TabletUi.Rect(this,cx + -9.0,cy + -11.0 + fVar2,fVar3 + cx,cy + -8.5 + (float)iVar1,c,method_00);
				iVar1 = iVar1 + 7;
				method_00 = extraout_x1_00;
			} while (iVar1 != 0x1c);
			return;
		}
		ThrowNullReferenceException();
	}

	private void SettingsPage()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		Wardraft_CargoPlane_TabletUi_o *pWVar5;
		System_String_o **ppSVar6;
		uint uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o fill_00;
		UnityEngine_Color_o fill_01;
		UnityEngine_Color_o fill_02;
		UnityEngine_Color_o fill_03;
		UnityEngine_Color_o fill_04;
		UnityEngine_Color_o fill_05;
		UnityEngine_Color_o fill_06;
		UnityEngine_Color_o fill_07;
		UnityEngine_Color_o fill_08;
		UnityEngine_Color_o fill_09;
		UnityEngine_Color_o fill_10;
		UnityEngine_Color_o fill_11;
		UnityEngine_Color_o fill_12;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		UnityEngine_Color_o *pUVar24;
		UnityEngine_Color_o *pUVar25;
		System_String_o *pSVar26;
		bool bVar27;
		bool bVar28;
		bool bVar29;
		Wardraft_CargoPlane_TabletSettings_c *pWVar30;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		Wardraft_CargoPlane_TabletUi_c *method_00;
		int iVar31;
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
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *extraout_x1_35;
		MethodInfo *extraout_x1_36;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_37;
		MethodInfo *extraout_x1_38;
		MethodInfo *method_08;
		MethodInfo *extraout_x1_39;
		MethodInfo *extraout_x1_40;
		MethodInfo *extraout_x1_41;
		MethodInfo *extraout_x1_42;
		MethodInfo *extraout_x1_43;
		MethodInfo *extraout_x1_44;
		MethodInfo *extraout_x1_45;
		MethodInfo *extraout_x1_46;
		MethodInfo *pMVar32;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar33;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar34;
		undefined4 uVar36;
		System_String_array *pSVar35;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		UnityEngine_Color_o *pUVar41;
		ulong uVar42;
		System_String_o *pSVar43;
		Wardraft_CargoPlane_TabletUi_o *pWVar44;
		int iVar45;
		Wardraft_CargoPlane_TabletUi_o *pWVar46;
		float fVar47;
		double dVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		double dVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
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
		UnityEngine_Color_o c_11;
		UnityEngine_Color_o c_12;
		UnityEngine_Color_o c_13;
		UnityEngine_Color_o c_14;
		UnityEngine_Color_o c_15;
		UnityEngine_Color_o c_16;
		UnityEngine_Color_o c_17;
		UnityEngine_Color_o c_18;
		float fStack_dc;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		undefined4 in_stack_ffffffffffffff58;
		undefined4 in_stack_ffffffffffffff5c;

		uVar42 = 0;
		pWVar46 = 0x0;
		pWVar44 = 0x0;
		iVar45 = 0x3e;
		fStack_dc = 0.95;
		fStack_c4 = 0.0;
		fStack_c8 = 0.0;
		fStack_cc = 0.0;
		fStack_b8 = 0.0;
		fStack_bc = 0.0;
		fStack_c0 = 0.0;
		fStack_d0 = 0.08;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if (uVar42 == 4) {
				pWVar30 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					pWVar30 = func_0x02600b6c();
				}
				bVar28 = Wardraft_CargoPlane_TabletSettings.get_MicOn(pWVar30);
				iVar45 = this.pressedId;
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar37 = (pWVar33.Panel).b;
				uVar16 = (pWVar33.Panel).r;
				uVar17 = (pWVar33.Panel).g;
				fill_02.g = (float)uVar17;
				fill_02.r = (float)uVar16;
				fill_02.b = (float)uVar37;
				fill_02.a = (pWVar33.Panel).a;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,346.0,1004.0,408.0,12.0,fill_02,method_01);
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar8 = (pWVar33.CyanDim).r;
				uVar9 = (pWVar33.CyanDim).g;
				c_09.g = (float)uVar9;
				c_09.r = (float)uVar8;
				c_09.b = (pWVar33.CyanDim).b;
				fVar61 = 0.55;
				c_09.a = 0.55;
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_09,method_02);
				pMVar32 = extraout_x1_16;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_17;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				lVar1 = 0x84;
				if (!bVar28) {
					lVar1 = 0xb4;
				}
				lVar2 = 0x88;
				if (!bVar28) {
					lVar2 = 0xb8;
				}
				lVar3 = 0x8c;
				if (!bVar28) {
					lVar3 = 0xbc;
				}
				lVar4 = 0x90;
				if (!bVar28) {
					lVar4 = 0xc0;
				}
				c_18.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_18.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_18.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_18.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				Wardraft_CargoPlane_TabletUi.Mic(this,260.0,377.0,c_18,pMVar32);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletUi.Text(this,"MICROPHONE",290.0,366.0,540.0,388.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
				pMVar32 = extraout_x1_18;
				if (bVar28) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_19;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					if (iVar45 == 0x50) {
						fVar53 = (pWVar33.Press).r;
						fVar50 = (pWVar33.Press).g;
						fVar52 = (pWVar33.Press).b;
						fVar59 = (pWVar33.Press).a;
					}
					else {
						fVar53 = (pWVar33.Action).r;
						fVar50 = (pWVar33.Action).g;
						fVar52 = (pWVar33.Action).b;
						fVar59 = (pWVar33.Action).a;
					}
				}
				else {
					fVar59 = 1.0;
					if (iVar45 == 0x50) {
						fVar53 = 0.3;
						fVar50 = 0.1;
						fVar52 = 0.08;
					}
					else {
						fVar53 = 0.18;
						fVar50 = 0.06;
						fVar52 = 0.05;
					}
				}
				fill_03.g = fVar50;
				fill_03.r = fVar53;
				fill_03.b = fVar52;
				fill_03.a = fVar59;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,600.0,358.0,990.0,396.0,10.0,fill_03,pMVar32);
				pMVar32 = extraout_x1_20;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_21;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				lVar1 = 0x14;
				if (!bVar28) {
					lVar1 = 0xb4;
				}
				lVar2 = 0x18;
				if (!bVar28) {
					lVar2 = 0xb8;
				}
				lVar3 = 0x1c;
				if (!bVar28) {
					lVar3 = 0xbc;
				}
				lVar4 = 0x20;
				if (!bVar28) {
					lVar4 = 0xc0;
				}
				c_10.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_10.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_10.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_10.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				ppSVar6 = &"MIC ON";
				if (!bVar28) {
					ppSVar6 = &"MIC OFF (MUTED)";
				}
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_10,pMVar32);
				pSVar43 = *ppSVar6;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar32 = 0x202;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,610.0,368.0,980.0,386.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,600.0,358.0,990.0,396.0,0x50,pMVar32);
				bVar28 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
				if (bVar28) {
					bVar27 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
					pMVar32 = extraout_x1_23;
				}
				else {
					bVar27 = false;
					pMVar32 = extraout_x1_22;
				}
				iVar45 = this.pressedId;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_24;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar38 = (pWVar33.Panel).b;
				uVar18 = (pWVar33.Panel).r;
				uVar19 = (pWVar33.Panel).g;
				fill_04.g = (float)uVar19;
				fill_04.r = (float)uVar18;
				fill_04.b = (float)uVar38;
				fill_04.a = (pWVar33.Panel).a;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,417.0,1004.0,479.0,12.0,fill_04,pMVar32);
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar10 = (pWVar33.CyanDim).r;
				uVar11 = (pWVar33.CyanDim).g;
				c_11.g = (float)uVar11;
				c_11.r = (float)uVar10;
				c_11.b = (pWVar33.CyanDim).b;
				c_11.a = 0.55;
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_11,method_03);
				pSVar43 = "GORE";
				if (bVar28) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					fVar62 = 429.0;
					fVar63 = 467.0;
					fVar60 = 10.0;
					fVar50 = (pWVar33.TextC).r;
					fVar52 = (pWVar33.TextC).g;
					fVar61 = (pWVar33.TextC).b;
					fVar47 = (pWVar33.TextC).a;
					fVar59 = 600.0;
					fVar53 = 990.0;
				}
				else {
					fVar50 = 0.45;
					fVar52 = 0.5;
					fVar47 = 1.0;
					fVar60 = 0.0;
					fVar63 = 0.0;
					fVar53 = 0.0;
					fVar62 = 0.0;
					fVar59 = 0.0;
				}
				c_02.g = fVar52;
				c_02.r = fVar50;
				c_02.a = fVar47;
				c_02.b = fVar61;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,244.0,439.0,540.0,457.0,c_02,0x201,in_x3);
				if (bVar28) {
					pMVar32 = method_04;
					if (bVar27 == false) {
						fVar61 = 1.0;
						if (iVar45 == 0x51) {
							fVar50 = 0.3;
							fVar52 = 0.1;
							fVar47 = 0.08;
						}
						else {
							fVar50 = 0.18;
							fVar52 = 0.06;
							fVar47 = 0.05;
						}
					}
					else {
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar32 = extraout_x1_25;
						}
						pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						if (iVar45 == 0x51) {
							fVar50 = (pWVar33.Press).r;
							fVar52 = (pWVar33.Press).g;
							fVar47 = (pWVar33.Press).b;
							fVar61 = (pWVar33.Press).a;
						}
						else {
							fVar50 = (pWVar33.Action).r;
							fVar52 = (pWVar33.Action).g;
							fVar47 = (pWVar33.Action).b;
							fVar61 = (pWVar33.Action).a;
						}
					}
					if ((this == null) || (!bVar28)) goto LAB_0270c124;
					fill_06.g = fVar52;
					fill_06.r = fVar50;
					fill_06.b = fVar47;
					fill_06.a = fVar61;
					Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar59,fVar62,fVar53,fVar63,fVar60,fill_06,pMVar32);
					pMVar32 = extraout_x1_27;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_28;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					if (bVar27 == false) {
						fVar61 = (pWVar33.Red).r;
						fVar59 = (pWVar33.Red).g;
						fVar53 = (pWVar33.Red).b;
						fVar50 = (pWVar33.Red).a;
					}
					else {
						fVar61 = (pWVar33.Cyan).r;
						fVar59 = (pWVar33.Cyan).g;
						fVar53 = (pWVar33.Cyan).b;
						fVar50 = (pWVar33.Cyan).a;
					}
				}
				else {
					fill_05.b = 0.19;
					fill_05.r = 0.16;
					fill_05.g = 0.17;
					fill_05.a = 1.0;
					Wardraft_CargoPlane_TabletUi.Chamfer(this,600.0,429.0,990.0,467.0,10.0,fill_05,method_04);
					fVar53 = 0.4;
					fVar59 = 0.37;
					fVar61 = 0.35;
					fVar50 = 1.0;
					pMVar32 = extraout_x1_26;
				}
				c_12.g = fVar59;
				c_12.r = fVar61;
				c_12.a = fVar50;
				c_12.b = fVar53;
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_12,pMVar32);
				ppSVar6 = &"GORE: OFF";
				if (bVar27 != false) {
					ppSVar6 = &"GORE: ON";
				}
				if (!bVar28) {
					ppSVar6 = &"GET THE GORE BUNDLE";
				}
				pSVar43 = *ppSVar6;
				if (bVar28) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					fVar61 = (pWVar33.TextC).r;
					fVar59 = (pWVar33.TextC).g;
					fVar53 = (pWVar33.TextC).b;
					fVar50 = (pWVar33.TextC).a;
				}
				else {
					fVar61 = 0.55;
					fVar59 = 0.58;
					fVar53 = 0.62;
					fVar50 = 1.0;
				}
				pMVar32 = 0x202;
				c_03.g = fVar59;
				c_03.r = fVar61;
				c_03.a = fVar50;
				c_03.b = fVar53;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,610.0,441.0,980.0,455.0,c_03,0x202,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,600.0,429.0,990.0,467.0,0x51,pMVar32);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar27 = Wardraft_Soundboard_Soundboard.get_HearOthers();
				iVar45 = this.pressedId;
				bVar28 = Wardraft_Soundboard_Soundboard.get_Owned();
				bVar29 = Wardraft_Soundboard_Soundboard.get_MineOn();
				iVar31 = this.pressedId;
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar39 = (pWVar33.Panel).b;
				uVar20 = (pWVar33.Panel).r;
				uVar21 = (pWVar33.Panel).g;
				fill_07.g = (float)uVar21;
				fill_07.r = (float)uVar20;
				fill_07.b = (float)uVar39;
				fill_07.a = (pWVar33.Panel).a;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,488.0,1004.0,550.0,12.0,fill_07,method_05);
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar12 = (pWVar33.CyanDim).r;
				uVar13 = (pWVar33.CyanDim).g;
				c_13.g = (float)uVar13;
				c_13.r = (float)uVar12;
				c_13.b = (pWVar33.CyanDim).b;
				c_13.a = 0.55;
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_13,method_06);
				fVar61 = 604.0;
				if (!bVar28) {
					fVar61 = 990.0;
				}
				pMVar32 = extraout_x1_29;
				if (bVar27) {
					bVar28 = bVar27 && bVar28;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_30;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					if (iVar45 == 0x52) {
						fVar53 = (pWVar33.Press).r;
						fVar50 = (pWVar33.Press).g;
						fVar52 = (pWVar33.Press).b;
						fVar59 = (pWVar33.Press).a;
					}
					else {
						fVar53 = (pWVar33.Action).r;
						fVar50 = (pWVar33.Action).g;
						fVar52 = (pWVar33.Action).b;
						fVar59 = (pWVar33.Action).a;
					}
				}
				else {
					fVar59 = 1.0;
					if (iVar45 == 0x52) {
						fVar52 = 0.08;
						fVar50 = 0.1;
						fVar53 = 0.3;
					}
					else {
						fVar52 = 0.05;
						fVar50 = 0.06;
						fVar53 = 0.18;
					}
				}
				fill_08.g = fVar50;
				fill_08.r = fVar53;
				fill_08.b = fVar52;
				fill_08.a = fVar59;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,236.0,500.0,fVar61,538.0,10.0,fill_08,pMVar32);
				pMVar32 = extraout_x1_31;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_32;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				lVar1 = 0x14;
				if (!bVar27) {
					lVar1 = 0xb4;
				}
				lVar2 = 0x18;
				if (!bVar27) {
					lVar2 = 0xb8;
				}
				lVar3 = 0x1c;
				if (!bVar27) {
					lVar3 = 0xbc;
				}
				lVar4 = 0x20;
				if (!bVar27) {
					lVar4 = 0xc0;
				}
				c_14.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				c_14.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_14.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_14.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				ppSVar6 = &"HEAR SOUNDBOARDS: ON";
				if (!bVar27) {
					ppSVar6 = &"HEAR SOUNDBOARDS: OFF";
				}
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_14,pMVar32);
				pSVar43 = *ppSVar6;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar32 = 0x202;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,246.0,512.0,fVar61 + -10.0,526.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,236.0,500.0,fVar61,538.0,0x52,pMVar32);
				if (bVar28 != false) {
					pMVar32 = extraout_x1_33;
					if (bVar29) {
						if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar32 = extraout_x1_34;
						}
						pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
						if (iVar31 == 0x54) {
							fVar59 = (pWVar33.Press).r;
							fVar53 = (pWVar33.Press).g;
							fVar50 = (pWVar33.Press).b;
							fVar61 = (pWVar33.Press).a;
						}
						else {
							fVar59 = (pWVar33.Action).r;
							fVar53 = (pWVar33.Action).g;
							fVar50 = (pWVar33.Action).b;
							fVar61 = (pWVar33.Action).a;
						}
					}
					else {
						fVar61 = 1.0;
						if (iVar31 == 0x54) {
							fVar50 = 0.08;
							fVar53 = 0.1;
							fVar59 = 0.3;
						}
						else {
							fVar50 = 0.05;
							fVar53 = 0.06;
							fVar59 = 0.18;
						}
					}
					fill_09.g = fVar53;
					fill_09.r = fVar59;
					fill_09.b = fVar50;
					fill_09.a = fVar61;
					Wardraft_CargoPlane_TabletUi.Chamfer(this,620.0,500.0,990.0,538.0,10.0,fill_09,pMVar32);
					pMVar32 = extraout_x1_35;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_36;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					lVar1 = 0x14;
					if (!bVar29) {
						lVar1 = 0xb4;
					}
					lVar2 = 0x18;
					if (!bVar29) {
						lVar2 = 0xb8;
					}
					lVar3 = 0x1c;
					if (!bVar29) {
						lVar3 = 0xbc;
					}
					lVar4 = 0x20;
					if (!bVar29) {
						lVar4 = 0xc0;
					}
					c_15.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
					c_15.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
					c_15.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
					c_15.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
					ppSVar6 = &"MY SOUNDBOARD: ON";
					if (!bVar29) {
						ppSVar6 = &"MY SOUNDBOARD: OFF";
					}
					Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_15,pMVar32);
					pSVar43 = *ppSVar6;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar32 = 0x202;
					Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,630.0,512.0,980.0,526.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
					Wardraft_CargoPlane_TabletUi.AddHit(this,620.0,500.0,990.0,538.0,0x54,pMVar32);
				}
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = Wardraft_Player_SmoothTurn.get_Enabled();
				iVar45 = this.pressedId;
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				uVar40 = (pWVar33.Panel).b;
				uVar22 = (pWVar33.Panel).r;
				uVar23 = (pWVar33.Panel).g;
				fill_10.g = (float)uVar23;
				fill_10.r = (float)uVar22;
				fill_10.b = (float)uVar40;
				fill_10.a = (pWVar33.Panel).a;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,559.0,1004.0,621.0,12.0,fill_10,method_07);
				iVar31 = this.dragSlider;
				pMVar32 = extraout_x1_37;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_38;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				if (iVar31 == 4) {
					fVar61 = (pWVar33.Cyan).a;
					pUVar41 = &pWVar33.Cyan;
					pUVar24 = &pWVar33.Cyan;
					pUVar25 = &pWVar33.Cyan;
				}
				else {
					fVar61 = 0.55;
					pUVar41 = &pWVar33.CyanDim;
					pUVar24 = &pWVar33.CyanDim;
					pUVar25 = &pWVar33.CyanDim;
				}
				c_16.r = pUVar41.r;
				c_16.g = pUVar24.g;
				c_16.b = pUVar25.b;
				c_16.a = fVar61;
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_16,pMVar32);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletUi.Text(this,"SMOOTH TURN",244.0,577.0,430.0,603.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
				if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar59 = Wardraft_Player_SmoothTurn.get_Speed01();
				fVar53 = 1.0;
				fVar61 = fVar59;
				if (1.0 < fVar59) {
					fVar61 = 1.0;
				}
				fVar61 = fVar61 * 210.0 + 440.0;
				if (fVar59 < 0.0) {
					fVar61 = 440.0;
				}
				c_04.b = 0.28;
				c_04.a = 1.0;
				c_04.r = 0.08;
				c_04.g = 0.2;
				Wardraft_CargoPlane_TabletUi.Rect(this,440.0,587.0,650.0,593.0,c_04,method_08);
				pMVar32 = extraout_x1_39;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_40;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				lVar1 = 0x14;
				if (!bVar28) {
					lVar1 = 0x24;
				}
				lVar2 = 0x18;
				if (!bVar28) {
					lVar2 = 0x28;
				}
				lVar3 = 0x1c;
				if (!bVar28) {
					lVar3 = 0x2c;
				}
				lVar4 = 0x20;
				if (!bVar28) {
					lVar4 = 0x30;
				}
				c_05.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_05.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_05.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_05.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				Wardraft_CargoPlane_TabletUi.Rect(this,440.0,587.0,fVar61,593.0,c_05,pMVar32);
				pMVar32 = extraout_x1_41;
				if (this.dragSlider == 4) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_42;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					fVar59 = (pWVar33.TextC).r;
					fVar50 = (pWVar33.TextC).g;
					fVar52 = (pWVar33.TextC).b;
					fVar53 = (pWVar33.TextC).a;
				}
				else {
					fVar50 = 0.95;
					fVar59 = 0.75;
					fVar52 = 1.0;
				}
				fill_11.g = fVar50;
				fill_11.r = fVar59;
				fill_11.b = fVar52;
				fill_11.a = fVar53;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar61 + -13.0,570.0,fVar61 + 13.0,610.0,6.0,fill_11,pMVar32);
				method_00 = Wardraft_CargoPlane_TabletUi_TypeInfo;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pSVar43 = Wardraft_CargoPlane_TabletUi.TurnSpeedText(method_00);
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
				}
				lVar1 = 0x14;
				if (!bVar28) {
					lVar1 = 0x24;
				}
				lVar2 = 0x18;
				if (!bVar28) {
					lVar2 = 0x28;
				}
				lVar3 = 0x1c;
				if (!bVar28) {
					lVar3 = 0x2c;
				}
				lVar4 = 0x20;
				if (!bVar28) {
					lVar4 = 0x30;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				fVar59 = 0.0;
				fVar61 = fVar59;
				fVar53 = 10.0;
				if (!bVar28) {
					fVar53 = 0.0;
					fVar61 = 10.0;
				}
				c_06.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_06.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_06.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_06.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				fVar50 = fVar59;
				fVar52 = fVar59;
				fVar47 = fVar59;
				fVar60 = 990.0;
				fVar63 = 830.0;
				fVar62 = 569.0;
				fVar54 = 611.0;
				if (!bVar28) {
					fVar54 = 0.0;
					fVar62 = 0.0;
					fVar63 = 0.0;
					fVar59 = 830.0;
					fVar50 = 569.0;
					fVar52 = 990.0;
					fVar47 = 611.0;
					fVar60 = fVar59;
				}
				pMVar32 = 0x204;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,672.0,577.0,820.0,603.0,c_06,0x204,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,410.0,559.0,674.0,621.0,0x4a,pMVar32);
				pMVar32 = extraout_x1_43;
				if (bVar28) {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_44;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					if (iVar45 == 0x55) {
						fVar61 = (pWVar33.Press).r;
						fVar59 = (pWVar33.Press).g;
						fVar50 = (pWVar33.Press).b;
						fVar55 = (pWVar33.Press).a;
					}
					else {
						fVar61 = (pWVar33.Action).r;
						fVar59 = (pWVar33.Action).g;
						fVar50 = (pWVar33.Action).b;
						fVar55 = (pWVar33.Action).a;
					}
				}
				else {
					fVar55 = 1.0;
					fVar53 = fVar61;
					fVar60 = fVar52;
					fVar54 = fVar47;
					fVar62 = fVar50;
					fVar63 = fVar59;
					if (iVar45 == 0x55) {
						fVar61 = 0.3;
						fVar59 = 0.1;
						fVar50 = 0.08;
						fVar55 = 1.0;
					}
					else {
						fVar61 = 0.18;
						fVar59 = 0.06;
						fVar50 = 0.05;
					}
				}
				fill_12.g = fVar59;
				fill_12.r = fVar61;
				fill_12.b = fVar50;
				fill_12.a = fVar55;
				Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar63,fVar62,fVar60,fVar54,fVar53,fill_12,pMVar32);
				pMVar32 = extraout_x1_45;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_46;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				lVar1 = 0x14;
				if (!bVar28) {
					lVar1 = 0xb4;
				}
				lVar2 = 0x18;
				if (!bVar28) {
					lVar2 = 0xb8;
				}
				lVar3 = 0x1c;
				if (!bVar28) {
					lVar3 = 0xbc;
				}
				lVar4 = 0x20;
				if (!bVar28) {
					lVar4 = 0xc0;
				}
				c_17.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				c_17.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_17.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_17.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_17,pMVar32);
				pSVar43 = "ON";
				pSVar26 = "OFF";
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (!bVar28) {
					pSVar43 = pSVar26;
				}
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,840.0,579.0,980.0,601.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
				pMVar32 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
				__this_00 = this.hits;
				if (__this_00 != null) {
					pWVar34 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pWVar34 != null) {
						uVar7 = __this_00._size;
						if (uVar7 < (uint)pWVar34.Length) {
							__this_00._size = uVar7 + 1;
							pWVar34[(int)uVar7].r.m_XMin = 830.0;
							pWVar34[(int)uVar7].r.m_YMin = 569.0;
							pWVar34[(int)uVar7].r.m_Width = 160.0;
							pWVar34[(int)uVar7].r.m_Height = 42.0;
							pWVar34[(int)uVar7].id = 0x55;
						}
						else {
							System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar32 + 0x20) + 0xc0) + 0x70));
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
			fVar61 = (float)iVar45;
			pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			uVar36 = (pWVar33.Panel).b;
			uVar14 = (pWVar33.Panel).r;
			uVar15 = (pWVar33.Panel).g;
			fill.g = (float)uVar15;
			fill.r = (float)uVar14;
			fVar59 = fVar61 + 62.0;
			fill.b = (float)uVar36;
			fill.a = (pWVar33.Panel).a;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,fVar61,1004.0,fVar59,12.0,fill,method);
			uVar7 = this.dragSlider;
			pMVar32 = extraout_x1_01;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar32 = extraout_x1_02;
			}
			pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			if (uVar42 == uVar7) {
				fVar53 = (pWVar33.Cyan).a;
				pUVar41 = &pWVar33.Cyan;
				pUVar24 = &pWVar33.Cyan;
				pUVar25 = &pWVar33.Cyan;
			}
			else {
				fVar53 = 0.55;
				pUVar41 = &pWVar33.CyanDim;
				pUVar24 = &pWVar33.CyanDim;
				pUVar25 = &pWVar33.CyanDim;
			}
			c_07.r = pUVar41.r;
			c_07.g = pUVar24.g;
			c_07.b = pUVar25.b;
			c_07.a = fVar53;
			Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_07,pMVar32);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = Wardraft_CargoPlane_TabletUi.SliderNames;
			if (pSVar35 == null) goto LAB_0270c124;
			if ((uint)pSVar35.Length <= uVar42) break;
			fVar53 = fVar61 + 20.0;
			fVar50 = fVar59 + -20.0;
			Wardraft_CargoPlane_TabletUi.Text(this,pSVar35[uVar42],244.0,fVar53,420.0,fVar50, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
			pMVar32 = extraout_x1_03;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar32 = extraout_x1_04;
			}
			fVar47 = Wardraft_CargoPlane_TabletSettings.Get((int)uVar42,pMVar32);
			fVar52 = 880.0;
			if (uVar42 == 3) {
				pWVar30 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					pWVar30 = func_0x02600b6c();
				}
				bVar28 = Wardraft_CargoPlane_TabletSettings.get_MusicOn(pWVar30);
				pMVar32 = extraout_x1_06;
				fVar52 = 720.0;
			}
			else {
				bVar28 = true;
				pMVar32 = extraout_x1_05;
			}
			fVar63 = (fVar59 + fVar61) * 0.5;
			fVar60 = fVar47;
			if (fVar47 < 0.0) {
				fVar60 = 0.0;
			}
			c.b = 0.28;
			c.a = 1.0;
			c.r = 0.08;
			c.g = 0.2;
			Wardraft_CargoPlane_TabletUi.Rect(this,440.0,fVar63 + -3.0,fVar52,fVar63 + 3.0,c,pMVar32);
			pMVar32 = extraout_x1_07;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar32 = extraout_x1_08;
			}
			pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			bVar27 = bVar28 != false;
			lVar1 = 0x24;
			if (bVar27) {
				lVar1 = 0x14;
			}
			lVar2 = 0x28;
			if (bVar27) {
				lVar2 = 0x18;
			}
			lVar3 = 0x2c;
			if (bVar27) {
				lVar3 = 0x1c;
			}
			lVar4 = 0x30;
			if (bVar27) {
				lVar4 = 0x20;
			}
			c_00.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
			c_00.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
			c_00.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
			c_00.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
			fVar60 = (fVar52 + -440.0) * fVar60 + 440.0;
			Wardraft_CargoPlane_TabletUi.Rect(this,440.0,fVar63 + -3.0,fVar60,fVar63 + 3.0,c_00,pMVar32);
			pMVar32 = extraout_x1_09;
			if (uVar42 == (uint)this.dragSlider) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_10;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				fVar55 = (pWVar33.TextC).r;
				fVar57 = (pWVar33.TextC).b;
				fVar54 = (pWVar33.TextC).a;
				fVar62 = (pWVar33.TextC).g;
			}
			else {
				fVar55 = 0.75;
				fVar54 = 1.0;
				fVar57 = 1.0;
				fVar62 = fStack_dc;
			}
			fill_00.g = fVar62;
			fill_00.r = fVar55;
			fill_00.b = fVar57;
			fill_00.a = fVar54;
			Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar60 + -13.0,fVar63 + -20.0,fVar60 + 13.0,fVar63 + 20.0,6.0,fill_00,pMVar32);
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = Wardraft_CargoPlane_TabletUi.Percent;
			fVar60 = fVar59;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar58 = (double)(fVar47 * 100.0);
			dVar48 = (double)func_0x05699b50(dVar58,&stack0xffffffffffffff58);
			if (0.0 <= fVar47 * 100.0) {
				if (dVar48 == 0.5) {
					dVar48 = 1.0;
					goto LAB_0270b2ec;
				}
				dVar58 = (double)(long)(dVar58 + 0.5);
			}
			else if (dVar48 == -0.5) {
				dVar48 = -1.0;
		LAB_0270b2ec:
				dVar58 = (double)CONCAT44(in_stack_ffffffffffffff5c,in_stack_ffffffffffffff58);
				if (((long)dVar58 & 1U) != 0) {
					dVar58 = dVar58 + dVar48;
				}
			}
			else {
				dVar58 = (double)(long)(dVar58 + -0.5);
			}
			uVar7 = 0x80000000;
			if (dVar58 != INFINITY) {
				uVar7 = (int)dVar58;
			}
			if (pSVar35 == null) {
		LAB_0270c124:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar35.Length <= uVar7) break;
			pSVar43 = pSVar35[(int)uVar7];
			if (uVar42 == 3) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar27 = bVar28 != false;
				if (bVar27) {
					fStack_c0 = 10.0;
				}
				fVar63 = 990.0;
				fVar47 = 830.0;
				fVar62 = 10.0;
				if (bVar27) {
					fVar62 = fStack_cc;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				if (bVar27) {
					fStack_bc = fVar63;
				}
				lVar1 = 0x24;
				if (bVar27) {
					lVar1 = 0x14;
					fStack_b8 = fVar47;
				}
				lVar2 = 0x28;
				if (bVar27) {
					lVar2 = 0x18;
				}
				lVar3 = 0x2c;
				fVar54 = fVar63;
				if (bVar27) {
					lVar3 = 0x1c;
					fVar54 = fStack_c8;
				}
				lVar4 = 0x30;
				if (bVar27) {
					lVar4 = 0x20;
				}
				c_01.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_01.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_01.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_01.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				fVar55 = fVar47;
				if (bVar27) {
					fVar55 = fStack_c4;
				}
				pMVar32 = 0x204;
				pWVar5 = this;
				if (bVar27) {
					pWVar5 = pWVar46;
					pWVar44 = this;
				}
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,736.0,fVar53,806.0,fVar50,c_01,0x204,in_x3);
				Wardraft_CargoPlane_TabletUi.AddHit(this,410.0,fVar61,fVar52 + 24.0,fVar59,0x49,pMVar32);
				iVar31 = this.pressedId;
				pMVar32 = extraout_x1_11;
				if (bVar28 == false) {
					fVar53 = 1.0;
					pWVar46 = pWVar5;
					fVar50 = fVar62;
					fVar52 = fVar54;
					fVar57 = fVar55;
					if (iVar31 == 0x53) {
						fVar49 = 0.3;
						fVar51 = 0.1;
						fVar56 = fStack_d0;
					}
					else {
						fVar49 = 0.18;
						fVar51 = 0.06;
						fVar56 = 0.05;
					}
				}
				else {
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar32 = extraout_x1_12;
					}
					pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
					pWVar46 = pWVar44;
					fVar50 = fStack_c0;
					fVar52 = fStack_bc;
					fVar57 = fStack_b8;
					if (iVar31 == 0x53) {
						fVar49 = (pWVar33.Press).r;
						fVar51 = (pWVar33.Press).g;
						fVar56 = (pWVar33.Press).b;
						fVar53 = (pWVar33.Press).a;
					}
					else {
						fVar49 = (pWVar33.Action).r;
						fVar51 = (pWVar33.Action).g;
						fVar56 = (pWVar33.Action).b;
						fVar53 = (pWVar33.Action).a;
					}
				}
				if (pWVar46 == null) goto LAB_0270c124;
				fVar59 = fVar59 + -12.0;
				fill_01.g = fVar51;
				fill_01.r = fVar49;
				fill_01.b = fVar56;
				fill_01.a = fVar53;
				Wardraft_CargoPlane_TabletUi.Chamfer(pWVar46,fVar57,fVar61 + 12.0,fVar52,fVar59,fVar50,fill_01,pMVar32);
				pMVar32 = extraout_x1_13;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar32 = extraout_x1_14;
				}
				pWVar33 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
				bVar28 = bVar28 != false;
				lVar1 = 0xb4;
				if (bVar28) {
					lVar1 = 0x14;
				}
				lVar2 = 0xb8;
				if (bVar28) {
					lVar2 = 0x18;
				}
				lVar3 = 0xbc;
				if (bVar28) {
					lVar3 = 0x1c;
				}
				lVar4 = 0xc0;
				if (bVar28) {
					lVar4 = 0x20;
				}
				c_08.a = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar4);
				c_08.b = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar3);
				c_08.g = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar2);
				c_08.r = *(undefined4 *)(&pWVar33.ShowCreditsTab + lVar1);
				ppSVar6 = &"OFF";
				if (bVar28) {
					ppSVar6 = &"ON";
				}
				Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_08,pMVar32);
				pSVar43 = *ppSVar6;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar32 = 0x202;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,840.0,fVar61 + 22.0,980.0,fVar60 + -22.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
				iVar31 = 0x53;
				pWVar46 = pWVar5;
				fVar61 = fVar61 + 12.0;
				fStack_cc = fVar62;
				fStack_c8 = fVar54;
				fStack_c4 = fVar55;
			}
			else {
				pMVar32 = 0x204;
				Wardraft_CargoPlane_TabletUi.Text(this,pSVar43,906.0,fVar53,990.0,fVar50, Wardraft_CargoPlane_TabletUi.Cyan,0x204,in_x3);
				fVar63 = fVar52 + 30.0;
				iVar31 = (int)uVar42 + 0x46;
				fVar47 = 410.0;
			}
			Wardraft_CargoPlane_TabletUi.AddHit(this,fVar47,fVar61,fVar63,fVar59,iVar31,pMVar32);
			uVar42 = uVar42 + 1;
			iVar45 = iVar45 + 0x47;
			method = extraout_x1_15;
		}
		ThrowIndexOutOfRangeException();
	}

	private static float RowY(int i)
	{
		return (float)(i * 0x47 + 0x3e);
	}

	private void TurnRowUi()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		int iVar5;
		int iVar6;
		uint uVar7;
		float fVar8;
		UnityEngine_Color_o fill;
		UnityEngine_Color_o fill_00;
		UnityEngine_Color_o fill_01;
		undefined4 uVar9;
		undefined4 uVar10;
		UnityEngine_Color_o *pUVar11;
		UnityEngine_Color_o *pUVar12;
		System_String_o *pSVar13;
		bool bVar14;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		Wardraft_CargoPlane_TabletUi_c *method_00;
		System_String_o *pSVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *pMVar16;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar17;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar18;
		undefined4 uVar19;
		UnityEngine_Color_o *pUVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
		}
		bVar14 = Wardraft_Player_SmoothTurn.get_Enabled();
		iVar5 = this.pressedId;
		pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		uVar19 = (pWVar18.Panel).b;
		uVar9 = (pWVar18.Panel).r;
		uVar10 = (pWVar18.Panel).g;
		fill.g = (float)uVar10;
		fill.r = (float)uVar9;
		fill.b = (float)uVar19;
		fill.a = (pWVar18.Panel).a;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,222.0,559.0,1004.0,621.0,12.0,fill,method_01);
		iVar6 = this.dragSlider;
		pMVar16 = extraout_x1_01;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar16 = extraout_x1_02;
		}
		pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		if (iVar6 == 4) {
			fVar27 = (pWVar18.Cyan).a;
			pUVar20 = &pWVar18.Cyan;
			pUVar11 = &pWVar18.Cyan;
			pUVar12 = &pWVar18.Cyan;
		}
		else {
			fVar27 = 0.55;
			pUVar20 = &pWVar18.CyanDim;
			pUVar11 = &pWVar18.CyanDim;
			pUVar12 = &pWVar18.CyanDim;
		}
		c_02.r = pUVar20.r;
		c_02.g = pUVar11.g;
		c_02.b = pUVar12.b;
		c_02.a = fVar27;
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_02,pMVar16);
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_TabletUi.Text(this,"SMOOTH TURN",244.0,577.0,430.0,603.0, Wardraft_CargoPlane_TabletUi.TextC,0x201,in_x3);
		if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar21 = Wardraft_Player_SmoothTurn.get_Speed01();
		fVar29 = 1.0;
		fVar27 = fVar21;
		if (1.0 < fVar21) {
			fVar27 = 1.0;
		}
		fVar27 = fVar27 * 210.0 + 440.0;
		if (fVar21 < 0.0) {
			fVar27 = 440.0;
		}
		c.b = 0.28;
		c.a = 1.0;
		c.r = 0.08;
		c.g = 0.2;
		Wardraft_CargoPlane_TabletUi.Rect(this,440.0,587.0,650.0,593.0,c,method_02);
		pMVar16 = extraout_x1_03;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar16 = extraout_x1_04;
		}
		pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		lVar1 = 0x14;
		if (!bVar14) {
			lVar1 = 0x24;
		}
		lVar2 = 0x18;
		if (!bVar14) {
			lVar2 = 0x28;
		}
		lVar3 = 0x1c;
		if (!bVar14) {
			lVar3 = 0x2c;
		}
		lVar4 = 0x20;
		if (!bVar14) {
			lVar4 = 0x30;
		}
		c_00.a = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar4);
		c_00.b = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar3);
		c_00.g = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar2);
		c_00.r = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar1);
		Wardraft_CargoPlane_TabletUi.Rect(this,440.0,587.0,fVar27,593.0,c_00,pMVar16);
		pMVar16 = extraout_x1_05;
		if (this.dragSlider == 4) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar16 = extraout_x1_06;
			}
			pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			fVar21 = (pWVar18.TextC).r;
			fVar23 = (pWVar18.TextC).g;
			fVar28 = (pWVar18.TextC).b;
			fVar29 = (pWVar18.TextC).a;
		}
		else {
			fVar23 = 0.95;
			fVar21 = 0.75;
			fVar28 = 1.0;
		}
		fill_00.g = fVar23;
		fill_00.r = fVar21;
		fill_00.b = fVar28;
		fill_00.a = fVar29;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar27 + -13.0,570.0,fVar27 + 13.0,610.0,6.0,fill_00,pMVar16);
		method_00 = Wardraft_CargoPlane_TabletUi_TypeInfo;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar15 = Wardraft_CargoPlane_TabletUi.TurnSpeedText(method_00);
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
		}
		lVar1 = 0x14;
		if (!bVar14) {
			lVar1 = 0x24;
		}
		lVar2 = 0x18;
		if (!bVar14) {
			lVar2 = 0x28;
		}
		lVar3 = 0x1c;
		if (!bVar14) {
			lVar3 = 0x2c;
		}
		lVar4 = 0x20;
		if (!bVar14) {
			lVar4 = 0x30;
		}
		pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		fVar21 = 0.0;
		fVar27 = fVar21;
		fVar29 = 10.0;
		if (!bVar14) {
			fVar29 = 0.0;
			fVar27 = 10.0;
		}
		c_01.a = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar4);
		c_01.b = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar3);
		c_01.g = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar2);
		c_01.r = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar1);
		fVar23 = fVar21;
		fVar28 = fVar21;
		fVar8 = fVar21;
		fVar30 = 990.0;
		fVar26 = 830.0;
		fVar25 = 569.0;
		fVar24 = 611.0;
		if (!bVar14) {
			fVar24 = 0.0;
			fVar25 = 0.0;
			fVar26 = 0.0;
			fVar21 = 830.0;
			fVar23 = 569.0;
			fVar28 = 990.0;
			fVar8 = 611.0;
			fVar30 = fVar21;
		}
		pMVar16 = 0x204;
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar15,672.0,577.0,820.0,603.0,c_01,0x204,in_x3);
		Wardraft_CargoPlane_TabletUi.AddHit(this,410.0,559.0,674.0,621.0,0x4a,pMVar16);
		pMVar16 = extraout_x1_07;
		if (bVar14) {
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar16 = extraout_x1_08;
			}
			pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
			if (iVar5 == 0x55) {
				fVar27 = (pWVar18.Press).r;
				fVar21 = (pWVar18.Press).g;
				fVar23 = (pWVar18.Press).b;
				fVar22 = (pWVar18.Press).a;
			}
			else {
				fVar27 = (pWVar18.Action).r;
				fVar21 = (pWVar18.Action).g;
				fVar23 = (pWVar18.Action).b;
				fVar22 = (pWVar18.Action).a;
			}
		}
		else {
			fVar22 = 1.0;
			fVar29 = fVar27;
			fVar30 = fVar28;
			fVar24 = fVar8;
			fVar25 = fVar23;
			fVar26 = fVar21;
			if (iVar5 == 0x55) {
				fVar27 = 0.3;
				fVar21 = 0.1;
				fVar23 = 0.08;
				fVar22 = 1.0;
			}
			else {
				fVar27 = 0.18;
				fVar21 = 0.06;
				fVar23 = 0.05;
			}
		}
		fill_01.g = fVar21;
		fill_01.r = fVar27;
		fill_01.b = fVar23;
		fill_01.a = fVar22;
		Wardraft_CargoPlane_TabletUi.Chamfer(this,fVar26,fVar25,fVar30,fVar24,fVar29,fill_01,pMVar16);
		pMVar16 = extraout_x1_09;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar16 = extraout_x1_10;
		}
		pWVar18 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		lVar1 = 0x14;
		if (!bVar14) {
			lVar1 = 0xb4;
		}
		lVar2 = 0x18;
		if (!bVar14) {
			lVar2 = 0xb8;
		}
		lVar3 = 0x1c;
		if (!bVar14) {
			lVar3 = 0xbc;
		}
		lVar4 = 0x20;
		if (!bVar14) {
			lVar4 = 0xc0;
		}
		c_03.r = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar1);
		c_03.g = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar2);
		c_03.b = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar3);
		c_03.a = *(undefined4 *)(&pWVar18.ShowCreditsTab + lVar4);
		Wardraft_CargoPlane_TabletUi.Outline(this,2.0,c_03,pMVar16);
		pSVar15 = "ON";
		pSVar13 = "OFF";
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (!bVar14) {
			pSVar15 = pSVar13;
		}
		Wardraft_CargoPlane_TabletUi.Text(this,pSVar15,840.0,579.0,980.0,601.0, Wardraft_CargoPlane_TabletUi.TextC,0x202,in_x3);
		pMVar16 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
		__this_00 = this.hits;
		if (__this_00 != null) {
			pWVar17 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pWVar17 != null) {
				uVar7 = __this_00._size;
				if (uVar7 < (uint)pWVar17.Length) {
					__this_00._size = uVar7 + 1;
					pWVar17[(int)uVar7].r.m_XMin = 830.0;
					pWVar17[(int)uVar7].r.m_YMin = 569.0;
					pWVar17[(int)uVar7].r.m_Width = 160.0;
					pWVar17[(int)uVar7].r.m_Height = 42.0;
					pWVar17[(int)uVar7].id = 0x55;
				}
				else {
					System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&stack0xffffffffffffffa8, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static string TurnSpeedText()
	{
		uint uVar1;
		System_String_o *pSVar2;
		System_String_array *pSVar3;
		float fVar4;
		double dVar5;
		double dVar6;
		uint uStack_44;
		double dStack_28;

		uStack_44 = 0;
		if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = Wardraft_Player_SmoothTurn.get_Speed();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)fVar4;
		dVar5 = (double)func_0x05699b50(dVar6,&dStack_28);
		if (0.0 <= fVar4) {
			if (dVar5 == 0.5) {
				dVar5 = 1.0;
				goto LAB_02712834;
			}
			dStack_28 = (double)(long)(dVar6 + 0.5);
		}
		else if (dVar5 == -0.5) {
			dVar5 = -1.0;
		LAB_02712834:
			if (((long)dStack_28 & 1U) != 0) {
				dStack_28 = dStack_28 + dVar5;
			}
		}
		else {
			dStack_28 = (double)(long)(dVar6 + -0.5);
		}
		uVar1 = 0x80000000;
		if (dStack_28 != INFINITY) {
			uVar1 = (int)dStack_28;
		}
		if (0x12a < (int)uVar1) {
			uVar1 = 299;
		}
		uVar1 = uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
		uStack_44 = uVar1;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_TabletUi.turnTexts;
		if (pSVar3 != null) {
			if ((uint)pSVar3.Length <= uVar1) {
		LAB_02712940:
				ThrowIndexOutOfRangeException();
			}
			pSVar2 = pSVar3[uVar1];
			if (pSVar2 == null) {
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar3 = Wardraft_CargoPlane_TabletUi.turnTexts;
				}
				pSVar2 = System_Int32.ToString((int)&uStack_44);
				pSVar2 = System_String.Concat(pSVar2," DEG/S");
				if (pSVar3 == null) goto LAB_0271293c;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_02712940;
				pSVar3[uVar1] = pSVar2;
				func_0x026009b8(pSVar3.m_Items + uVar1,pSVar2);
			}
			return pSVar2;
		}
		LAB_0271293c:
		ThrowNullReferenceException();
	}

	private TextMeshPro Text(string s, float x0, float y0, float x1, float y1, Color c, TextAlignmentOptions align)
	{
		bool bVar1;
		int iVar2;
		TMPro_TextMeshPro_o *__this_00;
		System_String_o *pSVar3;
		UnityEngine_RectTransform_o *__this_01;
		System_String_o *extraout_x1;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 in_register_00005084;
		undefined4 in_register_000050a4;
		undefined4 in_register_000050c4;
		undefined4 in_register_000050e4;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector2_o UVar11;

		pSVar3 = s;
		fVar5 = y0;
		fVar6 = x1;
		fVar7 = y1;
		if (this.texts != null) {
			iVar2 = this.textCount;
			if (this.texts._size <= iVar2) {
				Wardraft_CargoPlane_TabletUi.NewText(this,pSVar3);
				iVar2 = this.textCount;
			}
			this.textCount = iVar2 + 1;
			if (this.textUsed != null) {
				System_Collections_Generic_List<bool>.set_Item(this.textUsed,iVar2,true, Method_System_Collections_Generic_List<bool>_set_Item__);
				if ((this.texts != null) && (__this_00 =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar2,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), __this_00 != null)) {
					pSVar3 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
					if (pSVar3 != s) {
						pSVar3 =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
						bVar1 = System_String.op_Inequality(pSVar3,s);
						if (bVar1) {
							(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,s,(__this_00.klass.vtable)._66_set_text.method);
						}
					}
					fVar4 = (float)(*(__this_00.klass.vtable)._22_get_color.methodPtr) (__this_00,(__this_00.klass.vtable)._22_get_color.method);
					fVar4 = fVar4 - c.r;
					fVar5 = fVar5 - c.g;
					fVar6 = fVar6 - c.b;
					fVar7 = fVar7 - c.a;
					if (9.9999994e-11 <= fVar7 * fVar7 + fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5) {
						(*(__this_00.klass.vtable)._23_set_color.methodPtr) (CONCAT44(in_register_00005084,c.r),CONCAT44(in_register_000050a4,c.g), CONCAT44(in_register_000050c4,c.b),CONCAT44(in_register_000050e4,c.a),__this_00,(__this_00.klass.vtable)._23_set_color.method);
					}
					iVar2 = TMPro_TMP_Text.get_alignment(__this_00);
					if (iVar2 != align) {
						TMPro_TMP_Text.set_alignment(__this_00,align);
					}
					__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
					if (__this_01 != null) {
						fVar7 = x1 - x0;
						fVar4 = (y1 - y0) * 2.2;
						UVar11 = UnityEngine_RectTransform.get_sizeDelta(__this_01);
						fVar5 = UVar11.x - fVar7;
						fVar6 = UVar11.y - fVar4;
						if (9.9999994e-11 <= fVar5 * fVar5 + fVar6 * fVar6) {
							UVar11.y = fVar4;
							UVar11.x = fVar7;
							UnityEngine_RectTransform.set_sizeDelta(__this_01,UVar11);
						}
						fVar8 = (x0 + x1) * 0.5 + -512.0;
						fVar9 = 320.0 - (y0 + y1) * 0.5;
						UVar10 = UnityEngine_Transform.get_localPosition(__this_01);
						fVar5 = UVar10.x - fVar8;
						fVar6 = UVar10.y - fVar9;
						fVar4 = UVar10.z + 1.0;
						if (9.9999994e-11 <= fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6) {
							UVar10.y = fVar9;
							UVar10.x = fVar8;
							UVar10.z = -1.0;
							UnityEngine_Transform.set_localPosition(__this_01,UVar10);
						}
						fVar6 = (float)NEON_fminnm(y1 - y0,0x42380000);
						fVar6 = fVar6 * 1.05;
						TMPro_TMP_Text.set_fontSize(__this_00,fVar6);
						UVar11 = TMPro_TMP_Text.GetPreferredValues(__this_00,s,99999.0,99999.0);
						fVar5 = UVar11.x;
						if ((fVar7 * 0.98 < fVar5) && (0.01 < fVar5)) {
							fVar7 = fVar6 * ((fVar7 * 0.98) / fVar5);
							fVar5 = fVar6 * 0.6;
							if (fVar6 * 0.6 <= fVar7) {
								fVar5 = fVar7;
							}
							TMPro_TMP_Text.set_fontSize(__this_00,fVar5);
						}
						return __this_00;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void NewText()
	{
		uint uVar1;
		bool bVar2;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *__this_02;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_List_TextMeshPro__o *__this_03;
		System_Collections_Generic_List_MeshRenderer__o *__this_04;
		System_Collections_Generic_List_bool__o *__this_05;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		TMPro_TextMeshPro_array *pTVar5;
		UnityEngine_MeshRenderer_array *pUVar6;
		System_Boolean_array *pSVar7;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Object_o *x_00;
		int iStack_34;

		if (this.texts != null) {
			iStack_34 = this.texts._size;
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			pSVar3 = System_String.Concat("T",pSVar3);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar3);
			if (__this_00 != null) {
				UnityEngine_GameObject.set_layer(__this_00,0x1e);
				__this_01 = UnityEngine_GameObject.get_transform(__this_00);
				if ((this.root != null) && (parent = UnityEngine_GameObject.get_transform(this.root), __this_01 != null)) {
					UnityEngine_Transform.SetParent(__this_01,parent,false);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					x = this.font;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (__this_02 == null) goto LAB_02712d68;
						TMPro_TMP_Text.set_font(__this_02,this.font);
					}
					x_00 = this.textMat;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar2) {
						if (__this_02 == null) goto LAB_02712d68;
						(*(__this_02.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_02,this.textMat, (__this_02.klass.vtable)._68_set_fontSharedMaterial.method);
					}
					else if (__this_02 == null) goto LAB_02712d68;
					TMPro_TMP_Text.set_enableWordWrapping(__this_02,false);
					TMPro_TMP_Text.set_overflowMode(__this_02,1);
					TMPro_TMP_Text.set_enableAutoSizing(__this_02,false);
					TMPro_TMP_Text.set_characterSpacing(__this_02,3.0);
					TMPro_TMP_Text.set_richText(__this_02,false);
					TMPro_TMP_Text.set_isOrthographic(__this_02,true);
					(*(__this_02.klass.vtable)._66_set_text.methodPtr) (__this_02,"",(__this_02.klass.vtable)._66_set_text.method);
					r =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					pMVar4 = extraout_x1;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletUi_TypeInfo);
						pMVar4 = extraout_x1_00;
					}
					Wardraft_CargoPlane_TabletUi.Plain(r,pMVar4);
					if (r != null) {
						UnityEngine_Renderer.set_forceRenderingOff(r,true);
						pMVar4 = Method_System_Collections_Generic_List<TextMeshPro>_Add__;
						__this_03 = this.texts;
						if (__this_03 != null) {
							pTVar5 = __this_03._items;
							__this_03._version = __this_03._version + 1;
							if (pTVar5 != null) {
								uVar1 = __this_03._size;
								if (uVar1 < (uint)pTVar5.Length) {
									__this_03._size = uVar1 + 1;
									pTVar5[(int)uVar1] = __this_02;
									func_0x026009b8(pTVar5.m_Items + (int)uVar1,__this_02);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_03, __this_02, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								pMVar4 = Method_System_Collections_Generic_List<MeshRenderer>_Add__;
								__this_04 = this.textR;
								if (__this_04 != null) {
									pUVar6 = __this_04._items;
									__this_04._version = __this_04._version + 1;
									if (pUVar6 != null) {
										uVar1 = __this_04._size;
										if (uVar1 < (uint)pUVar6.Length) {
											__this_04._size = uVar1 + 1;
											pUVar6[(int)uVar1] = r;
											func_0x026009b8(pUVar6.m_Items + (int)uVar1,r);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_04, r, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
										pMVar4 = Method_System_Collections_Generic_List<bool>_Add__;
										__this_05 = this.textUsed;
										if (__this_05 != null) {
											pSVar7 = __this_05._items;
											__this_05._version = __this_05._version + 1;
											if (pSVar7 != null) {
												uVar1 = __this_05._size;
												if (uVar1 < (uint)pSVar7.Length) {
													__this_05._size = uVar1 + 1;
													pSVar7[(int)uVar1] = false;
												}
												else {
													System_Collections_Generic_List<bool>.AddWithResize(__this_05,false, *(MethodInfo_34B802C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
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
		LAB_02712d68:
		ThrowNullReferenceException();
	}

	private void AddHit(float x0, float y0, float x1, float y1, int id)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_TabletUi_Hit__o *__this_00;
		Wardraft_CargoPlane_TabletUi_Hit_array *pWVar3;
		Wardraft_CargoPlane_TabletUi_Hit_o WStack_58;

		pMVar2 = Method_System_Collections_Generic_List<TabletUi_Hit>_Add__;
		__this_00 = this.hits;
		if (__this_00 != null) {
			pWVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pWVar3 != null) {
				uVar1 = __this_00._size;
				WStack_58.r.m_Width = x1 - x0;
				WStack_58.r.m_Height = y1 - y0;
				if (uVar1 < (uint)pWVar3.Length) {
					__this_00._size = uVar1 + 1;
					pWVar3[(int)uVar1].r.m_XMin = x0;
					pWVar3[(int)uVar1].r.m_YMin = y0;
					pWVar3[(int)uVar1].r.m_Width = WStack_58.r.m_Width;
					pWVar3[(int)uVar1].r.m_Height = WStack_58.r.m_Height;
					pWVar3[(int)uVar1].id = id;
				}
				else {
					WStack_58.r.m_XMin = x0;
					WStack_58.r.m_YMin = y0;
					WStack_58.id = id;
					System_Collections_Generic_List<TabletUi_Hit>.AddWithResize(__this_00,&WStack_58, *(MethodInfo_3686B50 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public bool TryHitRect(int id, out Rect r)
	{
		int index;
		Wardraft_CargoPlane_TabletUi_Hit_o WStack_68;
		Wardraft_CargoPlane_TabletUi_Hit_o WStack_50;

		if (this.hits != null) {
			index = this.hits._size;
			do {
				index = index + -1;
				if (index < 0) {
					r.m_XMin = 0.0;
					r.m_YMin = 0.0;
					r.m_Width = 0.0;
					r.m_Height = 0.0;
					goto LAB_02712e28;
				}
				if (this.hits == null) goto LAB_02712e44;
				System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_50,this.hits,index,  Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
			} while (WStack_50.id != id);
			if (this.hits != null) {
				System_Collections_Generic_List<TabletUi_Hit>.get_Item(&WStack_68,this.hits,index,  Method_System_Collections_Generic_List<TabletUi_Hit>_get_Item__);
				r.m_Width = WStack_68.r.m_Width;
				r.m_Height = WStack_68.r.m_Height;
				r.m_XMin = WStack_68.r.m_XMin;
				r.m_YMin = WStack_68.r.m_YMin;
		LAB_02712e28:
				return (bool)((byte)~(byte)((uint)index >> 0x18) >> 7);
			}
		}
		LAB_02712e44:
		ThrowNullReferenceException();
	}

	private Vector3 P(float x, float y)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = x + -512.0;
		UVar1.y = 320.0 - y;
		UVar1.z = 0.0;
		return UVar1;
	}

	private void V(float x, float y, Color c, Vector2 uv)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Collections_Generic_List_Vector2__o *pSVar3;
		UnityEngine_Vector3_array *pUVar4;
		UnityEngine_Color_array *pUVar5;
		UnityEngine_Vector2_array *pUVar6;
		UnityEngine_Vector3_o item;

		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		__this_00 = this.vs;
		if (__this_00 != null) {
			pUVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar4 != null) {
				uVar1 = __this_00._size;
				item.x = x + -512.0;
				item.y = 320.0 - y;
				if (uVar1 < (uint)pUVar4.Length) {
					__this_00._size = uVar1 + 1;
					pUVar4[(int)uVar1].x = item.x;
					pUVar4[(int)uVar1].y = item.y;
					pUVar4[(int)uVar1].z = 0.0;
				}
				else {
					item.z = 0.0;
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pMVar2 = Method_System_Collections_Generic_List<Color>_Add__;
				__this_01 = this.cs;
				if (__this_01 != null) {
					pUVar5 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pUVar5 != null) {
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pUVar5.Length) {
							__this_01._size = uVar1 + 1;
							pUVar5[(int)uVar1].r = c.r;
							pUVar5[(int)uVar1].g = c.g;
							pUVar5[(int)uVar1].b = c.b;
							pUVar5[(int)uVar1].a = c.a;
						}
						else {
							System_Collections_Generic_List<Color>.AddWithResize(__this_01,c, *(MethodInfo_34C4EC4 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
						pSVar3 = this.uvs;
						if (pSVar3 != null) {
							pUVar6 = pSVar3._items;
							pSVar3._version = pSVar3._version + 1;
							if (pUVar6 != null) {
								uVar1 = pSVar3._size;
								if (uVar1 < (uint)pUVar6.Length) {
									pSVar3._size = uVar1 + 1;
									pUVar6[(int)uVar1].x = uv.x;
									pUVar6[(int)uVar1].y = uv.y;
									return;
								}
								uVar1 = pSVar3._size;
								FUN_036ca818(pSVar3,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
								pUVar6 = pSVar3._items;
								pSVar3._size = uVar1 + 1;
								if (pUVar6 != null) {
									if (uVar1 < (uint)pUVar6.Length) {
										pUVar6[(int)uVar1].x = uv.x;
										pUVar6[(int)uVar1].y = uv.y;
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
		ThrowNullReferenceException();
	}

	private void QuadV(int a, int b, int c, int d)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		System_Int32_array *pSVar3;

		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = a;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = b;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,b, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = c;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,c, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = a;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = c;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,c, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = d;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = d;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Rect(float x0, float y0, float x1, float y1, Color c)
	{
		int item;
		int item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar3;

		item_00 = this.vs._size;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.V(this,x0,y0,c,Wardraft_CargoPlane_TabletUi.Solid,method);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y0,c,Wardraft_CargoPlane_TabletUi.Solid,method_00);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y1,c,Wardraft_CargoPlane_TabletUi.Solid,method_01);
		Wardraft_CargoPlane_TabletUi.V(this,x0,y1,c,Wardraft_CargoPlane_TabletUi.Solid,method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Gradient(float x0, float y0, float x1, float y1, Color top, Color bottom)
	{
		int item;
		int item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar3;

		item_00 = this.vs._size;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.V(this,x0,y0,top,Wardraft_CargoPlane_TabletUi.Solid,method);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y0,top,Wardraft_CargoPlane_TabletUi.Solid,method_00);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y1,bottom,Wardraft_CargoPlane_TabletUi.Solid, method_01);
		Wardraft_CargoPlane_TabletUi.V(this,x0,y1,bottom,Wardraft_CargoPlane_TabletUi.Solid, method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Frame(float x0, float y0, float x1, float y1, float th, Color c)
	{
		int item;
		int item_00;
		uint uVar1;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_01;
		System_Int32_array *pSVar3;
		float y1_00;
		float y0_00;

		y1_00 = y0 + th;
		Wardraft_CargoPlane_TabletUi.Rect(this,x0,y0,x1,y1_00,c,method);
		y0_00 = y1 - th;
		Wardraft_CargoPlane_TabletUi.Rect(this,x0,y0_00,x1,y1,c,method_03);
		Wardraft_CargoPlane_TabletUi.Rect(this,x0,y1_00,x0 + th,y0_00,c,method_04);
		pMVar2 = extraout_x1_01;
		item_00 = this.vs._size;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar2 = extraout_x1_00;
		}
		Wardraft_CargoPlane_TabletUi.V(this,x1 - th,y1_00,c,Wardraft_CargoPlane_TabletUi.Solid, pMVar2);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y1_00,c,Wardraft_CargoPlane_TabletUi.Solid,method_00);
		Wardraft_CargoPlane_TabletUi.V(this,x1,y0_00,c,Wardraft_CargoPlane_TabletUi.Solid,method_01);
		Wardraft_CargoPlane_TabletUi.V(this,x1 - th,y0_00,c,Wardraft_CargoPlane_TabletUi.Solid, method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Chamfer(float x0, float y0, float x1, float y1, float cut, Color fill)
	{
		int item;
		int item_00;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		uint uVar2;
		int iVar3;
		long lVar4;
		UnityEngine_Vector2_array *pUVar5;
		System_Int32_array *pSVar6;
		float *pfVar7;
		long lVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		undefined1 auVar12 [16];

		auVar12 = func_0x02600adc(float___TypeInfo,3);
		pMVar1 = auVar12._8_8_;
		lVar8 = auVar12._0_8_;
		if (lVar8 == 0) goto LAB_0270cb28;
		uVar2 = (uint)*(ulong *)(lVar8 + 0x18);
		if ((uVar2 != 0) && (*(float *)(lVar8 + 0x20) = cut, uVar2 != 1)) {
			fVar10 = (x1 - x0) * 0.3;
			*(float *)(lVar8 + 0x24) = fVar10;
			if (2 < uVar2) {
				*(float *)(lVar8 + 0x28) = (y1 - y0) * 0.3;
				fVar11 = cut;
				if (1 < (int)uVar2) {
					fVar11 = fVar10;
					if (cut <= fVar10) {
						fVar11 = cut;
					}
					lVar4 = (*(ulong *)(lVar8 + 0x18) & 0xffffffff) - 2;
					if (lVar4 != 0) {
						pfVar7 = (float *)(lVar8 + 0x28);
						do {
							fVar10 = *pfVar7;
							if (fVar11 <= *pfVar7) {
								fVar10 = fVar11;
							}
							fVar11 = fVar10;
							lVar4 = lVar4 + -1;
							pfVar7 = pfVar7 + 1;
						} while (lVar4 != 0);
					}
				}
				pUVar5 = this.poly;
				if (pUVar5 == null) {
		LAB_0270cb28:
					ThrowNullReferenceException();
				}
				if ((int)pUVar5.Length != 0) {
					pUVar5[0].x = fVar11 + x0;
					pUVar5[0].y = y0;
					pUVar5 = this.poly;
					if (pUVar5 == null) goto LAB_0270cb28;
					if (1 < (uint)pUVar5.Length) {
						pUVar5[1].x = x1;
						pUVar5[1].y = y0;
						pUVar5 = this.poly;
						if (pUVar5 == null) goto LAB_0270cb28;
						if (2 < (uint)pUVar5.Length) {
							pUVar5[2].x = x1;
							pUVar5[2].y = y1 - fVar11;
							pUVar5 = this.poly;
							if (pUVar5 == null) goto LAB_0270cb28;
							if (3 < (uint)pUVar5.Length) {
								pUVar5[3].x = x1 - fVar11;
								pUVar5[3].y = y1;
								pUVar5 = this.poly;
								if (pUVar5 == null) goto LAB_0270cb28;
								if (4 < (uint)pUVar5.Length) {
									pUVar5[4].x = x0;
									pUVar5[4].y = y1;
									pUVar5 = this.poly;
									if (pUVar5 == null) goto LAB_0270cb28;
									if (5 < (uint)pUVar5.Length) {
										pUVar5[5].x = x0;
										pUVar5[5].y = fVar11 + y0;
										this.polyN = 6;
										if (fill.a <= 0.001) {
											return;
										}
										if (this.vs != null) {
											iVar3 = this.polyN;
											item_00 = this.vs._size;
											if (0 < iVar3) {
												lVar8 = 0;
												uVar9 = 0;
												do {
													pUVar5 = this.poly;
													if (pUVar5 == null) goto LAB_02713534;
													fVar11 = *(float *)((long)&pUVar5[0].x + lVar8);
													fVar10 = *(float *)((long)&pUVar5[0].y + lVar8);
													if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar1 = extraout_x1_00;
													}
													Wardraft_CargoPlane_TabletUi.V(this,fVar11,fVar10,fill, Wardraft_CargoPlane_TabletUi.Solid, pMVar1);
													iVar3 = this.polyN;
													uVar9 = uVar9 + 1;
													lVar8 = lVar8 + 8;
													pMVar1 = extraout_x1_01;
												} while ((long)uVar9 < (long)iVar3);
											}
											if (1 < iVar3 + -1) {
												iVar3 = 1;
												do {
													pMVar1 = Method_System_Collections_Generic_List<int>_Add__;
													__this_00 = this.ts;
													if (__this_00 == null) goto LAB_02713534;
													pSVar6 = __this_00._items;
													__this_00._version = __this_00._version + 1;
													if (pSVar6 == null) goto LAB_02713534;
													uVar2 = __this_00._size;
													if (uVar2 < (uint)pSVar6.Length) {
														__this_00._size = uVar2 + 1;
														pSVar6[(int)uVar2] = item_00;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
														__this_00 = this.ts;
														if (__this_00 == null) goto LAB_02713534;
													}
													pMVar1 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar6 = __this_00._items;
													__this_00._version = __this_00._version + 1;
													if (pSVar6 == null) goto LAB_02713534;
													uVar2 = __this_00._size;
													if (uVar2 < (uint)pSVar6.Length) {
														__this_00._size = uVar2 + 1;
														pSVar6[(int)uVar2] = item_00 + iVar3;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + iVar3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
														__this_00 = this.ts;
														if (__this_00 == null) goto LAB_02713534;
													}
													pMVar1 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar6 = __this_00._items;
													__this_00._version = __this_00._version + 1;
													if (pSVar6 == null) goto LAB_02713534;
													uVar2 = __this_00._size;
													item = item_00 + iVar3 + 1;
													if (uVar2 < (uint)pSVar6.Length) {
														__this_00._size = uVar2 + 1;
														pSVar6[(int)uVar2] = item;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
													}
													iVar3 = iVar3 + 1;
												} while (iVar3 < this.polyN + -1);
											}
											return;
										}
		LAB_02713534:
										ThrowNullReferenceException();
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

	private void Fan(Color c)
	{
		int item;
		int item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar3;
		UnityEngine_Vector2_array *pUVar4;
		System_Int32_array *pSVar5;
		long lVar6;
		ulong uVar7;
		float y;
		float x;

		if (this.vs != null) {
			iVar3 = this.polyN;
			item_00 = this.vs._size;
			if (0 < iVar3) {
				lVar6 = 0;
				uVar7 = 0;
				do {
					pUVar4 = this.poly;
					if (pUVar4 == null) goto LAB_02713534;
					x = *(float *)((long)&pUVar4[0].x + lVar6);
					y = *(float *)((long)&pUVar4[0].y + lVar6);
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_00;
					}
					Wardraft_CargoPlane_TabletUi.V(this,x,y,c,Wardraft_CargoPlane_TabletUi.Solid,method);
					iVar3 = this.polyN;
					uVar7 = uVar7 + 1;
					lVar6 = lVar6 + 8;
					method = extraout_x1_01;
				} while ((long)uVar7 < (long)iVar3);
			}
			if (1 < iVar3 + -1) {
				iVar3 = 1;
				do {
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_02713534;
					pSVar5 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar5 == null) goto LAB_02713534;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_00._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item_00;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_02713534;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar5 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar5 == null) goto LAB_02713534;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_00._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item_00 + iVar3;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + iVar3, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_02713534;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar5 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar5 == null) goto LAB_02713534;
					uVar1 = __this_00._size;
					item = item_00 + iVar3 + 1;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_00._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					iVar3 = iVar3 + 1;
				} while (iVar3 < this.polyN + -1);
			}
			return;
		}
		LAB_02713534:
		ThrowNullReferenceException();
	}

	private void Outline(float th, Color c)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		UnityEngine_Vector2_o *pUVar5;
		float fVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *in_x5;
		int iVar7;
		ulong uVar8;
		ulong uVar9;
		UnityEngine_Vector2_array *pUVar10;
		long lVar11;
		float fVar12;
		UnityEngine_Vector2_o UVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;

		uVar1 = this.polyN;
		uVar8 = (ulong)uVar1;
		if (0 < (int)uVar1) {
			pUVar10 = this.poly;
			if (pUVar10 == null) {
		LAB_0270cee0:
				ThrowNullReferenceException();
			}
			uVar9 = 0;
			UVar13 = UnityEngine_Vector2.zeroVector;
			do {
				if ((uint)pUVar10.Length <= uVar9) goto LAB_0270cedc;
				pUVar5 = pUVar10.m_Items + uVar9;
				uVar9 = uVar9 + 1;
				fVar16 = UVar13.y;
				UVar13.x = UVar13.x + (*pUVar5).x;
				UVar13.y = fVar16 + (*pUVar5).y;
			} while ((long)uVar9 < (long)(int)uVar1);
			if (0 < (int)uVar1) {
				lVar11 = 0;
				uVar9 = 0;
				do {
					pUVar10 = this.poly;
					if (pUVar10 == null) goto LAB_0270cee0;
					uVar2 = (uint)pUVar10.Length;
					if (uVar2 <= uVar9) {
		LAB_0270cedc:
						ThrowIndexOutOfRangeException();
					}
					uVar9 = uVar9 + 1;
					iVar4 = 0;
					iVar7 = (int)uVar8;
					if (iVar7 != 0) {
						iVar4 = (int)uVar9 / iVar7;
					}
					uVar3 = (int)uVar9 - iVar4 * iVar7;
					if (uVar2 <= uVar3) goto LAB_0270cedc;
					fVar18 = *(float *)((long)&pUVar10[0].x + lVar11);
					fVar17 = *(float *)((long)&pUVar10[0].y + lVar11);
					fVar19 = pUVar10[(int)uVar3].x;
					fVar16 = pUVar10[(int)uVar3].y;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_02;
					}
					fVar12 = fVar19 - fVar18;
					fVar14 = fVar16 - fVar17;
					fVar15 = SQRT(fVar12 * fVar12 + fVar14 * fVar14);
					if (fVar15 <= 1e-05) {
						fVar12 = (UnityEngine_Vector2.zeroVector).x;
						fVar14 = (UnityEngine_Vector2.zeroVector).y;
					}
					else {
						fVar12 = fVar12 / fVar15;
						fVar14 = fVar14 / fVar15;
					}
					fVar15 = fVar14;
					fVar6 = -fVar12;
					if (0.0 <= (UVar13.y / (float)(int)uVar1 - fVar17) * fVar12 - (UVar13.x / (float)(int)uVar1 - fVar18) * fVar14) {
						fVar15 = -fVar14;
						fVar6 = fVar12;
					}
					if (this.vs == null) goto LAB_0270cee0;
					iVar4 = this.vs._size;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_04;
					}
					fVar12 = fVar12 * th * 0.4;
					fVar14 = fVar14 * th * 0.4;
					Wardraft_CargoPlane_TabletUi.V(this,fVar18 - fVar12,fVar17 - fVar14,c, Wardraft_CargoPlane_TabletUi.Solid,method);
					Wardraft_CargoPlane_TabletUi.V(this,fVar19 + fVar12,fVar16 + fVar14,c, Wardraft_CargoPlane_TabletUi.Solid,method_00);
					Wardraft_CargoPlane_TabletUi.V(this,fVar12 + fVar19 + fVar15 * th,fVar14 + fVar16 + fVar6 * th,c, Wardraft_CargoPlane_TabletUi.Solid,method_01);
					Wardraft_CargoPlane_TabletUi.V(this,(fVar18 + fVar15 * th) - fVar12,(fVar17 + fVar6 * th) - fVar14,c, Wardraft_CargoPlane_TabletUi.Solid,method_02);
					Wardraft_CargoPlane_TabletUi.QuadV(this,iVar4,iVar4 + 1,iVar4 + 2,iVar4 + 3,in_x5);
					uVar8 = (ulong)this.polyN;
					lVar11 = lVar11 + 8;
					method = extraout_x1_05;
				} while ((long)uVar9 < (long)uVar8);
			}
		}
		return;
	}

	private void LineSeg(float x0, float y0, float x1, float y1, float th, Color c)
	{
		int item;
		int item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar6 = x1 - x0;
		fVar5 = y1 - y0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		fVar4 = SQRT(fVar6 * fVar6 + fVar5 * fVar5);
		if (fVar4 <= 1e-05) {
			fVar6 = (UnityEngine_Vector2.zeroVector).x;
			fVar5 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar6 = fVar6 / fVar4;
			fVar5 = fVar5 / fVar4;
		}
		item_00 = this.vs._size;
		fVar5 = th * 0.5 * -fVar5;
		fVar6 = th * 0.5 * fVar6;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_03;
		}
		Wardraft_CargoPlane_TabletUi.V(this,x0 - fVar5,y0 - fVar6,c, Wardraft_CargoPlane_TabletUi.Solid,method);
		Wardraft_CargoPlane_TabletUi.V(this,x1 - fVar5,y1 - fVar6,c, Wardraft_CargoPlane_TabletUi.Solid,method_00);
		Wardraft_CargoPlane_TabletUi.V(this,fVar5 + x1,fVar6 + y1,c, Wardraft_CargoPlane_TabletUi.Solid,method_01);
		Wardraft_CargoPlane_TabletUi.V(this,fVar5 + x0,fVar6 + y0,c, Wardraft_CargoPlane_TabletUi.Solid,method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Disc(float cx, float cy, float r, int seg, Color c)
	{
		int iVar1;
		int item;
		uint uVar2;
		float fVar3;
		float fVar4;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Int32_array *pSVar6;
		int iVar7;
		float fStack_78;
		float fStack_74;

		pMVar5 = (ulong)(uint)seg;
		if (this.vs != null) {
			item = this.vs._size;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_00;
			}
			Wardraft_CargoPlane_TabletUi.V(this,cx,cy,c,Wardraft_CargoPlane_TabletUi.Solid,pMVar5);
			if (-1 < seg) {
				iVar7 = 0;
				do {
					func_0x05699b70(((float)iVar7 * 3.1415927 + (float)iVar7 * 3.1415927) / (float)seg, &fStack_74,&fStack_78);
					fVar4 = fStack_74;
					fVar3 = fStack_78;
					pMVar5 = extraout_x1_01;
					if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar5 = extraout_x1_02;
					}
					Wardraft_CargoPlane_TabletUi.V(this,fVar3 * r + cx,fVar4 * r + cy,c, Wardraft_CargoPlane_TabletUi.Solid,pMVar5);
					iVar7 = iVar7 + 1;
				} while (iVar7 <= seg);
				if (0 < seg) {
					iVar7 = 0;
					do {
						pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_02713a44;
						pSVar6 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar6 == null) goto LAB_02713a44;
						uVar2 = __this_00._size;
						if (uVar2 < (uint)pSVar6.Length) {
							__this_00._size = uVar2 + 1;
							pSVar6[(int)uVar2] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_02713a44;
						}
						pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar6 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar6 == null) goto LAB_02713a44;
						uVar2 = __this_00._size;
						iVar1 = item + iVar7 + 1;
						if (uVar2 < (uint)pSVar6.Length) {
							__this_00._size = uVar2 + 1;
							pSVar6[(int)uVar2] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_02713a44;
						}
						pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar6 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar6 == null) goto LAB_02713a44;
						uVar2 = __this_00._size;
						iVar1 = item + iVar7 + 2;
						if (uVar2 < (uint)pSVar6.Length) {
							__this_00._size = uVar2 + 1;
							pSVar6[(int)uVar2] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
						}
						iVar7 = iVar7 + 1;
					} while (seg != iVar7);
				}
			}
			return;
		}
		LAB_02713a44:
		ThrowNullReferenceException();
	}

	private void Arc(float cx, float cy, float r0, float r1, float a0, float a1, int seg, Color c)
	{
		int a;
		float fVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		float fStack_74;

		if (0 < seg) {
			iVar2 = 0;
			do {
				fVar3 = (float)iVar2;
				iVar2 = iVar2 + 1;
				fVar3 = fVar3 / (float)seg;
				fVar4 = fVar3;
				if (1.0 < fVar3) {
					fVar4 = 1.0;
				}
				fVar5 = (float)iVar2 / (float)seg;
				if (fVar3 < 0.0) {
					fVar4 = 0.0;
				}
				fVar3 = fVar5;
				if (1.0 < fVar5) {
					fVar3 = 1.0;
				}
				if (fVar5 < 0.0) {
					fVar3 = 0.0;
				}
				a = this.vs._size;
				func_0x05699b70(((a1 - a0) * fVar4 + a0) * 0.017453292,&fStack_74,&fStack_78);
				fVar5 = fStack_74;
				fVar4 = fStack_78;
				method_00 = extraout_x1;
				if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				Wardraft_CargoPlane_TabletUi.V(this,fVar4 * r0 + cx,cy - fVar5 * r0,c, Wardraft_CargoPlane_TabletUi.Solid,method_00);
				func_0x05699b70(((a1 - a0) * fVar3 + a0) * 0.017453292,&fStack_7c,&fStack_80);
				fVar1 = fStack_7c;
				fVar3 = fStack_80;
				Wardraft_CargoPlane_TabletUi.V(this,fStack_80 * r0 + cx,cy - fStack_7c * r0,c, Wardraft_CargoPlane_TabletUi.Solid,method_01);
				Wardraft_CargoPlane_TabletUi.V(this,fVar3 * r1 + cx,cy - fVar1 * r1,c, Wardraft_CargoPlane_TabletUi.Solid,method_02);
				Wardraft_CargoPlane_TabletUi.V(this,fVar4 * r1 + cx,cy - fVar5 * r1,c, Wardraft_CargoPlane_TabletUi.Solid,method_03);
				Wardraft_CargoPlane_TabletUi.QuadV(this,a,a + 1,a + 2,a + 3,in_x5);
			} while (seg != iVar2);
		}
		return;
	}

	private void Icon(int cell, float x0, float y0, float x1, float y1, Color c)
	{
		int iVar1;
		int item;
		uint uVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar4;
		float x;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float y;
		float fVar9;
		UnityEngine_Vector2_o uv;
		UnityEngine_Vector2_o uv_00;
		UnityEngine_Vector2_o uv_01;
		UnityEngine_Vector2_o uv_02;

		pMVar3 = (ulong)(uint)cell;
		iVar1 = cell + 3;
		if (-1 < cell) {
			iVar1 = cell;
		}
		fVar9 = x1 - x0;
		if (y1 - y0 <= x1 - x0) {
			fVar9 = y1 - y0;
		}
		item = this.vs._size;
		fVar5 = (y0 + y1) * 0.5;
		fVar6 = (x0 + x1) * 0.5;
		fVar9 = fVar9 * 0.5;
		fVar7 = (float)(cell % 4) * 0.25;
		fVar8 = (float)(iVar1 >> 2) * -0.25 + 1.0;
		x = fVar6 - fVar9;
		y = fVar5 - fVar9;
		fVar5 = fVar5 + fVar9;
		fVar6 = fVar6 + fVar9;
		uv.y = fVar8;
		uv.x = fVar7;
		Wardraft_CargoPlane_TabletUi.V(this,x,y,c,uv,pMVar3);
		uv_00.y = fVar8;
		uv_00.x = fVar7 + 0.25;
		Wardraft_CargoPlane_TabletUi.V(this,fVar6,y,c,uv_00,method_00);
		uv_01.y = fVar8 + -0.25;
		uv_01.x = fVar7 + 0.25;
		Wardraft_CargoPlane_TabletUi.V(this,fVar6,fVar5,c,uv_01,method_01);
		uv_02.y = fVar8 + -0.25;
		uv_02.x = fVar7;
		Wardraft_CargoPlane_TabletUi.V(this,x,fVar5,c,uv_02,method_02);
		iVar1 = item + 2;
		pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar4 != null) {
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar4.Length) {
					__this_00._size = uVar2 + 1;
					pSVar4[(int)uVar2] = item;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar4 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar4 != null) {
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar4.Length) {
						__this_00._size = uVar2 + 1;
						pSVar4[(int)uVar2] = item + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar4 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar4 != null) {
						uVar2 = __this_00._size;
						if (uVar2 < (uint)pSVar4.Length) {
							__this_00._size = uVar2 + 1;
							pSVar4[(int)uVar2] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar4 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar4 != null) {
							uVar2 = __this_00._size;
							if (uVar2 < (uint)pSVar4.Length) {
								__this_00._size = uVar2 + 1;
								pSVar4[(int)uVar2] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar4 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar4 != null) {
								uVar2 = __this_00._size;
								if (uVar2 < (uint)pSVar4.Length) {
									__this_00._size = uVar2 + 1;
									pSVar4[(int)uVar2] = iVar1;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar4 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar4 != null) {
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar4.Length) {
										__this_00._size = uVar2 + 1;
										pSVar4[(int)uVar2] = item + 3;
										return;
									}
									uVar2 = __this_00._size;
									FUN_035f38b4(__this_00,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar4 = __this_00._items;
									__this_00._size = uVar2 + 1;
									if (pSVar4 != null) {
										if (uVar2 < (uint)pSVar4.Length) {
											pSVar4[(int)uVar2] = item + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void CardImage(float x0, float y0, float x1, float y1, int which, float bright)
	{
		int item;
		int item_00;
		uint uVar1;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *pMVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector2_o uv;
		UnityEngine_Vector2_o uv_00;
		UnityEngine_Vector2_o uv_01;
		UnityEngine_Vector2_o uv_02;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;

		pMVar2 = (ulong)(uint)which;
		fVar6 = (x1 - x0) / (y1 - y0);
		if (1.5 <= fVar6) {
			fVar4 = (1.5 / fVar6) * 0.5;
			fVar6 = 0.25;
		}
		else {
			fVar4 = 0.5;
			fVar6 = ((fVar6 * 0.5) / 1.5) * 0.5;
		}
		fVar5 = (float)which * 0.5 + 0.25;
		item_00 = this.vs._size;
		fVar7 = (fVar5 - fVar6) + 2.0;
		fVar6 = fVar5 + fVar6 + 2.0;
		uv.y = fVar4 + 0.5;
		uv.x = fVar7;
		c.g = bright;
		c.r = bright;
		c.a = 1.0;
		c.b = bright;
		Wardraft_CargoPlane_TabletUi.V(this,x0,y0,c,uv,pMVar2);
		uv_00.y = fVar4 + 0.5;
		uv_00.x = fVar6;
		c_00.g = bright;
		c_00.r = bright;
		c_00.a = 1.0;
		c_00.b = bright;
		Wardraft_CargoPlane_TabletUi.V(this,x1,y0,c_00,uv_00,method_00);
		uv_01.y = 0.5 - fVar4;
		uv_01.x = fVar6;
		c_01.g = bright;
		c_01.r = bright;
		c_01.a = 1.0;
		c_01.b = bright;
		Wardraft_CargoPlane_TabletUi.V(this,x1,y1,c_01,uv_01,method_01);
		uv_02.y = 0.5 - fVar4;
		uv_02.x = fVar7;
		c_02.g = bright;
		c_02.r = bright;
		c_02.a = 1.0;
		c_02.b = bright;
		Wardraft_CargoPlane_TabletUi.V(this,x0,y1,c_02,uv_02,method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Avatar(float cx, float cy, float r, Color c, Color inner)
	{
		int a;
		float fVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x2;
		MethodInfo *in_x5;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o c_00;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		float afStack_74 [6];
		float fStack_5c;
		float fStack_58;
		float fStack_54;

		fStack_58 = inner.g;
		fStack_54 = inner.r;
		fStack_5c = inner.a;
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,cy,r,0x28,c,in_x2);
		c_00.g = fStack_58;
		c_00.r = fStack_54;
		c_00.a = fStack_5c;
		c_00.b = inner.b;
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,cy,r * 0.9,0x28,c_00,in_x2);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,cy + r * -0.22,r * 0.3,0x18,c,in_x2);
		fVar7 = r * 0.56;
		fVar5 = r * 0.66 + cy;
		iVar2 = 0;
		while( true ) {
			fVar3 = (float)iVar2;
			iVar2 = iVar2 + 1;
			fVar3 = fVar3 / 18.0;
			fVar4 = fVar3;
			if (1.0 < fVar3) {
				fVar4 = 1.0;
			}
			fVar6 = (float)iVar2 / 18.0;
			if (fVar3 < 0.0) {
				fVar4 = 0.0;
			}
			fVar3 = fVar6;
			if (1.0 < fVar6) {
				fVar3 = 1.0;
			}
			if (fVar6 < 0.0) {
				fVar3 = 0.0;
			}
			if (this.vs == null) break;
			a = this.vs._size;
			func_0x05699b70((fVar4 * 180.0 + 0.0) * 0.017453292,afStack_74,&fStack_78);
			fVar6 = afStack_74[0];
			fVar4 = fStack_78;
			method_00 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			Wardraft_CargoPlane_TabletUi.V(this,fVar4 * 0.0 + cx,fVar5 - fVar6 * 0.0,c, Wardraft_CargoPlane_TabletUi.Solid,method_00);
			func_0x05699b70((fVar3 * 180.0 + 0.0) * 0.017453292,&fStack_7c,&fStack_80);
			fVar1 = fStack_7c;
			fVar3 = fStack_80;
			Wardraft_CargoPlane_TabletUi.V(this,fStack_80 * 0.0 + cx,fVar5 - fStack_7c * 0.0,c, Wardraft_CargoPlane_TabletUi.Solid,method_01);
			Wardraft_CargoPlane_TabletUi.V(this,fVar3 * fVar7 + cx,fVar5 - fVar1 * fVar7,c, Wardraft_CargoPlane_TabletUi.Solid,method_02);
			Wardraft_CargoPlane_TabletUi.V(this,fVar4 * fVar7 + cx,fVar5 - fVar6 * fVar7,c, Wardraft_CargoPlane_TabletUi.Solid,method_03);
			Wardraft_CargoPlane_TabletUi.QuadV(this,a,a + 1,a + 2,a + 3,in_x5);
			if (iVar2 == 0x12) {
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Chevrons(float cx, float cy, float s, Color c)
	{
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float x0;
		float x1;
		float fVar1;
		float y1;
		float fVar2;
		float th;

		fVar2 = s * 0.25;
		th = s * 0.22;
		fVar1 = (cy - fVar2) + s * 0.0 * 0.55;
		x0 = cx - s * 0.6;
		x1 = s * 0.6 + cx;
		y1 = fVar1 - fVar2;
		fVar1 = s * 0.35 + fVar1;
		Wardraft_CargoPlane_TabletUi.LineSeg(this,x0,fVar1,cx,y1,th,c,method);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx,y1,x1,fVar1,th,c,method_00);
		fVar1 = (cy - fVar2) + s * 0.55;
		fVar2 = fVar1 - fVar2;
		fVar1 = s * 0.35 + fVar1;
		Wardraft_CargoPlane_TabletUi.LineSeg(this,x0,fVar1,cx,fVar2,th,c,method_01);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx,fVar2,x1,fVar1,th,c,method_02);
		return;
	}

	private void People(float cx, float cy, Color c)
	{
		undefined8 uVar1;
		UnityEngine_Color_o c_00;
		undefined1 auVar2 [12];
		UnityEngine_Color_o c_01;
		MethodInfo *in_x2;
		float fVar3;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;

		fVar3 = c.a * 0.75;
		uVar1 = c._0_8_;
		c_02.a = fVar3;
		c_02.b = c.b;
		c_02.r = (float)(int)uVar1;
		c_02.g = (float)(int)((ulong)uVar1 >> 0x20);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx + -18.0,cy + -9.0,6.5,0xc,c_02,in_x2);
		c_03.a = fVar3;
		c_03.b = c.b;
		c_03.r = (float)(int)uVar1;
		c_03.g = (float)(int)((ulong)uVar1 >> 0x20);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx + 18.0,cy + -9.0,6.5,0xc,c_03,in_x2);
		auVar2 = c._0_12_;
		c_00.a = fVar3;
		c_00.r = (float)auVar2._0_4_;
		c_00.g = (float)auVar2._4_4_;
		c_00.b = (float)auVar2._8_4_;
		Wardraft_CargoPlane_TabletUi.Arc(this,cx + -18.0,cy + 12.0,0.0,11.0,0.0,180.0,8,c_00,in_x2);
		c_01.a = fVar3;
		c_01.r = (float)auVar2._0_4_;
		c_01.g = (float)auVar2._4_4_;
		c_01.b = (float)auVar2._8_4_;
		Wardraft_CargoPlane_TabletUi.Arc(this,cx + 18.0,cy + 12.0,0.0,11.0,0.0,180.0,8,c_01,in_x2);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,cy + -11.0,8.5,0xe,c,in_x2);
		Wardraft_CargoPlane_TabletUi.Arc(this,cx,cy + 14.0,0.0,14.0,0.0,180.0,10,c,in_x2);
		return;
	}

	private void Gear(float cx, float cy, float r, Color c)
	{
		MethodInfo *method_00;
		MethodInfo *in_x2;
		int iVar1;
		float fStack_68;
		float fStack_64;

		Wardraft_CargoPlane_TabletUi.Arc(this,cx,cy,r * 0.42,r * 0.82,0.0,360.0,0x14,c,in_x2);
		iVar1 = 0;
		do {
			func_0x05699b70((float)iVar1 * 45.0 * 0.017453292,&fStack_64,&fStack_68);
			Wardraft_CargoPlane_TabletUi.LineSeg(this,fStack_68 * r * 0.7 + cx,fStack_64 * r * 0.7 + cy,fStack_68 * r * 1.08 + cx, fStack_64 * r * 1.08 + cy,r * 0.34,c,method_00);
			iVar1 = iVar1 + 1;
		} while (iVar1 != 8);
		return;
	}

	private void Lock(float cx, float cy, float s, Color c)
	{
		int item;
		int item_00;
		uint uVar1;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		System_Int32_array *pSVar3;
		float y;
		float x;
		float y_00;
		float fVar4;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;

		fVar4 = cy - (s + s);
		Wardraft_CargoPlane_TabletUi.Rect(this,cx - s * 11.0,fVar4,s * 11.0 + cx,s * 15.0 + cy,c,method);
		Wardraft_CargoPlane_TabletUi.Arc(this,cx,fVar4,s * 5.5,s * 8.5,0.0,180.0,10,c,in_x2);
		y = s * 3.0 + cy;
		y_00 = s * 10.0 + cy;
		fVar4 = cx - s * 1.6;
		x = s * 1.6 + cx;
		pMVar2 = extraout_x1_01;
		item_00 = this.vs._size;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar2 = extraout_x1_00;
		}
		c_00.b = 0.08;
		c_00.a = 1.0;
		c_00.r = 0.02;
		c_00.g = 0.05;
		Wardraft_CargoPlane_TabletUi.V(this,fVar4,y,c_00,Wardraft_CargoPlane_TabletUi.Solid,pMVar2);
		c_01.b = 0.08;
		c_01.a = 1.0;
		c_01.r = 0.02;
		c_01.g = 0.05;
		Wardraft_CargoPlane_TabletUi.V(this,x,y,c_01,Wardraft_CargoPlane_TabletUi.Solid,method_00);
		c_02.b = 0.08;
		c_02.a = 1.0;
		c_02.r = 0.02;
		c_02.g = 0.05;
		Wardraft_CargoPlane_TabletUi.V(this,x,y_00,c_02,Wardraft_CargoPlane_TabletUi.Solid, method_01);
		c_03.b = 0.08;
		c_03.a = 1.0;
		c_03.r = 0.02;
		c_03.g = 0.05;
		Wardraft_CargoPlane_TabletUi.V(this,fVar4,y_00,c_03,Wardraft_CargoPlane_TabletUi.Solid, method_02);
		item = item_00 + 2;
		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		__this_00 = this.ts;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					__this_00 = this.ts;
					if (__this_00 == null) goto LAB_027132e0;
				}
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = item_00 + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.ts;
						if (__this_00 == null) goto LAB_027132e0;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar3 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar3 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar3.Length) {
							__this_00._size = uVar1 + 1;
							pSVar3[(int)uVar1] = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.ts;
							if (__this_00 == null) goto LAB_027132e0;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar3.Length) {
								__this_00._size = uVar1 + 1;
								pSVar3[(int)uVar1] = item_00;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.ts;
								if (__this_00 == null) goto LAB_027132e0;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar3 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar3 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar3.Length) {
									__this_00._size = uVar1 + 1;
									pSVar3[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.ts;
									if (__this_00 == null) goto LAB_027132e0;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar3 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar3 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar3.Length) {
										__this_00._size = uVar1 + 1;
										pSVar3[(int)uVar1] = item_00 + 3;
										return;
									}
									uVar1 = __this_00._size;
									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar3 = __this_00._items;
									__this_00._size = uVar1 + 1;
									if (pSVar3 != null) {
										if (uVar1 < (uint)pSVar3.Length) {
											pSVar3[(int)uVar1] = item_00 + 3;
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
		LAB_027132e0:
		ThrowNullReferenceException();
	}

	private void Crown(float cx, float cy, float s)
	{
		int item;
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		System_Int32_array *pSVar4;
		int iVar5;
		float x1;
		float y;
		float fVar6;
		float fVar7;
		float fVar8;

		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		fVar6 = cx - s * 11.0;
		x1 = s * 11.0 + cx;
		Wardraft_CargoPlane_TabletUi.Rect(this,fVar6,s * 3.0 + cy,x1,s * 8.0 + cy, Wardraft_CargoPlane_TabletUi.Gold,method);
		if (this.vs != null) {
			fVar7 = s * 4.0;
			iVar1 = this.vs._size;
			y = fVar7 + cy;
			Wardraft_CargoPlane_TabletUi.V(this,fVar6,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_00);
			Wardraft_CargoPlane_TabletUi.V(this,cx - fVar7,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_01);
			fVar8 = s * 10.0;
			fVar6 = cy - s * 8.0;
			Wardraft_CargoPlane_TabletUi.V(this,cx - fVar8,fVar6,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_02);
			Wardraft_CargoPlane_TabletUi.V(this,cx - s * 5.0,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_03);
			Wardraft_CargoPlane_TabletUi.V(this,s * 5.0 + cx,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_04);
			Wardraft_CargoPlane_TabletUi.V(this,cx,cy - fVar8,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_05);
			Wardraft_CargoPlane_TabletUi.V(this,fVar7 + cx,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_06);
			Wardraft_CargoPlane_TabletUi.V(this,x1,y,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_07);
			Wardraft_CargoPlane_TabletUi.V(this,fVar8 + cx,fVar6,Wardraft_CargoPlane_TabletUi.Gold, Wardraft_CargoPlane_TabletUi.Solid,method_08);
			iVar5 = 0;
			while (pMVar3 = Method_System_Collections_Generic_List<int>_Add__, __this_00 = this.ts, __this_00 != null) {
				pSVar4 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar4 == null) break;
				uVar2 = __this_00._size;
				item = iVar1 + iVar5;
				if (uVar2 < (uint)pSVar4.Length) {
					__this_00._size = uVar2 + 1;
					pSVar4[(int)uVar2] = item;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				iVar5 = iVar5 + 1;
				if (iVar5 == 9) {
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void BackspaceIcon(float cx, float cy, Color c)
	{
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		float y1;
		float y1_00;
		float x1;
		float x1_00;

		x1 = cx + -7.0;
		y1 = cy + -12.0;
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx + -18.0,cy,x1,y1,3.0,c,method);
		y1_00 = cy + 12.0;
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx + -18.0,cy,x1,y1_00,3.0,c,method_00);
		x1_00 = cx + 18.0;
		Wardraft_CargoPlane_TabletUi.LineSeg(this,x1,y1,x1_00,y1,3.0,c,method_01);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,x1,y1_00,x1_00,y1_00,3.0,c,method_02);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,x1_00,y1,x1_00,y1_00,3.0,c,method_03);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx + -2.0,cy + -6.0,cx + 10.0,cy + 6.0,3.0,c,method_04);
		Wardraft_CargoPlane_TabletUi.LineSeg(this,cx + -2.0,cy + 6.0,cx + 10.0,cy + -6.0,3.0,c,method_05);
		return;
	}

	private void Mic(float cx, float cy, Color c)
	{
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar5 = cy + 2.0;
		Wardraft_CargoPlane_TabletUi.Rect(this,cx + -6.0,cy + -18.0,cx + 6.0,fVar5,c,method);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,cy + -18.0,6.0,10,c,in_x2);
		Wardraft_CargoPlane_TabletUi.Disc(this,cx,fVar5,6.0,10,c,in_x2);
		Wardraft_CargoPlane_TabletUi.Arc(this,cx,fVar5,9.0,12.0,180.0,360.0,10,c,in_x2);
		Wardraft_CargoPlane_TabletUi.Rect(this,cx + -1.5,cy + 12.0,cx + 1.5,cy + 20.0,c,method_00);
		Wardraft_CargoPlane_TabletUi.Rect(this,cx + -8.0,cy + 19.0,cx + 8.0,cy + 22.0,c,method_01);
		method_02 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_02 = extraout_x1_01;
		}
		pWVar1 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		fVar5 = c.r - (pWVar1.Red).r;
		fVar2 = c.g - (pWVar1.Red).g;
		fVar3 = c.b - (pWVar1.Red).b;
		fVar4 = c.a - (pWVar1.Red).a;
		if (fVar4 * fVar4 + fVar3 * fVar3 + fVar5 * fVar5 + fVar2 * fVar2 < 9.9999994e-11) {
			Wardraft_CargoPlane_TabletUi.LineSeg(this,cx + -15.0,cy + -20.0,cx + 15.0,cy + 20.0,3.5,c,method_02);
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		Wardraft_CargoPlane_TabletUi_c *pWVar2;
		System_String_array *pSVar3;
		System_String_array **ppSVar4;
		UnityEngine_Color_array *pUVar5;
		MethodInfo *method_00;
		Wardraft_CargoPlane_TabletUi_StaticFields *pWVar6;
		UnityEngine_Vector2_o UVar7;

		pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		pWVar6.ShowCreditsTab = true;
		(pWVar6.Bg).b = 0.058;
		(pWVar6.Bg).a = 1.0;
		(pWVar6.Bg).r = 0.012;
		pWVar2 = Wardraft_CargoPlane_TabletUi_TypeInfo;
		(pWVar6.Bg).g = 0.032;
		pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo.static_fields;
		(pWVar6.Cyan).b = 1.0;
		(pWVar6.Cyan).a = 1.0;
		(pWVar6.Cyan).r = 0.3;
		(pWVar6.Cyan).g = 0.84;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.CyanDim).b = 0.62;
		(pWVar6.CyanDim).a = 1.0;
		(pWVar6.CyanDim).r = 0.14;
		(pWVar6.CyanDim).g = 0.44;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Line).b = 1.0;
		(pWVar6.Line).a = 0.35;
		(pWVar6.Line).r = 0.3;
		(pWVar6.Line).g = 0.84;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Panel).b = 0.14;
		(pWVar6.Panel).a = 0.94;
		(pWVar6.Panel).r = 0.03;
		(pWVar6.Panel).g = 0.085;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.PanelHi).b = 0.27;
		(pWVar6.PanelHi).a = 0.96;
		(pWVar6.PanelHi).r = 0.05;
		(pWVar6.PanelHi).g = 0.175;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Press).b = 0.55;
		(pWVar6.Press).a = 1.0;
		(pWVar6.Press).r = 0.1;
		(pWVar6.Press).g = 0.4;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Action).b = 0.4;
		(pWVar6.Action).a = 1.0;
		(pWVar6.Action).r = 0.06;
		(pWVar6.Action).g = 0.28;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.TextC).b = 1.0;
		(pWVar6.TextC).a = 1.0;
		(pWVar6.TextC).r = 0.86;
		(pWVar6.TextC).g = 0.97;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.TextDim).b = 0.8;
		(pWVar6.TextDim).a = 1.0;
		(pWVar6.TextDim).r = 0.48;
		(pWVar6.TextDim).g = 0.7;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Amber).b = 0.3;
		(pWVar6.Amber).a = 1.0;
		(pWVar6.Amber).r = 1.0;
		(pWVar6.Amber).g = 0.72;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Red).b = 0.34;
		(pWVar6.Red).a = 1.0;
		(pWVar6.Red).r = 1.0;
		(pWVar6.Red).g = 0.4;
		pWVar6 = pWVar2.static_fields;
		(pWVar6.Gold).b = 0.3;
		(pWVar6.Gold).a = 1.0;
		(pWVar6.Gold).r = 1.0;
		(pWVar6.Gold).g = 0.8;
		pWVar2.static_fields.LastTab = 1;
		pSVar3 = func_0x02600adc(string___TypeInfo,6);
		if (pSVar3 == null) goto LAB_02714334;
		if ((int)pSVar3.Length != 0) {
			pSVar3[0] = "PROFILE";
			func_0x026009b8(pSVar3.m_Items);
			if (1 < (uint)pSVar3.Length) {
				pSVar3[1] = "GAME MODES";
				func_0x026009b8(pSVar3.m_Items + 1);
				if (2 < (uint)pSVar3.Length) {
					pSVar3[2] = "RANKED";
					func_0x026009b8(pSVar3.m_Items + 2);
					if (3 < (uint)pSVar3.Length) {
						pSVar3[3] = "JOIN CODE";
						func_0x026009b8(pSVar3.m_Items + 3);
						if (4 < (uint)pSVar3.Length) {
							pSVar3[4] = "SETTINGS";
							func_0x026009b8(pSVar3.m_Items + 4);
							if (5 < (uint)pSVar3.Length) {
								pSVar3[5] = "CREDITS";
								func_0x026009b8();
								ppSVar4 = &Wardraft_CargoPlane_TabletUi.TabNames;
								*ppSVar4 = pSVar3;
								func_0x026009b8(ppSVar4,pSVar3);
								pSVar3 = func_0x02600adc(string___TypeInfo,5);
								if (pSVar3 == null) {
		LAB_02714334:
									ThrowNullReferenceException();
								}
								if ((int)pSVar3.Length != 0) {
									pSVar3[0] = "KILLS";
									func_0x026009b8(pSVar3.m_Items);
									if (1 < (uint)pSVar3.Length) {
										pSVar3[1] = "DEATHS";
										func_0x026009b8(pSVar3.m_Items + 1);
										if (2 < (uint)pSVar3.Length) {
											pSVar3[2] = "K/D";
											func_0x026009b8(pSVar3.m_Items + 2);
											if (3 < (uint)pSVar3.Length) {
												pSVar3[3] = "MATCHES";
												func_0x026009b8(pSVar3.m_Items + 3);
												if (4 < (uint)pSVar3.Length) {
													pSVar3[4] = "WINS";
													func_0x026009b8();
													ppSVar4 = &Wardraft_CargoPlane_TabletUi.StatNames;
													*ppSVar4 = pSVar3;
													func_0x026009b8(ppSVar4,pSVar3);
													pUVar5 =  func_0x02600adc(UnityEngine_Color___TypeInfo,5);
													if (pUVar5 == null) goto LAB_02714334;
													uVar1 = (uint)pUVar5.Length;
													if (uVar1 != 0) {
														pUVar5[0].b = 0.11;
														pUVar5[0].a = 0.97;
														pUVar5[0].r = 0.035;
														pUVar5[0].g = 0.2;
														if (uVar1 != 1) {
															pUVar5[1].b = 0.08;
															pUVar5[1].a = 0.95;
															pUVar5[1].r = 0.03;
															pUVar5[1].g = 0.1;
															if (2 < uVar1) {
																pUVar5[2].b = 0.03;
																pUVar5[2].a = 0.97;
																pUVar5[2].r = 0.24;
																pUVar5[2].g = 0.15;
																if (uVar1 != 3) {
																	pUVar5[3].b = 0.05;
																	pUVar5[3].a = 0.97;
																	pUVar5[3].r = 0.22;
																	pUVar5[3].g = 0.05;
																	if (4 < uVar1) {
																		pUVar5[4].b = 0.145;
																		pUVar5[4].a = 0.96;
																		pUVar5[4].r = 0.06;
																		pUVar5[4].g = 0.115;
																		Wardraft_CargoPlane_TabletUi.ToneFill = pUVar5;
																		func_0x026009b8();
																		pUVar5 =  func_0x02600adc(UnityEngine_Color___TypeInfo,5);
																		if (pUVar5 == null) goto LAB_02714334;
																		uVar1 = (uint)pUVar5.Length;
																		if (uVar1 != 0) {
																			pUVar5[0].b = 0.58;
																			pUVar5[0].a = 1.0;
																			pUVar5[0].r = 0.38;
																			pUVar5[0].g = 1.0;
																			if (uVar1 != 1) {
																				pUVar5[1].b = 0.36;
																				pUVar5[1].a = 1.0;
																				pUVar5[1].r = 0.22;
																				pUVar5[1].g = 0.55;
																				if (2 < uVar1) {
																					pUVar5[2].b = 0.3;
																					pUVar5[2].a = 1.0;
																					pUVar5[2].r = 1.0;
																					pUVar5[2].g = 0.72;
																					if (uVar1 != 3) {
																						pUVar5[3].b = 0.36;
																						pUVar5[3].a = 1.0;
																						pUVar5[3].r = 1.0;
																						pUVar5[3].g = 0.42;
																						if (4 < uVar1) {
																							pUVar5[4].b = 0.7;
																							pUVar5[4].a = 1.0;
																							pUVar5[4].r = 0.48;
																							pUVar5[4].g = 0.64;
																							Wardraft_CargoPlane_TabletUi. ToneEdge = pUVar5;
																							func_0x026009b8();
																							pSVar3 =  func_0x02600adc(string___TypeInfo,0x80);
																							ppSVar4 = &Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields.charStrings;
																							*ppSVar4 = pSVar3;
																							func_0x026009b8(ppSVar4,pSVar3);
																							pSVar3 =  func_0x02600adc(string___TypeInfo,4);
																							if (pSVar3 == null) goto LAB_02714334;
																							if ((int)pSVar3.Length != 0) {
																								pSVar3[0] = "MASTER";
																								func_0x026009b8(pSVar3.m_Items);
																								if (1 < (uint)pSVar3.Length) {
																									pSVar3[1] = "SFX";
																									func_0x026009b8(pSVar3.m_Items + 1);
																									if (2 < (uint)pSVar3.Length) {
																										pSVar3[2] = "VOICE";
																										func_0x026009b8(pSVar3.m_Items + 2);
																										if (3 < (uint)pSVar3.Length) {
																											pSVar3[3] = "MUSIC";
																											func_0x026009b8();
																											pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields;
																											pWVar6.SliderNames = pSVar3;
																											method_00 =  func_0x026009b8(&pWVar6.SliderNames,pSVar3);
																											pSVar3 = Wardraft_CargoPlane_TabletUi.BuildPercent(method_00);
																										pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields;
																										pWVar6.Percent = pSVar3;
																										func_0x026009b8(&pWVar6.Percent);
																										pSVar3 =  func_0x02600adc(string___TypeInfo,300);
																										pWVar6 = Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields;
																										pWVar6.turnTexts = pSVar3;
																										func_0x026009b8(&pWVar6.turnTexts);
																										UVar7 = (UnityEngine_Vector2_o) NEON_fmov(0xbf800000,4);
																										Wardraft_CargoPlane_TabletUi_TypeInfo. static_fields.Solid = UVar7;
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
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

