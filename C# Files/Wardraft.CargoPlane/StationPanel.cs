// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class StationPanel.Buf // TypeDefIndex: 344
{
	// Fields
	public readonly List<Vector3> v; // 0x10
	public readonly List<Vector2> uv; // 0x18
	public readonly List<Vector4> r1; // 0x20
	public readonly List<Vector4> r2; // 0x28
	public readonly List<Color32> col; // 0x30
	public readonly List<int> tri; // 0x38

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Vector2__o *__this_01;
		System_Collections_Generic_List_Vector4__o *pSVar1;
		System_Collections_Generic_List_Color32__o *__this_02;
		System_Collections_Generic_List_int__o *__this_03;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = __this_00;
		func_0x026009b8(&this.v,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_01,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = __this_01;
		func_0x026009b8(&this.uv,__this_01);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.r1 = pSVar1;
		func_0x026009b8(&this.r1,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.r2 = pSVar1;
		func_0x026009b8(&this.r2,pSVar1);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<Color32>_TypeInfo);
		System_Collections_Generic_List<Color32>.ctor(__this_02,Method_System_Collections_Generic_List<Color32>__ctor__);
		this.col = __this_02;
		func_0x026009b8(&this.col,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_03,Method_System_Collections_Generic_List<int>__ctor__);
		this.tri = __this_03;
		func_0x026009b8(&this.tri,__this_03);
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class StationPanel : MonoBehaviour // TypeDefIndex: 345
{
	// Fields
	public const float PW = 0.4;
	public const float PH = 0.6;
	public const float PY = -0.05;
	public Material uiMaterial; // 0x20
	public TMP_FontAsset font; // 0x28
	public Color textColor; // 0x30
	public Color dimColor; // 0x40
	public Color goodColor; // 0x50
	public Color badColor; // 0x60
	private Mesh cyan; // 0x70
	private Mesh green; // 0x78
	private Mesh red; // 0x80
	private Material greenMat; // 0x88
	private Material redMat; // 0x90
	private Material textMat; // 0x98
	private Material backMat; // 0xA0
	private TextMeshPro title; // 0xA8
	private TextMeshPro magText; // 0xB0
	private TextMeshPro focusTitle; // 0xB8
	private readonly TextMeshPro[] labels; // 0xC0
	private readonly TextMeshPro[] values; // 0xC8
	private readonly TextMeshPro[] pros; // 0xD0
	private readonly TextMeshPro[] cons; // 0xD8
	public const int HowToLines = 4;
	private readonly TextMeshPro[] howTo; // 0xE0
	private bool built; // 0xE8
	private int layer; // 0xEC
	private const float BarX0 = -0.055;
	private const float BarW = 0.15;
	private const float BarH = 0.016;
	private static readonly float[] RowY; // 0x0
	private readonly Dictionary<Mesh, StationPanel.Buf> bufs; // 0xF0
	private static readonly StringBuilder sb; // 0x8

	// Properties
	public string[] ShownHowTo { get; }

	// Methods

	public string[] get_ShownHowTo()
	{
		bool bVar1;
		System_String_array *pSVar2;
		System_String_o *pSVar3;
		TMPro_TextMeshPro_array *pTVar4;
		System_String_o **ppSVar5;
		TMPro_TextMeshPro_o *pTVar6;
		long lVar7;
		ulong uVar8;

		lVar7 = 4;
		pSVar2 = func_0x02600adc(string___TypeInfo,4);
		ppSVar5 = pSVar2.m_Items;
		while( true ) {
			pTVar4 = this.howTo;
			if (pTVar4 == null) goto LAB_026eefc0;
			uVar8 = lVar7 - 4;
			if ((uint)pTVar4.Length <= uVar8) break;
			pTVar6 = pTVar4[lVar7 + -4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar6,null);
			pSVar3 = "";
			if (bVar1) {
				pTVar4 = this.howTo;
				if (pTVar4 == null) goto LAB_026eefc0;
				if ((uint)pTVar4.Length <= uVar8) break;
				pTVar6 = pTVar4[lVar7 + -4];
				if (pTVar6 == null) goto LAB_026eefc0;
				pSVar3 =  (*(pTVar6.klass.vtable)._65_get_text.methodPtr) (pTVar6,(pTVar6.klass.vtable)._65_get_text.method);
			}
			if (pSVar2 == null) {
		LAB_026eefc0:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar2.Length <= uVar8) break;
			*ppSVar5 = pSVar3;
			func_0x026009b8(ppSVar5);
			lVar7 = lVar7 + 1;
			ppSVar5 = ppSVar5 + 1;
			if (lVar7 == 8) {
				return pSVar2;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void Build()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Object_o *pUVar4;
		Wardraft_CargoPlane_StationPanel_o *pWVar5;
		UnityEngine_Mesh_o *pUVar6;
		TMPro_TextMeshPro_o *pTVar7;
		System_String_o *pSVar8;
		long lVar9;
		long lVar10;
		undefined8 uVar11;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		System_Single_array *pSVar12;
		System_String_array *pSVar13;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Material_o **ppUVar14;
		UnityEngine_Material_o *pUVar15;
		TMPro_TextMeshPro_array *pTVar16;
		UnityEngine_Color_o UVar18;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Vector2_o pos;
		UnityEngine_Vector2_o pos_00;
		uint uStack_7c;
		uint uStack_78;
		uint uStack_74;
		float fVar17;

		uStack_7c = 0;
		uStack_78 = 0;
		if (this.built != false) {
			return;
		}
		this.built = true;
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 == null) goto LAB_026efa04;
		iVar3 = UnityEngine_GameObject.get_layer(__this_00);
		this.layer = iVar3;
		x = this.font;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		pWVar5 = (ulong)bVar2;
		if (bVar2) {
			if (this.font == null) goto LAB_026efa04;
			pUVar15 = this.font.material;
			pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(pUVar4,pUVar15);
			if (pUVar4 == null) goto LAB_026efa04;
			UnityEngine_Object.set_name(pUVar4,"StationText");
			method_00 = 0x0;
			UnityEngine_Material.set_renderQueue(pUVar4,0xbc2);
			this.textMat = pUVar4;
			pWVar5 = func_0x026009b8(&this.textMat,pUVar4);
		}
		pUVar6 = Wardraft_CargoPlane_StationPanel.NewMesh(pWVar5,"StationPanelUi",method_00);
		this.cyan = pUVar6;
		pWVar5 = func_0x026009b8();
		pUVar6 = Wardraft_CargoPlane_StationPanel.NewMesh(pWVar5,"StationPanelGood",method_00);
		this.green = pUVar6;
		pWVar5 = func_0x026009b8();
		pUVar6 = Wardraft_CargoPlane_StationPanel.NewMesh(pWVar5,"StationPanelBad",method_00);
		this.red = pUVar6;
		func_0x026009b8(&this.red,pUVar6);
		pUVar15 = this.uiMaterial;
		pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(pUVar4,pUVar15);
		if (pUVar4 != null) {
			UnityEngine_Object.set_name(pUVar4,"StationStatsBack");
			ppUVar14 = &this.backMat;
			*ppUVar14 = pUVar4;
			func_0x026009b8(ppUVar14,pUVar4);
			if (*ppUVar14 != null) {
				bVar2 = UnityEngine_Material.HasProperty(*ppUVar14,"_Back");
				if (bVar2) {
					if (*ppUVar14 == null) goto LAB_026efa04;
					UVar18 = UnityEngine_Material.GetColor(*ppUVar14,"_Back");
					value.b = UVar18.b;
					if (*ppUVar14 == null) goto LAB_026efa04;
					fVar17 = UVar18.a;
					if (UVar18.a <= 0.9) {
						fVar17 = 0.9;
					}
					value.a = fVar17;
					value.r = (float)(int)UVar18._0_8_;
					value.g = (float)(int)((ulong)UVar18._0_8_ >> 0x20);
					UnityEngine_Material.SetColor(*ppUVar14,"_Back",value);
				}
				Wardraft_CargoPlane_StationPanel.Part(this,"Ui",this.cyan,this.backMat,in_x4);
				pUVar15 = this.uiMaterial;
				pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar4,pUVar15);
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,"StationGood");
					ppUVar14 = &this.greenMat;
					*ppUVar14 = pUVar4;
					func_0x026009b8(ppUVar14,pUVar4);
					if (*ppUVar14 != null) {
						UVar18.b = 0.45;
						UVar18.a = 1.0;
						UVar18.r = 0.3;
						UVar18.g = 0.95;
						UnityEngine_Material.SetColor(*ppUVar14,"_Color",UVar18);
						if (this.uiMaterial != null) {
							pUVar15 = this.greenMat;
							iVar3 = UnityEngine_Material.get_renderQueue(this.uiMaterial);
							if (pUVar15 != null) {
								UnityEngine_Material.set_renderQueue(pUVar15,iVar3 + 1);
								pUVar15 = this.uiMaterial;
								pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
								UnityEngine_Material.ctor(pUVar4,pUVar15);
								if (pUVar4 != null) {
									UnityEngine_Object.set_name(pUVar4,"StationBad");
									ppUVar14 = &this.redMat;
									*ppUVar14 = pUVar4;
									func_0x026009b8(ppUVar14,pUVar4);
									if (*ppUVar14 != null) {
										value_00.b = 0.25;
										value_00.a = 1.0;
										value_00.r = 1.0;
										value_00.g = 0.3;
										UnityEngine_Material.SetColor(*ppUVar14,"_Color",value_00);
										if (this.uiMaterial != null) {
											pUVar15 = this.redMat;
											iVar3 = UnityEngine_Material.get_renderQueue(this.uiMaterial);
											if (pUVar15 != null) {
												UnityEngine_Material.set_renderQueue(pUVar15,iVar3 + 1);
												Wardraft_CargoPlane_StationPanel.Part(this,"Good",this.green,this.greenMat,in_x4);
												pUVar15 = this.redMat;
												Wardraft_CargoPlane_StationPanel.Part(this,"Bad",this.red,pUVar15,in_x4);
												pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,"Title", (UnityEngine_Vector2_o)0x3e5b22d100000000, (UnityEngine_Vector2_o)0x3d0b43963ebd70a4,0x201, this.textColor,pUVar15);
												this.title = pTVar7;
												func_0x026009b8();
												uStack_74 = 0;
												do {
													uVar1 = uStack_74;
													pTVar16 = this.labels;
													pSVar8 = System_Int32.ToString((int)&uStack_74);
													pSVar8 = System_String.Concat("L",pSVar8);
													if ((Wardraft_CargoPlane_StationPanel_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_CargoPlane_StationPanel_TypeInfo);
													}
													pSVar12 = Wardraft_CargoPlane_StationPanel.RowY;
													if (pSVar12 == null) goto LAB_026efa04;
													if ((uint)pSVar12.Length <= uStack_74) goto LAB_026efa08;
													pos.y = pSVar12[(int)uStack_74];
													pos.x = -0.13;
													pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,pSVar8,pos, (UnityEngine_Vector2_o)0x3cc49ba63e000000,0x201, this.dimColor,pUVar15);
													if (pTVar16 == null) goto LAB_026efa04;
													if ((pTVar7 != null) && (lVar9 = func_0x02600b70(pTVar7,(((pTVar16.obj).klass)._1). element_class), lVar9 == 0)) goto LAB_026efa0c;
													if ((uint)pTVar16.Length <= uVar1) goto LAB_026efa08;
													pTVar16[(int)uVar1] = pTVar7;
													func_0x026009b8(pTVar16.m_Items + (int)uVar1,pTVar7);
													pTVar16 = this.labels;
													if (pTVar16 == null) goto LAB_026efa04;
													if ((uint)pTVar16.Length <= uStack_74) goto LAB_026efa08;
													pTVar7 = pTVar16[(int)uStack_74];
													if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2). cctor_finished == 0) {
														func_0x02600b6c();
													}
													pSVar13 = Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo. static_fields.StatNames;
													if (pSVar13 == null) goto LAB_026efa04;
													if ((uint)pSVar13.Length <= uStack_74) goto LAB_026efa08;
													if (pTVar7 == null) goto LAB_026efa04;
													pUVar15 = 0x0;
													TMPro_TMP_Text.SetText(pTVar7,pSVar13[(int)uStack_74],true);
													uVar1 = uStack_74;
													pTVar16 = this.values;
													lVar9 = (long)(int)uStack_74;
													pSVar8 = System_Int32.ToString((int)&uStack_74);
													pSVar8 = System_String.Concat("V",pSVar8);
													pSVar12 = Wardraft_CargoPlane_StationPanel.RowY;
													if (pSVar12 == null) goto LAB_026efa04;
													if ((uint)pSVar12.Length <= uStack_74) goto LAB_026efa08;
													pos_00.y = pSVar12[(int)uStack_74];
													pos_00.x = 0.15;
													pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,pSVar8,pos_00, (UnityEngine_Vector2_o)0x3cc49ba63dae147b,0x204, this.textColor,pUVar15);
													if (pTVar16 == null) goto LAB_026efa04;
													if ((pTVar7 != null) && (lVar10 = func_0x02600b70(pTVar7,(((pTVar16.obj).klass)._1). element_class), lVar10 == 0)) goto LAB_026efa0c;
													if ((uint)pTVar16.Length <= uVar1) goto LAB_026efa08;
													pTVar16[lVar9] = pTVar7;
													func_0x026009b8(pTVar16.m_Items + lVar9,pTVar7);
													uStack_74 = uStack_74 + 1;
												} while ((int)uStack_74 < 6);
												pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,"Mag", (UnityEngine_Vector2_o)0xbded916800000000, (UnityEngine_Vector2_o)0x3cd4fdf43ebd70a4,0x201, this.textColor,pUVar15);
												this.magText = pTVar7;
												func_0x026009b8();
												pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,"Focus", (UnityEngine_Vector2_o)0xbe1fbe7700000000, (UnityEngine_Vector2_o)0x3cc49ba63ebd70a4,0x201, this.textColor,pUVar15);
												this.focusTitle = pTVar7;
												func_0x026009b8();
												uStack_78 = 0;
												do {
													uVar1 = uStack_78;
													pTVar16 = this.pros;
													pSVar8 = System_Int32.ToString((int)&uStack_78);
													pSVar8 = System_String.Concat("P",pSVar8);
													pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,pSVar8, (UnityEngine_Vector2_o) ((ulong)(uint)((float)(int)uStack_78 * -0.023 + -0.186) << 0x20),(UnityEngine_Vector2_o)0x3c9ba5e33ebd70a4,0x201,this.goodColor,pUVar15);
													if (pTVar16 == null) goto LAB_026efa04;
													if ((pTVar7 != null) && (lVar9 = func_0x02600b70(pTVar7,(((pTVar16.obj).klass)._1). element_class), lVar9 == 0)) goto LAB_026efa0c;
													if ((uint)pTVar16.Length <= uVar1) goto LAB_026efa08;
													pTVar16[(int)uVar1] = pTVar7;
													func_0x026009b8(pTVar16.m_Items + (int)uVar1,pTVar7);
													uVar1 = uStack_78;
													pTVar16 = this.cons;
													lVar9 = (long)(int)uStack_78;
													pSVar8 = System_Int32.ToString((int)&uStack_78);
													pSVar8 = System_String.Concat("C",pSVar8);
													pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,pSVar8, (UnityEngine_Vector2_o) ((ulong)(uint)((float)(int)(uStack_78 + 1) * -0.023 + -0.186) << 0x20), (UnityEngine_Vector2_o)0x3c9ba5e33ebd70a4,0x201, this.badColor,pUVar15);
													if (pTVar16 == null) goto LAB_026efa04;
													if ((pTVar7 != null) && (lVar10 = func_0x02600b70(pTVar7,(((pTVar16.obj).klass)._1). element_class), lVar10 == 0)) goto LAB_026efa0c;
													if ((uint)pTVar16.Length <= uVar1) goto LAB_026efa08;
													pTVar16[lVar9] = pTVar7;
													func_0x026009b8(pTVar16.m_Items + lVar9,pTVar7);
													uStack_78 = uStack_78 + 1;
												} while ((int)uStack_78 < 3);
												uStack_7c = 0;
												while( true ) {
													uVar1 = uStack_7c;
													pTVar16 = this.howTo;
													pSVar8 = System_Int32.ToString((int)&uStack_7c);
													pSVar8 = System_String.Concat("H",pSVar8);
													pTVar7 = Wardraft_CargoPlane_StationPanel.Text(this,pSVar8, (UnityEngine_Vector2_o) ((ulong)(uint)((float)(int)uStack_7c * -0.023 + -0.186) << 0x20),(UnityEngine_Vector2_o)0x3c9ba5e33ebd70a4,0x201,this.textColor,pUVar15);
													if (pTVar16 == null) break;
													if ((pTVar7 != null) && (lVar9 = func_0x02600b70(pTVar7,(((pTVar16.obj).klass)._1). element_class), lVar9 == 0)) {
		LAB_026efa0c:
														uVar11 = func_0x02600cac();
														FUN_02600b5c(uVar11,0);
													}
													if ((uint)pTVar16.Length <= uVar1) {
		LAB_026efa08:
														ThrowIndexOutOfRangeException();
													}
													pTVar16[(int)uVar1] = pTVar7;
													func_0x026009b8(pTVar16.m_Items + (int)uVar1,pTVar7);
													uStack_7c = uStack_7c + 1;
													if (3 < (int)uStack_7c) {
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
		LAB_026efa04:
		ThrowNullReferenceException();
	}

	private Mesh NewMesh(string n)
	{
		UnityEngine_Object_o *__this_00;

		__this_00 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_00);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,n);
			UnityEngine_Mesh.MarkDynamic(__this_00);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void Part(string n, Mesh m, Material mat)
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
						if (pcRam0000000005e1a240 == (code *)0x0) {
							pcRam0000000005e1a240 = (code *)func_0x026009d0(&UNK_0116944c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a240)(__this_03,0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private TextMeshPro Text(string n, Vector2 pos, Vector2 size, TextAlignmentOptions align, Color c)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Object_o *x_00;
		undefined4 in_register_00005084;
		undefined4 in_register_000050a4;
		undefined4 in_register_000050c4;
		undefined4 in_register_000050e4;
		UnityEngine_Vector3_o value;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,this.layer);
			pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar2 != null) {
					value.z = -0.004;
					value._0_8_ = pos;
					UnityEngine_Transform.set_localPosition(pUVar2,value);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					x = this.font;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_026efee8;
						TMPro_TMP_Text.set_font(__this_01,this.font);
					}
					x_00 = this.textMat;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_026efee8;
						(*(__this_01.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_01,this.textMat, (__this_01.klass.vtable)._68_set_fontSharedMaterial.method);
					}
					else if (__this_01 == null) goto LAB_026efee8;
					(*(__this_01.klass.vtable)._23_set_color.methodPtr) (CONCAT44(in_register_00005084,c.r),CONCAT44(in_register_000050a4,c.g), CONCAT44(in_register_000050c4,c.b),CONCAT44(in_register_000050e4,c.a),__this_01, (__this_01.klass.vtable)._23_set_color.method);
					TMPro_TMP_Text.set_alignment(__this_01,align);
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
		LAB_026efee8:
		ThrowNullReferenceException();
	}

	private void Quad(Mesh target, Vector2 c, Vector2 s, float z, float kind, float edge, float fill)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		Wardraft_CargoPlane_StationPanel_Buf_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar7;
		System_Collections_Generic_List_Vector2__o *pSVar8;
		System_Collections_Generic_List_Vector4__o *pSVar9;
		System_Collections_Generic_List_Color32__o *__this_01;
		System_Collections_Generic_List_int__o *pSVar10;
		UnityEngine_Vector3_array *pUVar11;
		UnityEngine_Vector2_array *pUVar12;
		UnityEngine_Vector4_array *pUVar13;
		UnityEngine_Color32_array *pUVar14;
		UnityEngine_Vector4_StaticFields *pUVar15;
		System_Int32_array *pSVar16;
		System_Collections_Generic_Dictionary_Mesh__StationPanel_Buf__o *__this_02;
		UnityEngine_Color32_o item;
		int iVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		undefined1 auVar24 [16];
		UnityEngine_Vector4_o UVar25;
		Wardraft_CargoPlane_StationPanel_Buf_o *pWStack_58;

		fVar20 = s.y;
		fVar18 = s.x;
		pWStack_58 = 0x0;
		if (this.bufs != null) {
			bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.bufs, target,(Il2CppObject **)&pWStack_58,  Method_System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>_TryGetValue__);
			if (!bVar6) {
				__this_02 = this.bufs;
				auVar24 = func_0x02600c80(Wardraft_CargoPlane_StationPanel_Buf_TypeInfo);
				__this_00 = auVar24._0_8_;
				Wardraft_CargoPlane_StationPanel_Buf.ctor(__this_00,auVar24._8_8_);
				pWStack_58 = __this_00;
				if (__this_02 == null) goto LAB_026f0808;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_02, target,__this_00,  Method_System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>_set_Item__);
			}
			pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if ((pWStack_58 != null) && (pSVar7 = pWStack_58.v, pSVar7 != null)) {
				uVar1 = pSVar7._size;
				pUVar11 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pUVar11 != null) {
					item_00.x = c.x - fVar18 * 0.5;
					fVar22 = c.y - fVar20 * 0.5;
					if (uVar1 < (uint)pUVar11.Length) {
						pSVar7._size = uVar1 + 1;
						pUVar11[(int)uVar1].x = item_00.x;
						pUVar11[(int)uVar1].y = fVar22;
						pUVar11[(int)uVar1].z = z;
					}
					else {
						item_00.y = fVar22;
						item_00.z = z;
						System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					if ((pWStack_58 != null) && (pSVar7 = pWStack_58.v, pSVar7 != null)) {
						pUVar11 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pUVar11 != null) {
							uVar2 = pSVar7._size;
							fVar23 = c.x + fVar18 * 0.5;
							if (uVar2 < (uint)pUVar11.Length) {
								pSVar7._size = uVar2 + 1;
								pUVar11[(int)uVar2].x = fVar23;
								pUVar11[(int)uVar2].y = fVar22;
								pUVar11[(int)uVar2].z = z;
							}
							else {
								item_01.y = fVar22;
								item_01.x = fVar23;
								item_01.z = z;
								System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
							pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
							if ((pWStack_58 != null) && (pSVar7 = pWStack_58.v, pSVar7 != null)) {
								pUVar11 = pSVar7._items;
								pSVar7._version = pSVar7._version + 1;
								if (pUVar11 != null) {
									uVar2 = pSVar7._size;
									fVar22 = c.y + fVar20 * 0.5;
									if (uVar2 < (uint)pUVar11.Length) {
										pSVar7._size = uVar2 + 1;
										pUVar11[(int)uVar2].x = fVar23;
										pUVar11[(int)uVar2].y = fVar22;
										pUVar11[(int)uVar2].z = z;
									}
									else {
										item_02.y = fVar22;
										item_02.x = fVar23;
										item_02.z = z;
										System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
									}
									pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
									if ((pWStack_58 != null) && (pSVar7 = pWStack_58.v, pSVar7 != null)) {
										pUVar11 = pSVar7._items;
										pSVar7._version = pSVar7._version + 1;
										if (pUVar11 != null) {
											uVar2 = pSVar7._size;
											if (uVar2 < (uint)pUVar11.Length) {
												pSVar7._size = uVar2 + 1;
												pUVar11[(int)uVar2].x = item_00.x;
												pUVar11[(int)uVar2].y = fVar22;
												pUVar11[(int)uVar2].z = z;
											}
											else {
												item_03.y = fVar22;
												item_03.x = item_00.x;
												item_03.z = z;
												System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
											}
											pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
											if ((pWStack_58 != null) && (pSVar8 = pWStack_58.uv, pSVar8 != null)) {
												pUVar12 = pSVar8._items;
												pSVar8._version = pSVar8._version + 1;
												if (pUVar12 != null) {
													uVar2 = pSVar8._size;
													if (uVar2 < (uint)pUVar12.Length) {
														pSVar8._size = uVar2 + 1;
														pUVar12[(int)uVar2].x = 0.0;
														pUVar12[(int)uVar2].y = 0.0;
													}
													else {
														System_Collections_Generic_List<Vector2>.AddWithResize(pSVar8,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
													}
													pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
													if ((pWStack_58 != null) && (pSVar8 = pWStack_58.uv, pSVar8 != null)) {
														pUVar12 = pSVar8._items;
														pSVar8._version = pSVar8._version + 1;
														if (pUVar12 != null) {
															uVar2 = pSVar8._size;
															if (uVar2 < (uint)pUVar12.Length) {
																pSVar8._size = uVar2 + 1;
																pUVar12[(int)uVar2].x = fVar18;
																pUVar12[(int)uVar2].y = 0.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar8,(UnityEngine_Vector2_o)((ulong)s & 0xffffffff), *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
															}
															pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
															if ((pWStack_58 != null) && (pSVar8 = pWStack_58.uv, pSVar8 != null)) {
																pUVar12 = pSVar8._items;
																pSVar8._version = pSVar8._version + 1;
																if (pUVar12 != null) {
																	uVar2 = pSVar8._size;
																	if (uVar2 < (uint)pUVar12.Length) {
																		pSVar8._size = uVar2 + 1;
																		pUVar12[(int)uVar2].x = fVar18;
																		pUVar12[(int)uVar2].y = fVar20;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar8,s,*(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	if ((pWStack_58 != null) && (pSVar8 = pWStack_58.uv, pSVar8 != null)) {
																		pUVar12 = pSVar8._items;
																		pSVar8._version = pSVar8._version + 1;
																		if (pUVar12 != null) {
																			uVar2 = pSVar8._size;
																			if (uVar2 < (uint)pUVar12.Length) {
																				pSVar8._size = uVar2 + 1;
																				pUVar12[(int)uVar2].x = 0.0;
																				pUVar12[(int)uVar2].y = fVar20;
																			}
																			else {
																				System_Collections_Generic_List<Vector2>.AddWithResize(pSVar8,(UnityEngine_Vector2_o) ((ulong)(uint)fVar20 << 0x20), *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																			}
																			fVar22 = fill * 255.0;
																			if (fill < 0.0) {
																				fVar22 = 0.0;
																			}
																			if (pWStack_58 != null)
																			{
																				iVar17 = 5;
																				uVar2 = (int)fVar22 << 0x10 | 0xff000000;
																				item.r = 0;
																				item.g = 0;
																				item.b = 0;
																				item.a = 0;
																				item.rgba = uVar2;
																				while (pMVar5 = Method_System_Collections_Generic_List<Vector4>_Add__, pMVar4 = Method_System_Collections_Generic_List<int>_Add__, iVar17 = iVar17 + -1, iVar17 != 0) {
																					pSVar9 = pWStack_58.r1;
																					if (pSVar9 ==  0x0) goto LAB_026f0808;
																					pUVar13 = pSVar9._items;
																					pSVar9._version = pSVar9._version + 1;
																					if (pUVar13 == null) goto LAB_026f0808;
																					uVar3 = pSVar9._size;
																					if (uVar3 < (uint)pUVar13.Length) {
																						pSVar9._size = uVar3 + 1;
																						pUVar13[(int)uVar3].x = fVar18;
																						pUVar13[(int)uVar3].y = fVar20;
																						pUVar13[(int)uVar3].z = kind;
																						pUVar13[(int)uVar3].w = edge;
																					}
																					else {
																						UVar25.w = edge;
																						UVar25.z = kind;
																						UVar25._0_8_ = s;
																						System_Collections_Generic_List<Vector4>.AddWithResize(pSVar9,UVar25, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
																					}
																					if (pWStack_58 == null) goto LAB_026f0808;
																					pSVar9 = pWStack_58.r2;
																					pMVar4 = Method_System_Collections_Generic_List<Vector4>_Add__;
																					if (pSVar9 ==  0x0) goto LAB_026f0808;
																					pUVar15 = UnityEngine_Vector4_TypeInfo.static_fields;
																					pUVar13 = pSVar9._items;
																					fVar22 = (pUVar15.zeroVector).x;
																					fVar23 = (pUVar15.zeroVector).y;
																					fVar19 = (pUVar15.zeroVector).z;
																					fVar21 = (pUVar15.zeroVector).w;
																					UVar25 = pUVar15.zeroVector;
																					pSVar9._version = pSVar9._version + 1;
																					if (pUVar13 == null) goto LAB_026f0808;
																					uVar3 = pSVar9._size;
																					if (uVar3 < (uint)pUVar13.Length) {
																						pSVar9._size = uVar3 + 1;
																						pUVar13[(int)uVar3].x = fVar22;
																						pUVar13[(int)uVar3].y = fVar23;
																						pUVar13[(int)uVar3].z = fVar19;
																						pUVar13[(int)uVar3].w = fVar21;
																					}
																					else {
																						System_Collections_Generic_List<Vector4>.AddWithResize(pSVar9,UVar25, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																					}
																					pMVar4 = Method_System_Collections_Generic_List<Color32>_Add__;
																					if ((pWStack_58 == null) || (__this_01 = pWStack_58.col, __this_01 == null)) goto LAB_026f0808;
																					pUVar14 = __this_01._items;
																					__this_01._version = __this_01._version + 1;
																					if (pUVar14 == null) goto LAB_026f0808;
																					uVar3 = __this_01._size;
																					if (uVar3 < (uint)pUVar14.Length) {
																						__this_01._size = uVar3 + 1;
																						(&pUVar14[0].rgba)[(int)uVar3] = uVar2;
																					}
																					else {
																						System_Collections_Generic_List<Color32>.AddWithResize(__this_01,item, *(MethodInfo_34C77EC **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																					}
																					if (pWStack_58 == null) goto LAB_026f0808;
																				}
																				pSVar10 = pWStack_58.tri;
																				if (pSVar10 != null)
																				{
																					pSVar16 = pSVar10._items;
																					pSVar10._version = pSVar10._version + 1;
																					if (pSVar16 != null) {
																						uVar2 = pSVar10._size;
																						if (uVar2 < (uint)pSVar16.Length) {
																							pSVar10._size = uVar2 + 1;
																							pSVar16[(int)uVar2] = uVar1;
																						}
																						else {
																							System_Collections_Generic_List<int>.AddWithResize(pSVar10,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																							if (pWStack_58 == null) goto LAB_026f0808;
																						}
																						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																						pSVar10 = pWStack_58.tri;
																						if (pSVar10 != null) {
																							pSVar16 = pSVar10._items;
																							pSVar10._version = pSVar10._version + 1;
																							if (pSVar16 != null) {
																								uVar2 = pSVar10._size;
																								iVar17 = uVar1 + 2;
																								if (uVar2 < (uint)pSVar16.Length) {
																									pSVar10._size = uVar2 + 1;
																									pSVar16[(int)uVar2] = iVar17;
																								}
																								else {
																									System_Collections_Generic_List<int>.AddWithResize(pSVar10,iVar17, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																									if (pWStack_58 == null) goto LAB_026f0808;
																								}
																								pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																								pSVar10 = pWStack_58.tri;
																								if (pSVar10 != null) {
																									pSVar16 = pSVar10._items;
																									pSVar10._version = pSVar10._version + 1;
																									if (pSVar16 != null) {
																										uVar2 = pSVar10._size;
																										if (uVar2 < (uint)pSVar16.Length) {
																											pSVar10._size = uVar2 + 1;
																											pSVar16[(int)uVar2] = uVar1 + 1;
																										}
																										else {

																										System_Collections_Generic_List<int>.AddWithResize(pSVar10,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																										if (pWStack_58 == null) goto LAB_026f0808;
																										}
																										pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar10 = pWStack_58.tri;
																										if (pSVar10 != null)
																										{
																											pSVar16 = pSVar10._items;
																											pSVar10._version = pSVar10._version + 1;
																											if (pSVar16 != null) {
																												uVar2 = pSVar10._size;
																												if (uVar2 < (uint)pSVar16.Length) {
																													pSVar10._size = uVar2 + 1;
																													pSVar16[(int)uVar2] = uVar1;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(pSVar10,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																										if (pWStack_58 == null) goto LAB_026f0808;
																										}
																										pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar10 = pWStack_58.tri;
																										if (pSVar10 != null)
																										{
																											pSVar16 = pSVar10._items;
																											pSVar10._version = pSVar10._version + 1;
																											if (pSVar16 != null) {
																												uVar2 = pSVar10._size;
																												if (uVar2 < (uint)pSVar16.Length) {
																													pSVar10._size = uVar2 + 1;
																													pSVar16[(int)uVar2] = uVar1 + 3;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(pSVar10,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																										if (pWStack_58 == null) goto LAB_026f0808;
																										}
																										pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar10 = pWStack_58.tri;
																										if (pSVar10 != null)
																										{
																											pSVar16 = pSVar10._items;
																											pSVar10._version = pSVar10._version + 1;
																											if (pSVar16 != null) {
																												uVar1 = pSVar10._size;
																												if (uVar1 < (uint)pSVar16.Length) {
																													pSVar10._size = uVar1 + 1;
																													pSVar16[(int)uVar1] = iVar17;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(pSVar10,iVar17, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026f0808:
		ThrowNullReferenceException();
	}

	private void Flush(Mesh m)
	{
		bool bVar1;
		Wardraft_CargoPlane_StationPanel_Buf_o *__this_00;
		System_Collections_Generic_List_int__o *pSVar2;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		System_Collections_Generic_List_Vector4__o *pSVar5;
		System_Collections_Generic_List_Color32__o *pSVar6;
		System_Collections_Generic_Dictionary_Mesh__StationPanel_Buf__o *__this_01;
		undefined1 auVar7 [16];
		UnityEngine_Bounds_o UStack_40;
		Wardraft_CargoPlane_StationPanel_Buf_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.bufs != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.bufs, m,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>_TryGetValue__);
			if (!bVar1) {
				__this_01 = this.bufs;
				auVar7 = func_0x02600c80(Wardraft_CargoPlane_StationPanel_Buf_TypeInfo);
				__this_00 = auVar7._0_8_;
				Wardraft_CargoPlane_StationPanel_Buf.ctor(__this_00,auVar7._8_8_);
				pWStack_28 = __this_00;
				if (__this_01 == null) goto LAB_026f0c58;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_01, m,__this_00,  Method_System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>_set_Item__);
			}
			if (m != null) {
				UnityEngine_Mesh.Clear(m);
				if (pWStack_28 != null) {
					UnityEngine_Mesh.SetVertices(m,pWStack_28.v);
					if (pWStack_28 != null) {
						UnityEngine_Mesh.SetUVs(m,0,pWStack_28.uv);
						if (pWStack_28 != null) {
							UnityEngine_Mesh.SetUVs(m,1,pWStack_28.r1);
							if (pWStack_28 != null) {
								UnityEngine_Mesh.SetUVs(m,2,pWStack_28.r2);
								if (pWStack_28 != null) {
									UnityEngine_Mesh.SetColors(m,pWStack_28.col);
									if (pWStack_28 != null) {
										UnityEngine_Mesh.SetTriangles(m,pWStack_28.tri,0);
										UStack_40.m_Center.z = 0.0;
										UStack_40.m_Extents.x = 0.25;
										UStack_40.m_Center.x = 0.0;
										UStack_40.m_Center.y = -0.05;
										UStack_40.m_Extents.y = 0.35000002;
										UStack_40.m_Extents.z = 0.025;
										UnityEngine_Mesh.set_bounds(m,&UStack_40);
										if ((pWStack_28 != null) && (pSVar3 = pWStack_28.v, pSVar3 != null)) {
											pSVar3._size = 0;
											pSVar3._version = pSVar3._version + 1;
											pSVar4 = pWStack_28.uv;
											if (pSVar4 != null) {
												pSVar4._size = 0;
												pSVar4._version = pSVar4._version + 1;
												pSVar5 = pWStack_28.r1;
												if (pSVar5 != null) {
													pSVar5._size = 0;
													pSVar5._version = pSVar5._version + 1;
													pSVar5 = pWStack_28.r2;
													if (pSVar5 != null) {
														pSVar5._size = 0;
														pSVar5._version = pSVar5._version + 1;
														pSVar6 = pWStack_28.col;
														if (pSVar6 != null) {
															pSVar6._size = 0;
															pSVar6._version = pSVar6._version + 1;
															pSVar2 = pWStack_28.tri;
															if (pSVar2 != null) {
																pSVar2._size = 0;
																pSVar2._version = pSVar2._version + 1;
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
		LAB_026f0c58:
		ThrowNullReferenceException();
	}

	public void Show(string gunName, AttachmentStats.Sheet bare, AttachmentStats.Sheet now, GunSpec spec, AttachmentId focus)
	{
		long lVar1;
		float fVar2;
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		bool bVar6;
		bool bVar7;
		TMPro_TextMeshPro_o *pTVar8;
		System_String_o *pSVar9;
		System_Text_StringBuilder_o *pSVar10;
		UnityEngine_Transform_o *pUVar11;
		System_String_o *extraout_x1;
		Wardraft_Weapons_Attachments_AttachmentStats_Sheet_o *method_00;
		System_Single_array *pSVar12;
		TMPro_TextMeshPro_array *pTVar13;
		System_String_array *pSVar14;
		System_Single_array *pSVar15;
		float *pfVar16;
		float *pfVar17;
		float *pfVar18;
		UnityEngine_Color_o *pUVar19;
		int iVar20;
		uint s;
		long lVar21;
		ulong uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector2_o c;
		UnityEngine_Vector2_o c_00;
		UnityEngine_Vector2_o c_01;
		UnityEngine_Vector2_o s_00;
		UnityEngine_Vector2_o s_01;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_e8;

		pSVar9 = gunName;
		method_00 = bare;
		Wardraft_CargoPlane_StationPanel.Build(this,pSVar9);
		Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,(UnityEngine_Vector2_o)0xbd4ccccd00000000, (UnityEngine_Vector2_o)0x3f19999a3ecccccd,0.0,2.0,1.0,0.03,method_00);
		Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,(UnityEngine_Vector2_o)0x3e449ba600000000, (UnityEngine_Vector2_o)0x3b23d70a3eb851ec,-0.0015,0.0,0.6,0.4,method_00);
		Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,(UnityEngine_Vector2_o)0xbd6560423bc49ba6, (UnityEngine_Vector2_o)0x3f19999a3ecccccd,0.01,0.0,0.22,0.01,method_00);
		Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,(UnityEngine_Vector2_o)0xbe0b439600000000, (UnityEngine_Vector2_o)0x3b03126f3eb851ec,-0.0015,0.0,0.5,0.3,method_00);
		lVar21 = 0;
		do {
			if ((Wardraft_CargoPlane_StationPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_CargoPlane_StationPanel.RowY;
			if (pSVar12 == null) goto LAB_026f18b4;
			s = (uint)lVar21;
			if ((uint)pSVar12.Length <= s) goto LAB_026f18b8;
			fVar25 = pSVar12[lVar21];
			c.y = fVar25;
			c.x = 0.020000003;
			Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,c,(UnityEngine_Vector2_o)0x3cb439583e1fbe77,-0.0015,0.0,0.45,0.02,method_00);
			pSVar12 = bare.bar;
			if (pSVar12 == null) goto LAB_026f18b4;
			if ((uint)pSVar12.Length <= s) goto LAB_026f18b8;
			fVar23 = pSVar12[lVar21];
			pSVar12 = now.bar;
			fVar26 = fVar23;
			if (1.0 < fVar23) {
				fVar26 = 1.0;
			}
			if (fVar23 < 0.0) {
				fVar26 = 0.0;
			}
			if (pSVar12 == null) goto LAB_026f18b4;
			if ((uint)pSVar12.Length <= s) goto LAB_026f18b8;
			fVar24 = pSVar12[lVar21];
			fVar23 = fVar24;
			if (1.0 < fVar24) {
				fVar23 = 1.0;
			}
			if (fVar24 < 0.0) {
				fVar23 = 0.0;
			}
			fVar24 = fVar26;
			if (fVar23 <= fVar26) {
				fVar24 = fVar23;
			}
			fVar2 = fVar26;
			if (fVar26 <= fVar23) {
				fVar2 = fVar23;
			}
			if (0.002 < fVar24) {
				s_00.x = fVar24 * 0.15;
				c_00.x = s_00.x * 0.5 + -0.055;
				c_00.y = fVar25;
				s_00.y = 0.016;
				Wardraft_CargoPlane_StationPanel.Quad(this,this.cyan,c_00,s_00,-0.0025,0.0,0.0,0.62,method_00);
			}
			if (0.002 < fVar2 - fVar24) {
				if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_Weapons_Attachments_AttachmentStats.LowerIsBetter(s);
				bVar7 = fVar26 != fVar23 && fVar26 >= fVar23;
				if (!bVar6) {
					bVar7 = fVar26 < fVar23;
				}
				lVar1 = 0x78;
				if (!bVar7) {
					lVar1 = 0x80;
				}
				s_01.x = (fVar2 - fVar24) * 0.15;
				c_01.x = (fVar24 + fVar2) * 0.15 * 0.5 + -0.055;
				c_01.y = fVar25;
				s_01.y = 0.016;
				Wardraft_CargoPlane_StationPanel.Quad(this,*(UnityEngine_Mesh_o **)((long)&this.klass + lVar1),c_01,s_01,-0.0025,0.0,0.2,0.75,method_00);
			}
			pTVar13 = this.values;
			if (pTVar13 == null) goto LAB_026f18b4;
			if ((uint)pTVar13.Length <= s) goto LAB_026f18b8;
			pSVar14 = now.text;
			if (pSVar14 == null) goto LAB_026f18b4;
			if ((uint)pSVar14.Length <= s) goto LAB_026f18b8;
			if (pTVar13[lVar21] == null) goto LAB_026f18b4;
			method_00 = 0x1;
			TMPro_TMP_Text.SetText(pTVar13[lVar21],pSVar14[lVar21],true);
			pSVar12 = now.value;
			if (pSVar12 == null) goto LAB_026f18b4;
			if ((uint)pSVar12.Length <= s) goto LAB_026f18b8;
			pSVar15 = bare.value;
			if (pSVar15 == null) goto LAB_026f18b4;
			if ((uint)pSVar15.Length <= s) goto LAB_026f18b8;
			fVar25 = pSVar12[lVar21];
			fVar26 = pSVar15[lVar21];
			if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = Wardraft_Weapons_Attachments_AttachmentStats.LowerIsBetter(s);
			pSVar12 = now.value;
			if (pSVar12 == null) goto LAB_026f18b4;
			if ((uint)pSVar12.Length <= s) goto LAB_026f18b8;
			pSVar15 = bare.value;
			if (pSVar15 == null) goto LAB_026f18b4;
			if ((uint)pSVar15.Length <= s) goto LAB_026f18b8;
			fVar23 = pSVar12[lVar21];
			fVar24 = pSVar15[lVar21];
			pTVar13 = this.values;
			bVar6 = fVar23 < fVar24;
			if (!bVar7) {
				bVar6 = fVar23 != fVar24 && fVar23 >= fVar24;
			}
			if (pTVar13 == null) goto LAB_026f18b4;
			if ((uint)pTVar13.Length <= s) goto LAB_026f18b8;
			pfVar16 = &(this.textColor).b;
			pfVar17 = &(this.textColor).a;
			pfVar18 = &(this.textColor).g;
			pUVar19 = &this.textColor;
			if ((0.001 < ABS(fVar25 - fVar26)) && (pfVar16 = &(this.goodColor).b, pfVar17 = &(this.goodColor).a, pfVar18 = &(this.goodColor).g, pUVar19 = &this.goodColor, !bVar6)) {
				pfVar16 = &(this.badColor).b;
				pfVar17 = &(this.badColor).a;
				pfVar18 = &(this.badColor).g;
				pUVar19 = &this.badColor;
			}
			pTVar8 = pTVar13[lVar21];
			if (pTVar8 == null) goto LAB_026f18b4;
			(*(pTVar8.klass.vtable)._23_set_color.methodPtr) (pUVar19.r,*pfVar18,*pfVar16,*pfVar17,pTVar8, (pTVar8.klass.vtable)._23_set_color.method);
			lVar21 = lVar21 + 1;
		} while ((int)lVar21 != 6);
		Wardraft_CargoPlane_StationPanel.Flush(this,this.cyan,method_00);
		Wardraft_CargoPlane_StationPanel.Flush(this,this.green,method_00);
		Wardraft_CargoPlane_StationPanel.Flush(this,this.red,method_00);
		pTVar8 = this.title;
		pSVar9 = System_String.Concat("STATS  /  ",gunName);
		if (pTVar8 != null) {
			TMPro_TMP_Text.SetText(pTVar8,pSVar9,true);
			if ((Wardraft_CargoPlane_StationPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_StationPanel.sb;
			if (((pSVar10 != null) && (pSVar10 = System_Text_StringBuilder.Clear(pSVar10), pSVar10 != null)) && (pSVar10 = System_Text_StringBuilder.Append(pSVar10,"MAG  "), pSVar10 != null)) {
				System_Text_StringBuilder.Append(pSVar10,now.magText);
				if (now.mag != bare.mag) {
					if ((Wardraft_CargoPlane_StationPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_StationPanel.sb;
					if (((pSVar10 == null) || (pSVar10 = System_Text_StringBuilder.Append(pSVar10,"  <color=#66F28C>(+"), pSVar10 == null)) || (pSVar10 = System_Text_StringBuilder.Append(pSVar10,now.mag - bare.mag), pSVar10 == null)) goto LAB_026f18b4;
					System_Text_StringBuilder.Append(pSVar10,")</color>");
				}
				if ((Wardraft_CargoPlane_StationPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_CargoPlane_StationPanel.sb;
				if ((pSVar10 != null) && (pSVar10 = System_Text_StringBuilder.Append(pSVar10,"      RESERVE  "), pSVar10 != null)) {
					System_Text_StringBuilder.Append(pSVar10,now.reserve);
					if (this.magText != null) {
						TMPro_TMP_Text.SetText(this.magText, Wardraft_CargoPlane_StationPanel.sb);
						if ((spec == null) || (focus == 0)) {
							if (this.focusTitle != null) {
								TMPro_TMP_Text.SetText(this.focusTitle,"PICK AN ATTACHMENT",true);
								pTVar8 = this.focusTitle;
								if (pTVar8 != null) {
									(*(pTVar8.klass.vtable)._23_set_color.methodPtr) ((this.dimColor).r,(this.dimColor).g,(this.dimColor).b, (this.dimColor).a,pTVar8,(pTVar8.klass.vtable)._23_set_color.method);
									lVar21 = 4;
									do {
										pTVar13 = this.pros;
										if (pTVar13 == null) goto LAB_026f18b4;
										if ((ulong)(uint)pTVar13.Length <= lVar21 - 4U) goto LAB_026f18b8;
										if (pTVar13[lVar21 + -4] == null) goto LAB_026f18b4;
										TMPro_TMP_Text.SetText(pTVar13[lVar21 + -4],"",true);
										pTVar13 = this.cons;
										if (pTVar13 == null) goto LAB_026f18b4;
										if ((ulong)(uint)pTVar13.Length <= lVar21 - 4U) goto LAB_026f18b8;
										if (pTVar13[lVar21 + -4] == null) goto LAB_026f18b4;
										TMPro_TMP_Text.SetText(pTVar13[lVar21 + -4],"",true);
										lVar21 = lVar21 + 1;
									} while (lVar21 != 7);
									uVar22 = 0;
									while (pTVar13 = this.howTo, pTVar13 != null) {
										if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
										if (pTVar13[uVar22] == null) break;
										TMPro_TMP_Text.SetText(pTVar13[uVar22],"",true);
										uVar22 = uVar22 + 1;
										if (uVar22 == 4) {
											return;
										}
									}
								}
							}
						}
						else {
							if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Weapons_Attachments_AttachmentCatalog.Mods(&WStack_e8,spec,focus);
							pTVar8 = this.focusTitle;
							pSVar9 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(focus);
							if (pTVar8 != null) {
								TMPro_TMP_Text.SetText(pTVar8,pSVar9,true);
								pTVar8 = this.focusTitle;
								if (pTVar8 != null) {
									(*(pTVar8.klass.vtable)._23_set_color.methodPtr) ((this.textColor).r,(this.textColor).g,(this.textColor).b, (this.textColor).a,pTVar8,(pTVar8.klass.vtable)._23_set_color.method);
									iVar20 = 0;
									lVar21 = 4;
									do {
										uVar22 = lVar21 - 4;
										if (WStack_e8.howTo == null) {
											bVar7 = false;
										}
										else {
											bVar7 = (long)uVar22 < (long)(int)(WStack_e8.howTo).Length;
										}
										pTVar13 = this.howTo;
										if (pTVar13 == null) goto LAB_026f18b4;
										if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
										pTVar8 = pTVar13[lVar21 + -4];
										if (bVar7) {
											if (WStack_e8.howTo == null) goto LAB_026f18b4;
											if ((uint)(WStack_e8.howTo).Length <= uVar22) goto LAB_026f18b8;
											if (pTVar8 == null) goto LAB_026f18b4;
											TMPro_TMP_Text.SetText(pTVar8,(WStack_e8.howTo)[lVar21 + -4], true);
											pTVar13 = this.howTo;
											if (pTVar13 == null) goto LAB_026f18b4;
											if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
											if ((pTVar13[lVar21 + -4] == null) || (pUVar11 = TMPro_TextMeshPro.get_transform(pTVar13[lVar21 + -4]), pUVar11 == null)) goto LAB_026f18b4;
											auVar3._4_4_ = 0xbb83126f;
											auVar3._0_4_ = (float)iVar20 * -0.026 + -0.184;
											auVar3._8_4_ = 0;
											UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(auVar3 << 0x20));
											iVar20 = iVar20 + 1;
										}
										else {
											if (pTVar8 == null) goto LAB_026f18b4;
											TMPro_TMP_Text.SetText(pTVar8,"",true);
										}
										lVar21 = lVar21 + 1;
									} while (lVar21 != 8);
									lVar21 = 4;
									do {
										uVar22 = lVar21 - 4;
										if (WStack_e8.pros == null) {
											bVar7 = false;
										}
										else {
											bVar7 = (long)uVar22 < (long)(int)(WStack_e8.pros).Length;
										}
										pTVar13 = this.pros;
										if (pTVar13 == null) goto LAB_026f18b4;
										if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
										pTVar8 = pTVar13[lVar21 + -4];
										if (bVar7) {
											if (WStack_e8.pros == null) goto LAB_026f18b4;
											if ((uint)(WStack_e8.pros).Length <= uVar22) goto LAB_026f18b8;
											pSVar9 = System_String.Concat("+ ",(WStack_e8.pros)[lVar21 + -4]);
											if (pTVar8 == null) goto LAB_026f18b4;
											TMPro_TMP_Text.SetText(pTVar8,pSVar9,true);
											pTVar13 = this.pros;
											if (pTVar13 == null) goto LAB_026f18b4;
											if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
											if ((pTVar13[lVar21 + -4] == null) || (pUVar11 = TMPro_TextMeshPro.get_transform(pTVar13[lVar21 + -4]), pUVar11 == null)) goto LAB_026f18b4;
											auVar4._4_4_ = 0xbb83126f;
											auVar4._0_4_ = (float)iVar20 * -0.026 + -0.184;
											auVar4._8_4_ = 0;
											UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(auVar4 << 0x20));
											iVar20 = iVar20 + 1;
										}
										else {
											if (pTVar8 == null) goto LAB_026f18b4;
											TMPro_TMP_Text.SetText(pTVar8,"",true);
										}
										lVar21 = lVar21 + 1;
									} while (lVar21 != 7);
									lVar21 = 4;
									do {
										uVar22 = lVar21 - 4;
										if (WStack_e8.cons == null) {
											bVar7 = false;
										}
										else {
											bVar7 = (long)uVar22 < (long)(int)(WStack_e8.cons).Length;
										}
										pTVar13 = this.cons;
										if (pTVar13 == null) break;
										if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
										pTVar8 = pTVar13[lVar21 + -4];
										if (bVar7) {
											if (WStack_e8.cons == null) break;
											if ((uint)(WStack_e8.cons).Length <= uVar22) {
		LAB_026f18b8:
												ThrowIndexOutOfRangeException();
											}
											pSVar9 = System_String.Concat("- ",(WStack_e8.cons)[lVar21 + -4]);
											if (pTVar8 == null) break;
											TMPro_TMP_Text.SetText(pTVar8,pSVar9,true);
											pTVar13 = this.cons;
											if (pTVar13 == null) break;
											if ((uint)pTVar13.Length <= uVar22) goto LAB_026f18b8;
											if ((pTVar13[lVar21 + -4] == null) || (pUVar11 = TMPro_TextMeshPro.get_transform(pTVar13[lVar21 + -4]), pUVar11 == null)) break;
											auVar5._4_4_ = 0xbb83126f;
											auVar5._0_4_ = (float)iVar20 * -0.026 + -0.184;
											auVar5._8_4_ = 0;
											UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(auVar5 << 0x20));
											iVar20 = iVar20 + 1;
										}
										else {
											if (pTVar8 == null) break;
											TMPro_TMP_Text.SetText(pTVar8,"",true);
										}
										lVar21 = lVar21 + 1;
										if (lVar21 == 7) {
											return;
										}
									} while( true );
								}
							}
						}
					}
				}
			}
		}
		LAB_026f18b4:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_Object_o *pUVar3;

		pUVar3 = this.backMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.backMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		pUVar3 = this.greenMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.greenMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		pUVar3 = this.redMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.redMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		pUVar3 = this.textMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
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

	public void .ctor()
	{
		TMPro_TextMeshPro_array *pTVar1;
		System_Collections_Generic_Dictionary_Mesh__StationPanel_Buf__o *__this_00;

		(this.textColor).b = 0.97;
		(this.textColor).a = 1.0;
		(this.textColor).r = 0.8;
		(this.textColor).g = 0.93;
		(this.dimColor).b = 0.66;
		(this.dimColor).a = 1.0;
		(this.dimColor).r = 0.45;
		(this.dimColor).g = 0.6;
		(this.goodColor).b = 0.55;
		(this.goodColor).a = 1.0;
		(this.goodColor).r = 0.4;
		(this.goodColor).g = 0.95;
		(this.badColor).b = 0.36;
		(this.badColor).a = 1.0;
		(this.badColor).r = 1.0;
		(this.badColor).g = 0.42;
		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,6);
		this.labels = pTVar1;
		func_0x026009b8();
		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,6);
		this.values = pTVar1;
		func_0x026009b8();
		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.pros = pTVar1;
		func_0x026009b8();
		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.cons = pTVar1;
		func_0x026009b8();
		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,4);
		this.howTo = pTVar1;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Mesh,_StationPanel_Buf>__ctor__);
		this.bufs = __this_00;
		func_0x026009b8(&this.bufs,__this_00);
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
		System_Single_array *array;
		Wardraft_CargoPlane_StationPanel_StaticFields *pWVar4;

		array = func_0x02600adc(float___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_06F56D6BFAA7DB79E4D5CA8BC846B958754AC61ACFC240B4E883B87AACEFEFF1);
		Wardraft_CargoPlane_StationPanel.RowY = array;
		pWVar4 = Wardraft_CargoPlane_StationPanel_TypeInfo.static_fields;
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

