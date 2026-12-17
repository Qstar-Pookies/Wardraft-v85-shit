// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class MatchBoard : MonoBehaviour, ILaserPanel, ILaserPanelExtras // TypeDefIndex: 506
{
	// Fields
	public const int MaxRows = 16;
	private const float Height = 1;
	private const float RowStep = 0.0318;
	private Transform root; // 0x20
	private TextMeshPro title; // 0x28
	private TextMeshPro status; // 0x30
	private TextMeshPro sub; // 0x38
	private TextMeshPro header; // 0x40
	private TextMeshPro footer; // 0x48
	private readonly TextMeshPro[] rowText; // 0x50
	private readonly MeshFilter[] rowPlate; // 0x58
	private readonly MeshFilter[] rowMedal; // 0x60
	private readonly GameObject[] rowRing; // 0x68
	private readonly GameObject[] rowBox; // 0x70
	private readonly GameObject[] rowCheck; // 0x78
	private readonly GameObject[] rowMe; // 0x80
	private readonly UiButton[] buttons; // 0x88
	private GameObject buttonCheck; // 0x90
	private Mesh plateGold; // 0x98
	private Mesh plateMe; // 0xA0
	private bool results; // 0xA8
	private int shownSig; // 0xAC
	private int hovered; // 0xB0
	private float width; // 0xB4
	private readonly StringBuilder sb; // 0xB8
	private string hexSub; // 0xC0
	private string tagInMatch; // 0xC8
	private string tagWaiting; // 0xD0
	private string tagReady; // 0xD8
	private string tagNotReady; // 0xE0
	private static readonly Color LeaveRed; // 0x0
	private static readonly Color GreyedTint; // 0x10
	private static readonly string[] Waiting; // 0x20
	private string shownTitle; // 0xE8
	private const float ResultsMedalX = 0.092;
	private const float ResultsNameX = 0.056;
	private string posName; // 0xF0

	// Properties
	public bool Visible { get; }
	public bool IsResults { get; }
	public Transform Root { get; }
	public int HoveredButton { get; }
	private static DeathScreenSettings D { get; }
	private static DeathmatchSettings S { get; }
	public bool LaserVisible { get; }
	public bool LaserSelfGated { get; }
	private static float ButtonY { get; }

	// Methods

	public bool get_Visible()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.root != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.root), pUVar3 != null)) {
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

	public bool get_IsResults()
	{
		return this.results;
	}

	public Transform get_Root()
	{
		return this.root;
	}

	public int get_HoveredButton()
	{
		return this.hovered;
	}

	private static DeathScreenSettings get_D()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathScreenSettings",  Method_UnityEngine_Resources_Load<DeathScreenSettings>__);
			Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathScreenSettings>__);
				Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_DeathScreenSettings.cached;
	}

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	private void Start()
	{
		UnityEngine_Color_o *pUVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined1 auVar8 [12];
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o top;
		UnityEngine_Color_o color_02;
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
		undefined4 uVar20;
		bool bVar21;
		Wardraft_Combat_DeathScreenSettings_o *pWVar22;
		Wardraft_Match_DeathmatchSettings_o *pWVar23;
		System_String_o *pSVar24;
		System_String_o *str1;
		System_String_o *pSVar25;
		UnityEngine_GameObject_o *pUVar26;
		TMPro_TextMeshPro_o *pTVar27;
		long lVar28;
		System_Globalization_CultureInfo_o *method_00;
		UnityEngine_MeshRenderer_o *__this_00;
		UnityEngine_Mesh_o *pUVar29;
		UnityEngine_Object_o *__this_01;
		UnityEngine_MeshFilter_o *pUVar30;
		long lVar31;
		Wardraft_Match_UiButton_o *__this_02;
		undefined8 uVar32;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar33;
		undefined4 uVar35;
		ulong uVar34;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		uint uVar39;
		ulong uVar40;
		UnityEngine_GameObject_array *pUVar41;
		TMPro_TextMeshPro_array *pTVar42;
		UnityEngine_Transform_o *pUVar43;
		UnityEngine_GameObject_o **ppUVar44;
		System_String_o **ppSVar45;
		UnityEngine_Transform_o *__this_03;
		TMPro_TextMeshPro_o **ppTVar46;
		UnityEngine_Material_o *mat;
		UnityEngine_Mesh_o *pUVar47;
		UnityEngine_Transform_o **ppUVar48;
		Wardraft_Match_UiButton_array *pWVar49;
		UnityEngine_MeshFilter_array *pUVar50;
		undefined4 uVar51;
		float fVar52;
		float __this_04;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Vector3_o local_02;
		UnityEngine_Vector3_o local_03;
		UnityEngine_Vector3_o local_04;
		UnityEngine_Color_o UVar59;
		UnityEngine_Vector2_o box;
		UnityEngine_Vector2_o box_00;
		UnityEngine_Vector2_o box_01;
		UnityEngine_Vector2_o box_02;
		UnityEngine_Vector2_o box_03;
		UnityEngine_Vector2_o box_04;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o color_03;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		uint uStack_c4;
		undefined1 auStack_c0 [8];
		UnityEngine_MeshRenderer_o *pUStack_b8;
		UnityEngine_MeshRenderer_o *pUStack_b0;
		UnityEngine_Mesh_o *pUStack_a8;

		pUStack_b0 = 0x0;
		pUStack_a8 = 0x0;
		auStack_c0 = (undefined1  [8])0x0;
		pUStack_b8 = 0x0;
		uStack_c4 = 0;
		ppUVar48 = &this.root;
		pUVar43 = *ppUVar48;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar21 = UnityEngine_Object.op_Inequality(pUVar43,null);
		if (bVar21) {
			return;
		}
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
		pWVar23 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar23 != null) && (this.width = pWVar23.boardWidth, pWVar22 != null))
		{
			pSVar24 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar22.subColor);
			ppSVar45 = &this.hexSub;
			*ppSVar45 = pSVar24;
			func_0x026009b8(ppSVar45,pSVar24);
			pSVar24 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar23.readyColor);
			uVar54 = (pWVar22.subColor).b;
			uVar55 = (pWVar22.subColor).a;
			uVar51 = (pWVar22.subColor).r;
			uVar53 = (pWVar22.subColor).g;
			UVar59.r = (float)uVar51 + (0.3 - (float)uVar51) * 0.5;
			UVar59.g = (float)uVar53 + (0.33 - (float)uVar53) * 0.5;
			UVar59.a = (float)uVar55 + (1.0 - (float)uVar55) * 0.5;
			UVar59.b = (float)uVar54 + (0.36 - (float)uVar54) * 0.5;
			str1 = UnityEngine_ColorUtility.ToHtmlStringRGB(UVar59);
			pSVar25 = System_String.Concat("<color=#",*ppSVar45,">IN MATCH</color>");
			this.tagInMatch = pSVar25;
			func_0x026009b8();
			pSVar25 = System_String.Concat("<color=#",str1,">WAITING</color>");
			this.tagWaiting = pSVar25;
			func_0x026009b8();
			pSVar24 = System_String.Concat("<color=#",pSVar24,">READY</color>");
			this.tagReady = pSVar24;
			func_0x026009b8();
			pSVar24 = System_String.Concat("<color=#",str1,">NOT READY</color>");
			this.tagNotReady = pSVar24;
			func_0x026009b8();
			pUVar26 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar26,"[MatchBoard]");
			if (pUVar26 != null) {
				pUVar43 = UnityEngine_GameObject.get_transform(pUVar26);
				this.root = pUVar43;
				func_0x026009b8(ppUVar48,pUVar43);
				__this_03 = this.root;
				pUVar43 = UnityEngine_Component.get_transform(this);
				if (__this_03 != null) {
					UnityEngine_Transform.SetParent(__this_03,pUVar43,false);
					pUVar43 = this.root;
					fVar56 = this.width;
					if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_MatchUi.Panel(pUVar43,fVar56,1.0,0xfd2,&pUStack_b0,&pUStack_b8);
					uVar35 = (pWVar22.titleColor).b;
					uVar9 = (pWVar22.titleColor).r;
					uVar10 = (pWVar22.titleColor).g;
					color.g = (float)uVar10;
					color.r = (float)uVar9;
					box.x = this.width * 0.6;
					color.b = (float)uVar35;
					color.a = (pWVar22.titleColor).a;
					box.y = 0.11;
					pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Title", (UnityEngine_Vector3_o)(ZEXT412(0x3ed70a3e) << 0x20),box, pWVar22.headingSize,pWVar22.headingSize * 0.6,color,0x202,true,0);
					ppTVar46 = &this.title;
					*ppTVar46 = pTVar27;
					func_0x026009b8(ppTVar46,pTVar27);
					if (*ppTVar46 != null) {
						TMPro_TMP_Text.set_characterSpacing(*ppTVar46,6.0);
						lVar28 = func_0x02600adc(string___TypeInfo,2);
						if (lVar28 != 0) {
							if (*(int *)(lVar28 + 0x18) != 0) {
								*(undefined8 *)(lVar28 + 0x20) = "DRAFT ZONE";
								func_0x026009b8((undefined8 *)(lVar28 + 0x20));
								if (1 < *(uint *)(lVar28 + 0x18)) {
									*(undefined8 *)(lVar28 + 0x28) = "DEATHMATCH";
									func_0x026009b8((undefined8 *)(lVar28 + 0x28));
									if ((int)*(ulong *)(lVar28 + 0x18) < 1) {
										fVar56 = 0.0;
									}
									else {
										uVar40 = 0;
										uVar34 = *(ulong *)(lVar28 + 0x18) & 0xffffffff;
										fVar56 = 0.0;
										do {
											if (uVar34 <= uVar40) goto LAB_027d9d34;
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											(*(pTVar27.klass.vtable)._66_set_text.methodPtr) (pTVar27,*(undefined8 *)(lVar28 + 0x20 + uVar40 * 8), (pTVar27.klass.vtable)._66_set_text.method);
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											(*(pTVar27.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar27,0,0,(pTVar27.klass.vtable)._106_ForceMeshUpdate.method);
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											fVar52 = (float)(*(pTVar27.klass.vtable)._84_get_preferredWidth.methodPtr) (pTVar27,(pTVar27.klass.vtable). _84_get_preferredWidth.method);
											uVar34 = (ulong)*(uint *)(lVar28 + 0x18);
											uVar40 = uVar40 + 1;
											if (fVar56 <= fVar52) {
												fVar56 = fVar52;
											}
										} while ((long)uVar40 < (long)(int)*(uint *)(lVar28 + 0x18));
									}
									pTVar27 = *ppTVar46;
									pSVar24 = Wardraft_Match_ModeNames.get_Current();
									if (pTVar27 != null) {
										(*(pTVar27.klass.vtable)._66_set_text.methodPtr) (pTVar27,pSVar24,(pTVar27.klass.vtable)._66_set_text.method);
										pTVar27 = *ppTVar46;
										if (pTVar27 != null) {
											pSVar24 =  (*(pTVar27.klass.vtable)._65_get_text.methodPtr) (pTVar27,(pTVar27.klass.vtable)._65_get_text.method);
											this.shownTitle = pSVar24;
											func_0x026009b8(&this.shownTitle,pSVar24);
											pUVar43 = this.root;
											fVar52 = this.width * 0.6;
											if (fVar52 <= fVar56) {
												fVar56 = fVar52;
											}
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Match_MatchUi.AccentLines(pUVar43,0.42000002,fVar56 * 0.5 + 0.03,0.09,0xfd6);
											uVar36 = (pWVar22.titleColor).b;
											uVar11 = (pWVar22.titleColor).r;
											uVar12 = (pWVar22.titleColor).g;
											color_00.g = (float)uVar12;
											color_00.r = (float)uVar11;
											box_00.x = this.width + -0.14;
											color_00.b = (float)uVar36;
											color_00.a = (pWVar22.titleColor).a;
											box_00.y = 0.055;
											pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Status", (UnityEngine_Vector3_o)(ZEXT412(0x3ea8f5c2) << 0x20),box_00,pWVar22.causeSize,pWVar22.causeSize * 0.6,color_00,0x202,true,0);
											ppTVar46 = &this.status;
											*ppTVar46 = pTVar27;
											func_0x026009b8(ppTVar46,pTVar27);
											if (*ppTVar46 != null) {
												TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
												uVar37 = (pWVar22.subColor).b;
												uVar13 = (pWVar22.subColor).r;
												uVar14 = (pWVar22.subColor).g;
												color_01.g = (float)uVar14;
												color_01.r = (float)uVar13;
												box_01.x = this.width + -0.14;
												color_01.b = (float)uVar37;
												color_01.a = (pWVar22.subColor).a;
												box_01.y = 0.04;
												pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Sub", (UnityEngine_Vector3_o)(ZEXT412(0x3e8e5604) << 0x20), box_01,pWVar22.footerSize,pWVar22.footerSize * 0.7, color_01,0x202,false,0);
												ppTVar46 = &this.sub;
												*ppTVar46 = pTVar27;
												func_0x026009b8(ppTVar46,pTVar27);
												if (*ppTVar46 != null) {
													TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
													fVar52 = this.width;
													fVar56 = fVar52 + -0.14;
													fVar58 = fVar56 + -0.06;
													auStack_c0._4_4_ = (0.056 / fVar58) * 100.0;
													if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													method_00 = System_Globalization_CultureInfo.get_InvariantCulture();
													pSVar24 = System_Single.ToString(__this_04,(auStack_c0 + 4), "F1", method_00);
													pSVar24 = System_String.Concat("<pos=",pSVar24,"%>");
													this.posName = pSVar24;
													func_0x026009b8();
													pUVar43 = this.root;
													fVar57 = pWVar22.footerSize;
													UVar59 = Wardraft_Match_MatchUi.get_Dim();
													box_02.y = 0.035;
													box_02.x = fVar58;
													pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,"Header", (UnityEngine_Vector3_o)ZEXT812(0x3e5f3b643cf5c28f), box_02,fVar57 * 0.9,0.0,UVar59,0x201,false,0);
													ppTVar46 = &this.header;
													*ppTVar46 = pTVar27;
													func_0x026009b8(ppTVar46,pTVar27);
													if (*ppTVar46 != null) {
														TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
														pUVar43 = *ppUVar48;
														mat = pWVar22.uiMaterial;
														if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														__this_00 = Wardraft_Combat_FrostUi.Part(pUVar43,"Divider",mat,0xfd4,&pUStack_a8);
														uVar2 = (pWVar22.subColor).r;
														uVar3 = (pWVar22.subColor).g;
														color_03.g = (float)uVar3;
														color_03.r = (float)uVar2;
														color_03.b = (pWVar22.subColor).b;
														color_03.a = 0.35;
														Wardraft_Combat_FrostUi.Line(pUStack_a8,fVar56,0.0016,color_03,true,true);
														if ((__this_00 != null) && (pUVar43 = UnityEngine_Component.get_transform(__this_00), pUVar43 != null)) {
															UnityEngine_Transform.set_localPosition(pUVar43,(UnityEngine_Vector3_o)(ZEXT412(0x3e4ac084) << 0x20));
															uVar4 = (pWVar23.gold).r;
															uVar5 = (pWVar23.gold).g;
															c.g = (float)uVar5;
															c.r = (float)uVar4;
															fVar57 = (pWVar23.gold).b;
															pMVar33 = extraout_x1_00;
															if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar33 = extraout_x1_01;
															}
															c.a = 0.12;
															c.b = fVar57;
															pUVar29 = Wardraft_Match_MatchBoard.Flat("PlateGold",fVar56,0.029,c,pMVar33);
															this.plateGold = pUVar29;
															func_0x026009b8();
															c_00.b = 1.0;
															c_00.a = 0.06;
															c_00.r = 1.0;
															c_00.g = 1.0;
															pUVar29 = Wardraft_Match_MatchBoard.Flat("PlateMe",fVar56,0.029,c_00,method_01);
															this.plateMe = pUVar29;
															func_0x026009b8();
															UVar59 = Wardraft_Match_MatchUi.get_Accent();
															pUVar29 = Wardraft_Match_MatchBoard.Flat("Me",0.004,0.022,UVar59,method_02);
															__this_01 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
															UnityEngine_Mesh.ctor(__this_01);
															if (__this_01 != null) {
																fVar56 = fVar52 * -0.5 + 0.07;
																UnityEngine_Object.set_name(__this_01,"CheckBox");
																pUVar1 = &pWVar22.subColor;
																uVar6 = pUVar1.r;
																uVar7 = pUVar1.g;
																bottom.g = (float)uVar7;
																bottom.r = (float)uVar6;
																bottom.b = (pWVar22.subColor).b;
																uVar17 = pUVar1.r;
																uVar18 = pUVar1.g;
																uVar19 = pUVar1.b;
																top.b = (float)uVar19;
																top.g = (float)uVar18;
																top.r = (float)uVar17;
																top.a = 0.7;
																bottom.a = 0.55;
																Wardraft_Combat_FrostUi.RoundedBorder(__this_01,0.02,0.02,0.003,0.0022, bottom,top,6);
																auStack_c0 = (undefined1  [8])((ulong)auStack_c0 & 0xffffffff00000000);
																uVar39 = 0;
																do {
																	pUVar50 = this.rowPlate;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowPlate",pSVar24);
																	pUVar47 = this.plateMe;
																	if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
																	}
																	fVar52 = (float)(int)uVar39 * -0.0318 + 0.16999999;
																	auVar8._4_8_ = 0;
																	auVar8._0_4_ = fVar52;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47, (UnityEngine_Vector3_o)(auVar8 << 0x20),0xfd4);
																	if (pUVar50 == null) goto LAB_027d9d30;
																	if ((uint)pUVar50.Length <= uVar39) goto LAB_027d9d34;
																	pUVar50[(int)uVar39] = pUVar30;
																	func_0x026009b8();
																	pUVar41 = this.rowMe;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowMe",pSVar24);
																	local.x = this.width * -0.5 + 0.045;
																	local.y = fVar52;
																	local.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar29,local,0xfd6);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar41 = this.rowBox;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowBox",pSVar24);
																	local_00.y = fVar52;
																	local_00.x = fVar56 + 0.012;
																	local_00.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,__this_01,local_00,0xfd6);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar41 = this.rowCheck;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowCheck",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.get_Check();
																	local_01.y = fVar52 + 0.002;
																	local_01.x = fVar56 + 0.014;
																	local_01.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_01,0xfd7);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar50 = this.rowMedal;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowMedal",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.MedalMesh(1);
																	local_02.y = fVar52;
																	local_02.x = fVar56 + 0.092;
																	local_02.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_02,0xfd6);
																	if (pUVar50 == null) goto LAB_027d9d30;
																	if ((uint)pUVar50.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar50[lVar28] = pUVar30;
																	func_0x026009b8();
																	pUVar41 = this.rowRing;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowRing",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.get_MedalRing();
																	local_03.y = fVar52;
																	local_03.x = fVar56 + 0.012;
																	local_03.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_03,0xfd7);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pTVar42 = this.rowText;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("Row",pSVar24);
																	uVar38 = (pWVar22.titleColor).b;
																	uVar15 = (pWVar22.titleColor).r;
																	uVar16 = (pWVar22.titleColor).g;
																	color_02.g = (float)uVar16;
																	color_02.r = (float)uVar15;
																	pMVar33 = 0x201;
																	color_02.b = (float)uVar38;
																	color_02.a = (pWVar22.titleColor).a;
																	local_04.y = fVar52;
																	local_04.x = 0.03;
																	local_04.z = 0.0;
																	box_03.y = 0.03;
																	box_03.x = fVar58;
																	pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,pSVar24,local_04,box_03, pWVar22.causeSize * 0.72, pWVar22.causeSize * 0.5,color_02,0x201,false,0);
																	if (pTVar42 == null) goto LAB_027d9d30;
																	if ((uint)pTVar42.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pTVar42[lVar28] = pTVar27;
																	func_0x026009b8(pTVar42.m_Items + lVar28,pTVar27);
																	uVar39 = auStack_c0._0_4_ + 1;
																	auStack_c0._0_4_ = uVar39;
																} while ((int)uVar39 < 0x10);
																Wardraft_Match_MatchBoard.ClearRows(this,0,pMVar33);
																uStack_c4 = 0;
																pWVar49 = this.buttons;
																do {
																	uVar39 = uStack_c4;
																	pUVar43 = *ppUVar48;
																	pSVar24 = System_Int32.ToString((int)&uStack_c4);
																	pSVar24 = System_String.Concat("Button",pSVar24);
																	fVar56 = pWVar22.causeSize;
																	__this_02 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																	Wardraft_Match_UiButton.ctor(__this_02,pUVar43,pSVar24, (UnityEngine_Vector2_o)0x3d8f5c293e99999a,fVar56 * 0.9, 0xfd5);
																	if (pWVar49 == null) goto LAB_027d9d30;
																	if ((uint)pWVar49.Length <= uVar39) goto LAB_027d9d34;
																	pWVar49[(int)uVar39] = __this_02;
																	func_0x026009b8(pWVar49.m_Items + (int)uVar39,__this_02);
																	uStack_c4 = uStack_c4 + 1;
																	pWVar49 = this.buttons;
																} while ((int)uStack_c4 < 2);
																if (pWVar49 != null) {
																	if ((int)pWVar49.Length == 0) goto LAB_027d9d34;
																	if (pWVar49[0] != null) {
																		pUVar43 = pWVar49[0].Root;
																		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		pUVar29 = Wardraft_Match_MatchUi.get_Check();
																		pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,"Check",pUVar29, (UnityEngine_Vector3_o) ZEXT812(0x3b03126fbdf9db24),0xfd7);
																		if (pUVar30 != null) {
																			pUVar26 = UnityEngine_Component.get_gameObject(pUVar30);
																			ppUVar44 = &this.buttonCheck;
																			*ppUVar44 = pUVar26;
																			func_0x026009b8(ppUVar44,pUVar26);
																			if (*ppUVar44 != null) {
																				UnityEngine_GameObject.SetActive(*ppUVar44,false);
																				pWVar49 = this.buttons;
																				if (pWVar49 != null) {
																					if ((int)pWVar49.Length == 0) goto LAB_027d9d34;
																					if (pWVar49[0] != null)
																					{
																						pUVar43 = pWVar49[0].Root;
																						if ((Wardraft_Match_MatchBoard_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						if (pUVar43 != null) {
																							UnityEngine_Transform.set_localPosition(pUVar43,(UnityEngine_Vector3_o) (ZEXT412(0xbecf5c29) << 0x20));
																							pWVar49 = this.buttons;
																							if (pWVar49 != null) {
																								if ((uint)pWVar49.Length < 2) goto LAB_027d9d34;
																								if (pWVar49[1] != null) {
																									Wardraft_Match_UiButton.Show(pWVar49[1],false);
																									fVar56 = this.width;
																									pUVar43 = this.root;
																									fVar52 = pWVar22.footerSize;
																									UVar59 = Wardraft_Match_MatchUi.get_Dim();
																									box_04.y = 0.035;
																									box_04.x = fVar56 + -0.2;
																									pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,"Footer", (UnityEngine_Vector3_o) (ZEXT412(0xbef0a3d7) << 0x20), box_04,fVar52 * 0.9, fVar52 * 0.6,UVar59,0x202,false,0);
																									ppTVar46 = &this.footer;
																									*ppTVar46 = pTVar27;
																									func_0x026009b8(ppTVar46,pTVar27);
																									if (*ppTVar46 != null) {
																										TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
																										if ((*ppUVar48 != null) && (pUVar26 = UnityEngine_Component.get_gameObject(*ppUVar48), pUVar26 != null)) {
																											UnityEngine_GameObject.SetActive(pUVar26,false);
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
									goto LAB_027d9d30;
								}
							}
		LAB_027d9d34:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_027d9d30:
		ThrowNullReferenceException();
	}

	public void PlaceInFront(Vector3 eye, float yaw)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Quaternion_o rotation;

		pUVar4 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar2) {
			Wardraft_Match_MatchBoard.Build(this,method_00);
		}
		auVar1._4_8_ = 0;
		auVar1._0_4_ = yaw * 0.017453292;
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
		UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
		pUVar4 = this.root;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar3 != null) {
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if ((pWVar3 != null) && (pUVar4 != null)) {
				if (pcRam0000000005e1b380 == (code *)0x0) {
					pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Show(bool on, bool resultsMode)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		UnityEngine_Color_o *pUVar11;
		UnityEngine_Color_o *pUVar12;
		UnityEngine_Color_o *pUVar13;
		undefined4 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		bool bVar17;
		bool bVar18;
		int iVar19;
		int iVar20;
		UnityEngine_GameObject_o *pUVar21;
		VirtualInvokeData *pVVar22;
		long *plVar23;
		undefined8 *puVar24;
		Wardraft_Match_RosterEntry_o *pWVar25;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar26;
		Wardraft_Match_DeathmatchSettings_o *pWVar27;
		System_String_o *pSVar28;
		Wardraft_Match_UiButton_o *pWVar29;
		System_Text_StringBuilder_o *pSVar30;
		Wardraft_Combat_DeathScreenSettings_o *pWVar31;
		Wardraft_Match_MatchDirector_c *pWVar32;
		System_String_o *value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *pMVar33;
		UnityEngine_Mesh_o *pUVar34;
		int iVar35;
		MethodInfo *in_x7;
		char cVar36;
		uint uVar37;
		System_Collections_Generic_List_RosterEntry__c *pSVar38;
		long lVar39;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar40;
		TMPro_TextMeshPro_c *pTVar41;
		Wardraft_Match_UiButton_array *pWVar42;
		Wardraft_Match_MatchBoard_StaticFields *pWVar43;
		TMPro_TextMeshPro_array *pTVar44;
		System_String_array *pSVar45;
		uint uVar46;
		ulong uVar47;
		System_String_o **ppSVar48;
		ulong uVar49;
		int *piVar50;
		Wardraft_Match_MatchDirector_o *__this_00;
		uint uVar51;
		UnityEngine_Transform_o *pUVar52;
		System_Collections_Generic_List_RosterEntry__o *pSVar53;
		TMPro_TextMeshPro_o *pTVar54;
		float fVar55;
		undefined4 uVar56;
		float fVar57;
		float fVar58;
		undefined4 uVar60;
		float fVar61;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o UVar62;
		undefined1 auStack_d0 [16];
		undefined1 auStack_c0 [16];
		undefined8 uStack_b0;
		undefined1 auStack_a8 [16];
		undefined8 uStack_98;
		ulong uStack_90;
		System_Nullable_Color__o SStack_88;
		uint auStack_74 [5];
		ulong uVar59;

		pUVar52 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar17 = UnityEngine_Object.op_Equality(pUVar52,null);
		if (bVar17) {
			Wardraft_Match_MatchBoard.Build(this,method_00);
		}
		if ((this.root == null) || (pUVar21 = UnityEngine_Component.get_gameObject(this.root), pUVar21 == null)) {
		LAB_027da064:
			ThrowNullReferenceException();
		}
		bVar17 = UnityEngine_GameObject.get_activeSelf(pUVar21);
		if (bVar17 != on) {
			if ((this.root == null) || (pUVar21 = UnityEngine_Component.get_gameObject(this.root), pUVar21 == null)) goto LAB_027da064;
			UnityEngine_GameObject.SetActive(pUVar21,on);
		}
		if (this.results != resultsMode) {
			this.results = resultsMode;
			this.shownSig = -0x80000000;
		}
		if (!on) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar17 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar17) {
			return;
		}
		if (__this_00 != null) {
			iVar20 = __this_00._PhaseEndMs_k__BackingField;
			if (iVar20 == 0) {
				fVar55 = -NAN;
			}
			else {
				iVar19 = Wardraft_Match_MatchNet.get_NowMs();
				fVar61 = (float)(iVar20 - iVar19) / 1000.0;
				if (fVar61 <= 0.0) {
					fVar61 = 0.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar55 = -0.0;
				if ((float)(int)fVar61 != INFINITY) {
					fVar55 = (float)(int)fVar61;
				}
			}
			if ((this.results == false) && (__this_00._Phase_k__BackingField == 0)) {
				fVar61 = UnityEngine_Time.get_unscaledTime();
				uVar51 = 0;
				if (fVar61 * 2.5 != INFINITY) {
					uVar51 = (int)(fVar61 * 2.5) & 3;
				}
			}
			else {
				uVar51 = 0;
			}
			if ((__this_00.Roster != null) && (pSVar53 = __this_00.Roster.entries, pSVar53 != null)) {
				pSVar38 = pSVar53.klass;
				uVar2._0_1_ = (pSVar38._2).rank;
				uVar2._1_1_ = (pSVar38._2).minimumAlignment;
				uVar47 = (ulong)uVar2;
				if (uVar47 != 0) {
					piVar50 = &((pSVar38._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar22 = &(pSVar38.vtable)._0_Equals + *piVar50;
							goto LAB_027da268;
						}
						uVar47 = uVar47 - 1;
						piVar50 = piVar50 + 4;
					} while (uVar47 != 0);
				}
				pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar53,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027da268:
				plVar23 = (long *)(*pVVar22.methodPtr)(pSVar53,pVVar22.method);
				iVar20 = 0;
				do {
					lVar39 = *plVar23;
					uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
					if (uVar47 != 0) {
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar50 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
								goto LAB_027da2dc;
							}
							uVar47 = uVar47 - 1;
							piVar50 = piVar50 + 4;
						} while (uVar47 != 0);
					}
					puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027da2dc:
					uVar47 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					if ((uVar47 & 1) == 0) {
						if (plVar23 == (long *)0x0) goto LAB_027da3d4;
						lVar39 = *plVar23;
						uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
						if (uVar47 == 0) goto LAB_027da3ac;
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						goto LAB_027da394;
					}
					lVar39 = *plVar23;
					uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
					if (uVar47 != 0) {
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar50 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
								goto LAB_027da338;
							}
							uVar47 = uVar47 - 1;
							piVar50 = piVar50 + 4;
						} while (uVar47 != 0);
					}
					puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027da338:
					pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					bVar17 = Wardraft_Match_RosterEntry.get_Connected(pWVar25);
					if (bVar17) {
						iVar20 = iVar20 + (uint)pWVar25.ready;
					}
				} while( true );
			}
		}
		LAB_027da554:
		ThrowNullReferenceException();
		while( true ) {
			uVar47 = uVar47 - 1;
			piVar50 = piVar50 + 4;
			if (uVar47 == 0) break;
		LAB_027dc338:
			if (*(System_IDisposable_c **)(piVar50 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
				goto LAB_027dc36c;
			}
		}
		LAB_027dc350:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_027dc36c:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_027dc378:
		pTVar54 = this.status;
		bVar1 = __this_00._Phase_k__BackingField & 0xfe;
		auStack_d0[0xc] = bVar1 != 2;
		auStack_d0._13_3_ = 0;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar31 = Wardraft_Combat_DeathScreenSettings.Get();
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if ((pWVar31 == null) || (pTVar54 == null)) goto LAB_027dce58;
		uVar49 = (ulong)(uint)(pWVar31.titleColor).a;
		uVar47 = (ulong)(uint)(pWVar31.titleColor).g;
		(*(pTVar54.klass.vtable)._23_set_color.methodPtr) ((pWVar31.titleColor).r,uVar47,(pWVar31.titleColor).b,uVar49,pTVar54, (pTVar54.klass.vtable)._23_set_color.method);
		uVar60 = (undefined4)(uVar49 >> 0x20);
		uVar56 = (undefined4)(uVar47 >> 0x20);
		uVar14 = auStack_d0._8_4_;
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (__this_00._Phase_k__BackingField == 1) {
			pTVar54 = this.status;
			if (pTVar54 == null) goto LAB_027dce58;
			if ((int)auStack_d0._8_4_ < 4) {
				(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,"GET READY",(pTVar54.klass.vtable)._66_set_text.method);
			}
			else {
				TMPro_TMP_Text.SetText(pTVar54,"STARTING IN {0}:{1:00}", (float)((uint)auStack_d0._8_4_ / 0x3c),(float)((uint)auStack_d0._8_4_ % 0x3c));
			}
			pTVar54 = this.sub;
			pSVar28 = "{0} / {1} READY";
			uVar47 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pTVar54 == null) goto LAB_027dce58;
		LAB_027dc6a0:
			uVar56 = 0;
			TMPro_TMP_Text.SetText(pTVar54,pSVar28,(float)iVar19,(float)iVar20);
		}
		else if ((__this_00._Phase_k__BackingField & 0xfe) == 2) {
			pTVar54 = this.status;
			if (pTVar54 == null) goto LAB_027dce58;
			(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,"MATCH IN PROGRESS",(pTVar54.klass.vtable)._66_set_text.method);
			pTVar54 = this.sub;
			uVar47 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pTVar54 == null) goto LAB_027dce58;
			if (__this_00._Phase_k__BackingField == 2) {
				iVar19 = (int)uVar14 / 0x3c;
				iVar20 = (int)uVar14 % 0x3c;
				pSVar28 = "ENDS IN {0}:{1:00}";
				goto LAB_027dc6a0;
			}
			(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,"ENDING",(pTVar54.klass.vtable)._66_set_text.method);
		}
		else {
			pWVar32 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar32 = func_0x02600b6c();
			}
			bVar17 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar32);
			if ((bVar17) && (__this_00._PhaseEndMs_k__BackingField != 0)) {
				pTVar54 = this.status;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar47 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pTVar54 == null) goto LAB_027dce58;
				uVar56 = 0;
				TMPro_TMP_Text.SetText(pTVar54,"WAITING FOR PLAYERS {0}/{1}",(float)iVar20, (float)Wardraft_Match_MatchDirector.Capacity);
				fVar55 = Wardraft_Match_MatchDirector.get_LobbyElapsed(__this_00,method_05);
				iVar35 = Wardraft_Match_MatchDirector.Capacity;
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar28 = Wardraft_Match_DzPubLobby.BlockedReason(fVar55,iVar20,iVar35);
				uVar47 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pSVar28 == null) goto LAB_027dce58;
				uVar51 = auStack_d0._8_4_ & ((int)auStack_d0._8_4_ >> 0x1f ^ 0xffffffffU);
				if (pSVar28._stringLength < 1) {
					if (this.sub == null) goto LAB_027dce58;
					uVar56 = 0;
					uVar60 = 0;
					TMPro_TMP_Text.SetText(this.sub,"STARTS IN {0}:{1:00}  -  {2} / {3} READY",(float)(uVar51 / 0x3c), (float)(uVar51 % 0x3c),(float)iVar19,(float)iVar20);
				}
				else {
					if ((((this.sb == null) || (pSVar30 = System_Text_StringBuilder.Clear(this.sb), uVar47 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar30 == null)) || (pSVar30 = System_Text_StringBuilder.Append(pSVar30,"STARTS IN "), uVar47 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar30 == null)) || (pSVar30 = System_Text_StringBuilder.Append(pSVar30,uVar51 / 0x3c), uVar47 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar30 == null)) goto LAB_027dce58;
					pSVar30 = System_Text_StringBuilder.Append(pSVar30,0x3a);
					auStack_74[0] = uVar51 % 0x3c;
					value = System_Int32.ToString((int)auStack_74,"00");
					uVar47 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (((pSVar30 == null) || (pSVar30 = System_Text_StringBuilder.Append(pSVar30,value), uVar47 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar30 == null)) || (pSVar30 = System_Text_StringBuilder.Append(pSVar30,"  -  "), uVar47 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar30 == null)) goto LAB_027dce58;
					System_Text_StringBuilder.Append(pSVar30,pSVar28);
					uVar47 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (this.sub == null) goto LAB_027dce58;
					TMPro_TMP_Text.SetText(this.sub,this.sb);
				}
			}
			else {
				pTVar54 = this.status;
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar45 = Wardraft_Match_MatchBoard.Waiting;
				uVar47 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pSVar45 == null) goto LAB_027dce58;
				if ((uint)pSVar45.Length <= uVar51) goto LAB_027dce5c;
				if (pTVar54 == null) goto LAB_027dce58;
				(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,pSVar45[(int)uVar51],(pTVar54.klass.vtable)._66_set_text.method);
				pTVar54 = this.sub;
				ppSVar48 = &"";
				if (iVar20 < 2) {
					pWVar32 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar32 = func_0x02600b6c();
					}
					bVar17 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar32);
					if (!bVar17) {
						ppSVar48 = &"READY UP TO PLAY SOLO";
					}
				}
				uVar47 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pTVar54 == null) goto LAB_027dce58;
				(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,*ppSVar48,(pTVar54.klass.vtable)._66_set_text.method);
			}
		}
		pTVar54 = this.header;
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pTVar54 == null) goto LAB_027dce58;
		ppSVar48 = &"PLAYER<pos=76%>STATUS";
		if (bVar1 != 2) {
			ppSVar48 = &"PLAYER<pos=76%>READY";
		}
		(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,*ppSVar48,(pTVar54.klass.vtable)._66_set_text.method);
		pWVar42 = this.buttons;
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar42 == null) goto LAB_027dce58;
		if ((int)pWVar42.Length == 0) goto LAB_027dce5c;
		if (pWVar42[0] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar42[0],SUB81(auStack_d0._8_8_,4));
		pWVar42 = this.buttons;
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar42 == null) goto LAB_027dce58;
		if ((uint)pWVar42.Length < 2) goto LAB_027dce5c;
		if (pWVar42[1] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar42[1],false);
		if (bVar1 == 2) {
		LAB_027dc800:
			bVar17 = false;
		LAB_027dc82c:
			bVar18 = true;
		}
		else {
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_06);
			if (bVar17) {
				pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_07);
				if (pWVar25 == null) goto LAB_027dc800;
				bVar17 = pWVar25.ready != false;
				goto LAB_027dc82c;
			}
			bVar18 = false;
			bVar17 = false;
		}
		pWVar42 = this.buttons;
		uVar47 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar42 == null) goto LAB_027dce58;
		if ((int)pWVar42.Length == 0) goto LAB_027dce5c;
		pWVar29 = pWVar42[0];
		if (bVar18) {
			if (bVar17) {
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar43 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
				fVar55 = (pWVar43.LeaveRed).r;
				fVar61 = (pWVar43.LeaveRed).g;
				fVar57 = (pWVar43.LeaveRed).b;
				fVar58 = (pWVar43.LeaveRed).a;
				goto LAB_027dc8ac;
			}
			uStack_90 = 0;
			SStack_88.hasValue = false;
			SStack_88._1_3_ = 0;
			SStack_88.value.r = 0.0;
			SStack_88.value._4_8_ = SStack_88.value._4_8_ & 0xffffffff00000000;
			uVar16 = SStack_88._0_8_;
			uVar49 = uStack_90;
		}
		else {
			if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar43 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			fVar55 = (pWVar43.GreyedTint).r;
			fVar61 = (pWVar43.GreyedTint).g;
			fVar57 = (pWVar43.GreyedTint).b;
			fVar58 = (pWVar43.GreyedTint).a;
		LAB_027dc8ac:
			auStack_a8._0_8_ = 0;
			auStack_a8[8] = false;
			auStack_a8._9_3_ = 0;
			auStack_a8._12_4_ = 0.0;
			uStack_98 = (ulong)uStack_98._4_4_ << 0x20;
			UVar62.g = fVar61;
			UVar62.r = fVar55;
			UVar62.a = fVar58;
			UVar62.b = fVar57;
			uVar60 = 0;
			uVar56 = 0;
			System_Nullable<Color>.ctor(auStack_a8,UVar62, Method_System_Nullable<Color>__ctor__);
			SStack_88.value.g = (float)uStack_98;
			uVar16 = auStack_a8._8_8_;
			uVar49 = auStack_a8._0_8_;
			uVar47 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
		}
		auStack_c0._0_8_ = uVar49;
		auStack_c0._8_8_ = uVar16;
		uStack_90 = auStack_c0._0_8_;
		SStack_88._0_8_ = auStack_c0._8_8_;
		if (pWVar29 != null) {
			uVar47 = uStack_b0 >> 0x20;
			uStack_b0 = CONCAT44((int)uVar47,SStack_88.value.g);
			Wardraft_Match_UiButton.SetTint(pWVar29,auStack_c0);
			pWVar42 = this.buttons;
			uVar47 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pWVar42 != null) {
				if ((int)pWVar42.Length == 0) goto LAB_027dce5c;
				if (pWVar42[0] != null) {
					pTVar54 = pWVar42[0].Label;
					if (bVar18) {
						if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar31 = Wardraft_Combat_DeathScreenSettings.Get();
						uVar47 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if (pWVar31 == null) goto LAB_027dce58;
						fVar55 = (pWVar31.titleColor).r;
						uVar49 = (ulong)(uint)(pWVar31.titleColor).g;
						fVar61 = (pWVar31.titleColor).b;
						uVar59 = (ulong)(uint)(pWVar31.titleColor).a;
					}
					else {
						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar62 = Wardraft_Match_MatchUi.get_Dim();
						uVar59 = CONCAT44(uVar60,UVar62.a);
						fVar61 = UVar62.b;
						uVar49 = CONCAT44(uVar56,UVar62.g);
						fVar55 = UVar62.r;
					}
					uVar47 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (pTVar54 != null) {
						(*(pTVar54.klass.vtable)._23_set_color.methodPtr) (fVar55,uVar49,fVar61,uVar59,pTVar54, (pTVar54.klass.vtable)._23_set_color.method);
						uVar47 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if (bVar1 == 2) {
							pTVar54 = this.footer;
							if (pTVar54 == null) goto LAB_027dce58;
							pMVar33 = (pTVar54.klass.vtable)._66_set_text.method;
							(*(pTVar54.klass.vtable)._66_set_text.methodPtr)(pTVar54,"YOU'LL JOIN THE NEXT MATCH");
						}
						else {
							pWVar42 = this.buttons;
							if (pWVar42 == null) goto LAB_027dce58;
							if ((int)pWVar42.Length == 0) {
		LAB_027dce5c:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar42[0] == null) goto LAB_027dce58;
							pUVar52 = pWVar42[0].Root;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar47 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pUVar52 == null) goto LAB_027dce58;
							UnityEngine_Transform.set_localPosition(pUVar52,(UnityEngine_Vector3_o)(ZEXT412(0xbecf5c29) << 0x20));
							pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_08);
							if (pWVar25 == null) {
								bVar17 = false;
							}
							else {
								bVar17 = pWVar25.ready != false;
							}
							pWVar42 = this.buttons;
							uVar47 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pWVar42 == null) goto LAB_027dce58;
							if ((int)pWVar42.Length == 0) goto LAB_027dce5c;
							if ((pWVar42[0] == null) || (pTVar54 = pWVar42[0].Label, pTVar54 == null)) goto LAB_027dce58;
							ppSVar48 = &"UNREADY";
							if (!bVar17) {
								ppSVar48 = &"READY UP";
							}
							pMVar33 = (pTVar54.klass.vtable)._66_set_text.method;
							(*(pTVar54.klass.vtable)._66_set_text.methodPtr)(pTVar54,*ppSVar48);
							pUVar21 = this.buttonCheck;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchBoard.SetActive(pUVar21,false,pMVar33);
							pTVar54 = this.footer;
							uVar47 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pTVar54 == null) goto LAB_027dce58;
							ppSVar48 = &"PRESS AGAIN TO CANCEL";
							if (!bVar17) {
								ppSVar48 = &"POINT + TRIGGER";
							}
							if (!bVar18) {
								ppSVar48 = &"READY IS NOT AVAILABLE YET";
							}
							pMVar33 = (pTVar54.klass.vtable)._66_set_text.method;
							(*(pTVar54.klass.vtable)._66_set_text.methodPtr)(pTVar54,*ppSVar48);
						}
						uVar47 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if ((__this_00.Roster != null) && (pSVar53 = __this_00.Roster.entries, pSVar53 != null)) {
							pSVar38 = pSVar53.klass;
							uVar10._0_1_ = (pSVar38._2).rank;
							uVar10._1_1_ = (pSVar38._2).minimumAlignment;
							uVar47 = (ulong)uVar10;
							if (uVar47 != 0) {
								piVar50 = &((pSVar38._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
										pVVar22 = &(pSVar38.vtable)._0_Equals + *piVar50;
										goto LAB_027dcb44;
									}
									uVar47 = uVar47 - 1;
									piVar50 = piVar50 + 4;
								} while (uVar47 != 0);
							}
							pMVar33 = 0x0;
							pVVar22 = (VirtualInvokeData *)func_0x025e35b8(pSVar53);
		LAB_027dcb44:
							plVar23 = (long *)(*pVVar22.methodPtr)(pSVar53,pVVar22.method);
							uVar47 = 0;
							do {
								lVar39 = *plVar23;
								uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
								if (uVar49 != 0) {
									piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar50 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
											goto LAB_027dcba8;
										}
										uVar49 = uVar49 - 1;
										piVar50 = piVar50 + 4;
									} while (uVar49 != 0);
								}
								pMVar33 = 0x0;
								puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027dcba8:
								uVar49 = (*(code *)*puVar24)(plVar23,puVar24[1]);
								if ((uVar49 & 1) == 0) {
									if (plVar23 == (long *)0x0) goto LAB_027dcdc8;
									lVar39 = *plVar23;
									uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
									if (uVar49 == 0) goto LAB_027dcda0;
									piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
									goto LAB_027dcd88;
								}
								lVar39 = *plVar23;
								uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
								if (uVar49 != 0) {
									piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar50 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
											puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
											goto LAB_027dcc04;
										}
										uVar49 = uVar49 - 1;
										piVar50 = piVar50 + 4;
									} while (uVar49 != 0);
								}
								pMVar33 = 0x0;
								puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027dcc04:
								pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
								if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar25);
								if ((uVar47 < 0x10) && (bVar17)) {
									iVar20 = pWVar25.uid;
									iVar19 = __this_00._LocalUid_k__BackingField;
									System_Text_StringBuilder.Clear(this.sb);
									Wardraft_Match_MatchBoard.AppendName(this,pWVar25,pMVar33);
									System_Text_StringBuilder.Append(this.sb,"<pos=76%>");
									pSVar30 = this.sb;
									if (bVar1 == 2) {
										lVar39 = 0xd0;
										if (pWVar25.inMatch != false) {
											lVar39 = 200;
										}
										System_Text_StringBuilder.Append(pSVar30,*(System_String_o **)((long)&this.klass + lVar39));
									}
									else {
										lVar39 = 0xe0;
										if (pWVar25.ready != false) {
											lVar39 = 0xd8;
										}
										System_Text_StringBuilder.Append(pSVar30,*(System_String_o **)((long)&this.klass + lVar39));
									}
									if (iVar20 == iVar19) {
										pUVar34 = this.plateMe;
									}
									else {
										pUVar34 = 0x0;
									}
									if (bVar1 == 2) {
										cVar36 = '\0';
									}
									else {
										cVar36 = pWVar25.ready;
									}
									Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar47,pUVar34,iVar20 == iVar19,0,SUB81(auStack_d0._8_8_,4), cVar36 != '\0',in_x7);
									pTVar44 = this.rowText;
									pMVar33 = 0x0;
									TMPro_TMP_Text.SetText(pTVar44[uVar47],this.sb);
									uVar47 = uVar47 + 1;
								}
							} while( true );
						}
					}
				}
			}
		}
		goto LAB_027dce58;
		while( true ) {
			uVar47 = uVar47 - 1;
			piVar50 = piVar50 + 4;
			if (uVar47 == 0) break;
		LAB_027db8c4:
			if (*(System_IDisposable_c **)(piVar50 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
				goto LAB_027db8f8;
			}
		}
		LAB_027db8dc:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_027db8f8:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_027db904:
		if (this.footer != null) {
			pMVar33 = 0x0;
			TMPro_TMP_Text.SetText(this.footer,"NEXT ROUND IN {0}  -  {1} / {2} READY", (float)(int)((uint)fVar55 & ((int)fVar55 >> 0x1f ^ 0xffffffffU)),(float)iVar19, (float)iVar20);
			pSVar40 = pSVar26.klass;
			uVar8._0_1_ = (pSVar40._2).rank;
			uVar8._1_1_ = (pSVar40._2).minimumAlignment;
			uVar47 = (ulong)uVar8;
			if (uVar47 != 0) {
				piVar50 = &((pSVar40._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar40.vtable + *piVar50;
						goto LAB_027db984;
					}
					uVar47 = uVar47 - 1;
					piVar50 = piVar50 + 4;
				} while (uVar47 != 0);
			}
			pMVar33 = 0x0;
			pVVar22 = (VirtualInvokeData *)func_0x025e35b8(pSVar26);
		LAB_027db984:
			plVar23 = (long *)(*pVVar22.methodPtr)(pSVar26,pVVar22.method);
			uVar47 = 0;
			do {
				lVar39 = *plVar23;
				uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
				if (uVar49 != 0) {
					piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar50 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
							goto LAB_027db9e8;
						}
						uVar49 = uVar49 - 1;
						piVar50 = piVar50 + 4;
					} while (uVar49 != 0);
				}
				pMVar33 = 0x0;
				puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027db9e8:
				uVar49 = (*(code *)*puVar24)(plVar23,puVar24[1]);
				if ((uVar49 & 1) == 0) {
		LAB_027dbc80:
					if (plVar23 == (long *)0x0) goto LAB_027dbcec;
					lVar39 = *plVar23;
					uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
					if (uVar49 == 0) goto LAB_027dbcc4;
					piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
					goto LAB_027dbcac;
				}
				lVar39 = *plVar23;
				uVar49 = (ulong)*(ushort *)(lVar39 + 0x12e);
				if (uVar49 != 0) {
					piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar50 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
							goto LAB_027dba44;
						}
						uVar49 = uVar49 - 1;
						piVar50 = piVar50 + 4;
					} while (uVar49 != 0);
				}
				pMVar33 = 0x0;
				puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027dba44:
				pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
				if (uVar47 == 0x10) goto LAB_027dbc80;
				iVar20 = pWVar25.uid;
				iVar19 = __this_00._LocalUid_k__BackingField;
				System_Text_StringBuilder.Clear(this.sb);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar17 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar25);
				bVar18 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar25);
				if (bVar18) {
					pSVar30 = System_Text_StringBuilder.Append(this.sb,"<color=#");
					pSVar30 = System_Text_StringBuilder.Append(pSVar30,this.hexSub);
					pSVar30 = System_Text_StringBuilder.Append(pSVar30,0x3e);
					pSVar30 = System_Text_StringBuilder.Append(pSVar30,pWVar25.place);
					System_Text_StringBuilder.Append(pSVar30,"</color>");
				}
				pMVar33 = 0x0;
				System_Text_StringBuilder.Append(this.sb,this.posName);
				Wardraft_Match_MatchBoard.AppendName(this,pWVar25,pMVar33);
				pSVar30 = System_Text_StringBuilder.Append(this.sb,"<color=#");
				pSVar30 = System_Text_StringBuilder.Append(pSVar30,this.hexSub);
				pSVar30 = System_Text_StringBuilder.Append(pSVar30,"><pos=64%>");
				pSVar30 = System_Text_StringBuilder.Append(pSVar30,pWVar25.kills);
				pSVar30 = System_Text_StringBuilder.Append(pSVar30,"<pos=76%>");
				pSVar30 = System_Text_StringBuilder.Append(pSVar30,pWVar25.deaths);
				System_Text_StringBuilder.Append(pSVar30,"<pos=88%>");
				Wardraft_Match_MatchBoard.AppendKd(this,pWVar25.kills,pWVar25.deaths,method);
				System_Text_StringBuilder.Append(this.sb,"</color>");
				if ((bVar17) && (pWVar25.place == 1)) {
					pUVar34 = this.plateGold;
		LAB_027dbc24:
					iVar35 = pWVar25.place;
				}
				else {
					if (iVar20 != iVar19) {
						pUVar34 = 0x0;
						if (!bVar17) goto LAB_027dbc14;
						goto LAB_027dbc24;
					}
					pUVar34 = this.plateMe;
					if (bVar17) goto LAB_027dbc24;
		LAB_027dbc14:
					iVar35 = 0;
				}
				method = (ulong)(iVar20 == iVar19);
				Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar47,pUVar34,iVar20 == iVar19,iVar35,false,false,in_x7);
				pTVar44 = this.rowText;
				pMVar33 = 0x0;
				TMPro_TMP_Text.SetText(pTVar44[uVar47],this.sb);
				uVar47 = uVar47 + 1;
			} while( true );
		}
		goto LAB_027dbd2c;
		while( true ) {
			uVar49 = uVar49 - 1;
			piVar50 = piVar50 + 4;
			if (uVar49 == 0) break;
		LAB_027dcd88:
			if (*(System_IDisposable_c **)(piVar50 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
				goto LAB_027dcdbc;
			}
		}
		LAB_027dcda0:
		pMVar33 = 0x0;
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027dcdbc:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_027dcdc8:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar47,pMVar33);
		return;
		while( true ) {
			uVar49 = uVar49 - 1;
			piVar50 = piVar50 + 4;
			if (uVar49 == 0) break;
		LAB_027dbcac:
			if (*(System_IDisposable_c **)(piVar50 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
				goto LAB_027dbce0;
			}
		}
		LAB_027dbcc4:
		pMVar33 = 0x0;
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_027dbce0:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_027dbcec:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar47,pMVar33);
		return;
		while( true ) {
			uVar47 = uVar47 - 1;
			piVar50 = piVar50 + 4;
			if (uVar47 == 0) break;
		LAB_027da394:
			if (*(System_IDisposable_c **)(piVar50 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
				goto LAB_027da3c8;
			}
		}
		LAB_027da3ac:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_027da3c8:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_027da3d4:
		if (__this_00.Roster == null) goto LAB_027da554;
		iVar19 = Wardraft_Match_MatchRoster.get_Version(__this_00.Roster);
		bVar1 = __this_00._Phase_k__BackingField;
		pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_01);
		if (pWVar25 == null) {
			uVar37 = 0;
		}
		else {
			uVar37 = (uint)pWVar25.ready;
		}
		uVar37 = uVar37 ^ (((uint)bVar1 * 0x1f ^ iVar19 * 0x18d) * 0x11 ^ (int)fVar55 * 7) * 0xd;
		uVar46 = (uint)this.results << 1;
		pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_02);
		if (pWVar25 == null) {
			uVar37 = uVar46 ^ uVar37 ^ uVar51 << 2;
		LAB_027da480:
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_03);
			pMVar33 = extraout_x1_00;
		}
		else {
			uVar37 = uVar46 ^ uVar37 ^ uVar51 << 2;
			if (pWVar25.inMatch == false) goto LAB_027da480;
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_03);
			uVar37 = uVar37 ^ 0x40;
			pMVar33 = extraout_x1;
		}
		uVar46 = 0x100000;
		if (bVar17 == false) {
			uVar46 = 0;
		}
		uVar46 = uVar37 ^ iVar20 << 8 ^ uVar46;
		Wardraft_Match_MatchBoard.ModeTitle(this,pMVar33);
		if (uVar46 == this.shownSig) {
			return;
		}
		this.shownSig = uVar46;
		if (this.results == false) {
			auStack_74[0] = 0;
			uStack_90 = 0;
			SStack_88.hasValue = false;
			SStack_88._1_3_ = 0;
			SStack_88.value.r = 0.0;
			SStack_88.value._4_8_ = SStack_88.value._4_8_ & 0xffffffff00000000;
			uVar47 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (((__this_00 != null) && (__this_00.Roster != null)) && (pSVar53 = __this_00.Roster.entries, pSVar53 != null)) {
				pSVar38 = pSVar53.klass;
				auStack_d0._8_4_ = fVar55;
				uVar9._0_1_ = (pSVar38._2).rank;
				uVar9._1_1_ = (pSVar38._2).minimumAlignment;
				uVar47 = (ulong)uVar9;
				if (uVar47 != 0) {
					piVar50 = &((pSVar38._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar22 = &(pSVar38.vtable)._0_Equals + *piVar50;
							goto LAB_027dc1f0;
						}
						uVar47 = uVar47 - 1;
						piVar50 = piVar50 + 4;
					} while (uVar47 != 0);
				}
				pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar53,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027dc1f0:
				plVar23 = (long *)(*pVVar22.methodPtr)(pSVar53,pVVar22.method);
				iVar20 = 0;
				iVar19 = 0;
				do {
					lVar39 = *plVar23;
					uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
					if (uVar47 != 0) {
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar50 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
								goto LAB_027dc278;
							}
							uVar47 = uVar47 - 1;
							piVar50 = piVar50 + 4;
						} while (uVar47 != 0);
					}
					puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027dc278:
					uVar47 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					if ((uVar47 & 1) == 0) {
						if (plVar23 == (long *)0x0) goto LAB_027dc378;
						lVar39 = *plVar23;
						uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
						if (uVar47 == 0) goto LAB_027dc350;
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						goto LAB_027dc338;
					}
					lVar39 = *plVar23;
					uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
					if (uVar47 != 0) {
						piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar50 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
								goto LAB_027dc2d4;
							}
							uVar47 = uVar47 - 1;
							piVar50 = piVar50 + 4;
						} while (uVar47 != 0);
					}
					puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027dc2d4:
					pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar25);
					if (bVar17) {
						iVar20 = iVar20 + 1;
						iVar19 = iVar19 + (uint)pWVar25.ready;
					}
				} while( true );
			}
		LAB_027dce58:
			auStack_c0._8_8_ = uVar15;
			auStack_c0._0_8_ = uVar47;
			ThrowNullReferenceException();
		}
		if (((__this_00 == null) || (__this_00.Roster == null)) || (pSVar26 = Wardraft_Match_MatchRoster.get_Ranked(__this_00.Roster), pSVar26 == null)) goto LAB_027dbd2c;
		pSVar40 = pSVar26.klass;
		uVar3._0_1_ = (pSVar40._2).rank;
		uVar3._1_1_ = (pSVar40._2).minimumAlignment;
		uVar47 = (ulong)uVar3;
		if (uVar47 != 0) {
			piVar50 = &((pSVar40._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
					pVVar22 = pSVar40.vtable + *piVar50;
					goto LAB_027db13c;
				}
				uVar47 = uVar47 - 1;
				piVar50 = piVar50 + 4;
			} while (uVar47 != 0);
		}
		pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar26, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db13c:
		iVar20 = (*pVVar22.methodPtr)(pSVar26,pVVar22.method);
		if (iVar20 < 1) {
			pWVar25 = 0x0;
		}
		else {
			pSVar40 = pSVar26.klass;
			uVar4._0_1_ = (pSVar40._2).rank;
			uVar4._1_1_ = (pSVar40._2).minimumAlignment;
			uVar47 = (ulong)uVar4;
			if (uVar47 != 0) {
				piVar50 = &((pSVar40._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar40.vtable + *piVar50;
						goto LAB_027db1b8;
					}
					uVar47 = uVar47 - 1;
					piVar50 = piVar50 + 4;
				} while (uVar47 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar26,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db1b8:
			pWVar25 = (*pVVar22.methodPtr)(pSVar26,0,pVVar22.method);
		}
		pTVar54 = this.status;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar27 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar27 == null) || (pTVar54 == null)) goto LAB_027dbd2c;
		(*(pTVar54.klass.vtable)._23_set_color.methodPtr) ((pWVar27.gold).r,(pWVar27.gold).g,(pWVar27.gold).b,(pWVar27.gold).a,pTVar54, (pTVar54.klass.vtable)._23_set_color.method);
		if (pWVar25 == null) {
			pTVar54 = this.status;
			if (pTVar54 == null) goto LAB_027dbd2c;
			pTVar41 = pTVar54.klass;
			ppSVar48 = &"NO PLAYERS";
		LAB_027db338:
			(*(pTVar41.vtable)._66_set_text.methodPtr) (pTVar54,*ppSVar48,(pTVar41.vtable)._66_set_text.method);
			pMVar33 = extraout_x1_01;
		}
		else {
			if (pWVar25.kills < 1) {
				pTVar54 = this.status;
				if (pTVar54 == null) goto LAB_027dbd2c;
				pTVar41 = pTVar54.klass;
				ppSVar48 = &"NO TOP DRAFTER";
				goto LAB_027db338;
			}
			pSVar40 = pSVar26.klass;
			uVar5._0_1_ = (pSVar40._2).rank;
			uVar5._1_1_ = (pSVar40._2).minimumAlignment;
			uVar47 = (ulong)uVar5;
			if (uVar47 != 0) {
				piVar50 = &((pSVar40._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar40.vtable + *piVar50;
						goto LAB_027db2a4;
					}
					uVar47 = uVar47 - 1;
					piVar50 = piVar50 + 4;
				} while (uVar47 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar26, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db2a4:
			iVar20 = (*pVVar22.methodPtr)(pSVar26,pVVar22.method);
			if (1 < iVar20) {
				pSVar40 = pSVar26.klass;
				uVar6._0_1_ = (pSVar40._2).rank;
				uVar6._1_1_ = (pSVar40._2).minimumAlignment;
				uVar47 = (ulong)uVar6;
				if (uVar47 != 0) {
					piVar50 = &((pSVar40._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
							pVVar22 = pSVar40.vtable + *piVar50;
							goto LAB_027db304;
						}
						uVar47 = uVar47 - 1;
						piVar50 = piVar50 + 4;
					} while (uVar47 != 0);
				}
				pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar26, System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db304:
				lVar39 = (*pVVar22.methodPtr)(pSVar26,1,pVVar22.method);
				if (lVar39 == 0) goto LAB_027dbd2c;
				if (*(int *)(lVar39 + 0x34) == 1) {
					pTVar54 = this.status;
					if (pTVar54 == null) goto LAB_027dbd2c;
					pTVar41 = pTVar54.klass;
					ppSVar48 = &"TIE FOR TOP DRAFTER";
					goto LAB_027db338;
				}
			}
			if (this.sb == null) goto LAB_027dbd2c;
			System_Text_StringBuilder.Clear(this.sb);
			if (this.sb == null) goto LAB_027dbd2c;
			pMVar33 = 0x0;
			System_Text_StringBuilder.Append(this.sb,"TOP DRAFTER: ");
			Wardraft_Match_MatchBoard.AppendName(this,pWVar25,pMVar33);
			if (this.status == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.status,this.sb);
			pMVar33 = extraout_x1_02;
		}
		pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,pMVar33);
		if (pWVar25 == null) {
		LAB_027db3f8:
			pTVar54 = this.sub;
			if (pTVar54 == null) goto LAB_027dbd2c;
			(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,"MATCH RESULTS",(pTVar54.klass.vtable)._66_set_text.method);
		}
		else {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar17 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar25);
			if (!bVar17) goto LAB_027db3f8;
			if (this.sub == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.sub,"MATCH RESULTS  -  YOU PLACED #{0}",(float)pWVar25.place);
		}
		pTVar54 = this.header;
		pSVar28 = System_String.Concat(this.posName,"PLAYER<pos=64%>K<pos=76%>D<pos=88%>K/D");
		if (pTVar54 == null) goto LAB_027dbd2c;
		(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,pSVar28,(pTVar54.klass.vtable)._66_set_text.method);
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((int)pWVar42.Length == 0) goto LAB_027dbd70;
		pWVar29 = pWVar42[0];
		if (pWVar29 == null) goto LAB_027dbd2c;
		fVar61 = (pWVar29.Size).x;
		Wardraft_Match_UiButton.Show(pWVar29,true);
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((uint)pWVar42.Length < 2) goto LAB_027dbd70;
		if (pWVar42[1] == null) goto LAB_027dbd2c;
		Wardraft_Match_UiButton.Show(pWVar42[1],true);
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((int)pWVar42.Length == 0) goto LAB_027dbd70;
		if (pWVar42[0] == null) goto LAB_027dbd2c;
		pUVar52 = pWVar42[0].Root;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar52 == null) goto LAB_027dbd2c;
		fVar61 = fVar61 * 0.5 + 0.03;
		value_00.x = -fVar61;
		value_00.y = -0.405;
		value_00.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar52,value_00);
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((uint)pWVar42.Length < 2) goto LAB_027dbd70;
		if ((pWVar42[1] == null) || (pUVar52 = pWVar42[1].Root, pUVar52 == null)) goto LAB_027dbd2c;
		value_01.y = -0.405;
		value_01.x = fVar61;
		value_01.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar52,value_01);
		pWVar25 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_04);
		if (pWVar25 == null) {
			bVar17 = false;
		}
		else {
			bVar17 = pWVar25.ready != false;
		}
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((int)pWVar42.Length == 0) goto LAB_027dbd70;
		if ((pWVar42[0] == null) || (pTVar54 = pWVar42[0].Label, pTVar54 == null)) goto LAB_027dbd2c;
		ppSVar48 = &"UNREADY";
		if (!bVar17) {
			ppSVar48 = &"READY UP";
		}
		(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,*ppSVar48,(pTVar54.klass.vtable)._66_set_text.method);
		pWVar42 = this.buttons;
		if (pWVar42 == null) goto LAB_027dbd2c;
		if ((int)pWVar42.Length == 0) goto LAB_027dbd70;
		pWVar29 = pWVar42[0];
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (!bVar17) goto LAB_027db5f0;
		LAB_027db5d0:
			pWVar43 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			pUVar11 = &pWVar43.LeaveRed;
			pUVar12 = &pWVar43.LeaveRed;
			pUVar13 = &pWVar43.LeaveRed;
		}
		else {
			if (bVar17) goto LAB_027db5d0;
		LAB_027db5f0:
			pWVar27 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar27 == null) goto LAB_027dbd2c;
			pWVar43 = (Wardraft_Match_MatchBoard_StaticFields *)&pWVar27.readyColor;
			pUVar11 = &pWVar27.readyColor;
			pUVar12 = &pWVar27.readyColor;
			pUVar13 = &pWVar27.readyColor;
		}
		value_02.r = (pWVar43.LeaveRed).r;
		value_02.g = pUVar11.g;
		value_02.b = pUVar12.b;
		value_02.a = pUVar13.a;
		SStack_88.hasValue = false;
		SStack_88._1_3_ = 0;
		SStack_88.value.r = 0.0;
		SStack_88.value.g = 0.0;
		SStack_88.value.b = 0.0;
		SStack_88.value.a = 0.0;
		System_Nullable<Color>.ctor(&SStack_88,value_02,Method_System_Nullable<Color>__ctor__);
		if (pWVar29 != null) {
			uStack_98._0_4_ = SStack_88.value.g;
			uStack_98._4_4_ = (uint)SStack_88.value.b;
			auStack_a8[8] = SStack_88.hasValue;
			auStack_a8._9_3_ = SStack_88._1_3_;
			auStack_a8._12_4_ = SStack_88.value.r;
			uStack_90 = CONCAT44(uStack_90._4_4_,SStack_88.value.a);
			Wardraft_Match_UiButton.SetTint(pWVar29,(auStack_a8 + 8));
			pWVar42 = this.buttons;
			if (pWVar42 != null) {
				if ((uint)pWVar42.Length < 2) {
		LAB_027dbd70:
					ThrowIndexOutOfRangeException();
				}
				pWVar29 = pWVar42[1];
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_c0[8] = false;
				auStack_c0._9_3_ = 0;
				auStack_c0._12_4_ = 0.0;
				uStack_b0 = 0;
				auStack_a8._0_8_ = auStack_a8._0_8_ & 0xffffffff00000000;
				System_Nullable<Color>.ctor((auStack_c0 + 8), Wardraft_Match_MatchBoard.LeaveRed, Method_System_Nullable<Color>__ctor__);
				if (pWVar29 != null) {
					pMVar33 = 0x0;
					auStack_d0._8_8_ = uStack_b0;
					auStack_d0._0_8_ = auStack_c0._8_8_;
					auStack_c0._0_4_ = auStack_a8._0_4_;
					Wardraft_Match_UiButton.SetTint(pWVar29,auStack_d0);
					Wardraft_Match_MatchBoard.SetActive(this.buttonCheck,false,pMVar33);
					pWVar42 = this.buttons;
					if (pWVar42 != null) {
						if ((uint)pWVar42.Length < 2) goto LAB_027dbd70;
						if ((pWVar42[1] != null) && (pTVar54 = pWVar42[1].Label, pTVar54 != null)) {
							(*(pTVar54.klass.vtable)._66_set_text.methodPtr) (pTVar54,"LEAVE",(pTVar54.klass.vtable)._66_set_text.method);
							if ((__this_00.Roster != null) && (pSVar53 = __this_00.Roster.entries, pSVar53 != null)) {
								pSVar38 = pSVar53.klass;
								uVar7._0_1_ = (pSVar38._2).rank;
								uVar7._1_1_ = (pSVar38._2).minimumAlignment;
								uVar47 = (ulong)uVar7;
								if (uVar47 != 0) {
									piVar50 = &((pSVar38._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar50 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar22 = &(pSVar38.vtable)._0_Equals + *piVar50;
											goto LAB_027db784;
										}
										uVar47 = uVar47 - 1;
										piVar50 = piVar50 + 4;
									} while (uVar47 != 0);
								}
								pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar53, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027db784:
								plVar23 = (long *)(*pVVar22.methodPtr)(pSVar53,pVVar22.method);
								iVar20 = 0;
								iVar19 = 0;
								do {
									lVar39 = *plVar23;
									uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
									if (uVar47 != 0) {
										piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar50 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
												goto LAB_027db7fc;
											}
											uVar47 = uVar47 - 1;
											piVar50 = piVar50 + 4;
										} while (uVar47 != 0);
									}
									puVar24 = (undefined8 *) func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027db7fc:
									uVar47 = (*(code *)*puVar24)(plVar23,puVar24[1]);
									if ((uVar47 & 1) == 0) {
										if (plVar23 == (long *)0x0) goto LAB_027db904;
										lVar39 = *plVar23;
										uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
										if (uVar47 == 0) goto LAB_027db8dc;
										piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										goto LAB_027db8c4;
									}
									lVar39 = *plVar23;
									uVar47 = (ulong)*(ushort *)(lVar39 + 0x12e);
									if (uVar47 != 0) {
										piVar50 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar50 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar24 = (undefined8 *)(lVar39 + (long)*piVar50 * 0x10 + 0x138);
												goto LAB_027db858;
											}
											uVar47 = uVar47 - 1;
											piVar50 = piVar50 + 4;
										} while (uVar47 != 0);
									}
									puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027db858:
									pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
									if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar25);
									if (bVar17) {
										iVar20 = iVar20 + 1;
										iVar19 = iVar19 + (uint)pWVar25.ready;
									}
								} while( true );
							}
						}
					}
				}
			}
		}
		LAB_027dbd2c:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Match_UiButton_array *pWVar3;
		long lVar4;
		uint uVar5;

		bVar2 = Wardraft_Match_MatchBoard.get_Visible(this,method);
		if (!bVar2) {
			return;
		}
		pWVar3 = this.buttons;
		if (pWVar3 != null) {
			lVar4 = 4;
			do {
				uVar1 = (uint)pWVar3.Length;
				uVar5 = (int)lVar4 - 4;
				if ((int)uVar1 <= (int)uVar5) {
					return;
				}
				if (uVar1 <= uVar5) {
		LAB_027da6bc:
					ThrowIndexOutOfRangeException();
				}
				if (pWVar3[lVar4 + -4] == null) break;
				Wardraft_Match_UiButton.SetHover(pWVar3[lVar4 + -4],uVar5 == this.hovered);
				pWVar3 = this.buttons;
				if (pWVar3 == null) break;
				if ((uint)pWVar3.Length <= uVar5) goto LAB_027da6bc;
				if (pWVar3[lVar4 + -4] == null) break;
				Wardraft_Match_UiButton.Tick(pWVar3[lVar4 + -4]);
				pWVar3 = this.buttons;
				lVar4 = lVar4 + 1;
			} while (pWVar3 != null);
		}
		ThrowNullReferenceException();
	}

	public bool get_LaserVisible()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.root != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.root), pUVar3 != null)) {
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

	public void LaserHover(int button)
	{
		this.hovered = button;
		return;
	}

	public bool get_LaserSelfGated()
	{
		return false;
	}

	public bool LaserIsBack(int button)
	{
		return button == 1 && this.results != false;
	}

	public bool LaserButtonPoint(int button, out Vector3 world)
	{
		uint uVar1;
		Wardraft_Match_UiButton_array *pWVar2;
		Wardraft_Match_UiButton_o *pWVar3;
		UnityEngine_Vector3_o UVar4;

		world.z = 0.0;
		world.x = 0.0;
		world.y = 0.0;
		if (button < 0) {
			return false;
		}
		pWVar2 = this.buttons;
		if (pWVar2 != null) {
			uVar1 = (uint)pWVar2.Length;
			if ((int)uVar1 <= button) {
				return false;
			}
			pWVar3 = pWVar2[(uint)button];
			if (pWVar3 != null) {
				if (pWVar3.On == false) {
					return false;
				}
				if (pWVar3.Root != null) {
					UVar4 = UnityEngine_Transform.get_position(pWVar3.Root);
					world.x = UVar4.x;
					world.y = UVar4.y;
					world.z = UVar4.z;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool LaserRaycast(Ray ray, out Vector3 point, out int button)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		uint uVar5;
		long lVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;

		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		*button = -1;
		bVar2 = Wardraft_Match_MatchBoard.get_Visible(this,ray);
		if (!bVar2) {
			return false;
		}
		if (this.root != null) {
			UVar17 = UnityEngine_Transform.get_forward(this.root);
			fVar12 = UVar17.z;
			fVar14 = UVar17.y;
			fVar13 = UVar17.x;
			if (this.root != null) {
				UVar17 = UnityEngine_Transform.get_position(this.root);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14);
				if (fVar7 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = (pUVar3.zeroVector).x;
					fVar14 = (pUVar3.zeroVector).y;
					fVar7 = (pUVar3.zeroVector).z;
				}
				else {
					fVar13 = -fVar13 / fVar7;
					fVar14 = -fVar14 / fVar7;
					fVar7 = -fVar12 / fVar7;
				}
				fVar15 = (ray.m_Origin).z;
				fVar16 = (ray.m_Origin).x;
				fVar11 = (ray.m_Origin).y;
				fVar12 = fVar7 * (ray.m_Direction).z + fVar13 * (ray.m_Direction).x + fVar14 * (ray.m_Direction).y;
				fVar9 = ABS(fVar12);
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				fVar10 = UnityEngine_Mathf.Epsilon * 8.0;
				fVar8 = fVar9 * 1e-06;
				if (fVar9 * 1e-06 <= fVar10) {
					fVar8 = fVar10;
				}
				if ((ABS(0.0 - fVar12) < fVar8) || (fVar12 = ((UVar17.z * fVar7 + UVar17.x * fVar13 + UVar17.y * fVar14) - (fVar7 * fVar15 + fVar13 * fVar16 + fVar14 * fVar11)) / fVar12, fVar12 <= 0.0)) {
					return false;
				}
				UVar17 = UnityEngine_Ray.GetPoint(ray,fVar12);
				point.x = UVar17.x;
				point.y = UVar17.y;
				point.z = UVar17.z;
				if (this.root != null) {
					UVar17 = UnityEngine_Transform.InverseTransformPoint(this.root,UVar17);
					if (this.width * 0.5 < ABS(UVar17.x)) {
						return false;
					}
					if (0.5 < ABS(UVar17.y)) {
						return false;
					}
					pWVar4 = this.buttons;
					if (pWVar4 != null) {
						lVar6 = 0;
						do {
							uVar1 = (uint)pWVar4.Length;
							uVar5 = (uint)lVar6;
							if ((int)uVar1 <= (int)uVar5) {
								return true;
							}
							if (pWVar4[lVar6] == null) break;
							bVar2 = Wardraft_Match_UiButton.Contains(pWVar4[lVar6],UVar17);
							if (bVar2) {
								*button = uVar5;
								return true;
							}
							pWVar4 = this.buttons;
							lVar6 = lVar6 + 1;
						} while (pWVar4 != null);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void LaserPress(int index)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Match_RosterEntry_o *pWVar6;
		System_Byte_array *data;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 *puVar7;
		System_Collections_IEnumerator_o *pSVar8;
		Wardraft_CargoPlane_Destinations_c *pWVar9;
		ulong uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar13;
		MethodInfo *in_x3;
		Wardraft_Match_UiButton_array *pWVar14;
		System_Action_o *pSVar15;
		Wardraft_Match_MatchNet_StaticFields *pWVar16;
		long lVar17;
		int *piVar18;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_Match_MatchDirector_o *__this_01;
		System_Action_int__MatchMessage__byte____o *pSVar19;
		Wardraft_Match_IMatchTransport_o *pWVar20;
		Wardraft_Maps_MapDefinition_o *pWVar21;
		Wardraft_Network_Items_NetReader_o WStack_80;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
		if ((index < 0) || (bVar2)) {
			return;
		}
		pWVar14 = this.buttons;
		if (pWVar14 == null) goto LAB_027dac64;
		uVar1 = (uint)pWVar14.Length;
		if ((int)uVar1 <= index) {
			return;
		}
		if (uVar1 <= (uint)index) {
		LAB_027dac68:
			ThrowIndexOutOfRangeException();
		}
		if (pWVar14[(uint)index] == null) goto LAB_027dac64;
		if (pWVar14[(uint)index].On == false) {
			return;
		}
		if ((index == 0) && (this.results == false)) {
			if (__this_01 == null) goto LAB_027dac64;
			bVar2 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_01,method_01);
			if (!bVar2) {
				return;
			}
			pWVar14 = this.buttons;
			if (pWVar14 == null) goto LAB_027dac64;
		}
		if ((uint)pWVar14.Length <= (uint)index) goto LAB_027dac68;
		if (pWVar14[(uint)index] == null) {
		LAB_027dac64:
			ThrowNullReferenceException();
		}
		Wardraft_Match_UiButton.Pressed(pWVar14[(uint)index]);
		if ((index == 1) && (this.results != false)) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log("[Match] LEAVE pressed: back to your plane.");
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			iVar5 = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar9);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar13 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar2) {
				return;
			}
			if (__this_00 == null) {
		LAB_02cc02d4:
				ThrowNullReferenceException();
			}
			if (__this_00.travelling != false) {
				return;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.Switcher != null) {
				pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_Destinations.get_Current(pWVar9);
				if ((iVar5 != 3) && (iVar4 == iVar5)) {
					return;
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.Switcher != null) {
				pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar9);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((iVar5 != 2) && (iVar5 != 4)) {
						pWVar21 = Wardraft_Maps_MapState._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar13 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(pWVar21,null);
						if (bVar2) {
							pWVar21 = Wardraft_Maps_MapState._Current_k__BackingField;
							if (pWVar21 == null) goto LAB_02cc02d4;
							if ((pWVar21.noDamage != false) && (__this_00.waitingForPlace == false)) {
								pSVar8 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,iVar5,false,in_x3);
								goto LAB_02cc02a4;
							}
						}
					}
				}
			}
			pSVar8 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,iVar5,pMVar13);
		LAB_02cc02a4:
			if (pSVar8 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
				uVar11 = func_0x02600c80();
				uVar12 = func_0x02600a20(&"routine is null");
				FUN_04b526d4(uVar11,uVar12,0);
			}
			else {
				if (pcRam0000000005e1aed0 == (code *)0x0) {
					pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				uVar10 = (*pcRam0000000005e1aed0)(__this_00);
				if ((uVar10 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(__this_00,pSVar8);
					return;
				}
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar11 = func_0x02600c80();
				uVar12 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
				FUN_04aa56bc(uVar11,uVar12,0);
			}
			uVar12 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
			FUN_02600b5c(uVar11,uVar12);
		}
		if (__this_01 == null) goto LAB_027dac64;
		pWVar6 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_01,method_02);
		if (pWVar6 == null) {
			pMVar13 = 0x1;
		}
		else {
			pMVar13 = (ulong)(pWVar6.ready == false);
		}
		if (((int)pMVar13 != 0) && (bVar2 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_01,pMVar13), !bVar2)) {
			return;
		}
		if (__this_01.w == null) {
		LAB_027dae44:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(__this_01.w);
		if (__this_01.w == null) goto LAB_027dae44;
		Wardraft_Network_Items_NetWriter.Bool(__this_01.w,SUB81(pMVar13,0));
		pWVar6 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_01,method_03);
		if (pWVar6 != null) {
			pWVar6.ready = SUB81(pMVar13,0);
			if (__this_01.Roster == null) goto LAB_027dae44;
			Wardraft_Match_MatchRoster.Changed(__this_01.Roster);
			pSVar15 = __this_01.StateChanged;
			if (pSVar15 != null) {
				(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,pSVar15.method);
			}
		}
		if (__this_01.w == null) goto LAB_027dae44;
		data = Wardraft_Network_Items_NetWriter.ToArray(__this_01.w);
		iVar5 = __this_01.deputyActor;
		if (((iVar5 != 0) && (bVar2 = Wardraft_Match_MatchNet.get_Online(), bVar2)) && (bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar2)) {
			iVar4 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar5 == iVar4) {
				iVar5 = Wardraft_Match_MatchNet.get_LocalActor();
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				bVar2 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
				if (WStack_80.failed != false) {
					return;
				}
				bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
				if ((!bVar3) && (bVar3 = Wardraft_Match_MatchDirector.get_IsDeputy(__this_01,method_04), !bVar3)) {
					return;
				}
				if (__this_01.Roster == null) goto code_r0x027ee100;
				pWVar6 = Wardraft_Match_MatchRoster.ByActor(__this_01.Roster,iVar5);
				if (pWVar6 == null) {
					return;
				}
				if (4 < __this_01._Phase_k__BackingField) {
					return;
				}
				if ((1 << (ulong)(__this_01._Phase_k__BackingField & 0x1f) & 0x13U) == 0) {
					return;
				}
				if (bVar2) {
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
					if (((!bVar3) || (__this_01._Phase_k__BackingField != 0)) || (bVar3 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_01,method_05), bVar3)) goto code_r0x027ed0d0;
					pWVar6.ready = false;
				}
				else {
		code_r0x027ed0d0:
					pWVar6.ready = bVar2;
				}
				if (__this_01.Roster != null) {
					Wardraft_Match_MatchRoster.Changed(__this_01.Roster);
					pSVar15 = __this_01.StateChanged;
					__this_01.dirty = true;
					if (pSVar15 != null) {
						(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,pSVar15.method);
					}
					return;
				}
		code_r0x027ee100:
				ThrowNullReferenceException();
			}
			pWVar20 = Wardraft_Match_MatchNet.Transport;
			if (pWVar20 != null) {
				lVar17 = *(long *)pWVar20;
				uVar10 = (ulong)*(ushort *)(lVar17 + 0x12e);
				if (uVar10 != 0) {
					piVar18 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar18 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar7 = (undefined8 *)(lVar17 + (long)(*piVar18 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar10 = uVar10 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar10 != 0);
				}
				puVar7 = (undefined8 *)func_0x025e35b8(pWVar20,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar10 = (*(code *)*puVar7)(pWVar20,iVar5,puVar7[1]);
				if ((uVar10 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar13 = 0xb6;
		bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar13);
		if (bVar2) {
			pSVar19 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar19 == null) {
				return;
			}
			iVar5 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
			(**(code **)(pSVar19 + 0x18)) (*(undefined8 *)(pSVar19 + 0x40),iVar5,0xb6,data,*(undefined8 *)(pSVar19 + 0x28));
			return;
		}
		pWVar20 = Wardraft_Match_MatchNet.Transport;
		lVar17 = *(long *)pWVar20;
		uVar10 = (ulong)*(ushort *)(lVar17 + 0x12e);
		if (uVar10 != 0) {
			piVar18 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar18 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar7 = (undefined8 *)(lVar17 + (long)(*piVar18 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar10 = uVar10 - 1;
				piVar18 = piVar18 + 4;
			} while (uVar10 != 0);
		}
		puVar7 = (undefined8 *)func_0x025e35b8(pWVar20,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar5 = (*(code *)*puVar7)(pWVar20,puVar7[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar13 = 0xb6;
		bVar2 = Wardraft_Match_MatchNet.get_Online(pMVar13);
		if (!bVar2) {
			return;
		}
		pWVar16 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar4 = pWVar16._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar16 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar20 = pWVar16.Transport;
		pWVar16._Sent_k__BackingField = iVar4 + 1;
		lVar17 = *(long *)pWVar20;
		uVar10 = (ulong)*(ushort *)(lVar17 + 0x12e);
		if (uVar10 != 0) {
			piVar18 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar18 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar7 = (undefined8 *)(lVar17 + (long)(*piVar18 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar10 = uVar10 - 1;
				piVar18 = piVar18 + 4;
			} while (uVar10 != 0);
		}
		puVar7 = (undefined8 *)func_0x025e35b8(pWVar20,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar7)(pWVar20,0xb6,data,iVar5,puVar7[1]);
		return;
	}

	public void Press()
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Match_RosterEntry_o *pWVar5;
		System_Byte_array *data;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 *puVar6;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar7;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Match_UiButton_array *pWVar8;
		System_Action_o *pSVar9;
		Wardraft_Match_MatchNet_StaticFields *pWVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Match_MatchDirector_o *__this_00;
		System_Action_int__MatchMessage__byte____o *pSVar14;
		Wardraft_Match_IMatchTransport_o *pWVar15;
		Wardraft_Network_Items_NetReader_o WStack_80;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		pWVar8 = this.buttons;
		if (pWVar8 == null) goto LAB_027dac64;
		iVar4 = (int)pWVar8.Length;
		if (iVar4 < 1) {
			return;
		}
		if (iVar4 == 0) {
		LAB_027dac68:
			ThrowIndexOutOfRangeException();
		}
		if (pWVar8[0] == null) goto LAB_027dac64;
		if (pWVar8[0].On == false) {
			return;
		}
		if (this.results == false) {
			if (__this_00 == null) goto LAB_027dac64;
			bVar1 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_01);
			if (!bVar1) {
				return;
			}
			pWVar8 = this.buttons;
			if (pWVar8 == null) goto LAB_027dac64;
		}
		if ((int)pWVar8.Length == 0) goto LAB_027dac68;
		if ((pWVar8[0] == null) || (Wardraft_Match_UiButton.Pressed(pWVar8[0]), __this_00 == null)) {
		LAB_027dac64:
			ThrowNullReferenceException();
		}
		pWVar5 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_02);
		if (pWVar5 == null) {
			pMVar7 = 0x1;
		}
		else {
			pMVar7 = (ulong)(pWVar5.ready == false);
		}
		if (((int)pMVar7 != 0) && (bVar1 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,pMVar7), !bVar1)) {
			return;
		}
		if (__this_00.w == null) {
		LAB_027dae44:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(__this_00.w);
		if (__this_00.w == null) goto LAB_027dae44;
		Wardraft_Network_Items_NetWriter.Bool(__this_00.w,SUB81(pMVar7,0));
		pWVar5 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_03);
		if (pWVar5 != null) {
			pWVar5.ready = SUB81(pMVar7,0);
			if (__this_00.Roster == null) goto LAB_027dae44;
			Wardraft_Match_MatchRoster.Changed(__this_00.Roster);
			pSVar9 = __this_00.StateChanged;
			if (pSVar9 != null) {
				(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
			}
		}
		if (__this_00.w == null) goto LAB_027dae44;
		data = Wardraft_Network_Items_NetWriter.ToArray(__this_00.w);
		iVar4 = __this_00.deputyActor;
		if (((iVar4 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar4 == iVar3) {
				iVar4 = Wardraft_Match_MatchNet.get_LocalActor();
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				bVar1 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
				if (WStack_80.failed != false) {
					return;
				}
				bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
				if ((!bVar2) && (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(__this_00,method_04), !bVar2)) {
					return;
				}
				if (__this_00.Roster == null) goto code_r0x027ee100;
				pWVar5 = Wardraft_Match_MatchRoster.ByActor(__this_00.Roster,iVar4);
				if (pWVar5 == null) {
					return;
				}
				if (4 < __this_00._Phase_k__BackingField) {
					return;
				}
				if ((1 << (ulong)(__this_00._Phase_k__BackingField & 0x1f) & 0x13U) == 0) {
					return;
				}
				if (bVar1) {
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
					if (((!bVar2) || (__this_00._Phase_k__BackingField != 0)) || (bVar2 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_05), bVar2)) goto code_r0x027ed0d0;
					pWVar5.ready = false;
				}
				else {
		code_r0x027ed0d0:
					pWVar5.ready = bVar1;
				}
				if (__this_00.Roster != null) {
					Wardraft_Match_MatchRoster.Changed(__this_00.Roster);
					pSVar9 = __this_00.StateChanged;
					__this_00.dirty = true;
					if (pSVar9 != null) {
						(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
					}
					return;
				}
		code_r0x027ee100:
				ThrowNullReferenceException();
			}
			pWVar15 = Wardraft_Match_MatchNet.Transport;
			if (pWVar15 != null) {
				lVar11 = *(long *)pWVar15;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar6 = (undefined8 *)(lVar11 + (long)(*piVar13 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pWVar15,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar12 = (*(code *)*puVar6)(pWVar15,iVar4,puVar6[1]);
				if ((uVar12 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar7 = 0xb6;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar7);
		if (bVar1) {
			pSVar14 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar14 == null) {
				return;
			}
			iVar4 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
			(**(code **)(pSVar14 + 0x18)) (*(undefined8 *)(pSVar14 + 0x40),iVar4,0xb6,data,*(undefined8 *)(pSVar14 + 0x28));
			return;
		}
		pWVar15 = Wardraft_Match_MatchNet.Transport;
		lVar11 = *(long *)pWVar15;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar11 + (long)(*piVar13 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar15,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar4 = (*(code *)*puVar6)(pWVar15,puVar6[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar7 = 0xb6;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar7);
		if (!bVar1) {
			return;
		}
		pWVar10 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar3 = pWVar10._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar10 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar15 = pWVar10.Transport;
		pWVar10._Sent_k__BackingField = iVar3 + 1;
		lVar11 = *(long *)pWVar15;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar11 + (long)(*piVar13 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar15,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar6)(pWVar15,0xb6,data,iVar4,puVar6[1]);
		return;
	}

	private void Refresh()
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		UnityEngine_Color_o *pUVar11;
		UnityEngine_Color_o *pUVar12;
		UnityEngine_Color_o *pUVar13;
		undefined4 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		bool bVar17;
		bool bVar18;
		int iVar19;
		int iVar20;
		VirtualInvokeData *pVVar21;
		long *plVar22;
		undefined8 *puVar23;
		Wardraft_Match_RosterEntry_o *pWVar24;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar25;
		Wardraft_Match_DeathmatchSettings_o *pWVar26;
		System_String_o *pSVar27;
		Wardraft_Match_UiButton_o *pWVar28;
		System_Text_StringBuilder_o *pSVar29;
		Wardraft_Combat_DeathScreenSettings_o *pWVar30;
		Wardraft_Match_MatchDirector_c *pWVar31;
		System_String_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *pMVar32;
		UnityEngine_Mesh_o *pUVar33;
		MethodInfo *in_x3;
		int iVar34;
		MethodInfo *in_x7;
		char cVar35;
		uint uVar36;
		System_Collections_Generic_List_RosterEntry__c *pSVar37;
		long lVar38;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar39;
		TMPro_TextMeshPro_c *pTVar40;
		Wardraft_Match_UiButton_array *pWVar41;
		Wardraft_Match_MatchBoard_StaticFields *pWVar42;
		TMPro_TextMeshPro_array *pTVar43;
		System_String_array *pSVar44;
		uint uVar45;
		ulong uVar46;
		System_String_o **ppSVar47;
		ulong uVar48;
		int *piVar49;
		Wardraft_Match_MatchDirector_o *__this_00;
		uint uVar50;
		UnityEngine_GameObject_o *go;
		System_Collections_Generic_List_RosterEntry__o *pSVar51;
		UnityEngine_Transform_o *pUVar52;
		TMPro_TextMeshPro_o *pTVar53;
		float fVar54;
		undefined4 uVar55;
		float fVar56;
		float fVar57;
		undefined4 uVar59;
		float fVar60;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o UVar61;
		undefined1 auStack_d0 [16];
		undefined1 auStack_c0 [16];
		undefined8 uStack_b0;
		undefined1 auStack_a8 [16];
		undefined8 uStack_98;
		ulong uStack_90;
		System_Nullable_Color__o SStack_88;
		uint auStack_74 [5];
		ulong uVar58;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar17 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar17) {
			return;
		}
		if (__this_00 != null) {
			iVar20 = __this_00._PhaseEndMs_k__BackingField;
			if (iVar20 == 0) {
				fVar54 = -NAN;
			}
			else {
				iVar19 = Wardraft_Match_MatchNet.get_NowMs();
				fVar60 = (float)(iVar20 - iVar19) / 1000.0;
				if (fVar60 <= 0.0) {
					fVar60 = 0.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar54 = -0.0;
				if ((float)(int)fVar60 != INFINITY) {
					fVar54 = (float)(int)fVar60;
				}
			}
			if ((this.results == false) && (__this_00._Phase_k__BackingField == 0)) {
				fVar60 = UnityEngine_Time.get_unscaledTime();
				uVar50 = 0;
				if (fVar60 * 2.5 != INFINITY) {
					uVar50 = (int)(fVar60 * 2.5) & 3;
				}
			}
			else {
				uVar50 = 0;
			}
			if ((__this_00.Roster != null) && (pSVar51 = __this_00.Roster.entries, pSVar51 != null)) {
				pSVar37 = pSVar51.klass;
				uVar2._0_1_ = (pSVar37._2).rank;
				uVar2._1_1_ = (pSVar37._2).minimumAlignment;
				uVar46 = (ulong)uVar2;
				if (uVar46 != 0) {
					piVar49 = &((pSVar37._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar21 = &(pSVar37.vtable)._0_Equals + *piVar49;
							goto LAB_027da268;
						}
						uVar46 = uVar46 - 1;
						piVar49 = piVar49 + 4;
					} while (uVar46 != 0);
				}
				pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar51,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027da268:
				plVar22 = (long *)(*pVVar21.methodPtr)(pSVar51,pVVar21.method);
				iVar20 = 0;
				do {
					lVar38 = *plVar22;
					uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
					if (uVar46 != 0) {
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar49 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
								goto LAB_027da2dc;
							}
							uVar46 = uVar46 - 1;
							piVar49 = piVar49 + 4;
						} while (uVar46 != 0);
					}
					puVar23 = (undefined8 *)func_0x025e35b8(plVar22,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027da2dc:
					uVar46 = (*(code *)*puVar23)(plVar22,puVar23[1]);
					if ((uVar46 & 1) == 0) {
						if (plVar22 == (long *)0x0) goto LAB_027da3d4;
						lVar38 = *plVar22;
						uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
						if (uVar46 == 0) goto LAB_027da3ac;
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						goto LAB_027da394;
					}
					lVar38 = *plVar22;
					uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
					if (uVar46 != 0) {
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar49 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
								goto LAB_027da338;
							}
							uVar46 = uVar46 - 1;
							piVar49 = piVar49 + 4;
						} while (uVar46 != 0);
					}
					puVar23 = (undefined8 *) func_0x025e35b8(plVar22, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027da338:
					pWVar24 = (*(code *)*puVar23)(plVar22,puVar23[1]);
					bVar17 = Wardraft_Match_RosterEntry.get_Connected(pWVar24);
					if (bVar17) {
						iVar20 = iVar20 + (uint)pWVar24.ready;
					}
				} while( true );
			}
		}
		LAB_027da554:
		ThrowNullReferenceException();
		while( true ) {
			uVar46 = uVar46 - 1;
			piVar49 = piVar49 + 4;
			if (uVar46 == 0) break;
		LAB_027dc338:
			if (*(System_IDisposable_c **)(piVar49 + -2) == System_IDisposable_TypeInfo) {
				puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
				goto LAB_027dc36c;
			}
		}
		LAB_027dc350:
		puVar23 = (undefined8 *)func_0x025e35b8(plVar22,System_IDisposable_TypeInfo,0);
		LAB_027dc36c:
		(*(code *)*puVar23)(plVar22,puVar23[1]);
		LAB_027dc378:
		pTVar53 = this.status;
		bVar1 = __this_00._Phase_k__BackingField & 0xfe;
		auStack_d0[0xc] = bVar1 != 2;
		auStack_d0._13_3_ = 0;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar30 = Wardraft_Combat_DeathScreenSettings.Get();
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if ((pWVar30 == null) || (pTVar53 == null)) goto LAB_027dce58;
		uVar48 = (ulong)(uint)(pWVar30.titleColor).a;
		uVar46 = (ulong)(uint)(pWVar30.titleColor).g;
		(*(pTVar53.klass.vtable)._23_set_color.methodPtr) ((pWVar30.titleColor).r,uVar46,(pWVar30.titleColor).b,uVar48,pTVar53, (pTVar53.klass.vtable)._23_set_color.method);
		uVar59 = (undefined4)(uVar48 >> 0x20);
		uVar55 = (undefined4)(uVar46 >> 0x20);
		uVar14 = auStack_d0._8_4_;
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (__this_00._Phase_k__BackingField == 1) {
			pTVar53 = this.status;
			if (pTVar53 == null) goto LAB_027dce58;
			if ((int)auStack_d0._8_4_ < 4) {
				(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,"GET READY",(pTVar53.klass.vtable)._66_set_text.method);
			}
			else {
				TMPro_TMP_Text.SetText(pTVar53,"STARTING IN {0}:{1:00}", (float)((uint)auStack_d0._8_4_ / 0x3c),(float)((uint)auStack_d0._8_4_ % 0x3c));
			}
			pTVar53 = this.sub;
			pSVar27 = "{0} / {1} READY";
			uVar46 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pTVar53 == null) goto LAB_027dce58;
		LAB_027dc6a0:
			uVar55 = 0;
			TMPro_TMP_Text.SetText(pTVar53,pSVar27,(float)iVar19,(float)iVar20);
		}
		else if ((__this_00._Phase_k__BackingField & 0xfe) == 2) {
			pTVar53 = this.status;
			if (pTVar53 == null) goto LAB_027dce58;
			(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,"MATCH IN PROGRESS",(pTVar53.klass.vtable)._66_set_text.method);
			pTVar53 = this.sub;
			uVar46 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pTVar53 == null) goto LAB_027dce58;
			if (__this_00._Phase_k__BackingField == 2) {
				iVar19 = (int)uVar14 / 0x3c;
				iVar20 = (int)uVar14 % 0x3c;
				pSVar27 = "ENDS IN {0}:{1:00}";
				goto LAB_027dc6a0;
			}
			(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,"ENDING",(pTVar53.klass.vtable)._66_set_text.method);
		}
		else {
			pWVar31 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar31 = func_0x02600b6c();
			}
			bVar17 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar31);
			if ((bVar17) && (__this_00._PhaseEndMs_k__BackingField != 0)) {
				pTVar53 = this.status;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar46 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pTVar53 == null) goto LAB_027dce58;
				uVar55 = 0;
				TMPro_TMP_Text.SetText(pTVar53,"WAITING FOR PLAYERS {0}/{1}",(float)iVar20, (float)Wardraft_Match_MatchDirector.Capacity);
				fVar54 = Wardraft_Match_MatchDirector.get_LobbyElapsed(__this_00,method_04);
				iVar34 = Wardraft_Match_MatchDirector.Capacity;
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar27 = Wardraft_Match_DzPubLobby.BlockedReason(fVar54,iVar20,iVar34);
				uVar46 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pSVar27 == null) goto LAB_027dce58;
				uVar50 = auStack_d0._8_4_ & ((int)auStack_d0._8_4_ >> 0x1f ^ 0xffffffffU);
				if (pSVar27._stringLength < 1) {
					if (this.sub == null) goto LAB_027dce58;
					uVar55 = 0;
					uVar59 = 0;
					TMPro_TMP_Text.SetText(this.sub,"STARTS IN {0}:{1:00}  -  {2} / {3} READY",(float)(uVar50 / 0x3c), (float)(uVar50 % 0x3c),(float)iVar19,(float)iVar20);
				}
				else {
					if ((((this.sb == null) || (pSVar29 = System_Text_StringBuilder.Clear(this.sb), uVar46 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar29 == null)) || (pSVar29 = System_Text_StringBuilder.Append(pSVar29,"STARTS IN "), uVar46 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar29 == null)) || (pSVar29 = System_Text_StringBuilder.Append(pSVar29,uVar50 / 0x3c), uVar46 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar29 == null)) goto LAB_027dce58;
					pSVar29 = System_Text_StringBuilder.Append(pSVar29,0x3a);
					auStack_74[0] = uVar50 % 0x3c;
					value = System_Int32.ToString((int)auStack_74,"00");
					uVar46 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (((pSVar29 == null) || (pSVar29 = System_Text_StringBuilder.Append(pSVar29,value), uVar46 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar29 == null)) || (pSVar29 = System_Text_StringBuilder.Append(pSVar29,"  -  "), uVar46 = auStack_c0._0_8_, uVar15 = auStack_c0._8_8_, pSVar29 == null)) goto LAB_027dce58;
					System_Text_StringBuilder.Append(pSVar29,pSVar27);
					uVar46 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (this.sub == null) goto LAB_027dce58;
					TMPro_TMP_Text.SetText(this.sub,this.sb);
				}
			}
			else {
				pTVar53 = this.status;
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar44 = Wardraft_Match_MatchBoard.Waiting;
				uVar46 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pSVar44 == null) goto LAB_027dce58;
				if ((uint)pSVar44.Length <= uVar50) goto LAB_027dce5c;
				if (pTVar53 == null) goto LAB_027dce58;
				(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,pSVar44[(int)uVar50],(pTVar53.klass.vtable)._66_set_text.method);
				pTVar53 = this.sub;
				ppSVar47 = &"";
				if (iVar20 < 2) {
					pWVar31 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar31 = func_0x02600b6c();
					}
					bVar17 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar31);
					if (!bVar17) {
						ppSVar47 = &"READY UP TO PLAY SOLO";
					}
				}
				uVar46 = auStack_c0._0_8_;
				uVar15 = auStack_c0._8_8_;
				if (pTVar53 == null) goto LAB_027dce58;
				(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,*ppSVar47,(pTVar53.klass.vtable)._66_set_text.method);
			}
		}
		pTVar53 = this.header;
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pTVar53 == null) goto LAB_027dce58;
		ppSVar47 = &"PLAYER<pos=76%>STATUS";
		if (bVar1 != 2) {
			ppSVar47 = &"PLAYER<pos=76%>READY";
		}
		(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,*ppSVar47,(pTVar53.klass.vtable)._66_set_text.method);
		pWVar41 = this.buttons;
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar41 == null) goto LAB_027dce58;
		if ((int)pWVar41.Length == 0) goto LAB_027dce5c;
		if (pWVar41[0] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar41[0],SUB81(auStack_d0._8_8_,4));
		pWVar41 = this.buttons;
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar41 == null) goto LAB_027dce58;
		if ((uint)pWVar41.Length < 2) goto LAB_027dce5c;
		if (pWVar41[1] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar41[1],false);
		if (bVar1 == 2) {
		LAB_027dc800:
			bVar17 = false;
		LAB_027dc82c:
			bVar18 = true;
		}
		else {
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_05);
			if (bVar17) {
				pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_06);
				if (pWVar24 == null) goto LAB_027dc800;
				bVar17 = pWVar24.ready != false;
				goto LAB_027dc82c;
			}
			bVar18 = false;
			bVar17 = false;
		}
		pWVar41 = this.buttons;
		uVar46 = auStack_c0._0_8_;
		uVar15 = auStack_c0._8_8_;
		if (pWVar41 == null) goto LAB_027dce58;
		if ((int)pWVar41.Length == 0) goto LAB_027dce5c;
		pWVar28 = pWVar41[0];
		if (bVar18) {
			if (bVar17) {
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar42 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
				fVar54 = (pWVar42.LeaveRed).r;
				fVar60 = (pWVar42.LeaveRed).g;
				fVar56 = (pWVar42.LeaveRed).b;
				fVar57 = (pWVar42.LeaveRed).a;
				goto LAB_027dc8ac;
			}
			uStack_90 = 0;
			SStack_88.hasValue = false;
			SStack_88._1_3_ = 0;
			SStack_88.value.r = 0.0;
			SStack_88.value._4_8_ = SStack_88.value._4_8_ & 0xffffffff00000000;
			uVar16 = SStack_88._0_8_;
			uVar48 = uStack_90;
		}
		else {
			if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar42 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			fVar54 = (pWVar42.GreyedTint).r;
			fVar60 = (pWVar42.GreyedTint).g;
			fVar56 = (pWVar42.GreyedTint).b;
			fVar57 = (pWVar42.GreyedTint).a;
		LAB_027dc8ac:
			auStack_a8._0_8_ = 0;
			auStack_a8[8] = false;
			auStack_a8._9_3_ = 0;
			auStack_a8._12_4_ = 0.0;
			uStack_98 = (ulong)uStack_98._4_4_ << 0x20;
			UVar61.g = fVar60;
			UVar61.r = fVar54;
			UVar61.a = fVar57;
			UVar61.b = fVar56;
			uVar59 = 0;
			uVar55 = 0;
			System_Nullable<Color>.ctor(auStack_a8,UVar61, Method_System_Nullable<Color>__ctor__);
			SStack_88.value.g = (float)uStack_98;
			uVar16 = auStack_a8._8_8_;
			uVar48 = auStack_a8._0_8_;
			uVar46 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
		}
		auStack_c0._0_8_ = uVar48;
		auStack_c0._8_8_ = uVar16;
		uStack_90 = auStack_c0._0_8_;
		SStack_88._0_8_ = auStack_c0._8_8_;
		if (pWVar28 != null) {
			uVar46 = uStack_b0 >> 0x20;
			uStack_b0 = CONCAT44((int)uVar46,SStack_88.value.g);
			Wardraft_Match_UiButton.SetTint(pWVar28,auStack_c0);
			pWVar41 = this.buttons;
			uVar46 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (pWVar41 != null) {
				if ((int)pWVar41.Length == 0) goto LAB_027dce5c;
				if (pWVar41[0] != null) {
					pTVar53 = pWVar41[0].Label;
					if (bVar18) {
						if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar30 = Wardraft_Combat_DeathScreenSettings.Get();
						uVar46 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if (pWVar30 == null) goto LAB_027dce58;
						fVar54 = (pWVar30.titleColor).r;
						uVar48 = (ulong)(uint)(pWVar30.titleColor).g;
						fVar60 = (pWVar30.titleColor).b;
						uVar58 = (ulong)(uint)(pWVar30.titleColor).a;
					}
					else {
						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar61 = Wardraft_Match_MatchUi.get_Dim();
						uVar58 = CONCAT44(uVar59,UVar61.a);
						fVar60 = UVar61.b;
						uVar48 = CONCAT44(uVar55,UVar61.g);
						fVar54 = UVar61.r;
					}
					uVar46 = auStack_c0._0_8_;
					uVar15 = auStack_c0._8_8_;
					if (pTVar53 != null) {
						(*(pTVar53.klass.vtable)._23_set_color.methodPtr) (fVar54,uVar48,fVar60,uVar58,pTVar53, (pTVar53.klass.vtable)._23_set_color.method);
						uVar46 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if (bVar1 == 2) {
							pTVar53 = this.footer;
							if (pTVar53 == null) goto LAB_027dce58;
							pMVar32 = (pTVar53.klass.vtable)._66_set_text.method;
							(*(pTVar53.klass.vtable)._66_set_text.methodPtr)(pTVar53,"YOU'LL JOIN THE NEXT MATCH");
						}
						else {
							pWVar41 = this.buttons;
							if (pWVar41 == null) goto LAB_027dce58;
							if ((int)pWVar41.Length == 0) {
		LAB_027dce5c:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar41[0] == null) goto LAB_027dce58;
							pUVar52 = pWVar41[0].Root;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar46 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pUVar52 == null) goto LAB_027dce58;
							UnityEngine_Transform.set_localPosition(pUVar52,(UnityEngine_Vector3_o)(ZEXT412(0xbecf5c29) << 0x20));
							pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_07);
							if (pWVar24 == null) {
								bVar17 = false;
							}
							else {
								bVar17 = pWVar24.ready != false;
							}
							pWVar41 = this.buttons;
							uVar46 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pWVar41 == null) goto LAB_027dce58;
							if ((int)pWVar41.Length == 0) goto LAB_027dce5c;
							if ((pWVar41[0] == null) || (pTVar53 = pWVar41[0].Label, pTVar53 == null)) goto LAB_027dce58;
							ppSVar47 = &"UNREADY";
							if (!bVar17) {
								ppSVar47 = &"READY UP";
							}
							pMVar32 = (pTVar53.klass.vtable)._66_set_text.method;
							(*(pTVar53.klass.vtable)._66_set_text.methodPtr)(pTVar53,*ppSVar47);
							go = this.buttonCheck;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchBoard.SetActive(go,false,pMVar32);
							pTVar53 = this.footer;
							uVar46 = auStack_c0._0_8_;
							uVar15 = auStack_c0._8_8_;
							if (pTVar53 == null) goto LAB_027dce58;
							ppSVar47 = &"PRESS AGAIN TO CANCEL";
							if (!bVar17) {
								ppSVar47 = &"POINT + TRIGGER";
							}
							if (!bVar18) {
								ppSVar47 = &"READY IS NOT AVAILABLE YET";
							}
							pMVar32 = (pTVar53.klass.vtable)._66_set_text.method;
							(*(pTVar53.klass.vtable)._66_set_text.methodPtr)(pTVar53,*ppSVar47);
						}
						uVar46 = auStack_c0._0_8_;
						uVar15 = auStack_c0._8_8_;
						if ((__this_00.Roster != null) && (pSVar51 = __this_00.Roster.entries, pSVar51 != null)) {
							pSVar37 = pSVar51.klass;
							uVar10._0_1_ = (pSVar37._2).rank;
							uVar10._1_1_ = (pSVar37._2).minimumAlignment;
							uVar46 = (ulong)uVar10;
							if (uVar46 != 0) {
								piVar49 = &((pSVar37._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
										pVVar21 = &(pSVar37.vtable)._0_Equals + *piVar49;
										goto LAB_027dcb44;
									}
									uVar46 = uVar46 - 1;
									piVar49 = piVar49 + 4;
								} while (uVar46 != 0);
							}
							pMVar32 = 0x0;
							pVVar21 = (VirtualInvokeData *)func_0x025e35b8(pSVar51);
		LAB_027dcb44:
							plVar22 = (long *)(*pVVar21.methodPtr)(pSVar51,pVVar21.method);
							uVar46 = 0;
							do {
								lVar38 = *plVar22;
								uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
								if (uVar48 != 0) {
									piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar49 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
											goto LAB_027dcba8;
										}
										uVar48 = uVar48 - 1;
										piVar49 = piVar49 + 4;
									} while (uVar48 != 0);
								}
								pMVar32 = 0x0;
								puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027dcba8:
								uVar48 = (*(code *)*puVar23)(plVar22,puVar23[1]);
								if ((uVar48 & 1) == 0) {
									if (plVar22 == (long *)0x0) goto LAB_027dcdc8;
									lVar38 = *plVar22;
									uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
									if (uVar48 == 0) goto LAB_027dcda0;
									piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
									goto LAB_027dcd88;
								}
								lVar38 = *plVar22;
								uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
								if (uVar48 != 0) {
									piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar49 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
											puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
											goto LAB_027dcc04;
										}
										uVar48 = uVar48 - 1;
										piVar49 = piVar49 + 4;
									} while (uVar48 != 0);
								}
								pMVar32 = 0x0;
								puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027dcc04:
								pWVar24 = (*(code *)*puVar23)(plVar22,puVar23[1]);
								if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar24);
								if ((uVar46 < 0x10) && (bVar17)) {
									iVar20 = pWVar24.uid;
									iVar19 = __this_00._LocalUid_k__BackingField;
									System_Text_StringBuilder.Clear(this.sb);
									Wardraft_Match_MatchBoard.AppendName(this,pWVar24,pMVar32);
									System_Text_StringBuilder.Append(this.sb,"<pos=76%>");
									pSVar29 = this.sb;
									if (bVar1 == 2) {
										lVar38 = 0xd0;
										if (pWVar24.inMatch != false) {
											lVar38 = 200;
										}
										System_Text_StringBuilder.Append(pSVar29,*(System_String_o **)((long)&this.klass + lVar38));
									}
									else {
										lVar38 = 0xe0;
										if (pWVar24.ready != false) {
											lVar38 = 0xd8;
										}
										System_Text_StringBuilder.Append(pSVar29,*(System_String_o **)((long)&this.klass + lVar38));
									}
									if (iVar20 == iVar19) {
										pUVar33 = this.plateMe;
									}
									else {
										pUVar33 = 0x0;
									}
									if (bVar1 == 2) {
										cVar35 = '\0';
									}
									else {
										cVar35 = pWVar24.ready;
									}
									Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar46,pUVar33,iVar20 == iVar19,0,SUB81(auStack_d0._8_8_,4), cVar35 != '\0',in_x7);
									pTVar43 = this.rowText;
									pMVar32 = 0x0;
									TMPro_TMP_Text.SetText(pTVar43[uVar46],this.sb);
									uVar46 = uVar46 + 1;
								}
							} while( true );
						}
					}
				}
			}
		}
		goto LAB_027dce58;
		while( true ) {
			uVar46 = uVar46 - 1;
			piVar49 = piVar49 + 4;
			if (uVar46 == 0) break;
		LAB_027db8c4:
			if (*(System_IDisposable_c **)(piVar49 + -2) == System_IDisposable_TypeInfo) {
				puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
				goto LAB_027db8f8;
			}
		}
		LAB_027db8dc:
		puVar23 = (undefined8 *)func_0x025e35b8(plVar22,System_IDisposable_TypeInfo,0);
		LAB_027db8f8:
		(*(code *)*puVar23)(plVar22,puVar23[1]);
		LAB_027db904:
		if (this.footer != null) {
			pMVar32 = 0x0;
			TMPro_TMP_Text.SetText(this.footer,"NEXT ROUND IN {0}  -  {1} / {2} READY", (float)(int)((uint)fVar54 & ((int)fVar54 >> 0x1f ^ 0xffffffffU)),(float)iVar19, (float)iVar20);
			pSVar39 = pSVar25.klass;
			uVar8._0_1_ = (pSVar39._2).rank;
			uVar8._1_1_ = (pSVar39._2).minimumAlignment;
			uVar46 = (ulong)uVar8;
			if (uVar46 != 0) {
				piVar49 = &((pSVar39._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar21 = pSVar39.vtable + *piVar49;
						goto LAB_027db984;
					}
					uVar46 = uVar46 - 1;
					piVar49 = piVar49 + 4;
				} while (uVar46 != 0);
			}
			pMVar32 = 0x0;
			pVVar21 = (VirtualInvokeData *)func_0x025e35b8(pSVar25);
		LAB_027db984:
			plVar22 = (long *)(*pVVar21.methodPtr)(pSVar25,pVVar21.method);
			uVar46 = 0;
			do {
				lVar38 = *plVar22;
				uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
				if (uVar48 != 0) {
					piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar49 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
							goto LAB_027db9e8;
						}
						uVar48 = uVar48 - 1;
						piVar49 = piVar49 + 4;
					} while (uVar48 != 0);
				}
				pMVar32 = 0x0;
				puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027db9e8:
				uVar48 = (*(code *)*puVar23)(plVar22,puVar23[1]);
				if ((uVar48 & 1) == 0) {
		LAB_027dbc80:
					if (plVar22 == (long *)0x0) goto LAB_027dbcec;
					lVar38 = *plVar22;
					uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
					if (uVar48 == 0) goto LAB_027dbcc4;
					piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
					goto LAB_027dbcac;
				}
				lVar38 = *plVar22;
				uVar48 = (ulong)*(ushort *)(lVar38 + 0x12e);
				if (uVar48 != 0) {
					piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar49 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
							goto LAB_027dba44;
						}
						uVar48 = uVar48 - 1;
						piVar49 = piVar49 + 4;
					} while (uVar48 != 0);
				}
				pMVar32 = 0x0;
				puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027dba44:
				pWVar24 = (*(code *)*puVar23)(plVar22,puVar23[1]);
				if (uVar46 == 0x10) goto LAB_027dbc80;
				iVar20 = pWVar24.uid;
				iVar19 = __this_00._LocalUid_k__BackingField;
				System_Text_StringBuilder.Clear(this.sb);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar17 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar24);
				bVar18 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar24);
				if (bVar18) {
					pSVar29 = System_Text_StringBuilder.Append(this.sb,"<color=#");
					pSVar29 = System_Text_StringBuilder.Append(pSVar29,this.hexSub);
					pSVar29 = System_Text_StringBuilder.Append(pSVar29,0x3e);
					pSVar29 = System_Text_StringBuilder.Append(pSVar29,pWVar24.place);
					System_Text_StringBuilder.Append(pSVar29,"</color>");
				}
				pMVar32 = 0x0;
				System_Text_StringBuilder.Append(this.sb,this.posName);
				Wardraft_Match_MatchBoard.AppendName(this,pWVar24,pMVar32);
				pSVar29 = System_Text_StringBuilder.Append(this.sb,"<color=#");
				pSVar29 = System_Text_StringBuilder.Append(pSVar29,this.hexSub);
				pSVar29 = System_Text_StringBuilder.Append(pSVar29,"><pos=64%>");
				pSVar29 = System_Text_StringBuilder.Append(pSVar29,pWVar24.kills);
				pSVar29 = System_Text_StringBuilder.Append(pSVar29,"<pos=76%>");
				pSVar29 = System_Text_StringBuilder.Append(pSVar29,pWVar24.deaths);
				System_Text_StringBuilder.Append(pSVar29,"<pos=88%>");
				Wardraft_Match_MatchBoard.AppendKd(this,pWVar24.kills,pWVar24.deaths,in_x3);
				System_Text_StringBuilder.Append(this.sb,"</color>");
				if ((bVar17) && (pWVar24.place == 1)) {
					pUVar33 = this.plateGold;
		LAB_027dbc24:
					iVar34 = pWVar24.place;
				}
				else {
					if (iVar20 != iVar19) {
						pUVar33 = 0x0;
						if (!bVar17) goto LAB_027dbc14;
						goto LAB_027dbc24;
					}
					pUVar33 = this.plateMe;
					if (bVar17) goto LAB_027dbc24;
		LAB_027dbc14:
					iVar34 = 0;
				}
				in_x3 = (ulong)(iVar20 == iVar19);
				Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar46,pUVar33,iVar20 == iVar19,iVar34,false,false,in_x7);
				pTVar43 = this.rowText;
				pMVar32 = 0x0;
				TMPro_TMP_Text.SetText(pTVar43[uVar46],this.sb);
				uVar46 = uVar46 + 1;
			} while( true );
		}
		goto LAB_027dbd2c;
		while( true ) {
			uVar48 = uVar48 - 1;
			piVar49 = piVar49 + 4;
			if (uVar48 == 0) break;
		LAB_027dcd88:
			if (*(System_IDisposable_c **)(piVar49 + -2) == System_IDisposable_TypeInfo) {
				puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
				goto LAB_027dcdbc;
			}
		}
		LAB_027dcda0:
		pMVar32 = 0x0;
		puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027dcdbc:
		(*(code *)*puVar23)(plVar22,puVar23[1]);
		LAB_027dcdc8:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar46,pMVar32);
		return;
		while( true ) {
			uVar48 = uVar48 - 1;
			piVar49 = piVar49 + 4;
			if (uVar48 == 0) break;
		LAB_027dbcac:
			if (*(System_IDisposable_c **)(piVar49 + -2) == System_IDisposable_TypeInfo) {
				puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
				goto LAB_027dbce0;
			}
		}
		LAB_027dbcc4:
		pMVar32 = 0x0;
		puVar23 = (undefined8 *)func_0x025e35b8(plVar22);
		LAB_027dbce0:
		(*(code *)*puVar23)(plVar22,puVar23[1]);
		LAB_027dbcec:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar46,pMVar32);
		return;
		while( true ) {
			uVar46 = uVar46 - 1;
			piVar49 = piVar49 + 4;
			if (uVar46 == 0) break;
		LAB_027da394:
			if (*(System_IDisposable_c **)(piVar49 + -2) == System_IDisposable_TypeInfo) {
				puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
				goto LAB_027da3c8;
			}
		}
		LAB_027da3ac:
		puVar23 = (undefined8 *)func_0x025e35b8(plVar22,System_IDisposable_TypeInfo,0);
		LAB_027da3c8:
		(*(code *)*puVar23)(plVar22,puVar23[1]);
		LAB_027da3d4:
		if (__this_00.Roster == null) goto LAB_027da554;
		iVar19 = Wardraft_Match_MatchRoster.get_Version(__this_00.Roster);
		bVar1 = __this_00._Phase_k__BackingField;
		pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_00);
		if (pWVar24 == null) {
			uVar36 = 0;
		}
		else {
			uVar36 = (uint)pWVar24.ready;
		}
		uVar36 = uVar36 ^ (((uint)bVar1 * 0x1f ^ iVar19 * 0x18d) * 0x11 ^ (int)fVar54 * 7) * 0xd;
		uVar45 = (uint)this.results << 1;
		pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_01);
		if (pWVar24 == null) {
			uVar36 = uVar45 ^ uVar36 ^ uVar50 << 2;
		LAB_027da480:
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_02);
			pMVar32 = extraout_x1_04;
		}
		else {
			uVar36 = uVar45 ^ uVar36 ^ uVar50 << 2;
			if (pWVar24.inMatch == false) goto LAB_027da480;
			bVar17 = Wardraft_Match_MatchDirector.get_ReadyAllowed(__this_00,method_02);
			uVar36 = uVar36 ^ 0x40;
			pMVar32 = extraout_x1_03;
		}
		uVar45 = 0x100000;
		if (bVar17 == false) {
			uVar45 = 0;
		}
		uVar45 = uVar36 ^ iVar20 << 8 ^ uVar45;
		Wardraft_Match_MatchBoard.ModeTitle(this,pMVar32);
		if (uVar45 == this.shownSig) {
			return;
		}
		this.shownSig = uVar45;
		if (this.results == false) {
			auStack_74[0] = 0;
			uStack_90 = 0;
			SStack_88.hasValue = false;
			SStack_88._1_3_ = 0;
			SStack_88.value.r = 0.0;
			SStack_88.value._4_8_ = SStack_88.value._4_8_ & 0xffffffff00000000;
			uVar46 = auStack_c0._0_8_;
			uVar15 = auStack_c0._8_8_;
			if (((__this_00 != null) && (__this_00.Roster != null)) && (pSVar51 = __this_00.Roster.entries, pSVar51 != null)) {
				pSVar37 = pSVar51.klass;
				auStack_d0._8_4_ = fVar54;
				uVar9._0_1_ = (pSVar37._2).rank;
				uVar9._1_1_ = (pSVar37._2).minimumAlignment;
				uVar46 = (ulong)uVar9;
				if (uVar46 != 0) {
					piVar49 = &((pSVar37._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar21 = &(pSVar37.vtable)._0_Equals + *piVar49;
							goto LAB_027dc1f0;
						}
						uVar46 = uVar46 - 1;
						piVar49 = piVar49 + 4;
					} while (uVar46 != 0);
				}
				pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar51,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027dc1f0:
				plVar22 = (long *)(*pVVar21.methodPtr)(pSVar51,pVVar21.method);
				iVar20 = 0;
				iVar19 = 0;
				do {
					lVar38 = *plVar22;
					uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
					if (uVar46 != 0) {
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar49 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
								goto LAB_027dc278;
							}
							uVar46 = uVar46 - 1;
							piVar49 = piVar49 + 4;
						} while (uVar46 != 0);
					}
					puVar23 = (undefined8 *)func_0x025e35b8(plVar22,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027dc278:
					uVar46 = (*(code *)*puVar23)(plVar22,puVar23[1]);
					if ((uVar46 & 1) == 0) {
						if (plVar22 == (long *)0x0) goto LAB_027dc378;
						lVar38 = *plVar22;
						uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
						if (uVar46 == 0) goto LAB_027dc350;
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						goto LAB_027dc338;
					}
					lVar38 = *plVar22;
					uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
					if (uVar46 != 0) {
						piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar49 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
								goto LAB_027dc2d4;
							}
							uVar46 = uVar46 - 1;
							piVar49 = piVar49 + 4;
						} while (uVar46 != 0);
					}
					puVar23 = (undefined8 *) func_0x025e35b8(plVar22, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027dc2d4:
					pWVar24 = (*(code *)*puVar23)(plVar22,puVar23[1]);
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar24);
					if (bVar17) {
						iVar20 = iVar20 + 1;
						iVar19 = iVar19 + (uint)pWVar24.ready;
					}
				} while( true );
			}
		LAB_027dce58:
			auStack_c0._8_8_ = uVar15;
			auStack_c0._0_8_ = uVar46;
			ThrowNullReferenceException();
		}
		if (((__this_00 == null) || (__this_00.Roster == null)) || (pSVar25 = Wardraft_Match_MatchRoster.get_Ranked(__this_00.Roster), pSVar25 == null)) goto LAB_027dbd2c;
		pSVar39 = pSVar25.klass;
		uVar3._0_1_ = (pSVar39._2).rank;
		uVar3._1_1_ = (pSVar39._2).minimumAlignment;
		uVar46 = (ulong)uVar3;
		if (uVar46 != 0) {
			piVar49 = &((pSVar39._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
					pVVar21 = pSVar39.vtable + *piVar49;
					goto LAB_027db13c;
				}
				uVar46 = uVar46 - 1;
				piVar49 = piVar49 + 4;
			} while (uVar46 != 0);
		}
		pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar25, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db13c:
		iVar20 = (*pVVar21.methodPtr)(pSVar25,pVVar21.method);
		if (iVar20 < 1) {
			pWVar24 = 0x0;
		}
		else {
			pSVar39 = pSVar25.klass;
			uVar4._0_1_ = (pSVar39._2).rank;
			uVar4._1_1_ = (pSVar39._2).minimumAlignment;
			uVar46 = (ulong)uVar4;
			if (uVar46 != 0) {
				piVar49 = &((pSVar39._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar21 = pSVar39.vtable + *piVar49;
						goto LAB_027db1b8;
					}
					uVar46 = uVar46 - 1;
					piVar49 = piVar49 + 4;
				} while (uVar46 != 0);
			}
			pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar25,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db1b8:
			pWVar24 = (*pVVar21.methodPtr)(pSVar25,0,pVVar21.method);
		}
		pTVar53 = this.status;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar26 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar26 == null) || (pTVar53 == null)) goto LAB_027dbd2c;
		(*(pTVar53.klass.vtable)._23_set_color.methodPtr) ((pWVar26.gold).r,(pWVar26.gold).g,(pWVar26.gold).b,(pWVar26.gold).a,pTVar53, (pTVar53.klass.vtable)._23_set_color.method);
		if (pWVar24 == null) {
			pTVar53 = this.status;
			if (pTVar53 == null) goto LAB_027dbd2c;
			pTVar40 = pTVar53.klass;
			ppSVar47 = &"NO PLAYERS";
		LAB_027db338:
			(*(pTVar40.vtable)._66_set_text.methodPtr) (pTVar53,*ppSVar47,(pTVar40.vtable)._66_set_text.method);
			pMVar32 = extraout_x1_05;
		}
		else {
			if (pWVar24.kills < 1) {
				pTVar53 = this.status;
				if (pTVar53 == null) goto LAB_027dbd2c;
				pTVar40 = pTVar53.klass;
				ppSVar47 = &"NO TOP DRAFTER";
				goto LAB_027db338;
			}
			pSVar39 = pSVar25.klass;
			uVar5._0_1_ = (pSVar39._2).rank;
			uVar5._1_1_ = (pSVar39._2).minimumAlignment;
			uVar46 = (ulong)uVar5;
			if (uVar46 != 0) {
				piVar49 = &((pSVar39._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar21 = pSVar39.vtable + *piVar49;
						goto LAB_027db2a4;
					}
					uVar46 = uVar46 - 1;
					piVar49 = piVar49 + 4;
				} while (uVar46 != 0);
			}
			pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar25, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db2a4:
			iVar20 = (*pVVar21.methodPtr)(pSVar25,pVVar21.method);
			if (1 < iVar20) {
				pSVar39 = pSVar25.klass;
				uVar6._0_1_ = (pSVar39._2).rank;
				uVar6._1_1_ = (pSVar39._2).minimumAlignment;
				uVar46 = (ulong)uVar6;
				if (uVar46 != 0) {
					piVar49 = &((pSVar39._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
							pVVar21 = pSVar39.vtable + *piVar49;
							goto LAB_027db304;
						}
						uVar46 = uVar46 - 1;
						piVar49 = piVar49 + 4;
					} while (uVar46 != 0);
				}
				pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar25, System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db304:
				lVar38 = (*pVVar21.methodPtr)(pSVar25,1,pVVar21.method);
				if (lVar38 == 0) goto LAB_027dbd2c;
				if (*(int *)(lVar38 + 0x34) == 1) {
					pTVar53 = this.status;
					if (pTVar53 == null) goto LAB_027dbd2c;
					pTVar40 = pTVar53.klass;
					ppSVar47 = &"TIE FOR TOP DRAFTER";
					goto LAB_027db338;
				}
			}
			if (this.sb == null) goto LAB_027dbd2c;
			System_Text_StringBuilder.Clear(this.sb);
			if (this.sb == null) goto LAB_027dbd2c;
			pMVar32 = 0x0;
			System_Text_StringBuilder.Append(this.sb,"TOP DRAFTER: ");
			Wardraft_Match_MatchBoard.AppendName(this,pWVar24,pMVar32);
			if (this.status == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.status,this.sb);
			pMVar32 = extraout_x1_06;
		}
		pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,pMVar32);
		if (pWVar24 == null) {
		LAB_027db3f8:
			pTVar53 = this.sub;
			if (pTVar53 == null) goto LAB_027dbd2c;
			(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,"MATCH RESULTS",(pTVar53.klass.vtable)._66_set_text.method);
		}
		else {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar17 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar24);
			if (!bVar17) goto LAB_027db3f8;
			if (this.sub == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.sub,"MATCH RESULTS  -  YOU PLACED #{0}",(float)pWVar24.place);
		}
		pTVar53 = this.header;
		pSVar27 = System_String.Concat(this.posName,"PLAYER<pos=64%>K<pos=76%>D<pos=88%>K/D");
		if (pTVar53 == null) goto LAB_027dbd2c;
		(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,pSVar27,(pTVar53.klass.vtable)._66_set_text.method);
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((int)pWVar41.Length == 0) goto LAB_027dbd70;
		pWVar28 = pWVar41[0];
		if (pWVar28 == null) goto LAB_027dbd2c;
		fVar60 = (pWVar28.Size).x;
		Wardraft_Match_UiButton.Show(pWVar28,true);
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((uint)pWVar41.Length < 2) goto LAB_027dbd70;
		if (pWVar41[1] == null) goto LAB_027dbd2c;
		Wardraft_Match_UiButton.Show(pWVar41[1],true);
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((int)pWVar41.Length == 0) goto LAB_027dbd70;
		if (pWVar41[0] == null) goto LAB_027dbd2c;
		pUVar52 = pWVar41[0].Root;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar52 == null) goto LAB_027dbd2c;
		fVar60 = fVar60 * 0.5 + 0.03;
		value_00.x = -fVar60;
		value_00.y = -0.405;
		value_00.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar52,value_00);
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((uint)pWVar41.Length < 2) goto LAB_027dbd70;
		if ((pWVar41[1] == null) || (pUVar52 = pWVar41[1].Root, pUVar52 == null)) goto LAB_027dbd2c;
		value_01.y = -0.405;
		value_01.x = fVar60;
		value_01.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar52,value_01);
		pWVar24 = Wardraft_Match_MatchDirector.get_LocalEntry(__this_00,method_03);
		if (pWVar24 == null) {
			bVar17 = false;
		}
		else {
			bVar17 = pWVar24.ready != false;
		}
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((int)pWVar41.Length == 0) goto LAB_027dbd70;
		if ((pWVar41[0] == null) || (pTVar53 = pWVar41[0].Label, pTVar53 == null)) goto LAB_027dbd2c;
		ppSVar47 = &"UNREADY";
		if (!bVar17) {
			ppSVar47 = &"READY UP";
		}
		(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,*ppSVar47,(pTVar53.klass.vtable)._66_set_text.method);
		pWVar41 = this.buttons;
		if (pWVar41 == null) goto LAB_027dbd2c;
		if ((int)pWVar41.Length == 0) goto LAB_027dbd70;
		pWVar28 = pWVar41[0];
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (!bVar17) goto LAB_027db5f0;
		LAB_027db5d0:
			pWVar42 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			pUVar11 = &pWVar42.LeaveRed;
			pUVar12 = &pWVar42.LeaveRed;
			pUVar13 = &pWVar42.LeaveRed;
		}
		else {
			if (bVar17) goto LAB_027db5d0;
		LAB_027db5f0:
			pWVar26 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar26 == null) goto LAB_027dbd2c;
			pWVar42 = (Wardraft_Match_MatchBoard_StaticFields *)&pWVar26.readyColor;
			pUVar11 = &pWVar26.readyColor;
			pUVar12 = &pWVar26.readyColor;
			pUVar13 = &pWVar26.readyColor;
		}
		value_02.r = (pWVar42.LeaveRed).r;
		value_02.g = pUVar11.g;
		value_02.b = pUVar12.b;
		value_02.a = pUVar13.a;
		SStack_88.hasValue = false;
		SStack_88._1_3_ = 0;
		SStack_88.value.r = 0.0;
		SStack_88.value.g = 0.0;
		SStack_88.value.b = 0.0;
		SStack_88.value.a = 0.0;
		System_Nullable<Color>.ctor(&SStack_88,value_02,Method_System_Nullable<Color>__ctor__);
		if (pWVar28 != null) {
			uStack_98._0_4_ = SStack_88.value.g;
			uStack_98._4_4_ = (uint)SStack_88.value.b;
			auStack_a8[8] = SStack_88.hasValue;
			auStack_a8._9_3_ = SStack_88._1_3_;
			auStack_a8._12_4_ = SStack_88.value.r;
			uStack_90 = CONCAT44(uStack_90._4_4_,SStack_88.value.a);
			Wardraft_Match_UiButton.SetTint(pWVar28,(auStack_a8 + 8));
			pWVar41 = this.buttons;
			if (pWVar41 != null) {
				if ((uint)pWVar41.Length < 2) {
		LAB_027dbd70:
					ThrowIndexOutOfRangeException();
				}
				pWVar28 = pWVar41[1];
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_c0[8] = false;
				auStack_c0._9_3_ = 0;
				auStack_c0._12_4_ = 0.0;
				uStack_b0 = 0;
				auStack_a8._0_8_ = auStack_a8._0_8_ & 0xffffffff00000000;
				System_Nullable<Color>.ctor((auStack_c0 + 8), Wardraft_Match_MatchBoard.LeaveRed, Method_System_Nullable<Color>__ctor__);
				if (pWVar28 != null) {
					pMVar32 = 0x0;
					auStack_d0._8_8_ = uStack_b0;
					auStack_d0._0_8_ = auStack_c0._8_8_;
					auStack_c0._0_4_ = auStack_a8._0_4_;
					Wardraft_Match_UiButton.SetTint(pWVar28,auStack_d0);
					Wardraft_Match_MatchBoard.SetActive(this.buttonCheck,false,pMVar32);
					pWVar41 = this.buttons;
					if (pWVar41 != null) {
						if ((uint)pWVar41.Length < 2) goto LAB_027dbd70;
						if ((pWVar41[1] != null) && (pTVar53 = pWVar41[1].Label, pTVar53 != null)) {
							(*(pTVar53.klass.vtable)._66_set_text.methodPtr) (pTVar53,"LEAVE",(pTVar53.klass.vtable)._66_set_text.method);
							if ((__this_00.Roster != null) && (pSVar51 = __this_00.Roster.entries, pSVar51 != null)) {
								pSVar37 = pSVar51.klass;
								uVar7._0_1_ = (pSVar37._2).rank;
								uVar7._1_1_ = (pSVar37._2).minimumAlignment;
								uVar46 = (ulong)uVar7;
								if (uVar46 != 0) {
									piVar49 = &((pSVar37._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar49 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar21 = &(pSVar37.vtable)._0_Equals + *piVar49;
											goto LAB_027db784;
										}
										uVar46 = uVar46 - 1;
										piVar49 = piVar49 + 4;
									} while (uVar46 != 0);
								}
								pVVar21 = (VirtualInvokeData *) func_0x025e35b8(pSVar51, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027db784:
								plVar22 = (long *)(*pVVar21.methodPtr)(pSVar51,pVVar21.method);
								iVar20 = 0;
								iVar19 = 0;
								do {
									lVar38 = *plVar22;
									uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
									if (uVar46 != 0) {
										piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar49 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
												goto LAB_027db7fc;
											}
											uVar46 = uVar46 - 1;
											piVar49 = piVar49 + 4;
										} while (uVar46 != 0);
									}
									puVar23 = (undefined8 *) func_0x025e35b8(plVar22,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027db7fc:
									uVar46 = (*(code *)*puVar23)(plVar22,puVar23[1]);
									if ((uVar46 & 1) == 0) {
										if (plVar22 == (long *)0x0) goto LAB_027db904;
										lVar38 = *plVar22;
										uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
										if (uVar46 == 0) goto LAB_027db8dc;
										piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
										goto LAB_027db8c4;
									}
									lVar38 = *plVar22;
									uVar46 = (ulong)*(ushort *)(lVar38 + 0x12e);
									if (uVar46 != 0) {
										piVar49 = (int *)(*(long *)(lVar38 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar49 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar23 = (undefined8 *)(lVar38 + (long)*piVar49 * 0x10 + 0x138);
												goto LAB_027db858;
											}
											uVar46 = uVar46 - 1;
											piVar49 = piVar49 + 4;
										} while (uVar46 != 0);
									}
									puVar23 = (undefined8 *) func_0x025e35b8(plVar22, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027db858:
									pWVar24 = (*(code *)*puVar23)(plVar22,puVar23[1]);
									if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar17 = Wardraft_Match_MatchRoster.IsPresent(pWVar24);
									if (bVar17) {
										iVar20 = iVar20 + 1;
										iVar19 = iVar19 + (uint)pWVar24.ready;
									}
								} while( true );
							}
						}
					}
				}
			}
		}
		LAB_027dbd2c:
		ThrowNullReferenceException();
	}

	private void ModeTitle()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.title;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pTVar3,null);
		if (!bVar1) {
			pSVar2 = Wardraft_Match_ModeNames.get_Current();
			if (pSVar2 != this.shownTitle) {
				this.shownTitle = pSVar2;
				func_0x026009b8(&this.shownTitle,pSVar2);
				pTVar3 = this.title;
				if (pTVar3 != null) {
					(*(pTVar3.klass.vtable)._66_set_text.methodPtr) (pTVar3,pSVar2,(pTVar3.klass.vtable)._66_set_text.method);
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void FillLobby(MatchDirector dir, int secs, int dots)
	{
		byte bVar1;
		uint uVar2;
		int capacity;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		bool bVar10;
		VirtualInvokeData *pVVar11;
		long *plVar12;
		undefined8 *puVar13;
		Wardraft_Match_RosterEntry_o *pWVar14;
		Wardraft_Combat_DeathScreenSettings_o *pWVar15;
		Wardraft_Match_MatchDirector_c *pWVar16;
		System_String_o *pSVar17;
		System_String_o *value;
		System_Text_StringBuilder_o *pSVar18;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar19;
		UnityEngine_Mesh_o *plate;
		MethodInfo *in_x7;
		char cVar20;
		System_Collections_Generic_List_RosterEntry__c *pSVar21;
		long lVar22;
		System_String_array *pSVar23;
		Wardraft_Match_UiButton_array *pWVar24;
		Wardraft_Match_MatchBoard_StaticFields *pWVar25;
		TMPro_TextMeshPro_array *pTVar26;
		ulong uVar27;
		ulong uVar28;
		int *piVar29;
		System_Collections_Generic_List_RosterEntry__o *pSVar30;
		System_String_o **ppSVar31;
		int iVar32;
		Wardraft_Match_UiButton_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_GameObject_o *go;
		int iVar33;
		TMPro_TextMeshPro_o *pTVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		undefined4 uVar39;
		UnityEngine_Color_o UVar40;
		System_Nullable_Color__o SStack_c0;
		System_Nullable_Color__o SStack_a8;
		System_Nullable_Color__o SStack_90;
		uint uStack_74;

		uStack_74 = 0;
		SStack_90.hasValue = false;
		SStack_90._1_3_ = 0;
		SStack_90.value.r = 0.0;
		SStack_90.value.g = 0.0;
		SStack_90.value.b = 0.0;
		SStack_90.value.a = 0.0;
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (((dir != null) && (dir.Roster != null)) && (pSVar30 = dir.Roster.entries, pSVar30 != null)) {
			pSVar21 = pSVar30.klass;
			uVar3._0_1_ = (pSVar21._2).rank;
			uVar3._1_1_ = (pSVar21._2).minimumAlignment;
			uVar27 = (ulong)uVar3;
			if (uVar27 != 0) {
				piVar29 = &((pSVar21._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar11 = &(pSVar21.vtable)._0_Equals + *piVar29;
						goto LAB_027dc1f0;
					}
					uVar27 = uVar27 - 1;
					piVar29 = piVar29 + 4;
				} while (uVar27 != 0);
			}
			pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar30,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027dc1f0:
			plVar12 = (long *)(*pVVar11.methodPtr)(pSVar30,pVVar11.method);
			iVar33 = 0;
			iVar32 = 0;
			do {
				lVar22 = *plVar12;
				uVar27 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar27 != 0) {
					piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar29 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
							goto LAB_027dc278;
						}
						uVar27 = uVar27 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar27 != 0);
				}
				puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027dc278:
				uVar27 = (*(code *)*puVar13)(plVar12,puVar13[1]);
				if ((uVar27 & 1) == 0) {
					if (plVar12 == (long *)0x0) goto LAB_027dc378;
					lVar22 = *plVar12;
					uVar27 = (ulong)*(ushort *)(lVar22 + 0x12e);
					if (uVar27 == 0) goto LAB_027dc350;
					piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					goto LAB_027dc338;
				}
				lVar22 = *plVar12;
				uVar27 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar27 != 0) {
					piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
							goto LAB_027dc2d4;
						}
						uVar27 = uVar27 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar27 != 0);
				}
				puVar13 = (undefined8 *) func_0x025e35b8(plVar12,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027dc2d4:
				pWVar14 = (*(code *)*puVar13)(plVar12,puVar13[1]);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = Wardraft_Match_MatchRoster.IsPresent(pWVar14);
				if (bVar10) {
					iVar33 = iVar33 + 1;
					iVar32 = iVar32 + (uint)pWVar14.ready;
				}
			} while( true );
		}
		goto LAB_027dce58;
		while( true ) {
			uVar28 = uVar28 - 1;
			piVar29 = piVar29 + 4;
			if (uVar28 == 0) break;
		LAB_027dcd88:
			if (*(System_IDisposable_c **)(piVar29 + -2) == System_IDisposable_TypeInfo) {
				puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
				goto LAB_027dcdbc;
			}
		}
		LAB_027dcda0:
		pMVar19 = 0x0;
		puVar13 = (undefined8 *)func_0x025e35b8(plVar12);
		LAB_027dcdbc:
		(*(code *)*puVar13)(plVar12,puVar13[1]);
		LAB_027dcdc8:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar27,pMVar19);
		return;
		while( true ) {
			uVar27 = uVar27 - 1;
			piVar29 = piVar29 + 4;
			if (uVar27 == 0) break;
		LAB_027dc338:
			if (*(System_IDisposable_c **)(piVar29 + -2) == System_IDisposable_TypeInfo) {
				puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
				goto LAB_027dc36c;
			}
		}
		LAB_027dc350:
		puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_IDisposable_TypeInfo,0);
		LAB_027dc36c:
		(*(code *)*puVar13)(plVar12,puVar13[1]);
		LAB_027dc378:
		pTVar34 = this.status;
		bVar1 = dir._Phase_k__BackingField & 0xfe;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if ((pWVar15 == null) || (pTVar34 == null)) goto LAB_027dce58;
		uVar27 = (ulong)(uint)(pWVar15.titleColor).a;
		(*(pTVar34.klass.vtable)._23_set_color.methodPtr) ((pWVar15.titleColor).r,(pWVar15.titleColor).g,(pWVar15.titleColor).b,uVar27,pTVar34, (pTVar34.klass.vtable)._23_set_color.method);
		uVar39 = (undefined4)(uVar27 >> 0x20);
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (dir._Phase_k__BackingField == 1) {
			pTVar34 = this.status;
			if (pTVar34 == null) goto LAB_027dce58;
			if (secs < 4) {
				(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,"GET READY",(pTVar34.klass.vtable)._66_set_text.method);
			}
			else {
				TMPro_TMP_Text.SetText(pTVar34,"STARTING IN {0}:{1:00}",(float)((uint)secs / 0x3c), (float)((uint)secs % 0x3c));
			}
			pTVar34 = this.sub;
			pSVar17 = "{0} / {1} READY";
			uVar6 = SStack_c0._0_8_;
			uVar7 = SStack_c0.value._4_8_;
			fVar35 = SStack_c0.value.a;
			if (pTVar34 == null) goto LAB_027dce58;
		LAB_027dc6a0:
			TMPro_TMP_Text.SetText(pTVar34,pSVar17,(float)iVar32,(float)iVar33);
		}
		else if ((dir._Phase_k__BackingField & 0xfe) == 2) {
			pTVar34 = this.status;
			if (pTVar34 == null) goto LAB_027dce58;
			(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,"MATCH IN PROGRESS",(pTVar34.klass.vtable)._66_set_text.method);
			pTVar34 = this.sub;
			uVar6 = SStack_c0._0_8_;
			uVar7 = SStack_c0.value._4_8_;
			fVar35 = SStack_c0.value.a;
			if (pTVar34 == null) goto LAB_027dce58;
			if (dir._Phase_k__BackingField == 2) {
				iVar32 = secs / 0x3c;
				iVar33 = secs % 0x3c;
				pSVar17 = "ENDS IN {0}:{1:00}";
				goto LAB_027dc6a0;
			}
			(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,"ENDING",(pTVar34.klass.vtable)._66_set_text.method);
		}
		else {
			pWVar16 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar16 = func_0x02600b6c();
			}
			bVar10 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar16);
			if ((bVar10) && (dir._PhaseEndMs_k__BackingField != 0)) {
				pTVar34 = this.status;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = SStack_c0._0_8_;
				uVar7 = SStack_c0.value._4_8_;
				fVar35 = SStack_c0.value.a;
				if (pTVar34 == null) goto LAB_027dce58;
				TMPro_TMP_Text.SetText(pTVar34,"WAITING FOR PLAYERS {0}/{1}",(float)iVar33, (float)Wardraft_Match_MatchDirector.Capacity);
				fVar35 = Wardraft_Match_MatchDirector.get_LobbyElapsed(dir,method_00);
				capacity = Wardraft_Match_MatchDirector.Capacity;
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar17 = Wardraft_Match_DzPubLobby.BlockedReason(fVar35,iVar33,capacity);
				uVar6 = SStack_c0._0_8_;
				uVar7 = SStack_c0.value._4_8_;
				fVar35 = SStack_c0.value.a;
				if (pSVar17 == null) goto LAB_027dce58;
				uVar2 = secs & (secs >> 0x1f ^ 0xffffffffU);
				if (pSVar17._stringLength < 1) {
					if (this.sub == null) goto LAB_027dce58;
					uVar39 = 0;
					TMPro_TMP_Text.SetText(this.sub,"STARTS IN {0}:{1:00}  -  {2} / {3} READY",(float)(uVar2 / 0x3c), (float)(uVar2 % 0x3c),(float)iVar32,(float)iVar33);
				}
				else {
					if ((((this.sb == null) || (pSVar18 = System_Text_StringBuilder.Clear(this.sb), uVar6 = SStack_c0._0_8_, uVar7 = SStack_c0.value._4_8_, fVar35 = SStack_c0.value.a, pSVar18 == null)) || (pSVar18 = System_Text_StringBuilder.Append(pSVar18,"STARTS IN "), uVar6 = SStack_c0._0_8_, uVar7 = SStack_c0.value._4_8_, fVar35 = SStack_c0.value.a, pSVar18 == null)) || (pSVar18 = System_Text_StringBuilder.Append(pSVar18,uVar2 / 0x3c), uVar6 = SStack_c0._0_8_, uVar7 = SStack_c0.value._4_8_, fVar35 = SStack_c0.value.a, pSVar18 == null)) goto LAB_027dce58;
					pSVar18 = System_Text_StringBuilder.Append(pSVar18,0x3a);
					uStack_74 = uVar2 % 0x3c;
					value = System_Int32.ToString((int)&uStack_74,"00");
					uVar6 = SStack_c0._0_8_;
					uVar7 = SStack_c0.value._4_8_;
					fVar35 = SStack_c0.value.a;
					if (((pSVar18 == null) || (pSVar18 = System_Text_StringBuilder.Append(pSVar18,value), uVar6 = SStack_c0._0_8_, uVar7 = SStack_c0.value._4_8_, fVar35 = SStack_c0.value.a, pSVar18 == null)) || (pSVar18 = System_Text_StringBuilder.Append(pSVar18,"  -  "), uVar6 = SStack_c0._0_8_, uVar7 = SStack_c0.value._4_8_, fVar35 = SStack_c0.value.a, pSVar18 == null)) goto LAB_027dce58;
					System_Text_StringBuilder.Append(pSVar18,pSVar17);
					uVar6 = SStack_c0._0_8_;
					uVar7 = SStack_c0.value._4_8_;
					fVar35 = SStack_c0.value.a;
					if (this.sub == null) goto LAB_027dce58;
					TMPro_TMP_Text.SetText(this.sub,this.sb);
				}
			}
			else {
				pTVar34 = this.status;
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar23 = Wardraft_Match_MatchBoard.Waiting;
				uVar6 = SStack_c0._0_8_;
				uVar7 = SStack_c0.value._4_8_;
				fVar35 = SStack_c0.value.a;
				if (pSVar23 == null) goto LAB_027dce58;
				if ((uint)pSVar23.Length <= (uint)dots) goto LAB_027dce5c;
				if (pTVar34 == null) goto LAB_027dce58;
				(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,pSVar23[dots],(pTVar34.klass.vtable)._66_set_text.method);
				pTVar34 = this.sub;
				ppSVar31 = &"";
				if (iVar33 < 2) {
					pWVar16 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar16 = func_0x02600b6c();
					}
					bVar10 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar16);
					if (!bVar10) {
						ppSVar31 = &"READY UP TO PLAY SOLO";
					}
				}
				uVar6 = SStack_c0._0_8_;
				uVar7 = SStack_c0.value._4_8_;
				fVar35 = SStack_c0.value.a;
				if (pTVar34 == null) goto LAB_027dce58;
				(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,*ppSVar31,(pTVar34.klass.vtable)._66_set_text.method);
			}
		}
		pTVar34 = this.header;
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (pTVar34 == null) goto LAB_027dce58;
		ppSVar31 = &"PLAYER<pos=76%>STATUS";
		if (bVar1 != 2) {
			ppSVar31 = &"PLAYER<pos=76%>READY";
		}
		(*(pTVar34.klass.vtable)._66_set_text.methodPtr) (pTVar34,*ppSVar31,(pTVar34.klass.vtable)._66_set_text.method);
		pWVar24 = this.buttons;
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (pWVar24 == null) goto LAB_027dce58;
		if ((int)pWVar24.Length == 0) goto LAB_027dce5c;
		if (pWVar24[0] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar24[0],bVar1 != 2);
		pWVar24 = this.buttons;
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (pWVar24 == null) goto LAB_027dce58;
		if ((uint)pWVar24.Length < 2) goto LAB_027dce5c;
		if (pWVar24[1] == null) goto LAB_027dce58;
		Wardraft_Match_UiButton.Show(pWVar24[1],false);
		if (bVar1 == 2) {
		LAB_027dc800:
			bVar10 = false;
		LAB_027dc82c:
			bVar5 = true;
		}
		else {
			bVar10 = Wardraft_Match_MatchDirector.get_ReadyAllowed(dir,method_01);
			if (bVar10) {
				pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(dir,method_02);
				if (pWVar14 == null) goto LAB_027dc800;
				bVar10 = pWVar14.ready != false;
				goto LAB_027dc82c;
			}
			bVar5 = false;
			bVar10 = false;
		}
		pWVar24 = this.buttons;
		uVar6 = SStack_c0._0_8_;
		uVar7 = SStack_c0.value._4_8_;
		fVar35 = SStack_c0.value.a;
		if (pWVar24 == null) goto LAB_027dce58;
		if ((int)pWVar24.Length == 0) goto LAB_027dce5c;
		__this_00 = pWVar24[0];
		if (bVar5) {
			if (bVar10) {
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar25 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
				fVar35 = (pWVar25.LeaveRed).r;
				fVar36 = (pWVar25.LeaveRed).g;
				fVar37 = (pWVar25.LeaveRed).b;
				fVar38 = (pWVar25.LeaveRed).a;
				goto LAB_027dc8ac;
			}
			SStack_90.hasValue = false;
			SStack_90._1_3_ = 0;
			SStack_90.value.r = 0.0;
			SStack_90.value.g = 0.0;
			SStack_90.value.b = 0.0;
			SStack_90.value.a = 0.0;
			uVar8 = SStack_90.value._4_8_;
			uVar9 = SStack_90._0_8_;
			fVar36 = SStack_90.value.a;
		}
		else {
			if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar25 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			fVar35 = (pWVar25.GreyedTint).r;
			fVar36 = (pWVar25.GreyedTint).g;
			fVar37 = (pWVar25.GreyedTint).b;
			fVar38 = (pWVar25.GreyedTint).a;
		LAB_027dc8ac:
			SStack_a8.hasValue = false;
			SStack_a8._1_3_ = 0;
			SStack_a8.value.r = 0.0;
			SStack_a8.value.g = 0.0;
			SStack_a8.value.b = 0.0;
			SStack_a8.value.a = 0.0;
			UVar40.g = fVar36;
			UVar40.r = fVar35;
			UVar40.a = fVar38;
			UVar40.b = fVar37;
			uVar39 = 0;
			System_Nullable<Color>.ctor(&SStack_a8,UVar40,Method_System_Nullable<Color>__ctor__);
			uVar8 = SStack_a8.value._4_8_;
			uVar9 = SStack_a8._0_8_;
			fVar36 = SStack_a8.value.a;
			uVar6 = SStack_c0._0_8_;
			uVar7 = SStack_c0.value._4_8_;
			fVar35 = SStack_c0.value.a;
		}
		SStack_c0.value.a = fVar36;
		SStack_c0._0_8_ = uVar9;
		SStack_c0.value._4_8_ = uVar8;
		SStack_90._0_8_ = SStack_c0._0_8_;
		SStack_90.value._4_8_ = SStack_c0.value._4_8_;
		SStack_90.value.a = SStack_c0.value.a;
		if (__this_00 != null) {
			Wardraft_Match_UiButton.SetTint(__this_00,&SStack_c0);
			pWVar24 = this.buttons;
			uVar6 = SStack_c0._0_8_;
			uVar7 = SStack_c0.value._4_8_;
			fVar35 = SStack_c0.value.a;
			if (pWVar24 != null) {
				if ((int)pWVar24.Length == 0) goto LAB_027dce5c;
				if (pWVar24[0] != null) {
					pTVar34 = pWVar24[0].Label;
					if (bVar5) {
						if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
						uVar6 = SStack_c0._0_8_;
						uVar7 = SStack_c0.value._4_8_;
						fVar35 = SStack_c0.value.a;
						if (pWVar15 == null) goto LAB_027dce58;
						fVar36 = (pWVar15.titleColor).r;
						fVar37 = (pWVar15.titleColor).g;
						fVar38 = (pWVar15.titleColor).b;
						uVar27 = (ulong)(uint)(pWVar15.titleColor).a;
					}
					else {
						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar40 = Wardraft_Match_MatchUi.get_Dim();
						uVar27 = CONCAT44(uVar39,UVar40.a);
						fVar38 = UVar40.b;
						fVar37 = UVar40.g;
						fVar36 = UVar40.r;
					}
					uVar6 = SStack_c0._0_8_;
					uVar7 = SStack_c0.value._4_8_;
					fVar35 = SStack_c0.value.a;
					if (pTVar34 != null) {
						(*(pTVar34.klass.vtable)._23_set_color.methodPtr) (fVar36,fVar37,fVar38,uVar27,pTVar34, (pTVar34.klass.vtable)._23_set_color.method);
						uVar6 = SStack_c0._0_8_;
						uVar7 = SStack_c0.value._4_8_;
						fVar35 = SStack_c0.value.a;
						if (bVar1 == 2) {
							pTVar34 = this.footer;
							if (pTVar34 == null) goto LAB_027dce58;
							pMVar19 = (pTVar34.klass.vtable)._66_set_text.method;
							(*(pTVar34.klass.vtable)._66_set_text.methodPtr)(pTVar34,"YOU'LL JOIN THE NEXT MATCH");
						}
						else {
							pWVar24 = this.buttons;
							if (pWVar24 == null) goto LAB_027dce58;
							if ((int)pWVar24.Length == 0) {
		LAB_027dce5c:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar24[0] == null) goto LAB_027dce58;
							__this_01 = pWVar24[0].Root;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar6 = SStack_c0._0_8_;
							uVar7 = SStack_c0.value._4_8_;
							fVar35 = SStack_c0.value.a;
							if (__this_01 == null) goto LAB_027dce58;
							UnityEngine_Transform.set_localPosition(__this_01,(UnityEngine_Vector3_o)(ZEXT412(0xbecf5c29) << 0x20));
							pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(dir,method_03);
							if (pWVar14 == null) {
								bVar10 = false;
							}
							else {
								bVar10 = pWVar14.ready != false;
							}
							pWVar24 = this.buttons;
							uVar6 = SStack_c0._0_8_;
							uVar7 = SStack_c0.value._4_8_;
							fVar35 = SStack_c0.value.a;
							if (pWVar24 == null) goto LAB_027dce58;
							if ((int)pWVar24.Length == 0) goto LAB_027dce5c;
							if ((pWVar24[0] == null) || (pTVar34 = pWVar24[0].Label, pTVar34 == null)) goto LAB_027dce58;
							ppSVar31 = &"UNREADY";
							if (!bVar10) {
								ppSVar31 = &"READY UP";
							}
							pMVar19 = (pTVar34.klass.vtable)._66_set_text.method;
							(*(pTVar34.klass.vtable)._66_set_text.methodPtr)(pTVar34,*ppSVar31);
							go = this.buttonCheck;
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchBoard.SetActive(go,false,pMVar19);
							pTVar34 = this.footer;
							uVar6 = SStack_c0._0_8_;
							uVar7 = SStack_c0.value._4_8_;
							fVar35 = SStack_c0.value.a;
							if (pTVar34 == null) goto LAB_027dce58;
							ppSVar31 = &"PRESS AGAIN TO CANCEL";
							if (!bVar10) {
								ppSVar31 = &"POINT + TRIGGER";
							}
							if (!bVar5) {
								ppSVar31 = &"READY IS NOT AVAILABLE YET";
							}
							pMVar19 = (pTVar34.klass.vtable)._66_set_text.method;
							(*(pTVar34.klass.vtable)._66_set_text.methodPtr)(pTVar34,*ppSVar31);
						}
						uVar6 = SStack_c0._0_8_;
						uVar7 = SStack_c0.value._4_8_;
						fVar35 = SStack_c0.value.a;
						if ((dir.Roster != null) && (pSVar30 = dir.Roster.entries, pSVar30 != null)) {
							pSVar21 = pSVar30.klass;
							uVar4._0_1_ = (pSVar21._2).rank;
							uVar4._1_1_ = (pSVar21._2).minimumAlignment;
							uVar27 = (ulong)uVar4;
							if (uVar27 != 0) {
								piVar29 = &((pSVar21._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
										pVVar11 = &(pSVar21.vtable)._0_Equals + *piVar29;
										goto LAB_027dcb44;
									}
									uVar27 = uVar27 - 1;
									piVar29 = piVar29 + 4;
								} while (uVar27 != 0);
							}
							pMVar19 = 0x0;
							pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pSVar30);
		LAB_027dcb44:
							plVar12 = (long *)(*pVVar11.methodPtr)(pSVar30,pVVar11.method);
							uVar27 = 0;
							do {
								lVar22 = *plVar12;
								uVar28 = (ulong)*(ushort *)(lVar22 + 0x12e);
								if (uVar28 != 0) {
									piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar29 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
											goto LAB_027dcba8;
										}
										uVar28 = uVar28 - 1;
										piVar29 = piVar29 + 4;
									} while (uVar28 != 0);
								}
								pMVar19 = 0x0;
								puVar13 = (undefined8 *)func_0x025e35b8(plVar12);
		LAB_027dcba8:
								uVar28 = (*(code *)*puVar13)(plVar12,puVar13[1]);
								if ((uVar28 & 1) == 0) {
									if (plVar12 == (long *)0x0) goto LAB_027dcdc8;
									lVar22 = *plVar12;
									uVar28 = (ulong)*(ushort *)(lVar22 + 0x12e);
									if (uVar28 == 0) goto LAB_027dcda0;
									piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									goto LAB_027dcd88;
								}
								lVar22 = *plVar12;
								uVar28 = (ulong)*(ushort *)(lVar22 + 0x12e);
								if (uVar28 != 0) {
									piVar29 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
											puVar13 = (undefined8 *)(lVar22 + (long)*piVar29 * 0x10 + 0x138);
											goto LAB_027dcc04;
										}
										uVar28 = uVar28 - 1;
										piVar29 = piVar29 + 4;
									} while (uVar28 != 0);
								}
								pMVar19 = 0x0;
								puVar13 = (undefined8 *)func_0x025e35b8(plVar12);
		LAB_027dcc04:
								pWVar14 = (*(code *)*puVar13)(plVar12,puVar13[1]);
								if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = Wardraft_Match_MatchRoster.IsPresent(pWVar14);
								if ((uVar27 < 0x10) && (bVar10)) {
									iVar33 = pWVar14.uid;
									iVar32 = dir._LocalUid_k__BackingField;
									System_Text_StringBuilder.Clear(this.sb);
									Wardraft_Match_MatchBoard.AppendName(this,pWVar14,pMVar19);
									System_Text_StringBuilder.Append(this.sb,"<pos=76%>");
									pSVar18 = this.sb;
									if (bVar1 == 2) {
										lVar22 = 0xd0;
										if (pWVar14.inMatch != false) {
											lVar22 = 200;
										}
										System_Text_StringBuilder.Append(pSVar18,*(System_String_o **)((long)&this.klass + lVar22));
									}
									else {
										lVar22 = 0xe0;
										if (pWVar14.ready != false) {
											lVar22 = 0xd8;
										}
										System_Text_StringBuilder.Append(pSVar18,*(System_String_o **)((long)&this.klass + lVar22));
									}
									if (iVar33 == iVar32) {
										plate = this.plateMe;
									}
									else {
										plate = 0x0;
									}
									if (bVar1 == 2) {
										cVar20 = '\0';
									}
									else {
										cVar20 = pWVar14.ready;
									}
									Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar27,plate,iVar33 == iVar32,0,bVar1 != 2,cVar20 != '\0', in_x7);
									pTVar26 = this.rowText;
									pMVar19 = 0x0;
									TMPro_TMP_Text.SetText(pTVar26[uVar27],this.sb);
									uVar27 = uVar27 + 1;
								}
							} while( true );
						}
					}
				}
			}
		}
		LAB_027dce58:
		SStack_c0.value.a = fVar35;
		SStack_c0.value._4_8_ = uVar7;
		SStack_c0._0_8_ = uVar6;
		ThrowNullReferenceException();
	}

	private void FillResults(MatchDirector dir, int secs)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		UnityEngine_Color_o *pUVar7;
		UnityEngine_Color_o *pUVar8;
		UnityEngine_Color_o *pUVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar13;
		VirtualInvokeData *pVVar14;
		Wardraft_Match_RosterEntry_o *pWVar15;
		Wardraft_Match_DeathmatchSettings_o *pWVar16;
		long lVar17;
		System_String_o *pSVar18;
		Wardraft_Match_UiButton_o *pWVar19;
		long *plVar20;
		undefined8 *puVar21;
		System_Text_StringBuilder_o *pSVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar23;
		UnityEngine_Mesh_o *plate;
		int medal;
		MethodInfo *in_x7;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar24;
		TMPro_TextMeshPro_c *pTVar25;
		Wardraft_Match_UiButton_array *pWVar26;
		Wardraft_Match_MatchBoard_StaticFields *pWVar27;
		System_Collections_Generic_List_RosterEntry__c *pSVar28;
		TMPro_TextMeshPro_array *pTVar29;
		ulong uVar30;
		System_String_o **ppSVar31;
		ulong uVar32;
		int *piVar33;
		int iVar34;
		UnityEngine_Transform_o *pUVar35;
		System_Collections_Generic_List_RosterEntry__o *pSVar36;
		TMPro_TextMeshPro_o *pTVar37;
		float fVar38;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o value_01;
		System_Nullable_Color__o SStack_d0;
		System_Nullable_Color__o SStack_b8;
		System_Nullable_Color__o SStack_a0;
		System_Nullable_Color__o SStack_88;

		if (((dir == null) || (dir.Roster == null)) || (pSVar13 = Wardraft_Match_MatchRoster.get_Ranked(dir.Roster), pSVar13 == null)) goto LAB_027dbd2c;
		pSVar24 = pSVar13.klass;
		uVar1._0_1_ = (pSVar24._2).rank;
		uVar1._1_1_ = (pSVar24._2).minimumAlignment;
		uVar30 = (ulong)uVar1;
		if (uVar30 != 0) {
			piVar33 = &((pSVar24._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
					pVVar14 = pSVar24.vtable + *piVar33;
					goto LAB_027db13c;
				}
				uVar30 = uVar30 - 1;
				piVar33 = piVar33 + 4;
			} while (uVar30 != 0);
		}
		pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar13, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db13c:
		iVar12 = (*pVVar14.methodPtr)(pSVar13,pVVar14.method);
		if (iVar12 < 1) {
			pWVar15 = 0x0;
		}
		else {
			pSVar24 = pSVar13.klass;
			uVar2._0_1_ = (pSVar24._2).rank;
			uVar2._1_1_ = (pSVar24._2).minimumAlignment;
			uVar30 = (ulong)uVar2;
			if (uVar30 != 0) {
				piVar33 = &((pSVar24._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar14 = pSVar24.vtable + *piVar33;
						goto LAB_027db1b8;
					}
					uVar30 = uVar30 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar30 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar13,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db1b8:
			pWVar15 = (*pVVar14.methodPtr)(pSVar13,0,pVVar14.method);
		}
		pTVar37 = this.status;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar16 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar16 == null) || (pTVar37 == null)) goto LAB_027dbd2c;
		(*(pTVar37.klass.vtable)._23_set_color.methodPtr) ((pWVar16.gold).r,(pWVar16.gold).g,(pWVar16.gold).b,(pWVar16.gold).a,pTVar37, (pTVar37.klass.vtable)._23_set_color.method);
		if (pWVar15 == null) {
			pTVar37 = this.status;
			if (pTVar37 == null) goto LAB_027dbd2c;
			pTVar25 = pTVar37.klass;
			ppSVar31 = &"NO PLAYERS";
		LAB_027db338:
			(*(pTVar25.vtable)._66_set_text.methodPtr) (pTVar37,*ppSVar31,(pTVar25.vtable)._66_set_text.method);
			pMVar23 = extraout_x1;
		}
		else {
			if (pWVar15.kills < 1) {
				pTVar37 = this.status;
				if (pTVar37 == null) goto LAB_027dbd2c;
				pTVar25 = pTVar37.klass;
				ppSVar31 = &"NO TOP DRAFTER";
				goto LAB_027db338;
			}
			pSVar24 = pSVar13.klass;
			uVar3._0_1_ = (pSVar24._2).rank;
			uVar3._1_1_ = (pSVar24._2).minimumAlignment;
			uVar30 = (ulong)uVar3;
			if (uVar30 != 0) {
				piVar33 = &((pSVar24._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar14 = pSVar24.vtable + *piVar33;
						goto LAB_027db2a4;
					}
					uVar30 = uVar30 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar30 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar13, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027db2a4:
			iVar12 = (*pVVar14.methodPtr)(pSVar13,pVVar14.method);
			if (1 < iVar12) {
				pSVar24 = pSVar13.klass;
				uVar4._0_1_ = (pSVar24._2).rank;
				uVar4._1_1_ = (pSVar24._2).minimumAlignment;
				uVar30 = (ulong)uVar4;
				if (uVar30 != 0) {
					piVar33 = &((pSVar24._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
							pVVar14 = pSVar24.vtable + *piVar33;
							goto LAB_027db304;
						}
						uVar30 = uVar30 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar30 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar13, System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027db304:
				lVar17 = (*pVVar14.methodPtr)(pSVar13,1,pVVar14.method);
				if (lVar17 == 0) goto LAB_027dbd2c;
				if (*(int *)(lVar17 + 0x34) == 1) {
					pTVar37 = this.status;
					if (pTVar37 == null) goto LAB_027dbd2c;
					pTVar25 = pTVar37.klass;
					ppSVar31 = &"TIE FOR TOP DRAFTER";
					goto LAB_027db338;
				}
			}
			if (this.sb == null) goto LAB_027dbd2c;
			System_Text_StringBuilder.Clear(this.sb);
			if (this.sb == null) goto LAB_027dbd2c;
			pMVar23 = 0x0;
			System_Text_StringBuilder.Append(this.sb,"TOP DRAFTER: ");
			Wardraft_Match_MatchBoard.AppendName(this,pWVar15,pMVar23);
			if (this.status == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.status,this.sb);
			pMVar23 = extraout_x1_00;
		}
		pWVar15 = Wardraft_Match_MatchDirector.get_LocalEntry(dir,pMVar23);
		if (pWVar15 == null) {
		LAB_027db3f8:
			pTVar37 = this.sub;
			if (pTVar37 == null) goto LAB_027dbd2c;
			(*(pTVar37.klass.vtable)._66_set_text.methodPtr) (pTVar37,"MATCH RESULTS",(pTVar37.klass.vtable)._66_set_text.method);
		}
		else {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar15);
			if (!bVar10) goto LAB_027db3f8;
			if (this.sub == null) goto LAB_027dbd2c;
			TMPro_TMP_Text.SetText(this.sub,"MATCH RESULTS  -  YOU PLACED #{0}",(float)pWVar15.place);
		}
		pTVar37 = this.header;
		pSVar18 = System_String.Concat(this.posName,"PLAYER<pos=64%>K<pos=76%>D<pos=88%>K/D");
		if (pTVar37 == null) goto LAB_027dbd2c;
		(*(pTVar37.klass.vtable)._66_set_text.methodPtr) (pTVar37,pSVar18,(pTVar37.klass.vtable)._66_set_text.method);
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((int)pWVar26.Length == 0) goto LAB_027dbd70;
		pWVar19 = pWVar26[0];
		if (pWVar19 == null) goto LAB_027dbd2c;
		fVar38 = (pWVar19.Size).x;
		Wardraft_Match_UiButton.Show(pWVar19,true);
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((uint)pWVar26.Length < 2) goto LAB_027dbd70;
		if (pWVar26[1] == null) goto LAB_027dbd2c;
		Wardraft_Match_UiButton.Show(pWVar26[1],true);
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((int)pWVar26.Length == 0) goto LAB_027dbd70;
		if (pWVar26[0] == null) goto LAB_027dbd2c;
		pUVar35 = pWVar26[0].Root;
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar35 == null) goto LAB_027dbd2c;
		fVar38 = fVar38 * 0.5 + 0.03;
		value.x = -fVar38;
		value.y = -0.405;
		value.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar35,value);
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((uint)pWVar26.Length < 2) goto LAB_027dbd70;
		if ((pWVar26[1] == null) || (pUVar35 = pWVar26[1].Root, pUVar35 == null)) goto LAB_027dbd2c;
		value_00.y = -0.405;
		value_00.x = fVar38;
		value_00.z = 0.0;
		UnityEngine_Transform.set_localPosition(pUVar35,value_00);
		pWVar15 = Wardraft_Match_MatchDirector.get_LocalEntry(dir,method_00);
		if (pWVar15 == null) {
			bVar10 = false;
		}
		else {
			bVar10 = pWVar15.ready != false;
		}
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((int)pWVar26.Length == 0) goto LAB_027dbd70;
		if ((pWVar26[0] == null) || (pTVar37 = pWVar26[0].Label, pTVar37 == null)) goto LAB_027dbd2c;
		ppSVar31 = &"UNREADY";
		if (!bVar10) {
			ppSVar31 = &"READY UP";
		}
		(*(pTVar37.klass.vtable)._66_set_text.methodPtr) (pTVar37,*ppSVar31,(pTVar37.klass.vtable)._66_set_text.method);
		pWVar26 = this.buttons;
		if (pWVar26 == null) goto LAB_027dbd2c;
		if ((int)pWVar26.Length == 0) goto LAB_027dbd70;
		pWVar19 = pWVar26[0];
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (bVar10) goto LAB_027db5d0;
		LAB_027db5f0:
			pWVar16 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar16 == null) goto LAB_027dbd2c;
			pWVar27 = (Wardraft_Match_MatchBoard_StaticFields *)&pWVar16.readyColor;
			pUVar7 = &pWVar16.readyColor;
			pUVar8 = &pWVar16.readyColor;
			pUVar9 = &pWVar16.readyColor;
		}
		else {
			if (!bVar10) goto LAB_027db5f0;
		LAB_027db5d0:
			pWVar27 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
			pUVar7 = &pWVar27.LeaveRed;
			pUVar8 = &pWVar27.LeaveRed;
			pUVar9 = &pWVar27.LeaveRed;
		}
		value_01.r = (pWVar27.LeaveRed).r;
		value_01.g = pUVar7.g;
		value_01.b = pUVar8.b;
		value_01.a = pUVar9.a;
		SStack_88.hasValue = false;
		SStack_88._1_3_ = 0;
		SStack_88.value.r = 0.0;
		SStack_88.value.g = 0.0;
		SStack_88.value.b = 0.0;
		SStack_88.value.a = 0.0;
		System_Nullable<Color>.ctor(&SStack_88,value_01,Method_System_Nullable<Color>__ctor__);
		if (pWVar19 != null) {
			SStack_a0.value.g = SStack_88.value.g;
			SStack_a0.value.b = SStack_88.value.b;
			SStack_a0.hasValue = SStack_88.hasValue;
			SStack_a0._1_3_ = SStack_88._1_3_;
			SStack_a0.value.r = SStack_88.value.r;
			SStack_a0.value.a = SStack_88.value.a;
			Wardraft_Match_UiButton.SetTint(pWVar19,&SStack_a0);
			pWVar26 = this.buttons;
			if (pWVar26 != null) {
				if ((uint)pWVar26.Length < 2) {
		LAB_027dbd70:
					ThrowIndexOutOfRangeException();
				}
				pWVar19 = pWVar26[1];
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_b8.hasValue = false;
				SStack_b8._1_3_ = 0;
				SStack_b8.value.r = 0.0;
				SStack_b8.value.g = 0.0;
				SStack_b8.value.b = 0.0;
				SStack_b8.value.a = 0.0;
				System_Nullable<Color>.ctor(&SStack_b8,Wardraft_Match_MatchBoard.LeaveRed, Method_System_Nullable<Color>__ctor__);
				if (pWVar19 != null) {
					pMVar23 = 0x0;
					SStack_d0.value.g = SStack_b8.value.g;
					SStack_d0.value.b = SStack_b8.value.b;
					SStack_d0.hasValue = SStack_b8.hasValue;
					SStack_d0._1_3_ = SStack_b8._1_3_;
					SStack_d0.value.r = SStack_b8.value.r;
					SStack_d0.value.a = SStack_b8.value.a;
					Wardraft_Match_UiButton.SetTint(pWVar19,&SStack_d0);
					Wardraft_Match_MatchBoard.SetActive(this.buttonCheck,false,pMVar23);
					pWVar26 = this.buttons;
					if (pWVar26 != null) {
						if ((uint)pWVar26.Length < 2) goto LAB_027dbd70;
						if ((pWVar26[1] != null) && (pTVar37 = pWVar26[1].Label, pTVar37 != null)) {
							(*(pTVar37.klass.vtable)._66_set_text.methodPtr) (pTVar37,"LEAVE",(pTVar37.klass.vtable)._66_set_text.method);
							if ((dir.Roster != null) && (pSVar36 = dir.Roster.entries, pSVar36 != null)) {
								pSVar28 = pSVar36.klass;
								uVar5._0_1_ = (pSVar28._2).rank;
								uVar5._1_1_ = (pSVar28._2).minimumAlignment;
								uVar30 = (ulong)uVar5;
								if (uVar30 != 0) {
									piVar33 = &((pSVar28._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar14 = &(pSVar28.vtable)._0_Equals + *piVar33;
											goto LAB_027db784;
										}
										uVar30 = uVar30 - 1;
										piVar33 = piVar33 + 4;
									} while (uVar30 != 0);
								}
								pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar36, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027db784:
								plVar20 = (long *)(*pVVar14.methodPtr)(pSVar36,pVVar14.method);
								iVar12 = 0;
								iVar34 = 0;
								do {
									lVar17 = *plVar20;
									uVar30 = (ulong)*(ushort *)(lVar17 + 0x12e);
									if (uVar30 != 0) {
										piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
												goto LAB_027db7fc;
											}
											uVar30 = uVar30 - 1;
											piVar33 = piVar33 + 4;
										} while (uVar30 != 0);
									}
									puVar21 = (undefined8 *) func_0x025e35b8(plVar20,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027db7fc:
									uVar30 = (*(code *)*puVar21)(plVar20,puVar21[1]);
									if ((uVar30 & 1) == 0) {
										if (plVar20 == (long *)0x0) goto LAB_027db904;
										lVar17 = *plVar20;
										uVar30 = (ulong)*(ushort *)(lVar17 + 0x12e);
										if (uVar30 == 0) goto LAB_027db8dc;
										piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
										goto LAB_027db8c4;
									}
									lVar17 = *plVar20;
									uVar30 = (ulong)*(ushort *)(lVar17 + 0x12e);
									if (uVar30 != 0) {
										piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
												goto LAB_027db858;
											}
											uVar30 = uVar30 - 1;
											piVar33 = piVar33 + 4;
										} while (uVar30 != 0);
									}
									puVar21 = (undefined8 *) func_0x025e35b8(plVar20, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027db858:
									pWVar15 = (*(code *)*puVar21)(plVar20,puVar21[1]);
									if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = Wardraft_Match_MatchRoster.IsPresent(pWVar15);
									if (bVar10) {
										iVar12 = iVar12 + 1;
										iVar34 = iVar34 + (uint)pWVar15.ready;
									}
								} while( true );
							}
						}
					}
				}
			}
		}
		LAB_027dbd2c:
		ThrowNullReferenceException();
		while( true ) {
			uVar30 = uVar30 - 1;
			piVar33 = piVar33 + 4;
			if (uVar30 == 0) break;
		LAB_027db8c4:
			if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
				puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
				goto LAB_027db8f8;
			}
		}
		LAB_027db8dc:
		puVar21 = (undefined8 *)func_0x025e35b8(plVar20,System_IDisposable_TypeInfo,0);
		LAB_027db8f8:
		(*(code *)*puVar21)(plVar20,puVar21[1]);
		LAB_027db904:
		if (this.footer != null) {
			pMVar23 = 0x0;
			TMPro_TMP_Text.SetText(this.footer,"NEXT ROUND IN {0}  -  {1} / {2} READY", (float)(int)(secs & (secs >> 0x1f ^ 0xffffffffU)),(float)iVar34,(float)iVar12);
			pSVar24 = pSVar13.klass;
			uVar6._0_1_ = (pSVar24._2).rank;
			uVar6._1_1_ = (pSVar24._2).minimumAlignment;
			uVar30 = (ulong)uVar6;
			if (uVar30 != 0) {
				piVar33 = &((pSVar24._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar14 = pSVar24.vtable + *piVar33;
						goto LAB_027db984;
					}
					uVar30 = uVar30 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar30 != 0);
			}
			pMVar23 = 0x0;
			pVVar14 = (VirtualInvokeData *)func_0x025e35b8(pSVar13);
		LAB_027db984:
			plVar20 = (long *)(*pVVar14.methodPtr)(pSVar13,pVVar14.method);
			uVar30 = 0;
			do {
				lVar17 = *plVar20;
				uVar32 = (ulong)*(ushort *)(lVar17 + 0x12e);
				if (uVar32 != 0) {
					piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
							goto LAB_027db9e8;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				pMVar23 = 0x0;
				puVar21 = (undefined8 *)func_0x025e35b8(plVar20);
		LAB_027db9e8:
				uVar32 = (*(code *)*puVar21)(plVar20,puVar21[1]);
				if ((uVar32 & 1) == 0) {
		LAB_027dbc80:
					if (plVar20 == (long *)0x0) goto LAB_027dbcec;
					lVar17 = *plVar20;
					uVar32 = (ulong)*(ushort *)(lVar17 + 0x12e);
					if (uVar32 == 0) goto LAB_027dbcc4;
					piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
					goto LAB_027dbcac;
				}
				lVar17 = *plVar20;
				uVar32 = (ulong)*(ushort *)(lVar17 + 0x12e);
				if (uVar32 != 0) {
					piVar33 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
							goto LAB_027dba44;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				pMVar23 = 0x0;
				puVar21 = (undefined8 *)func_0x025e35b8(plVar20);
		LAB_027dba44:
				pWVar15 = (*(code *)*puVar21)(plVar20,puVar21[1]);
				if (uVar30 == 0x10) goto LAB_027dbc80;
				iVar12 = pWVar15.uid;
				iVar34 = dir._LocalUid_k__BackingField;
				System_Text_StringBuilder.Clear(this.sb);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar15);
				bVar11 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar15);
				if (bVar11) {
					pSVar22 = System_Text_StringBuilder.Append(this.sb,"<color=#");
					pSVar22 = System_Text_StringBuilder.Append(pSVar22,this.hexSub);
					pSVar22 = System_Text_StringBuilder.Append(pSVar22,0x3e);
					pSVar22 = System_Text_StringBuilder.Append(pSVar22,pWVar15.place);
					System_Text_StringBuilder.Append(pSVar22,"</color>");
				}
				pMVar23 = 0x0;
				System_Text_StringBuilder.Append(this.sb,this.posName);
				Wardraft_Match_MatchBoard.AppendName(this,pWVar15,pMVar23);
				pSVar22 = System_Text_StringBuilder.Append(this.sb,"<color=#");
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,this.hexSub);
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,"><pos=64%>");
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,pWVar15.kills);
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,"<pos=76%>");
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,pWVar15.deaths);
				System_Text_StringBuilder.Append(pSVar22,"<pos=88%>");
				Wardraft_Match_MatchBoard.AppendKd(this,pWVar15.kills,pWVar15.deaths,method);
				System_Text_StringBuilder.Append(this.sb,"</color>");
				if ((bVar10) && (pWVar15.place == 1)) {
					plate = this.plateGold;
		LAB_027dbc24:
					medal = pWVar15.place;
				}
				else {
					if (iVar12 != iVar34) {
						plate = 0x0;
						if (!bVar10) goto LAB_027dbc14;
						goto LAB_027dbc24;
					}
					plate = this.plateMe;
					if (bVar10) goto LAB_027dbc24;
		LAB_027dbc14:
					medal = 0;
				}
				method = (ulong)(iVar12 == iVar34);
				Wardraft_Match_MatchBoard.ShowRow(this,(int)uVar30,plate,iVar12 == iVar34,medal,false,false,in_x7);
				pTVar29 = this.rowText;
				pMVar23 = 0x0;
				TMPro_TMP_Text.SetText(pTVar29[uVar30],this.sb);
				uVar30 = uVar30 + 1;
			} while( true );
		}
		goto LAB_027dbd2c;
		while( true ) {
			uVar32 = uVar32 - 1;
			piVar33 = piVar33 + 4;
			if (uVar32 == 0) break;
		LAB_027dbcac:
			if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
				puVar21 = (undefined8 *)(lVar17 + (long)*piVar33 * 0x10 + 0x138);
				goto LAB_027dbce0;
			}
		}
		LAB_027dbcc4:
		pMVar23 = 0x0;
		puVar21 = (undefined8 *)func_0x025e35b8(plVar20);
		LAB_027dbce0:
		(*(code *)*puVar21)(plVar20,puVar21[1]);
		LAB_027dbcec:
		Wardraft_Match_MatchBoard.ClearRows(this,(int)uVar30,pMVar23);
		return;
	}

	private void AppendName(RosterEntry e)
	{
		System_String_o *value;
		int iVar1;
		uint uVar2;
		bool bVar3;
		ushort uVar4;
		int iVar5;
		System_String_o *pSVar6;
		System_Text_StringBuilder_o *pSVar7;
		System_Char_array *pSVar8;

		if (e != null) {
			bVar3 = Wardraft_Match_RosterEntry.get_Connected(e);
			if (bVar3) {
				iVar1 = e.actor;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Combat_PlayerNames.Of(iVar1);
			}
			else {
				pSVar6 = e.name;
			}
			bVar3 = System_String.IsNullOrEmpty(pSVar6);
			value = "PLAYER";
			if (!bVar3) {
				value = pSVar6;
			}
			if (((this.sb != null) && (System_Text_StringBuilder.Append(this.sb,"<noparse>"), value != null)) && (pSVar7 = this.sb, pSVar7 != null)) {
				if (value._stringLength < 0x11) {
					System_Text_StringBuilder.Append(pSVar7,value);
				}
				else {
					pSVar7 = System_Text_StringBuilder.Append(pSVar7,value,0,0xf);
					if (pSVar7 == null) goto LAB_027dd320;
					System_Text_StringBuilder.Append(pSVar7,0x2e);
				}
				pSVar6 = "</noparse>";
				pSVar7 = this.sb;
				if (pSVar7 != null) {
					if ("</noparse>" != null) {
						pSVar8 = pSVar7.m_ChunkChars;
						if (pSVar8 == null) {
							ThrowNullReferenceException(pSVar7,"</noparse>",0);
						}
						uVar2 = pSVar7.m_ChunkLength;
						iVar1 = "</noparse>"._stringLength;
						if ((int)(iVar1 + uVar2) < (int)pSVar8.Length) {
							if (iVar1 < 3) {
								if (0 < iVar1) {
									uVar4 = System_String.get_Chars("</noparse>",0);
									if ((uint)pSVar8.Length <= uVar2) {
		LAB_049bf2fc:
										ThrowIndexOutOfRangeException();
									}
									pSVar8[(int)uVar2] = uVar4;
									if (1 < iVar1) {
										uVar4 = System_String.get_Chars(pSVar6,1);
										if ((uint)pSVar8.Length <= uVar2 + 1) goto LAB_049bf2fc;
										pSVar8[(int)(uVar2 + 1)] = uVar4;
									}
								}
							}
							else {
								iVar5 = FUN_04a69330(0);
								if ((uint)pSVar8.Length <= uVar2) goto LAB_049bf2fc;
							}
							pSVar7.m_ChunkLength = iVar1 + uVar2;
						}
						else {
							FUN_049bf300(pSVar7,"</noparse>");
						}
					}
					return;
				}
			}
		}
		LAB_027dd320:
		ThrowNullReferenceException();
	}

	private void AppendKd(int k, int d)
	{
		MethodInfo *pMVar1;
		System_Text_StringBuilder_o *pSVar2;
		System_IFormatProvider_o *provider;
		System_String_o *value;
		int iVar3;
		double dVar4;
		double dVar5;
		float fVar6;
		double dStack_38;

		if (d < 1) {
			iVar3 = k * 100;
		}
		else {
			fVar6 = ((float)k * 100.0) / (float)d;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar5 = (double)fVar6;
			dVar4 = (double)func_0x05699b50(dVar5,&dStack_38);
			if (0.0 <= fVar6) {
				if (dVar4 == 0.5) {
					dVar4 = 1.0;
					goto LAB_027dd8f8;
				}
				dStack_38 = (double)(long)(dVar5 + 0.5);
			}
			else if (dVar4 == -0.5) {
				dVar4 = -1.0;
		LAB_027dd8f8:
				if (((long)dStack_38 & 1U) != 0) {
					dStack_38 = dStack_38 + dVar4;
				}
			}
			else {
				dStack_38 = (double)(long)(dVar5 + -0.5);
			}
			iVar3 = -0x80000000;
			if (dStack_38 != INFINITY) {
				iVar3 = (int)dStack_38;
			}
		}
		if ((this.sb != null) && (pSVar2 = System_Text_StringBuilder.Append(this.sb,iVar3 / 100), pSVar2 != null)) {
			System_Text_StringBuilder.Append(pSVar2,0x2e);
			if (iVar3 % 100 < 10) {
				if (this.sb == null) goto LAB_027dd9bc;
				System_Text_StringBuilder.Append(this.sb,0x30);
			}
			pSVar2 = this.sb;
			if (pSVar2 != null) {
				pMVar1 = Method_System_Text_StringBuilder_AppendSpanFormattable<int>__;
				if ((*(long *)(Method_System_Text_StringBuilder_AppendSpanFormattable<int>__ + 0x38) == 0) && (func_0x02600a0c(&System_Globalization_CultureInfo_TypeInfo), *(long *)(pMVar1 + 0x38) == 0)) {
					func_0x025e3510(pMVar1);
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				provider = FUN_04b03eb8(0);
				value = System_Int32.ToString((int)&stack0x00000000 + -0x14,0x0,provider, *(MethodInfo **)(*(long *)(pMVar1 + 0x38) + 8));
				System_Text_StringBuilder.Append(pSVar2,value);
				return;
			}
		}
		LAB_027dd9bc:
		ThrowNullReferenceException();
	}

	private void ShowRow(int i, Mesh plate, bool me, int medal, bool box, bool check)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *pUVar3;
		MethodInfo *pMVar4;
		TMPro_TextMeshPro_array *pTVar5;
		UnityEngine_MeshFilter_array *pUVar6;
		UnityEngine_GameObject_array *pUVar7;
		UnityEngine_MeshFilter_o *__this_00;

		pUVar3 = plate;
		pTVar5 = this.rowText;
		if (pTVar5 != null) {
			if ((uint)pTVar5.Length <= (uint)i) goto LAB_027dd644;
			if (pTVar5[i] != null) {
				pUVar2 = UnityEngine_Component.get_gameObject(pTVar5[i]);
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchBoard_TypeInfo);
				}
				Wardraft_Match_MatchBoard.SetActive(pUVar2,true,pUVar3);
				pUVar6 = this.rowPlate;
				if (pUVar6 != null) {
					if ((uint)pUVar6.Length <= (uint)i) goto LAB_027dd644;
					if (pUVar6[i] != null) {
						pUVar2 = UnityEngine_Component.get_gameObject(pUVar6[i]);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(plate,null);
						Wardraft_Match_MatchBoard.SetActive(pUVar2,bVar1,pMVar4);
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(plate,null);
						if (bVar1) {
							pUVar6 = this.rowPlate;
							if (pUVar6 == null) goto LAB_027dd640;
							if ((uint)pUVar6.Length <= (uint)i) goto LAB_027dd644;
							if (pUVar6[i] == null) goto LAB_027dd640;
							x =  UnityEngine_MeshFilter.get_sharedMesh(pUVar6[i]);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pMVar4 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(x,plate);
							if (bVar1) {
								pUVar6 = this.rowPlate;
								if (pUVar6 == null) goto LAB_027dd640;
								if ((uint)pUVar6.Length <= (uint)i) goto LAB_027dd644;
								if (pUVar6[i] == null) goto LAB_027dd640;
								pMVar4 = 0x0;
								UnityEngine_MeshFilter.set_sharedMesh(pUVar6[i],plate);
							}
						}
						pUVar7 = this.rowMe;
						if (pUVar7 != null) {
							if ((uint)pUVar7.Length <= (uint)i) {
		LAB_027dd644:
								ThrowIndexOutOfRangeException();
							}
							pUVar2 = pUVar7[i];
							if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchBoard.SetActive(pUVar2,me,pMVar4);
							pUVar6 = this.rowMedal;
							if (pUVar6 != null) {
								if ((uint)pUVar6.Length <= (uint)i) goto LAB_027dd644;
								if (pUVar6[i] != null) {
									pUVar2 = UnityEngine_Component.get_gameObject(pUVar6[i]);
									Wardraft_Match_MatchBoard.SetActive(pUVar2,0 < medal,pMVar4);
									pUVar7 = this.rowRing;
									if (pUVar7 != null) {
										if ((uint)pUVar7.Length <= (uint)i) goto LAB_027dd644;
										Wardraft_Match_MatchBoard.SetActive(pUVar7[i],false,pMVar4);
										if (0 < medal) {
											pUVar6 = this.rowMedal;
											if (pUVar6 == null) goto LAB_027dd640;
											if ((uint)pUVar6.Length <= (uint)i) goto LAB_027dd644;
											__this_00 = pUVar6[i];
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pUVar3 = Wardraft_Match_MatchUi.MedalMesh(medal);
											if (__this_00 == null) goto LAB_027dd640;
											pMVar4 = 0x0;
											UnityEngine_MeshFilter.set_sharedMesh(__this_00,pUVar3);
										}
										pUVar7 = this.rowBox;
										if (pUVar7 != null) {
											if ((uint)i < (uint)pUVar7.Length) {
												pUVar2 = pUVar7[i];
												if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Match_MatchBoard.SetActive(pUVar2,box,pMVar4);
												pUVar7 = this.rowCheck;
												if (pUVar7 == null) goto LAB_027dd640;
												if ((uint)i < (uint)pUVar7.Length) {
													pUVar2 = pUVar7[i];
													bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
													if (bVar1 != check) {
														if (pcRam0000000005e1ae08 == (code *)0x0) {
															pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
														}
														(*pcRam0000000005e1ae08)(pUVar2,check);
														return;
													}
													return;
												}
											}
											goto LAB_027dd644;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027dd640:
		ThrowNullReferenceException();
	}

	private void ClearRows(int from)
	{
		long lVar1;
		UnityEngine_Component_o *pUVar2;
		UnityEngine_GameObject_o *pUVar3;
		TMPro_TextMeshPro_array *pTVar4;
		UnityEngine_MeshFilter_array *pUVar5;
		UnityEngine_GameObject_array *pUVar6;
		long lVar7;
		uint uVar8;

		if (from < 0x10) {
			lVar7 = 0;
			lVar1 = (-(ulong)((uint)from >> 0x1f) & 0xfffffff800000000 | (ulong)(uint)from << 3) + 0x20;
			do {
				pTVar4 = this.rowText;
				if (pTVar4 == null) goto LAB_027dd810;
				uVar8 = from + (int)lVar7;
				if ((uint)pTVar4.Length <= uVar8) goto LAB_027dd814;
				pUVar2 = *(UnityEngine_Component_o **)((long)pTVar4.m_Items + lVar7 * 8 + lVar1 + -0x20);
				if (pUVar2 == null) {
		LAB_027dd810:
					ThrowNullReferenceException();
				}
				pUVar3 = UnityEngine_Component.get_gameObject(pUVar2);
				if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchBoard_TypeInfo);
				}
				Wardraft_Match_MatchBoard.SetActive(pUVar3,false,method);
				pUVar5 = this.rowPlate;
				if (pUVar5 == null) goto LAB_027dd810;
				if ((uint)pUVar5.Length <= uVar8) goto LAB_027dd814;
				pUVar2 = *(UnityEngine_Component_o **)((long)pUVar5.m_Items + lVar7 * 8 + lVar1 + -0x20);
				if (pUVar2 == null) goto LAB_027dd810;
				pUVar3 = UnityEngine_Component.get_gameObject(pUVar2);
				Wardraft_Match_MatchBoard.SetActive(pUVar3,false,method);
				pUVar6 = this.rowMe;
				if (pUVar6 == null) goto LAB_027dd810;
				if ((uint)pUVar6.Length <= uVar8) {
		LAB_027dd814:
					ThrowIndexOutOfRangeException();
				}
				Wardraft_Match_MatchBoard.SetActive(*(UnityEngine_GameObject_o **)((long)pUVar6.m_Items + lVar7 * 8 + lVar1 + -0x20), false,method);
				pUVar5 = this.rowMedal;
				if (pUVar5 == null) goto LAB_027dd810;
				if ((uint)pUVar5.Length <= uVar8) goto LAB_027dd814;
				pUVar2 = *(UnityEngine_Component_o **)((long)pUVar5.m_Items + lVar7 * 8 + lVar1 + -0x20);
				if (pUVar2 == null) goto LAB_027dd810;
				pUVar3 = UnityEngine_Component.get_gameObject(pUVar2);
				Wardraft_Match_MatchBoard.SetActive(pUVar3,false,method);
				pUVar6 = this.rowRing;
				if (pUVar6 == null) goto LAB_027dd810;
				if ((uint)pUVar6.Length <= uVar8) goto LAB_027dd814;
				Wardraft_Match_MatchBoard.SetActive(*(UnityEngine_GameObject_o **)((long)pUVar6.m_Items + lVar7 * 8 + lVar1 + -0x20), false,method);
				pUVar6 = this.rowBox;
				if (pUVar6 == null) goto LAB_027dd810;
				if ((uint)pUVar6.Length <= uVar8) goto LAB_027dd814;
				Wardraft_Match_MatchBoard.SetActive(*(UnityEngine_GameObject_o **)((long)pUVar6.m_Items + lVar7 * 8 + lVar1 + -0x20), false,method);
				pUVar6 = this.rowCheck;
				if (pUVar6 == null) goto LAB_027dd810;
				if ((uint)pUVar6.Length <= uVar8) goto LAB_027dd814;
				Wardraft_Match_MatchBoard.SetActive(*(UnityEngine_GameObject_o **)((long)pUVar6.m_Items + lVar7 * 8 + lVar1 + -0x20), false,method);
				lVar7 = lVar7 + 1;
			} while (0x10 - (long)from != lVar7);
		}
		return;
	}

	private static void SetActive(GameObject go, bool on)
	{
		bool bVar1;

		bVar1 = UnityEngine_GameObject.get_activeSelf(go);
		if (bVar1 != on) {
			if (pcRam0000000005e1ae08 == (code *)0x0) {
				pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			(*pcRam0000000005e1ae08)(go,on);
			return;
		}
		return;
	}

	private float RowY(int i)
	{
		return (float)i * -0.0318 + 0.16999999;
	}

	private static float get_ButtonY()
	{
		return -0.405;
	}

	private void Build()
	{
		UnityEngine_Color_o *pUVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined1 auVar8 [12];
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o top;
		UnityEngine_Color_o color_02;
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
		undefined4 uVar20;
		bool bVar21;
		Wardraft_Combat_DeathScreenSettings_o *pWVar22;
		Wardraft_Match_DeathmatchSettings_o *pWVar23;
		System_String_o *pSVar24;
		System_String_o *str1;
		System_String_o *pSVar25;
		UnityEngine_GameObject_o *pUVar26;
		TMPro_TextMeshPro_o *pTVar27;
		long lVar28;
		System_Globalization_CultureInfo_o *method_00;
		UnityEngine_MeshRenderer_o *__this_00;
		UnityEngine_Mesh_o *pUVar29;
		UnityEngine_Object_o *__this_01;
		UnityEngine_MeshFilter_o *pUVar30;
		long lVar31;
		Wardraft_Match_UiButton_o *__this_02;
		undefined8 uVar32;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar33;
		undefined4 uVar35;
		ulong uVar34;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		uint uVar39;
		ulong uVar40;
		UnityEngine_GameObject_array *pUVar41;
		TMPro_TextMeshPro_array *pTVar42;
		UnityEngine_Transform_o *pUVar43;
		UnityEngine_GameObject_o **ppUVar44;
		System_String_o **ppSVar45;
		UnityEngine_Transform_o *__this_03;
		TMPro_TextMeshPro_o **ppTVar46;
		UnityEngine_Material_o *mat;
		UnityEngine_Mesh_o *pUVar47;
		UnityEngine_Transform_o **ppUVar48;
		Wardraft_Match_UiButton_array *pWVar49;
		UnityEngine_MeshFilter_array *pUVar50;
		undefined4 uVar51;
		float fVar52;
		float __this_04;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Vector3_o local_02;
		UnityEngine_Vector3_o local_03;
		UnityEngine_Vector3_o local_04;
		UnityEngine_Color_o UVar59;
		UnityEngine_Vector2_o box;
		UnityEngine_Vector2_o box_00;
		UnityEngine_Vector2_o box_01;
		UnityEngine_Vector2_o box_02;
		UnityEngine_Vector2_o box_03;
		UnityEngine_Vector2_o box_04;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o color_03;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		uint uStack_c4;
		undefined1 auStack_c0 [8];
		UnityEngine_MeshRenderer_o *pUStack_b8;
		UnityEngine_MeshRenderer_o *pUStack_b0;
		UnityEngine_Mesh_o *pUStack_a8;

		pUStack_b0 = 0x0;
		pUStack_a8 = 0x0;
		auStack_c0 = (undefined1  [8])0x0;
		pUStack_b8 = 0x0;
		uStack_c4 = 0;
		ppUVar48 = &this.root;
		pUVar43 = *ppUVar48;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar21 = UnityEngine_Object.op_Inequality(pUVar43,null);
		if (bVar21) {
			return;
		}
		if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
		pWVar23 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar23 != null) && (this.width = pWVar23.boardWidth, pWVar22 != null))
		{
			pSVar24 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar22.subColor);
			ppSVar45 = &this.hexSub;
			*ppSVar45 = pSVar24;
			func_0x026009b8(ppSVar45,pSVar24);
			pSVar24 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar23.readyColor);
			uVar54 = (pWVar22.subColor).b;
			uVar55 = (pWVar22.subColor).a;
			uVar51 = (pWVar22.subColor).r;
			uVar53 = (pWVar22.subColor).g;
			UVar59.r = (float)uVar51 + (0.3 - (float)uVar51) * 0.5;
			UVar59.g = (float)uVar53 + (0.33 - (float)uVar53) * 0.5;
			UVar59.a = (float)uVar55 + (1.0 - (float)uVar55) * 0.5;
			UVar59.b = (float)uVar54 + (0.36 - (float)uVar54) * 0.5;
			str1 = UnityEngine_ColorUtility.ToHtmlStringRGB(UVar59);
			pSVar25 = System_String.Concat("<color=#",*ppSVar45,">IN MATCH</color>");
			this.tagInMatch = pSVar25;
			func_0x026009b8();
			pSVar25 = System_String.Concat("<color=#",str1,">WAITING</color>");
			this.tagWaiting = pSVar25;
			func_0x026009b8();
			pSVar24 = System_String.Concat("<color=#",pSVar24,">READY</color>");
			this.tagReady = pSVar24;
			func_0x026009b8();
			pSVar24 = System_String.Concat("<color=#",str1,">NOT READY</color>");
			this.tagNotReady = pSVar24;
			func_0x026009b8();
			pUVar26 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar26,"[MatchBoard]");
			if (pUVar26 != null) {
				pUVar43 = UnityEngine_GameObject.get_transform(pUVar26);
				this.root = pUVar43;
				func_0x026009b8(ppUVar48,pUVar43);
				__this_03 = this.root;
				pUVar43 = UnityEngine_Component.get_transform(this);
				if (__this_03 != null) {
					UnityEngine_Transform.SetParent(__this_03,pUVar43,false);
					pUVar43 = this.root;
					fVar56 = this.width;
					if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_MatchUi.Panel(pUVar43,fVar56,1.0,0xfd2,&pUStack_b0,&pUStack_b8);
					uVar35 = (pWVar22.titleColor).b;
					uVar9 = (pWVar22.titleColor).r;
					uVar10 = (pWVar22.titleColor).g;
					color.g = (float)uVar10;
					color.r = (float)uVar9;
					box.x = this.width * 0.6;
					color.b = (float)uVar35;
					color.a = (pWVar22.titleColor).a;
					box.y = 0.11;
					pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Title", (UnityEngine_Vector3_o)(ZEXT412(0x3ed70a3e) << 0x20),box, pWVar22.headingSize,pWVar22.headingSize * 0.6,color,0x202,true,0);
					ppTVar46 = &this.title;
					*ppTVar46 = pTVar27;
					func_0x026009b8(ppTVar46,pTVar27);
					if (*ppTVar46 != null) {
						TMPro_TMP_Text.set_characterSpacing(*ppTVar46,6.0);
						lVar28 = func_0x02600adc(string___TypeInfo,2);
						if (lVar28 != 0) {
							if (*(int *)(lVar28 + 0x18) != 0) {
								*(undefined8 *)(lVar28 + 0x20) = "DRAFT ZONE";
								func_0x026009b8((undefined8 *)(lVar28 + 0x20));
								if (1 < *(uint *)(lVar28 + 0x18)) {
									*(undefined8 *)(lVar28 + 0x28) = "DEATHMATCH";
									func_0x026009b8((undefined8 *)(lVar28 + 0x28));
									if ((int)*(ulong *)(lVar28 + 0x18) < 1) {
										fVar56 = 0.0;
									}
									else {
										uVar40 = 0;
										uVar34 = *(ulong *)(lVar28 + 0x18) & 0xffffffff;
										fVar56 = 0.0;
										do {
											if (uVar34 <= uVar40) goto LAB_027d9d34;
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											(*(pTVar27.klass.vtable)._66_set_text.methodPtr) (pTVar27,*(undefined8 *)(lVar28 + 0x20 + uVar40 * 8), (pTVar27.klass.vtable)._66_set_text.method);
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											(*(pTVar27.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar27,0,0,(pTVar27.klass.vtable)._106_ForceMeshUpdate.method);
											pTVar27 = *ppTVar46;
											if (pTVar27 == null) goto LAB_027d9d30;
											fVar52 = (float)(*(pTVar27.klass.vtable)._84_get_preferredWidth.methodPtr) (pTVar27,(pTVar27.klass.vtable). _84_get_preferredWidth.method);
											uVar34 = (ulong)*(uint *)(lVar28 + 0x18);
											uVar40 = uVar40 + 1;
											if (fVar56 <= fVar52) {
												fVar56 = fVar52;
											}
										} while ((long)uVar40 < (long)(int)*(uint *)(lVar28 + 0x18));
									}
									pTVar27 = *ppTVar46;
									pSVar24 = Wardraft_Match_ModeNames.get_Current();
									if (pTVar27 != null) {
										(*(pTVar27.klass.vtable)._66_set_text.methodPtr) (pTVar27,pSVar24,(pTVar27.klass.vtable)._66_set_text.method);
										pTVar27 = *ppTVar46;
										if (pTVar27 != null) {
											pSVar24 =  (*(pTVar27.klass.vtable)._65_get_text.methodPtr) (pTVar27,(pTVar27.klass.vtable)._65_get_text.method);
											this.shownTitle = pSVar24;
											func_0x026009b8(&this.shownTitle,pSVar24);
											pUVar43 = this.root;
											fVar52 = this.width * 0.6;
											if (fVar52 <= fVar56) {
												fVar56 = fVar52;
											}
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Match_MatchUi.AccentLines(pUVar43,0.42000002,fVar56 * 0.5 + 0.03,0.09,0xfd6);
											uVar36 = (pWVar22.titleColor).b;
											uVar11 = (pWVar22.titleColor).r;
											uVar12 = (pWVar22.titleColor).g;
											color_00.g = (float)uVar12;
											color_00.r = (float)uVar11;
											box_00.x = this.width + -0.14;
											color_00.b = (float)uVar36;
											color_00.a = (pWVar22.titleColor).a;
											box_00.y = 0.055;
											pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Status", (UnityEngine_Vector3_o)(ZEXT412(0x3ea8f5c2) << 0x20),box_00,pWVar22.causeSize,pWVar22.causeSize * 0.6,color_00,0x202,true,0);
											ppTVar46 = &this.status;
											*ppTVar46 = pTVar27;
											func_0x026009b8(ppTVar46,pTVar27);
											if (*ppTVar46 != null) {
												TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
												uVar37 = (pWVar22.subColor).b;
												uVar13 = (pWVar22.subColor).r;
												uVar14 = (pWVar22.subColor).g;
												color_01.g = (float)uVar14;
												color_01.r = (float)uVar13;
												box_01.x = this.width + -0.14;
												color_01.b = (float)uVar37;
												color_01.a = (pWVar22.subColor).a;
												box_01.y = 0.04;
												pTVar27 = Wardraft_Match_MatchUi.Text(this.root,"Sub", (UnityEngine_Vector3_o)(ZEXT412(0x3e8e5604) << 0x20), box_01,pWVar22.footerSize,pWVar22.footerSize * 0.7, color_01,0x202,false,0);
												ppTVar46 = &this.sub;
												*ppTVar46 = pTVar27;
												func_0x026009b8(ppTVar46,pTVar27);
												if (*ppTVar46 != null) {
													TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
													fVar52 = this.width;
													fVar56 = fVar52 + -0.14;
													fVar58 = fVar56 + -0.06;
													auStack_c0._4_4_ = (0.056 / fVar58) * 100.0;
													if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													method_00 = System_Globalization_CultureInfo.get_InvariantCulture();
													pSVar24 = System_Single.ToString(__this_04,(auStack_c0 + 4), "F1", method_00);
													pSVar24 = System_String.Concat("<pos=",pSVar24,"%>");
													this.posName = pSVar24;
													func_0x026009b8();
													pUVar43 = this.root;
													fVar57 = pWVar22.footerSize;
													UVar59 = Wardraft_Match_MatchUi.get_Dim();
													box_02.y = 0.035;
													box_02.x = fVar58;
													pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,"Header", (UnityEngine_Vector3_o)ZEXT812(0x3e5f3b643cf5c28f), box_02,fVar57 * 0.9,0.0,UVar59,0x201,false,0);
													ppTVar46 = &this.header;
													*ppTVar46 = pTVar27;
													func_0x026009b8(ppTVar46,pTVar27);
													if (*ppTVar46 != null) {
														TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
														pUVar43 = *ppUVar48;
														mat = pWVar22.uiMaterial;
														if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														__this_00 = Wardraft_Combat_FrostUi.Part(pUVar43,"Divider",mat,0xfd4,&pUStack_a8);
														uVar2 = (pWVar22.subColor).r;
														uVar3 = (pWVar22.subColor).g;
														color_03.g = (float)uVar3;
														color_03.r = (float)uVar2;
														color_03.b = (pWVar22.subColor).b;
														color_03.a = 0.35;
														Wardraft_Combat_FrostUi.Line(pUStack_a8,fVar56,0.0016,color_03,true,true);
														if ((__this_00 != null) && (pUVar43 = UnityEngine_Component.get_transform(__this_00), pUVar43 != null)) {
															UnityEngine_Transform.set_localPosition(pUVar43,(UnityEngine_Vector3_o)(ZEXT412(0x3e4ac084) << 0x20));
															uVar4 = (pWVar23.gold).r;
															uVar5 = (pWVar23.gold).g;
															c.g = (float)uVar5;
															c.r = (float)uVar4;
															fVar57 = (pWVar23.gold).b;
															pMVar33 = extraout_x1_00;
															if ((Wardraft_Match_MatchBoard_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar33 = extraout_x1_01;
															}
															c.a = 0.12;
															c.b = fVar57;
															pUVar29 = Wardraft_Match_MatchBoard.Flat("PlateGold",fVar56,0.029,c,pMVar33);
															this.plateGold = pUVar29;
															func_0x026009b8();
															c_00.b = 1.0;
															c_00.a = 0.06;
															c_00.r = 1.0;
															c_00.g = 1.0;
															pUVar29 = Wardraft_Match_MatchBoard.Flat("PlateMe",fVar56,0.029,c_00,method_01);
															this.plateMe = pUVar29;
															func_0x026009b8();
															UVar59 = Wardraft_Match_MatchUi.get_Accent();
															pUVar29 = Wardraft_Match_MatchBoard.Flat("Me",0.004,0.022,UVar59,method_02);
															__this_01 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
															UnityEngine_Mesh.ctor(__this_01);
															if (__this_01 != null) {
																fVar56 = fVar52 * -0.5 + 0.07;
																UnityEngine_Object.set_name(__this_01,"CheckBox");
																pUVar1 = &pWVar22.subColor;
																uVar6 = pUVar1.r;
																uVar7 = pUVar1.g;
																bottom.g = (float)uVar7;
																bottom.r = (float)uVar6;
																bottom.b = (pWVar22.subColor).b;
																uVar17 = pUVar1.r;
																uVar18 = pUVar1.g;
																uVar19 = pUVar1.b;
																top.b = (float)uVar19;
																top.g = (float)uVar18;
																top.r = (float)uVar17;
																top.a = 0.7;
																bottom.a = 0.55;
																Wardraft_Combat_FrostUi.RoundedBorder(__this_01,0.02,0.02,0.003,0.0022, bottom,top,6);
																auStack_c0 = (undefined1  [8])((ulong)auStack_c0 & 0xffffffff00000000);
																uVar39 = 0;
																do {
																	pUVar50 = this.rowPlate;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowPlate",pSVar24);
																	pUVar47 = this.plateMe;
																	if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
																	}
																	fVar52 = (float)(int)uVar39 * -0.0318 + 0.16999999;
																	auVar8._4_8_ = 0;
																	auVar8._0_4_ = fVar52;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47, (UnityEngine_Vector3_o)(auVar8 << 0x20),0xfd4);
																	if (pUVar50 == null) goto LAB_027d9d30;
																	if ((uint)pUVar50.Length <= uVar39) goto LAB_027d9d34;
																	pUVar50[(int)uVar39] = pUVar30;
																	func_0x026009b8();
																	pUVar41 = this.rowMe;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowMe",pSVar24);
																	local.x = this.width * -0.5 + 0.045;
																	local.y = fVar52;
																	local.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar29,local,0xfd6);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar41 = this.rowBox;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowBox",pSVar24);
																	local_00.y = fVar52;
																	local_00.x = fVar56 + 0.012;
																	local_00.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,__this_01,local_00,0xfd6);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar41 = this.rowCheck;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowCheck",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.get_Check();
																	local_01.y = fVar52 + 0.002;
																	local_01.x = fVar56 + 0.014;
																	local_01.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_01,0xfd7);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pUVar50 = this.rowMedal;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowMedal",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.MedalMesh(1);
																	local_02.y = fVar52;
																	local_02.x = fVar56 + 0.092;
																	local_02.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_02,0xfd6);
																	if (pUVar50 == null) goto LAB_027d9d30;
																	if ((uint)pUVar50.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar50[lVar28] = pUVar30;
																	func_0x026009b8();
																	pUVar41 = this.rowRing;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("RowRing",pSVar24);
																	pUVar47 = Wardraft_Match_MatchUi.get_MedalRing();
																	local_03.y = fVar52;
																	local_03.x = fVar56 + 0.012;
																	local_03.z = 0.0;
																	pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,pSVar24,pUVar47,local_03,0xfd7);
																	if ((pUVar30 == null) || (pUVar26 = UnityEngine_Component.get_gameObject(pUVar30), pUVar41 == null)) goto LAB_027d9d30;
																	if ((uint)pUVar41.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pUVar41[lVar28] = pUVar26;
																	func_0x026009b8();
																	pTVar42 = this.rowText;
																	uVar20 = auStack_c0._0_4_;
																	lVar28 = (long)(int)auStack_c0._0_4_;
																	pUVar43 = this.root;
																	pSVar24 = System_Int32.ToString((int)auStack_c0);
																	pSVar24 = System_String.Concat("Row",pSVar24);
																	uVar38 = (pWVar22.titleColor).b;
																	uVar15 = (pWVar22.titleColor).r;
																	uVar16 = (pWVar22.titleColor).g;
																	color_02.g = (float)uVar16;
																	color_02.r = (float)uVar15;
																	pMVar33 = 0x201;
																	color_02.b = (float)uVar38;
																	color_02.a = (pWVar22.titleColor).a;
																	local_04.y = fVar52;
																	local_04.x = 0.03;
																	local_04.z = 0.0;
																	box_03.y = 0.03;
																	box_03.x = fVar58;
																	pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,pSVar24,local_04,box_03, pWVar22.causeSize * 0.72, pWVar22.causeSize * 0.5,color_02,0x201,false,0);
																	if (pTVar42 == null) goto LAB_027d9d30;
																	if ((uint)pTVar42.Length <= (uint)uVar20) goto LAB_027d9d34;
																	pTVar42[lVar28] = pTVar27;
																	func_0x026009b8(pTVar42.m_Items + lVar28,pTVar27);
																	uVar39 = auStack_c0._0_4_ + 1;
																	auStack_c0._0_4_ = uVar39;
																} while ((int)uVar39 < 0x10);
																Wardraft_Match_MatchBoard.ClearRows(this,0,pMVar33);
																uStack_c4 = 0;
																pWVar49 = this.buttons;
																do {
																	uVar39 = uStack_c4;
																	pUVar43 = *ppUVar48;
																	pSVar24 = System_Int32.ToString((int)&uStack_c4);
																	pSVar24 = System_String.Concat("Button",pSVar24);
																	fVar56 = pWVar22.causeSize;
																	__this_02 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																	Wardraft_Match_UiButton.ctor(__this_02,pUVar43,pSVar24, (UnityEngine_Vector2_o)0x3d8f5c293e99999a,fVar56 * 0.9, 0xfd5);
																	if (pWVar49 == null) goto LAB_027d9d30;
																	if ((uint)pWVar49.Length <= uVar39) goto LAB_027d9d34;
																	pWVar49[(int)uVar39] = __this_02;
																	func_0x026009b8(pWVar49.m_Items + (int)uVar39,__this_02);
																	uStack_c4 = uStack_c4 + 1;
																	pWVar49 = this.buttons;
																} while ((int)uStack_c4 < 2);
																if (pWVar49 != null) {
																	if ((int)pWVar49.Length == 0) goto LAB_027d9d34;
																	if (pWVar49[0] != null) {
																		pUVar43 = pWVar49[0].Root;
																		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		pUVar29 = Wardraft_Match_MatchUi.get_Check();
																		pUVar30 = Wardraft_Match_MatchUi.Icon(pUVar43,"Check",pUVar29, (UnityEngine_Vector3_o) ZEXT812(0x3b03126fbdf9db24),0xfd7);
																		if (pUVar30 != null) {
																			pUVar26 = UnityEngine_Component.get_gameObject(pUVar30);
																			ppUVar44 = &this.buttonCheck;
																			*ppUVar44 = pUVar26;
																			func_0x026009b8(ppUVar44,pUVar26);
																			if (*ppUVar44 != null) {
																				UnityEngine_GameObject.SetActive(*ppUVar44,false);
																				pWVar49 = this.buttons;
																				if (pWVar49 != null) {
																					if ((int)pWVar49.Length == 0) goto LAB_027d9d34;
																					if (pWVar49[0] != null)
																					{
																						pUVar43 = pWVar49[0].Root;
																						if ((Wardraft_Match_MatchBoard_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						if (pUVar43 != null) {
																							UnityEngine_Transform.set_localPosition(pUVar43,(UnityEngine_Vector3_o) (ZEXT412(0xbecf5c29) << 0x20));
																							pWVar49 = this.buttons;
																							if (pWVar49 != null) {
																								if ((uint)pWVar49.Length < 2) goto LAB_027d9d34;
																								if (pWVar49[1] != null) {
																									Wardraft_Match_UiButton.Show(pWVar49[1],false);
																									fVar56 = this.width;
																									pUVar43 = this.root;
																									fVar52 = pWVar22.footerSize;
																									UVar59 = Wardraft_Match_MatchUi.get_Dim();
																									box_04.y = 0.035;
																									box_04.x = fVar56 + -0.2;
																									pTVar27 = Wardraft_Match_MatchUi.Text(pUVar43,"Footer", (UnityEngine_Vector3_o) (ZEXT412(0xbef0a3d7) << 0x20), box_04,fVar52 * 0.9, fVar52 * 0.6,UVar59,0x202,false,0);
																									ppTVar46 = &this.footer;
																									*ppTVar46 = pTVar27;
																									func_0x026009b8(ppTVar46,pTVar27);
																									if (*ppTVar46 != null) {
																										TMPro_TMP_Text.set_characterSpacing(*ppTVar46,2.0);
																										if ((*ppUVar48 != null) && (pUVar26 = UnityEngine_Component.get_gameObject(*ppUVar48), pUVar26 != null)) {
																											UnityEngine_GameObject.SetActive(pUVar26,false);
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
									goto LAB_027d9d30;
								}
							}
		LAB_027d9d34:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_027d9d30:
		ThrowNullReferenceException();
	}

	private static Mesh Flat(string name, float w, float h, Color c)
	{
		UnityEngine_Object_o *this;
		MethodInfo *extraout_x1;

		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo,method);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,name);
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FrostUi.Quad(this,w,h,c);
			return this;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		TMPro_TextMeshPro_array *pTVar1;
		UnityEngine_MeshFilter_array *pUVar2;
		UnityEngine_GameObject_array *pUVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		System_Text_StringBuilder_o *__this_00;

		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,0x10);
		this.rowText = pTVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.rowPlate = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.rowMedal = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.rowRing = pUVar3;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.rowBox = pUVar3;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.rowCheck = pUVar3;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.rowMe = pUVar3;
		func_0x026009b8();
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,2);
		this.buttons = pWVar4;
		func_0x026009b8();
		this.shownSig = -0x80000000;
		this.hovered = -1;
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00,0x100);
		this.sb = __this_00;
		func_0x026009b8(&this.sb,__this_00);
		this.posName = "<pos=6%>";
		func_0x026009b8();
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
		Wardraft_Match_MatchBoard_StaticFields *pWVar5;
		undefined8 *puVar6;

		pWVar5 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
		(pWVar5.LeaveRed).b = 0.2;
		(pWVar5.LeaveRed).a = 1.0;
		(pWVar5.LeaveRed).r = 0.86;
		(pWVar5.LeaveRed).g = 0.22;
		pWVar5 = Wardraft_Match_MatchBoard_TypeInfo.static_fields;
		(pWVar5.GreyedTint).b = 0.36;
		(pWVar5.GreyedTint).a = 1.0;
		(pWVar5.GreyedTint).r = 0.32;
		(pWVar5.GreyedTint).g = 0.34;
		lVar4 = func_0x02600adc(string___TypeInfo,4);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar6 = (undefined8 *)(lVar4 + 0x20);
				*puVar6 = "WAITING FOR PLAYERS";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar6 >> 0xc & 0x3f);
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
}

