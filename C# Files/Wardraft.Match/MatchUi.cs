// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class MatchUi // TypeDefIndex: 533
{
	// Fields
	private static readonly Dictionary<int, Mesh> medals; // 0x0
	private static Mesh check; // 0x8
	private static Mesh arrow; // 0x10
	private static Mesh ring; // 0x18
	private static Mesh speakerDim; // 0x20
	private static Mesh speakerOn; // 0x28
	private static Mesh waves; // 0x30
	private static Mesh muteX; // 0x38
	private static Mesh crown; // 0x40
	private static readonly Dictionary<long, Mesh[]> buttonMeshes; // 0x48
	private static readonly Dictionary<long, Mesh[]> tintedMeshes; // 0x50

	// Properties
	public static DeathScreenSettings D { get; }
	private static DeathmatchSettings S { get; }
	public static Color Accent { get; }
	public static Color Dim { get; }
	public static Mesh MedalRing { get; }
	public static Mesh Check { get; }
	public static Mesh Arrow { get; }
	public static Mesh Waves { get; }
	public static Mesh MuteX { get; }
	public static Mesh Crown { get; }

	// Methods

	public static DeathScreenSettings get_D()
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

	public static Color get_Accent()
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar1 != null) {
			return pWVar1.footerLineColor;
		}
		ThrowNullReferenceException();
	}

	public static Color get_Dim()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		UnityEngine_Color_o UVar4;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar3 != null) {
			uVar1 = (pWVar3.subColor).r;
			uVar2 = (pWVar3.subColor).g;
			UVar4.g = (float)uVar2;
			UVar4.r = (float)uVar1;
			UVar4.b = (pWVar3.subColor).b;
			UVar4.a = 0.55;
			return UVar4;
		}
		ThrowNullReferenceException();
	}

	public static Color Medal(int place)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Color_o *pUVar2;
		float *pfVar3;
		float *pfVar4;
		float *pfVar5;
		UnityEngine_Color_o UVar6;

		if (place < 2) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo,method);
			}
			pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar1 == null) {
		LAB_028014c0:
				ThrowNullReferenceException();
			}
			pUVar2 = &pWVar1.gold;
			pfVar3 = &(pWVar1.gold).g;
			pfVar4 = &(pWVar1.gold).b;
			pfVar5 = &(pWVar1.gold).a;
		}
		else {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo,method);
			}
			pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar1 == null) goto LAB_028014c0;
			if (place == 2) {
				pUVar2 = &pWVar1.silver;
				pfVar3 = &(pWVar1.silver).g;
				pfVar4 = &(pWVar1.silver).b;
				pfVar5 = &(pWVar1.silver).a;
			}
			else {
				pUVar2 = &pWVar1.bronze;
				pfVar3 = &(pWVar1.bronze).g;
				pfVar4 = &(pWVar1.bronze).b;
				pfVar5 = &(pWVar1.bronze).a;
			}
		}
		UVar6.a = *pfVar5;
		UVar6.b = *pfVar4;
		UVar6.g = *pfVar3;
		UVar6.r = pUVar2.r;
		return UVar6;
	}

	public static void Panel(Transform parent, float w, float h, int queue, out MeshRenderer glass, out MeshRenderer border)
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		UnityEngine_Transform_o *this;
		UnityEngine_Material_o *mat;
		UnityEngine_Mesh_o *pUStack_60;
		UnityEngine_Mesh_o *pUStack_58;

		pUStack_60 = 0x0;
		pUStack_58 = 0x0;
		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar1 != null) {
			mat = pWVar1.frostMaterial;
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = Wardraft_Combat_FrostUi.Part(parent,"Glass",mat,queue,&pUStack_58);
			*glass = pUVar2;
			func_0x026009b8(glass,pUVar2);
			Wardraft_Combat_FrostUi.RoundedRect(pUStack_58,w,h,pWVar1.panelCornerRadius,pWVar1.panelBottom,pWVar1.panelTop,0.002, 0.12,6);
			if ((*glass != null) && (this = UnityEngine_Component.get_transform(*glass), this != null)) {
				UnityEngine_Transform.set_localPosition(this,(UnityEngine_Vector3_o)(ZEXT412(0x3b83126f) << 0x40));
				pUVar2 = Wardraft_Combat_FrostUi.Part(parent,"Border",pWVar1.uiMaterial,queue + 1,&pUStack_60);
				*border = pUVar2;
				func_0x026009b8(border,pUVar2);
				Wardraft_Combat_FrostUi.RoundedBorder(pUStack_60,w,h,pWVar1.panelCornerRadius,pWVar1.borderWidth,pWVar1.borderBottom, pWVar1.borderTop,6);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Reshape(MeshRenderer glass, MeshRenderer border, float w, float h)
	{
		UnityEngine_Color_o UVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		UnityEngine_Color_o top;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		UnityEngine_MeshFilter_o *pUVar5;
		UnityEngine_Mesh_o *pUVar6;
		undefined4 uVar7;
		float r;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
		if (glass != null) {
			pUVar5 =  UnityEngine_Component.GetComponent<object>(glass,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			if (pUVar5 != null) {
				pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(pUVar5);
				if (pWVar4 != null) {
					r = pWVar4.panelCornerRadius;
					UVar1 = pWVar4.panelBottom;
					top = pWVar4.panelTop;
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_FrostUi.RoundedRect(pUVar6,w,h,r,UVar1,top,0.002,0.12,6);
					if ((border != null) && (pUVar5 =  UnityEngine_Component.GetComponent<object>(border,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), pUVar5 != null)) {
						pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(pUVar5);
						uVar7 = (pWVar4.borderTop).b;
						uVar2 = (pWVar4.borderTop).r;
						uVar3 = (pWVar4.borderTop).g;
						UVar1.g = (float)uVar3;
						UVar1.r = (float)uVar2;
						UVar1.b = (float)uVar7;
						UVar1.a = (pWVar4.borderTop).a;
						Wardraft_Combat_FrostUi.RoundedBorder(pUVar6,w,h,pWVar4.panelCornerRadius,pWVar4.borderWidth,pWVar4.borderBottom, UVar1,6);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static TextMeshPro Text(Transform parent, string name, Vector3 local, Vector2 box, float maxSize, float minSize, Color color, TextAlignmentOptions align, bool title, int queue = 0)
	{
		UnityEngine_GameObject_o *this;
		TMPro_TextMeshPro_o *t;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_RectTransform_o *__this_01;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (this != null) {
			t =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
			}
			__this_00 = Wardraft_Combat_DeathScreenSettings.Get();
			if (__this_00 != null) {
				Wardraft_Combat_DeathScreenSettings.Style(__this_00,t,title,queue);
				pUVar1 = UnityEngine_GameObject.get_transform(this);
				if (pUVar1 != null) {
					UnityEngine_Transform.SetParent(pUVar1,parent,false);
					pUVar1 = UnityEngine_GameObject.get_transform(this);
					if ((pUVar1 != null) && (UnityEngine_Transform.set_localPosition(pUVar1,local), t != null)) {
						TMPro_TMP_Text.set_fontSize(t,maxSize);
						if (0.0 < minSize) {
							TMPro_TMP_Text.set_enableAutoSizing(t,true);
							TMPro_TMP_Text.set_fontSizeMax(t,maxSize);
							TMPro_TMP_Text.set_fontSizeMin(t,minSize);
						}
						TMPro_TMP_Text.set_alignment(t,align);
						TMPro_TMP_Text.set_overflowMode(t,1);
						(*(t.klass.vtable)._23_set_color.methodPtr) (color.r,color.g,color.b,color.a,t,(t.klass.vtable)._23_set_color.method);
						__this_01 = TMPro_TMP_Text.get_rectTransform(t);
						if (__this_01 != null) {
							UnityEngine_RectTransform.set_sizeDelta(__this_01,box);
							return t;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh MedalMesh(int place)
	{
		int iVar1;
		UnityEngine_Color_o *pUVar2;
		int iVar3;
		int iVar4;
		uint a;
		uint uVar5;
		UnityEngine_Color_o topC;
		UnityEngine_Color_o topC_00;
		UnityEngine_Color_o topC_01;
		UnityEngine_Color_o topC_02;
		UnityEngine_Color_o botC;
		UnityEngine_Color_o botC_00;
		UnityEngine_Color_o botC_01;
		UnityEngine_Color_o botC_02;
		UnityEngine_Color_o botC_03;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		bool bVar9;
		System_Collections_Generic_Dictionary_int__object__o *pSVar10;
		Wardraft_Match_DeathmatchSettings_o *pWVar11;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Color__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Object_o *pUVar12;
		System_String_o *pSVar13;
		UnityEngine_Vector2_array *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar14;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		UnityEngine_Vector3_array *pUVar15;
		UnityEngine_Color_array *pUVar16;
		uint uVar17;
		int iVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		UnityEngine_Vector3_o item;
		UnityEngine_Color_o UVar38;
		UnityEngine_Color_o item_00;
		UnityEngine_Color_o topC_03;
		UnityEngine_Color_o topC_04;
		float fStack_b8;
		float fStack_b4;
		UnityEngine_Object_o *pUStack_b0;
		int iStack_a4;
		float fVar25;
		float fVar26;
		float fVar27;

		if (2 < place) {
			place = 3;
		}
		if (place < 2) {
			place = 1;
		}
		pUStack_b0 = 0x0;
		iStack_a4 = place;
		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo,method);
		}
		pSVar10 =  Wardraft_Match_MatchUi.medals;
		if (pSVar10 != null) {
			method_00 = Method_System_Collections_Generic_Dictionary<int,_Mesh>_TryGetValue__;
			bVar9 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar10,place,(Il2CppObject **)&pUStack_b0,  Method_System_Collections_Generic_Dictionary<int,_Mesh>_TryGetValue__);
			pUVar12 = pUStack_b0;
			pMVar14 = extraout_x1_00;
			if (bVar9) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar12,null);
				pMVar14 = extraout_x1_01;
				place = iStack_a4;
				if (bVar9) {
					return pUStack_b0;
				}
			}
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar14 = extraout_x1_02;
			}
			UVar38 = Wardraft_Match_MatchUi.Medal(place,pMVar14);
			fVar27 = UVar38.a;
			fVar26 = UVar38.b;
			fVar25 = UVar38.g;
			fVar19 = UVar38.r;
			pWVar11 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar11 != null) {
				pUVar2 = &pWVar11.accent;
				uVar34 = pUVar2.r;
				uVar35 = pUVar2.g;
				uVar36 = (pWVar11.accent).b;
				uVar37 = (pWVar11.accent).a;
				uVar6 = pUVar2.r;
				uVar7 = pUVar2.g;
				uVar8 = pUVar2.b;
				topC.b = (float)uVar8;
				topC.g = (float)uVar7;
				topC.r = (float)uVar6;
				pWVar11 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar11 != null) {
					uVar30 = (pWVar11.accent).b;
					uVar31 = (pWVar11.accent).a;
					uVar28 = (pWVar11.accent).r;
					uVar29 = (pWVar11.accent).g;
					item_00.r = fVar19 + (0.0 - fVar19) * 0.42;
					fVar21 = fVar25 + (0.0 - fVar25) * 0.42;
					fVar32 = fVar26 + (0.0 - fVar26) * 0.42;
					fVar33 = fVar27 + (1.0 - fVar27) * 0.42;
					fVar20 = (float)uVar28 + (0.0 - (float)uVar28) * 0.35;
					fVar22 = (float)uVar29 + (0.0 - (float)uVar29) * 0.35;
					fVar23 = (float)uVar30 + (0.0 - (float)uVar30) * 0.35;
					fVar24 = (float)uVar31 + (1.0 - (float)uVar31) * 0.35;
					this =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(this,0x60, Method_System_Collections_Generic_List<Vector3>__ctor__);
					__this_00 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
					System_Collections_Generic_List<Color>.ctor(__this_00,0x60, Method_System_Collections_Generic_List<Color>__ctor__);
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
					System_Collections_Generic_List<int>.ctor(__this_01,0xf0, Method_System_Collections_Generic_List<int>__ctor__);
					topC.a = (float)uVar37;
					botC_00.g = (float)uVar35 + (0.0 - (float)uVar35) * 0.15;
					botC_00.r = (float)uVar34 + (0.0 - (float)uVar34) * 0.15;
					botC_00.b = (float)uVar36 + (0.0 - (float)uVar36) * 0.15;
					botC_00.a = (float)uVar37 + (1.0 - (float)uVar37) * 0.15;
					Wardraft_Match_MatchUi.MQuad(this,__this_00,__this_01,(UnityEngine_Vector2_o)0x3c4154cabc06594b, (UnityEngine_Vector2_o)0x3c4154cabb6bedfa, (UnityEngine_Vector2_o)0x3a9d49523ab78034, (UnityEngine_Vector2_o)0x3a9d4952bb51b717,topC,botC_00,method_00);
					topC_00.g = fVar22;
					topC_00.r = fVar20;
					topC_00.b = fVar23;
					topC_00.a = fVar24;
					botC_01.g = fVar22 + (0.0 - fVar22) * 0.15;
					botC_01.r = fVar20 + (0.0 - fVar20) * 0.15;
					botC_01.b = fVar23 + (0.0 - fVar23) * 0.15;
					botC_01.a = fVar24 + (1.0 - fVar24) * 0.15;
					Wardraft_Match_MatchUi.MQuad(this,__this_00,__this_01,(UnityEngine_Vector2_o)0x3c4154ca3b6bedfa, (UnityEngine_Vector2_o)0x3c4154ca3c06594b, (UnityEngine_Vector2_o)0x3a9d49523b51b717, (UnityEngine_Vector2_o)0x3a9d4952bab78034,topC_00,botC_01,method_00);
					Wardraft_Match_MatchUi.MQuad(this,__this_00,__this_01,(UnityEngine_Vector2_o)0x3c4154cabbcb295f, (UnityEngine_Vector2_o)0x3c4154cabbb0f27c, (UnityEngine_Vector2_o)0x3a9d4952b9d1b717, (UnityEngine_Vector2_o)0x3a9d4952ba9d4952,UVar38,UVar38,method_00);
					topC_01.g = fVar21;
					topC_01.r = item_00.r;
					topC_01.b = fVar32;
					topC_01.a = fVar33;
					botC_02.g = fVar21;
					botC_02.r = item_00.r;
					botC_02.b = fVar32;
					botC_02.a = fVar33;
					Wardraft_Match_MatchUi.MQuad(this,__this_00,__this_01,(UnityEngine_Vector2_o)0x3c4154ca3bb0f27c, (UnityEngine_Vector2_o)0x3c4154ca3bcb295f, (UnityEngine_Vector2_o)0x3a9d49523a9d4952, (UnityEngine_Vector2_o)0x3a9d495239d1b717,topC_01,botC_02,method_00);
					topC_02.g = fVar21;
					topC_02.r = item_00.r;
					topC_02.b = fVar32;
					topC_02.a = fVar33;
					botC_03.g = fVar21;
					botC_03.r = item_00.r;
					botC_03.b = fVar32;
					botC_03.a = fVar33;
					Wardraft_Match_MatchUi.MQuad(this,__this_00,__this_01,(UnityEngine_Vector2_o)0x3b2a64c3bb449ba6, (UnityEngine_Vector2_o)0x3b2a64c33b449ba6, (UnityEngine_Vector2_o)0x39d1b7173b449ba6, (UnityEngine_Vector2_o)0x39d1b717bb449ba6,topC_02,botC_03,method_00);
					botC.g = fVar21;
					botC.r = item_00.r;
					botC.b = fVar32;
					botC.a = fVar33;
					topC_03.g = fVar21;
					topC_03.r = item_00.r;
					topC_03.a = fVar33;
					topC_03.b = fVar32;
					Wardraft_Match_MatchUi.MDisc(this,__this_00,__this_01,(UnityEngine_Vector2_o)0xbba3d70a00000000,0.0068, topC_03,botC,0x20,in_x4);
					topC_04.g = fVar25 + (1.0 - fVar25) * 0.28;
					topC_04.r = fVar19 + (1.0 - fVar19) * 0.28;
					topC_04.a = fVar27 + (1.0 - fVar27) * 0.28;
					topC_04.b = fVar26 + (1.0 - fVar26) * 0.28;
					Wardraft_Match_MatchUi.MDisc(this,__this_00,__this_01,(UnityEngine_Vector2_o)0xbb9d495100000000,0.0055, topC_04,UVar38,0x20,in_x4);
					pMVar14 = Method_System_Collections_Generic_List<Vector3>_Add__;
					if (this != null) {
						a = this._size;
						pUVar15 = this._items;
						this._version = this._version + 1;
						if (pUVar15 != null) {
							if (a < (uint)pUVar15.Length) {
								this._size = a + 1;
								pUVar15[(int)a].x = 0.0;
								pUVar15[(int)a].y = -0.005;
								pUVar15[(int)a].z = 0.0;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(this,(UnityEngine_Vector3_o)(ZEXT412(0xbba3d70a) << 0x20), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
							}
							pMVar14 = Method_System_Collections_Generic_List<Color>_Add__;
							if (__this_00 != null) {
								pUVar16 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar16 != null) {
									uVar17 = __this_00._size;
									if (uVar17 < (uint)pUVar16.Length) {
										__this_00._size = uVar17 + 1;
										pUVar16[(int)uVar17].r = item_00.r;
										pUVar16[(int)uVar17].g = fVar21;
										pUVar16[(int)uVar17].b = fVar32;
										pUVar16[(int)uVar17].a = fVar33;
									}
									else {
										item_00.g = fVar21;
										item_00.a = fVar33;
										item_00.b = fVar32;
										System_Collections_Generic_List<Color>.AddWithResize(__this_00,item_00, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
									}
									uVar17 = 0;
									do {
										func_0x05699b70(((float)(int)uVar17 * 3.1415927) / 5.0 + 1.5707964,&fStack_b4, &fStack_b8);
										pMVar14 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar15 = this._items;
										this._version = this._version + 1;
										if (pUVar15 == null) goto LAB_02801fe8;
										uVar5 = this._size;
										item.x = *(float *)(&UNK_011568d0 /* constant table: float[] {0.00145, 0.0034, 0.35, 14} or int[] {985533933, 996070025, 1051931443, 1096810496} */ + (ulong)((uVar17 & 1) == 0) * 4) * fStack_b8 + 0.0;
										item.y = *(float *)(&UNK_011568d0 /* constant table: float[] {0.00145, 0.0034, 0.35, 14} or int[] {985533933, 996070025, 1051931443, 1096810496} */ + (ulong)((uVar17 & 1) == 0) * 4) * fStack_b4 + -0.005;
										if (uVar5 < (uint)pUVar15.Length) {
											this._size = uVar5 + 1;
											pUVar15[(int)uVar5].x = item.x;
											pUVar15[(int)uVar5].y = item.y;
											pUVar15[(int)uVar5].z = 0.0;
										}
										else {
											item.z = 0.0;
											System_Collections_Generic_List<Vector3>.AddWithResize(this,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
										}
										pMVar14 = Method_System_Collections_Generic_List<Color>_Add__;
										pUVar16 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										if (pUVar16 == null) goto LAB_02801fe8;
										uVar5 = __this_00._size;
										if (uVar5 < (uint)pUVar16.Length) {
											__this_00._size = uVar5 + 1;
											pUVar16[(int)uVar5].r = item_00.r;
											pUVar16[(int)uVar5].g = fVar21;
											pUVar16[(int)uVar5].b = fVar32;
											pUVar16[(int)uVar5].a = fVar33;
										}
										else {
											UVar38.g = fVar21;
											UVar38.r = item_00.r;
											UVar38.a = fVar33;
											UVar38.b = fVar32;
											System_Collections_Generic_List<Color>.AddWithResize(__this_00,UVar38, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
										}
										uVar17 = uVar17 + 1;
									} while (uVar17 != 10);
									iVar18 = -10;
									do {
										if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar3 = a + iVar18;
										iVar1 = iVar18 + 0xb;
										bVar9 = iVar18 != -1;
										iVar18 = iVar18 + 1;
										iVar4 = 0;
										if (bVar9) {
											iVar4 = iVar1;
										}
										Wardraft_Match_MatchUi.MTri(this,__this_01,a,iVar3 + 0xb,iVar4 + a + 1,in_x5);
									} while (iVar18 != 0);
									pUVar12 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(pUVar12);
									pSVar13 = System_Int32.ToString((int)&iStack_a4);
									pSVar13 = System_String.Concat("Medal",pSVar13);
									if (pUVar12 != null) {
										UnityEngine_Object.set_name(pUVar12,pSVar13);
										pUStack_b0 = pUVar12;
										UnityEngine_Mesh.SetVertices(pUVar12,this);
										if (pUStack_b0 != null) {
											UnityEngine_Mesh.SetColors(pUStack_b0,__this_00);
											value =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,this._size);
											if ((((pUStack_b0 != null) && (UnityEngine_Mesh.set_uv(pUStack_b0,value), pUStack_b0 != null)) && (UnityEngine_Mesh.set_uv2(pUStack_b0,value), pUStack_b0 != null)) && ((UnityEngine_Mesh.SetTriangles(pUStack_b0,__this_01,0), pUStack_b0 != 0x0 && (UnityEngine_Mesh.RecalculateBounds(pUStack_b0), pUStack_b0 != null)))) {
												UnityEngine_Mesh.UploadMeshData(pUStack_b0,true);
												if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar10 =  Wardraft_Match_MatchUi.medals;
												if (pSVar10 != null) {
													System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar10,iStack_a4,pUStack_b0,  Method_System_Collections_Generic_Dictionary<int,_Mesh>_set_Item__);
													return pUStack_b0;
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
		LAB_02801fe8:
		ThrowNullReferenceException();
	}

	private static void MQuad(List<Vector3> v, List<Color> col, List<int> t, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color topC, Color botC)
	{
		int c_00;
		int index;
		int item;
		uint uVar1;
		uint uVar2;
		MethodInfo *in_x5;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Color_array *pUVar4;
		System_Int32_array *pSVar5;
		MethodInfo *pMVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;

		pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (v != null) {
			uVar1 = v._size;
			pUVar3 = v._items;
			v._version = v._version + 1;
			if (pUVar3 != null) {
				if (uVar1 < (uint)pUVar3.Length) {
					v._size = uVar1 + 1;
					pUVar3[(int)uVar1].x = a.x;
					pUVar3[(int)uVar1].y = a.y;
					pUVar3[(int)uVar1].z = 0.0;
				}
				else {
					UVar7.z = 0.0;
					UVar7._0_8_ = a;
					System_Collections_Generic_List<Vector3>.AddWithResize(v,UVar7,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
				}
				pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar3 = v._items;
				v._version = v._version + 1;
				if (pUVar3 != null) {
					uVar2 = v._size;
					if (uVar2 < (uint)pUVar3.Length) {
						v._size = uVar2 + 1;
						pUVar3[(int)uVar2].x = b.x;
						pUVar3[(int)uVar2].y = b.y;
						pUVar3[(int)uVar2].z = 0.0;
					}
					else {
						UVar8.z = 0.0;
						UVar8._0_8_ = b;
						System_Collections_Generic_List<Vector3>.AddWithResize(v,UVar8,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
					}
					pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar3 = v._items;
					v._version = v._version + 1;
					if (pUVar3 != null) {
						uVar2 = v._size;
						if (uVar2 < (uint)pUVar3.Length) {
							v._size = uVar2 + 1;
							pUVar3[(int)uVar2].x = c.x;
							pUVar3[(int)uVar2].y = c.y;
							pUVar3[(int)uVar2].z = 0.0;
						}
						else {
							UVar9.z = 0.0;
							UVar9._0_8_ = c;
							System_Collections_Generic_List<Vector3>.AddWithResize(v,UVar9,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
						}
						pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pUVar3 = v._items;
						v._version = v._version + 1;
						if (pUVar3 != null) {
							uVar2 = v._size;
							if (uVar2 < (uint)pUVar3.Length) {
								v._size = uVar2 + 1;
								pUVar3[(int)uVar2].x = d.x;
								pUVar3[(int)uVar2].y = d.y;
								pUVar3[(int)uVar2].z = 0.0;
							}
							else {
								UVar10.z = 0.0;
								UVar10._0_8_ = d;
								System_Collections_Generic_List<Vector3>.AddWithResize(v,UVar10,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
							}
							pMVar6 = Method_System_Collections_Generic_List<Color>_Add__;
							if (col != null) {
								pUVar4 = col._items;
								col._version = col._version + 1;
								if (pUVar4 != null) {
									uVar2 = col._size;
									if (uVar2 < (uint)pUVar4.Length) {
										col._size = uVar2 + 1;
										pUVar4[(int)uVar2].r = topC.r;
										pUVar4[(int)uVar2].g = topC.g;
										pUVar4[(int)uVar2].b = topC.b;
										pUVar4[(int)uVar2].a = topC.a;
									}
									else {
										System_Collections_Generic_List<Color>.AddWithResize(col,topC,*(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
									}
									pMVar6 = Method_System_Collections_Generic_List<Color>_Add__;
									pUVar4 = col._items;
									col._version = col._version + 1;
									if (pUVar4 != null) {
										uVar2 = col._size;
										if (uVar2 < (uint)pUVar4.Length) {
											col._size = uVar2 + 1;
											pUVar4[(int)uVar2].r = topC.r;
											pUVar4[(int)uVar2].g = topC.g;
											pUVar4[(int)uVar2].b = topC.b;
											pUVar4[(int)uVar2].a = topC.a;
										}
										else {
											System_Collections_Generic_List<Color>.AddWithResize(col,topC,*(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
										}
										pMVar6 = Method_System_Collections_Generic_List<Color>_Add__;
										pUVar4 = col._items;
										col._version = col._version + 1;
										if (pUVar4 != null) {
											uVar2 = col._size;
											if (uVar2 < (uint)pUVar4.Length) {
												col._size = uVar2 + 1;
												pUVar4[(int)uVar2].r = botC.r;
												pUVar4[(int)uVar2].g = botC.g;
												pUVar4[(int)uVar2].b = botC.b;
												pUVar4[(int)uVar2].a = botC.a;
											}
											else {
												System_Collections_Generic_List<Color>.AddWithResize(col,botC,*(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
											}
											pMVar6 = Method_System_Collections_Generic_List<Color>_Add__;
											pUVar4 = col._items;
											col._version = col._version + 1;
											if (pUVar4 != null) {
												uVar2 = col._size;
												if (uVar2 < (uint)pUVar4.Length) {
													col._size = uVar2 + 1;
													pUVar4[(int)uVar2].r = botC.r;
													pUVar4[(int)uVar2].g = botC.g;
													pUVar4[(int)uVar2].b = botC.b;
													pUVar4[(int)uVar2].a = botC.a;
												}
												else {
													System_Collections_Generic_List<Color>.AddWithResize(col,botC,*(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
												}
												if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												c_00 = uVar1 + 2;
												Wardraft_Match_MatchUi.MTri(v,t,uVar1,uVar1 + 1,c_00,in_x5);
												index = uVar1 + 3;
												if (v != null) {
													UVar7 = System_Collections_Generic_List<Vector3>.get_Item(v,c_00, Method_System_Collections_Generic_List<Vector3>_get_Item__);
													UVar8 = System_Collections_Generic_List<Vector3>.get_Item(v,uVar1,

																										Method_System_Collections_Generic_List<Vector3>_get_Item__);
													UVar9 = System_Collections_Generic_List<Vector3>.get_Item(v,index,

																										Method_System_Collections_Generic_List<Vector3>_get_Item__);
													UVar10 = System_Collections_Generic_List<Vector3>.get_Item(v,uVar1,

																										Method_System_Collections_Generic_List<Vector3>_get_Item__);
													pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
													item = index;
													if ((UVar7.x - UVar8.x) * (UVar9.y - UVar10.y) - (UVar7.y - UVar8.y) * (UVar9.x - UVar10.x) <= 0.0) {
														item = c_00;
														c_00 = index;
													}
													if (t != null) {
														pSVar5 = t._items;
														t._version = t._version + 1;
														if (pSVar5 != null) {
															uVar2 = t._size;
															if (uVar2 < (uint)pSVar5.Length) {
																t._size = uVar2 + 1;
																pSVar5[(int)uVar2] = uVar1;
																t._version = t._version + 1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(t,uVar1,*(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
																pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
																pSVar5 = t._items;
																t._version = t._version + 1;
																if (pSVar5 == null) goto LAB_02802a44;
															}
															uVar1 = t._size;
															if (uVar1 < (uint)pSVar5.Length) {
																t._size = uVar1 + 1;
																pSVar5[(int)uVar1] = item;
																t._version = t._version + 1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(t,item,*(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
																pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
																pSVar5 = t._items;
																t._version = t._version + 1;
																if (pSVar5 == null) goto LAB_02802a44;
															}
															uVar1 = t._size;
															if (uVar1 < (uint)pSVar5.Length) {
																t._size = uVar1 + 1;
																pSVar5[(int)uVar1] = c_00;
																return;
															}
															uVar1 = t._size;
															FUN_035f38b4(t,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
															pSVar5 = t._items;
															t._size = uVar1 + 1;
															pSVar5[(int)uVar1] = c_00;
															return;
														}
													}
												}
		LAB_02802a44:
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
		ThrowNullReferenceException();
	}

	private static void MDisc(List<Vector3> v, List<Color> col, List<int> t, Vector2 centre, float r, Color topC, Color botC, int seg)
	{
		int iVar1;
		uint a;
		uint uVar2;
		MethodInfo *pMVar3;
		MethodInfo *in_x5;
		UnityEngine_Vector3_array *pUVar4;
		UnityEngine_Color_array *pUVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Color_o item_01;
		UnityEngine_Color_o item_02;
		float fStack_98;
		float fStack_94;

		fVar11 = topC.a;
		fVar10 = topC.b;
		fVar9 = topC.g;
		fVar8 = topC.r;
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (v != null) {
			a = v._size;
			pUVar4 = v._items;
			v._version = v._version + 1;
			if (pUVar4 != null) {
				if (a < (uint)pUVar4.Length) {
					v._size = a + 1;
					pUVar4[(int)a].x = centre.x;
					pUVar4[(int)a].y = centre.y;
					pUVar4[(int)a].z = 0.0;
				}
				else {
					item.z = 0.0;
					item._0_8_ = centre;
					System_Collections_Generic_List<Vector3>.AddWithResize(v,item,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
				if (col != null) {
					pUVar5 = col._items;
					col._version = col._version + 1;
					if (pUVar5 != null) {
						uVar2 = col._size;
						item_01.r = fVar8 + (botC.r - fVar8) * 0.5;
						item_01.g = fVar9 + (botC.g - fVar9) * 0.5;
						item_01.b = fVar10 + (botC.b - fVar10) * 0.5;
						item_01.a = fVar11 + (botC.a - fVar11) * 0.5;
						if (uVar2 < (uint)pUVar5.Length) {
							col._size = uVar2 + 1;
							pUVar5[(int)uVar2].r = item_01.r;
							pUVar5[(int)uVar2].g = item_01.g;
							pUVar5[(int)uVar2].b = item_01.b;
							pUVar5[(int)uVar2].a = item_01.a;
						}
						else {
							System_Collections_Generic_List<Color>.AddWithResize(col,item_01, *(MethodInfo_34C4EC4 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						if (0 < seg) {
							iVar6 = 0;
							do {
								func_0x05699b70(((float)iVar6 * 3.1415927 + (float)iVar6 * 3.1415927) / (float)seg, &fStack_94,&fStack_98);
								fVar7 = fStack_94;
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pUVar4 = v._items;
								v._version = v._version + 1;
								if (pUVar4 == null) goto LAB_02802814;
								uVar2 = v._size;
								item_00.x = centre.x + fStack_98 * r;
								item_00.y = centre.y + fStack_94 * r;
								if (uVar2 < (uint)pUVar4.Length) {
									v._size = uVar2 + 1;
									pUVar4[(int)uVar2].x = item_00.x;
									pUVar4[(int)uVar2].y = item_00.y;
									pUVar4[(int)uVar2].z = 0.0;
								}
								else {
									item_00.z = 0.0;
									System_Collections_Generic_List<Vector3>.AddWithResize(v,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
								pUVar5 = col._items;
								fVar7 = fVar7 * 0.5 + 0.5;
								if (fVar7 < 0.0) {
									fVar7 = 0.0;
								}
								col._version = col._version + 1;
								if (pUVar5 == null) goto LAB_02802814;
								uVar2 = col._size;
								item_02.r = botC.r + (fVar8 - botC.r) * fVar7;
								item_02.g = botC.g + (fVar9 - botC.g) * fVar7;
								item_02.b = botC.b + (fVar10 - botC.b) * fVar7;
								item_02.a = botC.a + (fVar11 - botC.a) * fVar7;
								if (uVar2 < (uint)pUVar5.Length) {
									col._size = uVar2 + 1;
									pUVar5[(int)uVar2].r = item_02.r;
									pUVar5[(int)uVar2].g = item_02.g;
									pUVar5[(int)uVar2].b = item_02.b;
									pUVar5[(int)uVar2].a = item_02.a;
								}
								else {
									System_Collections_Generic_List<Color>.AddWithResize(col,item_02, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								iVar6 = iVar6 + 1;
							} while (seg != iVar6);
							if (0 < seg) {
								iVar6 = 1;
								do {
									if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar1 = 0;
									if (iVar6 != seg) {
										iVar1 = iVar6;
									}
									Wardraft_Match_MatchUi.MTri(v,t,a,a + iVar6,iVar1 + a + 1,in_x5);
									iVar6 = iVar6 + 1;
								} while (iVar6 - seg != 1);
							}
						}
						return;
					}
				}
			}
		}
		LAB_02802814:
		ThrowNullReferenceException();
	}

	private static void MTri(List<Vector3> v, List<int> t, int a, int b, int c)
	{
		int item;
		uint uVar1;
		System_Int32_array *pSVar2;
		MethodInfo *pMVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		if (v != null) {
			UVar4 = System_Collections_Generic_List<Vector3>.get_Item(v,b, Method_System_Collections_Generic_List<Vector3>_get_Item__);
			UVar5 = System_Collections_Generic_List<Vector3>.get_Item(v,a, Method_System_Collections_Generic_List<Vector3>_get_Item__);
			UVar6 = System_Collections_Generic_List<Vector3>.get_Item(v,c, Method_System_Collections_Generic_List<Vector3>_get_Item__);
			UVar7 = System_Collections_Generic_List<Vector3>.get_Item(v,a, Method_System_Collections_Generic_List<Vector3>_get_Item__);
			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			item = c;
			if ((UVar4.x - UVar5.x) * (UVar6.y - UVar7.y) - (UVar4.y - UVar5.y) * (UVar6.x - UVar7.x) <= 0.0) {
				item = b;
				b = c;
			}
			if (t != null) {
				pSVar2 = t._items;
				t._version = t._version + 1;
				if (pSVar2 != null) {
					uVar1 = t._size;
					if (uVar1 < (uint)pSVar2.Length) {
						t._size = uVar1 + 1;
						pSVar2[(int)uVar1] = a;
						t._version = t._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(t,a,*(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar2 = t._items;
						t._version = t._version + 1;
						if (pSVar2 == null) goto LAB_02802a44;
					}
					uVar1 = t._size;
					if (uVar1 < (uint)pSVar2.Length) {
						t._size = uVar1 + 1;
						pSVar2[(int)uVar1] = item;
						t._version = t._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(t,item,*(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar2 = t._items;
						t._version = t._version + 1;
						if (pSVar2 == null) goto LAB_02802a44;
					}
					uVar1 = t._size;
					if (uVar1 < (uint)pSVar2.Length) {
						t._size = uVar1 + 1;
						pSVar2[(int)uVar1] = b;
						return;
					}
					uVar1 = t._size;
					FUN_035f38b4(t,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar2 = t._items;
					t._size = uVar1 + 1;
					pSVar2[(int)uVar1] = b;
					return;
				}
			}
		}
		LAB_02802a44:
		ThrowNullReferenceException();
	}

	public static Mesh get_MedalRing()
	{
		bool bVar1;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Mesh_o *m;
		UnityEngine_Color_o color;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = Wardraft_Match_MatchUi.ring;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			pUVar3 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar3);
			UnityEngine_Object.set_name(pUVar3,"MedalRing");
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar2 = &Wardraft_Match_MatchUi.ring;
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
			m = Wardraft_Match_MatchUi.ring;
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			color.b = 1.0;
			color.a = 0.35;
			color.r = 1.0;
			color.g = 1.0;
			Wardraft_Combat_FrostUi.Arc(m,0.0128,0.0014,1.0,color,0x24);
		}
		return Wardraft_Match_MatchUi.ring;
	}

	public static Mesh get_Check()
	{
		bool bVar1;
		UnityEngine_Vector3_array *v;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		UnityEngine_Mesh_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar4;
		UnityEngine_Object_o *x;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchUi.check;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
			}
			Wardraft_Match_MatchUi.Stroke(v,0,(UnityEngine_Vector2_o)0x3a03126fbc0b4396, (UnityEngine_Vector2_o)0xbbcb295fbb378034,0.0034,method_00);
			Wardraft_Match_MatchUi.Stroke(v,4,(UnityEngine_Vector2_o)0xbbcb295fbb378034, (UnityEngine_Vector2_o)0x3c102de03c1ba5e3,0.0034,method_00);
			pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
			pUVar3 = Wardraft_Match_MatchUi.Build("Check",v,2,pWVar2.readyColor,in_x3);
			ppUVar4 = &Wardraft_Match_MatchUi.check;
			*ppUVar4 = pUVar3;
			func_0x026009b8(ppUVar4,pUVar3);
		}
		return Wardraft_Match_MatchUi.check;
	}

	public static Mesh get_Arrow()
	{
		bool bVar1;
		UnityEngine_Vector3_array *v;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Color_o c;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchUi.arrow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
			}
			Wardraft_Match_MatchUi.Stroke(v,0,(UnityEngine_Vector2_o)0xbc03126f,(UnityEngine_Vector2_o)0x3b83126f,0.0026, method_00);
			Wardraft_Match_MatchUi.Stroke(v,4,(UnityEngine_Vector2_o)0x3baa64c33ac49ba6,(UnityEngine_Vector2_o)0x3bff9724, 0.0026,method_00);
			Wardraft_Match_MatchUi.Stroke(v,8,(UnityEngine_Vector2_o)0xbbaa64c33ac49ba6,(UnityEngine_Vector2_o)0x3bff9724, 0.0026,method_00);
			c.b = 1.0;
			c.a = 1.0;
			c.r = 1.0;
			c.g = 1.0;
			pUVar2 = Wardraft_Match_MatchUi.Build("Arrow",v,3,c,in_x3);
			ppUVar3 = &Wardraft_Match_MatchUi.arrow;
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
		}
		return Wardraft_Match_MatchUi.arrow;
	}

	public static Mesh Speaker(bool on)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_Vector3_array *v;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *pUVar6;
		System_String_o *name;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Color_o c;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (on) {
			x = Wardraft_Match_MatchUi.speakerOn;
		}
		else {
			x = Wardraft_Match_MatchUi.speakerDim;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (on) {
				pUVar6 = Wardraft_Match_MatchUi.speakerOn;
			}
			else {
				pUVar6 = Wardraft_Match_MatchUi.speakerDim;
			}
			return pUVar6;
		}
		v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		if (v == null) {
		LAB_02803648:
			ThrowNullReferenceException();
		}
		uVar2 = (uint)v.Length;
		if (uVar2 != 0) {
			v[0].z = 0.0;
			v[0].x = -0.0062;
			v[0].y = -0.0019;
			if (uVar2 != 1) {
				v[1].z = 0.0;
				v[1].x = -0.0031;
				v[1].y = -0.0019;
				if (2 < uVar2) {
					v[2].z = 0.0;
					v[2].x = -0.0031;
					v[2].y = 0.0019;
					if (uVar2 != 3) {
						v[3].z = 0.0;
						v[3].x = -0.0062;
						v[3].y = 0.0019;
						if (4 < uVar2) {
							v[4].x = -0.0031;
							v[4].y = -0.0019;
							v[4].z = 0.0;
							if (uVar2 != 5) {
								v[5].z = 0.0;
								v[5].x = 0.0006;
								v[5].y = -0.0052;
								if (6 < uVar2) {
									v[6].z = 0.0;
									v[6].x = 0.0006;
									v[6].y = 0.0052;
									if (uVar2 != 7) {
										v[7].x = -0.0031;
										v[7].y = 0.0019;
										v[7].z = 0.0;
										if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
										if (pWVar4 != null) {
											ppSVar1 = &"SpeakerOn";
											if (!on) {
												ppSVar1 = &"SpeakerDim";
											}
											name = *ppSVar1;
											if (on) {
												uVar7 = 0x3f800000;
												fVar8 = 1.0;
												fVar9 = 1.0;
												fVar10 = 1.0;
											}
											else {
												fVar10 = (pWVar4.subColor).r;
												fVar9 = (pWVar4.subColor).g;
												fVar8 = (pWVar4.subColor).b;
												uVar7 = 0x3ee66666;
											}
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											c.g = fVar9;
											c.r = fVar10;
											c.a = (float)uVar7;
											c.b = fVar8;
											pUVar6 = Wardraft_Match_MatchUi.Build(name,v,2,c,in_x3);
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
											}
											if (on) {
												ppUVar5 = &Wardraft_Match_MatchUi.speakerOn;
												*ppUVar5 = pUVar6;
											}
											else {
												ppUVar5 = &Wardraft_Match_MatchUi.speakerDim;
												*ppUVar5 = pUVar6;
											}
											func_0x026009b8(ppUVar5,pUVar6);
											return pUVar6;
										}
										goto LAB_02803648;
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

	public static Mesh get_Waves()
	{
		bool bVar1;
		UnityEngine_Vector3_array *v;
		MethodInfo *method_00;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Color_o c;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchUi.waves;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
			}
			Wardraft_Match_MatchUi.Stroke(v,0,(UnityEngine_Vector2_o)0xbb2a64c33b102de0,(UnityEngine_Vector2_o)0x3b5ed289, 0.0011,method_01);
			Wardraft_Match_MatchUi.Stroke(v,4,(UnityEngine_Vector2_o)0x3b5ed289,(UnityEngine_Vector2_o)0x3b2a64c33b102de0, 0.0011,method_01);
			Wardraft_Match_MatchUi.Stroke(v,8,(UnityEngine_Vector2_o)0xbb9d49523b8ce704,(UnityEngine_Vector2_o)0x3bcb295f, 0.0011,method_01);
			Wardraft_Match_MatchUi.Stroke(v,0xc,(UnityEngine_Vector2_o)0x3bcb295f,(UnityEngine_Vector2_o)0x3b9d49523b8ce704, 0.0011,method_01);
			c = Wardraft_Match_MatchUi.get_Accent(method_00);
			pUVar2 = Wardraft_Match_MatchUi.Build("VoiceWaves",v,4,c,in_x3);
			ppUVar3 = &Wardraft_Match_MatchUi.waves;
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
		}
		return Wardraft_Match_MatchUi.waves;
	}

	public static Mesh get_MuteX()
	{
		bool bVar1;
		UnityEngine_Vector3_array *v;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_Mesh_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar4;
		UnityEngine_Object_o *x;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchUi.muteX;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
			}
			Wardraft_Match_MatchUi.Stroke(v,0,(UnityEngine_Vector2_o)0xbb51b7173b1d4952, (UnityEngine_Vector2_o)0x3b51b7173bebedfa,0.0013,method_00);
			Wardraft_Match_MatchUi.Stroke(v,4,(UnityEngine_Vector2_o)0x3b51b7173b1d4952, (UnityEngine_Vector2_o)0xbb51b7173bebedfa,0.0013,method_00);
			pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
			pUVar3 = Wardraft_Match_MatchUi.Build("VoiceMuted",v,2,pWVar2.accentColor,in_x3);
			ppUVar4 = &Wardraft_Match_MatchUi.muteX;
			*ppUVar4 = pUVar3;
			func_0x026009b8(ppUVar4,pUVar3);
		}
		return Wardraft_Match_MatchUi.muteX;
	}

	public static Mesh get_Crown()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Vector3_array *v;
		UnityEngine_Mesh_o *pUVar3;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Color_o c;

		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchUi.crown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		LAB_02803c98:
			return Wardraft_Match_MatchUi.crown;
		}
		v = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
		uVar1 = (uint)v.Length;
		if (uVar1 != 0) {
			v[0].z = 0.0;
			v[0].x = -0.0075;
			v[0].y = -0.005;
			if (uVar1 != 1) {
				v[1].z = 0.0;
				v[1].x = 0.0075;
				v[1].y = -0.005;
				if (2 < uVar1) {
					v[2].z = 0.0;
					v[2].x = 0.0075;
					v[2].y = -0.0018;
					if (uVar1 != 3) {
						v[3].z = 0.0;
						v[3].x = -0.0075;
						v[3].y = -0.0018;
						if (4 < uVar1) {
							v[4].z = 0.0;
							v[4].x = -0.0075;
							v[4].y = -0.002;
							if (uVar1 != 5) {
								v[5].z = 0.0;
								v[5].x = -0.0025;
								v[5].y = -0.002;
								if (6 < uVar1) {
									v[6].z = 0.0;
									v[6].x = -0.0068;
									v[6].y = 0.0052;
									if (uVar1 != 7) {
										v[7].x = -0.0068;
										v[7].y = 0.0052;
										v[7].z = 0.0;
										if (8 < uVar1) {
											v[8].z = 0.0;
											v[8].x = -0.0035;
											v[8].y = -0.002;
											if (uVar1 != 9) {
												v[9].z = 0.0;
												v[9].x = 0.0035;
												v[9].y = -0.002;
												if (10 < uVar1) {
													v[10].z = 0.0;
													v[10].x = 0.0;
													v[10].y = 0.0062;
													if (uVar1 != 0xb) {
														v[0xb].x = 0.0;
														v[0xb].y = 0.0062;
														v[0xb].z = 0.0;
														if (0xc < uVar1) {
															v[0xc].z = 0.0;
															v[0xc].x = 0.0025;
															v[0xc].y = -0.002;
															if (uVar1 != 0xd) {
																v[0xd].z = 0.0;
																v[0xd].x = 0.0075;
																v[0xd].y = -0.002;
																if (0xe < uVar1) {
																	v[0xe].z = 0.0;
																	v[0xe].x = 0.0068;
																	v[0xe].y = 0.0052;
																	if (uVar1 != 0xf) {
																		v[0xf].x = 0.0068;
																		v[0xf].y = 0.0052;
																		v[0xf].z = 0.0;
																		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		c.b = 0.3;
																		c.a = 1.0;
																		c.r = 1.0;
																		c.g = 0.8;
																		pUVar3 = Wardraft_Match_MatchUi.Build("Crown",v,4,c,in_x3);
																		ppUVar4 = &Wardraft_Match_MatchUi.crown;
																		*ppUVar4 = pUVar3;
																		func_0x026009b8(ppUVar4,pUVar3);
																		goto LAB_02803c98;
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

	private static void Stroke(Vector3[] v, int o, Vector2 p, Vector2 q, float th)
	{
		uint uVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar7 = q.x - p.x;
		fVar6 = q.y - p.y;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = SQRT(fVar7 * fVar7 + fVar6 * fVar6);
		if (fVar2 <= 1e-05) {
			fVar7 = (UnityEngine_Vector2.zeroVector).x;
			fVar6 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar7 = fVar7 / fVar2;
			fVar6 = fVar6 / fVar2;
		}
		if (v != null) {
			if ((uint)o < (uint)v.Length) {
				fVar4 = th * 0.35 * fVar7;
				fVar5 = th * 0.35 * fVar6;
				fVar6 = th * 0.5 * -fVar6;
				fVar7 = th * 0.5 * fVar7;
				fVar2 = p.x - fVar4;
				fVar3 = p.y - fVar5;
				v[o].x = fVar2 - fVar6;
				v[o].y = fVar3 - fVar7;
				v[o].z = 0.0;
				uVar1 = o + 1;
				if (uVar1 < (uint)v.Length) {
					fVar4 = q.x + fVar4;
					fVar5 = q.y + fVar5;
					v[(int)uVar1].x = fVar4 - fVar6;
					v[(int)uVar1].y = fVar5 - fVar7;
					v[(int)uVar1].z = 0.0;
					uVar1 = o + 2;
					if (uVar1 < (uint)v.Length) {
						v[(int)uVar1].x = fVar4 + fVar6;
						v[(int)uVar1].y = fVar7 + fVar5;
						v[(int)uVar1].z = 0.0;
						uVar1 = o + 3;
						if (uVar1 < (uint)v.Length) {
							v[(int)uVar1].x = fVar2 + fVar6;
							v[(int)uVar1].y = fVar7 + fVar3;
							v[(int)uVar1].z = 0.0;
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private static Mesh Build(string name, Vector3[] v, int strokes, Color c)
	{
		uint uVar1;
		System_Int32_array *t;
		UnityEngine_Color_array *value;
		UnityEngine_Object_o *this;
		UnityEngine_Vector2_array *pUVar2;
		MethodInfo *in_x6;
		ulong uVar3;
		float *pfVar4;
		int c_00;
		int at;

		t = func_0x02600adc(int___TypeInfo,strokes * 6);
		if (0 < strokes) {
			c_00 = 3;
			at = 3;
			do {
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchUi.Tri(v,t,at + -3,c_00 + -3,c_00 + -2,c_00 + -1,in_x6);
				Wardraft_Match_MatchUi.Tri(v,t,at,c_00 + -3,c_00 + -1,c_00,in_x6);
				at = at + 6;
				strokes = strokes + -1;
				c_00 = c_00 + 4;
			} while (strokes != 0);
		}
		if ((v != null) && (value =  func_0x02600adc(UnityEngine_Color_.TypeInfo,(int)v.Length), value != null)) {
			uVar1 = (uint)value.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar3 = 0;
				pfVar4 = &value[0].a;
				do {
					uVar3 = uVar3 + 1;
					((pfVar4 + -3)).r = c.r;
					pfVar4[-2] = c.g;
					pfVar4[-1] = c.b;
					*pfVar4 = c.a;
					pfVar4 = pfVar4 + 4;
				} while ((long)uVar3 < (long)(int)uVar1);
			}
			this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(this);
			if (this != null) {
				UnityEngine_Object.set_name(this,name);
				UnityEngine_Mesh.set_vertices(this,v);
				UnityEngine_Mesh.set_colors(this,value);
				pUVar2 =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)v.Length);
				UnityEngine_Mesh.set_uv(this,pUVar2);
				pUVar2 =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)v.Length);
				UnityEngine_Mesh.set_uv2(this,pUVar2);
				UnityEngine_Mesh.set_triangles(this,t);
				UnityEngine_Mesh.RecalculateBounds(this);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Tri(Vector3[] v, int[] t, int at, int a, int b, int c)
	{
		int iVar1;
		uint uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar6;
		undefined8 uVar5;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;

		if (v != null) {
			uVar2 = (uint)v.Length;
			if ((((uint)b < uVar2) && ((uint)a < uVar2)) && ((uint)c < uVar2)) {
				uVar3 = v[a].x;
				uVar6 = v[a].y;
				uVar7 = v[b].x;
				uVar8 = v[b].y;
				uVar9 = v[c].x;
				uVar10 = v[c].y;
				uVar5 = NEON_rev64(CONCAT44((float)uVar10 - (float)uVar6,(float)uVar9 - (float)uVar3),4);
				fVar4 = ((float)uVar7 - (float)uVar3) * (float)uVar5 - ((float)uVar8 - (float)uVar6) * (float)((ulong)uVar5 >> 0x20);
				iVar1 = c;
				if (fVar4 <= 0.0) {
					iVar1 = b;
				}
				if (t == null) goto LAB_02803d74;
				uVar2 = (uint)t.Length;
				if ((uint)at < uVar2) {
					t[at] = a;
					if (at + 1U < uVar2) {
						t[(int)(at + 1U)] = iVar1;
						if (at + 2U < uVar2) {
							if (fVar4 <= 0.0) {
								b = c;
							}
							t[(int)(at + 2U)] = b;
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02803d74:
		ThrowNullReferenceException();
	}

	public static MeshFilter Icon(Transform parent, string name, Mesh mesh, Vector3 local, int queue)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_Material_o *pUVar3;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,parent,false);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_00 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_00,mesh);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
					}
					pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar2 != null) {
						pUVar3 = pWVar2.uiMaterial;
						if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
						}
						pUVar3 = Wardraft_Combat_FrostUi.Queued(pUVar3,queue);
						if (__this_01 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_01,pUVar3);
							UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
							UnityEngine_Renderer.set_receiveShadows(__this_01,false);
							UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
							UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
							return __this_00;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void AccentLines(Transform parent, float y, float halfGap, float length, int queue)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		UnityEngine_Mesh_o *m;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		UnityEngine_MeshRenderer_o *this;
		UnityEngine_Transform_o *__this_00;
		int iVar4;
		System_String_o *name;
		UnityEngine_Material_o *mat;
		UnityEngine_Vector3_o value;
		UnityEngine_Mesh_o *pUStack_78;

		pUStack_78 = 0x0;
		iVar4 = -1;
		while( true ) {
			ppSVar2 = &"AccentL";
			if (-1 < iVar4) {
				ppSVar2 = &"AccentR";
			}
			name = *ppSVar2;
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar3 == null) break;
			mat = pWVar3.uiMaterial;
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
			}
			this = Wardraft_Combat_FrostUi.Part(parent,name,mat,queue,&pUStack_78);
			m = pUStack_78;
			pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
			if (((pWVar3 == null) || (Wardraft_Combat_FrostUi.Line(m,length,0.0022,pWVar3.footerLineColor,SUB41((uint)iVar4 >> 0x1f,0),0 < iVar4), this == null)) || (__this_00 = UnityEngine_Component.get_transform(this), __this_00 == null)) break;
			value.x = (length * 0.5 + halfGap) * (float)iVar4;
			value.y = y;
			value.z = 0.0;
			UnityEngine_Transform.set_localPosition(__this_00,value);
			bVar1 = -1 < iVar4;
			iVar4 = iVar4 + 2;
			if (bVar1) {
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh[] ButtonMeshes(Vector2 size)
	{
		UnityEngine_Color_o *pUVar1;
		long lVar2;
		long lVar3;
		float r;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Color_o top;
		UnityEngine_Color_o top_00;
		UnityEngine_Color_o top_01;
		undefined4 uVar6;
		undefined4 uVar7;
		uint uVar8;
		UnityEngine_Mesh_array *pUVar9;
		bool bVar10;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar11;
		Wardraft_Combat_DeathScreenSettings_o *pWVar12;
		UnityEngine_Object_o *this;
		System_String_o *pSVar13;
		undefined4 uVar14;
		UnityEngine_Mesh_o *m;
		float w;
		double dVar15;
		float h;
		double dVar16;
		double dVar17;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o bottom_00;
		UnityEngine_Color_o bottom_01;
		uint uStack_84;
		UnityEngine_Mesh_array *pUStack_80;
		double dStack_78;

		h = size.y;
		w = size.x;
		pUStack_80 = 0x0;
		uStack_84 = 0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar16 = (double)(w * 10000.0);
		dVar15 = (double)func_0x05699b50(dVar16,&dStack_78);
		if (0.0 <= w * 10000.0) {
			if (dVar15 == 0.5) {
				dVar15 = 1.0;
				goto LAB_02804098;
			}
			dVar16 = (double)(long)(dVar16 + 0.5);
		}
		else if (dVar15 == -0.5) {
			dVar15 = -1.0;
		LAB_02804098:
			dVar16 = dStack_78;
			if (((long)dStack_78 & 1U) != 0) {
				dVar16 = dStack_78 + dVar15;
			}
		}
		else {
			dVar16 = (double)(long)(dVar16 + -0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar17 = (double)(h * 10000.0);
		dVar15 = (double)func_0x05699b50(dVar17,&dStack_78);
		if (0.0 <= h * 10000.0) {
			if (dVar15 == 0.5) {
				dVar15 = 1.0;
				goto LAB_02804140;
			}
			dStack_78 = (double)(long)(dVar17 + 0.5);
		}
		else if (dVar15 == -0.5) {
			dVar15 = -1.0;
		LAB_02804140:
			if (((long)dStack_78 & 1U) != 0) {
				dStack_78 = dStack_78 + dVar15;
			}
		}
		else {
			dStack_78 = (double)(long)(dVar17 + -0.5);
		}
		lVar2 = -0xc35000000000;
		if (dVar16 != INFINITY) {
			lVar2 = (long)(int)dVar16 * 100000;
		}
		lVar3 = -0x80000000;
		if (dStack_78 != INFINITY) {
			lVar3 = (long)(int)dStack_78;
		}
		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 =  Wardraft_Match_MatchUi.buttonMeshes;
		if (pSVar11 != null) {
			bVar10 = System_Collections_Generic_Dictionary<long,_object>.TryGetValue(pSVar11,lVar3 + lVar2,(Il2CppObject **)&pUStack_80,  Method_System_Collections_Generic_Dictionary<long,_Mesh[]>_TryGetValue__);
			if (bVar10) {
				return pUStack_80;
			}
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			r = h * 0.3;
			if (0.012 < h * 0.3) {
				r = 0.012;
			}
			pUStack_80 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,4);
			uStack_84 = 0;
			do {
				pUVar9 = pUStack_80;
				uVar8 = uStack_84;
				this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(this);
				pSVar13 = System_Int32.ToString((int)&uStack_84);
				pSVar13 = System_String.Concat("Btn",pSVar13);
				if ((this == null) || (UnityEngine_Object.set_name(this,pSVar13), pUVar9 == null)) goto LAB_02804518;
				if ((uint)pUVar9.Length <= uVar8) goto LAB_0280451c;
				pUVar9[(int)uVar8] = this;
				func_0x026009b8(pUVar9.m_Items + (int)uVar8,this);
				uStack_84 = uStack_84 + 1;
			} while ((int)uStack_84 < 4);
			if (pUStack_80 != null) {
				if ((int)pUStack_80.Length == 0) {
		LAB_0280451c:
					ThrowIndexOutOfRangeException();
				}
				m = pUStack_80[0];
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				top.b = 0.15;
				top.r = 0.1;
				top.g = 0.12;
				top.a = 0.82;
				bottom.b = 0.065;
				bottom.a = 0.82;
				bottom.r = 0.04;
				bottom.g = 0.05;
				Wardraft_Combat_FrostUi.RoundedRect(m,w,h,r,bottom,top,0.002,0.12,6);
				if (pUStack_80 != null) {
					if ((uint)pUStack_80.Length < 2) goto LAB_0280451c;
					top_00.b = 0.34;
					top_00.r = 0.2;
					top_00.g = 0.28;
					top_00.a = 0.92;
					bottom_00.b = 0.19;
					bottom_00.a = 0.92;
					bottom_00.r = 0.1;
					bottom_00.g = 0.15;
					Wardraft_Combat_FrostUi.RoundedRect(pUStack_80[1],w,h,r,bottom_00,top_00,0.002,0.12,6);
					if (pUStack_80 != null) {
						if ((uint)pUStack_80.Length < 3) goto LAB_0280451c;
						if ((pWVar12 != null) && (uVar14 = (pWVar12.borderTop).b, uVar6 = (pWVar12.borderTop).r, uVar7 = (pWVar12.borderTop).g, top_01.g = (float)uVar7, top_01.r = (float)uVar6, top_01.b = (float)uVar14, top_01.a = (pWVar12.borderTop).a, Wardraft_Combat_FrostUi.RoundedBorder(pUStack_80[2],w,h,r,pWVar12.borderWidth,pWVar12.borderBottom, top_01,6), pUStack_80 != null)) {
							if ((uint)pUStack_80.Length < 4) goto LAB_0280451c;
							bottom_01.b = (pWVar12.footerLineColor).b;
							pUVar1 = &pWVar12.footerLineColor;
							uVar4 = pUVar1.r;
							uVar5 = pUVar1.g;
							bottom_01.g = (float)uVar5;
							bottom_01.r = (float)uVar4;
							bottom_01.a = 0.55;
							Wardraft_Combat_FrostUi.RoundedBorder(pUStack_80[3],w,h,r,pWVar12.borderWidth * 1.3,bottom_01,*pUVar1,6);
							if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 =  Wardraft_Match_MatchUi.buttonMeshes;
							if (pSVar11 != null) {
								System_Collections_Generic_Dictionary<long,_object>.set_Item(pSVar11,lVar3 + lVar2,&pUStack_80.obj,  Method_System_Collections_Generic_Dictionary<long,_Mesh[]>_set_Item__);
								return pUStack_80;
							}
						}
					}
				}
			}
		}
		LAB_02804518:
		ThrowNullReferenceException();
	}

	public static Mesh[] ButtonMeshesTinted(Vector2 size, Color tint)
	{
		long lVar1;
		long lVar2;
		UnityEngine_Color_o top;
		UnityEngine_Color_o top_00;
		UnityEngine_Color_o top_01;
		undefined1 auVar3 [12];
		UnityEngine_Color_o top_02;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		UnityEngine_Mesh_array *pUVar8;
		UnityEngine_Object_o *this;
		System_String_o *pSVar9;
		UnityEngine_Mesh_o *m;
		uint uVar10;
		float w;
		double dVar11;
		float h;
		float r;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Color32_c *pUVar16;
		double dVar17;
		UnityEngine_Color32_c *pUVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Color_o bottom;
		UnityEngine_Color_o bottom_00;
		UnityEngine_Color_o bottom_01;
		UnityEngine_Color_o bottom_02;
		UnityEngine_Color32_c *pUStack_b0;
		undefined8 uStack_a8;
		undefined4 uStack_a0;
		uint uStack_94;
		UnityEngine_Mesh_array *pUStack_48;

		fVar15 = tint.a;
		fVar14 = tint.b;
		fVar13 = tint.g;
		fVar12 = tint.r;
		h = size.y;
		w = size.x;
		pUStack_48 = 0x0;
		uStack_94 = 0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar17 = (double)(w * 10000.0);
		dVar11 = (double)func_0x05699b50(dVar17,&pUStack_b0);
		if (0.0 <= w * 10000.0) {
			if (dVar11 == 0.5) {
				dVar11 = 1.0;
				goto LAB_02804664;
			}
			pUVar16 = (long)(dVar17 + 0.5);
		}
		else if (dVar11 == -0.5) {
			dVar11 = -1.0;
		LAB_02804664:
			pUVar16 = pUStack_b0;
			if (((long)(double)pUStack_b0 & 1U) != 0) {
				pUVar16 = ((double)pUStack_b0 + dVar11);
			}
		}
		else {
			pUVar16 = (long)(dVar17 + -0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar17 = (double)(h * 10000.0);
		dVar11 = (double)func_0x05699b50(dVar17,&pUStack_b0);
		if (0.0 <= h * 10000.0) {
			if (dVar11 != 0.5) {
				pUVar18 = (long)(dVar17 + 0.5);
				goto LAB_02804744;
			}
			dVar11 = 1.0;
		}
		else {
			if (dVar11 != -0.5) {
				pUVar18 = (long)(dVar17 + -0.5);
				goto LAB_02804744;
			}
			dVar11 = -1.0;
		}
		pUVar18 = pUStack_b0;
		if (((long)(double)pUStack_b0 & 1U) != 0) {
			pUVar18 = ((double)pUStack_b0 + dVar11);
		}
		LAB_02804744:
		uStack_a0 = func_0x026bdcf4(fVar12,fVar13,fVar14,fVar15,0);
		pUStack_b0 = UnityEngine_Color32_TypeInfo;
		uStack_a8 = 0xffffffffffffffff;
		iVar5 = System_ValueType.GetHashCode(&pUStack_b0);
		lVar1 = -0xc35000000000;
		if ((double)pUVar16 != INFINITY) {
			lVar1 = (long)(int)(double)pUVar16 * 100000;
		}
		lVar2 = -0x80000000;
		if ((double)pUVar18 != INFINITY) {
			lVar2 = (long)(int)(double)pUVar18;
		}
		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 =  Wardraft_Match_MatchUi.tintedMeshes;
		if (pSVar6 != null) {
			lVar1 = (lVar2 + lVar1) * 0x1003 + (long)iVar5;
			bVar4 = System_Collections_Generic_Dictionary<long,_object>.TryGetValue(pSVar6,lVar1,(Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<long,_Mesh[]>_TryGetValue__);
			if (bVar4) {
				return pUStack_48;
			}
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Combat_DeathScreenSettings.Get();
			pUVar8 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,4);
			uStack_94 = 0;
			pUStack_48 = pUVar8;
			this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(this);
			pSVar9 = System_Int32.ToString((int)&uStack_94);
			pSVar9 = System_String.Concat("BtnTint",pSVar9);
			if (this != null) {
				r = h * 0.3;
				uVar10 = 0;
		LAB_028048ac:
				UnityEngine_Object.set_name(this,pSVar9);
				if (pUVar8 == null) goto LAB_0280492c;
				if (uVar10 < (uint)pUVar8.Length) {
					pUVar8[(int)uVar10] = this;
					func_0x026009b8(pUVar8.m_Items + (int)uVar10,this);
					pUVar8 = pUStack_48;
					uVar10 = uStack_94 + 1;
					uStack_94 = uVar10;
					if ((int)uVar10 < 4) {
						this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
						UnityEngine_Mesh.ctor(this);
						pSVar9 = System_Int32.ToString((int)&uStack_94);
						pSVar9 = System_String.Concat("BtnTint",pSVar9);
						if (this == null) goto LAB_0280492c;
						goto LAB_028048ac;
					}
					if (pUStack_48 == null) goto LAB_0280492c;
					if ((int)pUStack_48.Length != 0) {
						fVar21 = 0.0 - fVar12;
						fVar19 = 0.0 - fVar13;
						fVar20 = 0.0 - fVar14;
						m = pUStack_48[0];
						if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						top.g = fVar13 + fVar19 * 0.5;
						top.r = fVar12 + fVar21 * 0.5;
						top.b = fVar14 + fVar20 * 0.5;
						top.a = 0.88;
						bottom.g = fVar13 + fVar19 * 0.72;
						bottom.r = fVar12 + fVar21 * 0.72;
						bottom.a = 0.88;
						bottom.b = fVar14 + fVar20 * 0.72;
						Wardraft_Combat_FrostUi.RoundedRect(m,w,h,r,bottom,top,0.002,0.12,6);
						if (pUStack_48 == null) goto LAB_0280492c;
						if ((uint)pUStack_48.Length < 2) goto LAB_02804c28;
						bottom_00.g = fVar13 + fVar19 * 0.55;
						bottom_00.r = fVar12 + fVar21 * 0.55;
						bottom_00.b = fVar14 + fVar20 * 0.55;
						top_00.g = fVar13 + fVar19 * 0.3;
						top_00.r = fVar12 + fVar21 * 0.3;
						top_00.b = fVar14 + fVar20 * 0.3;
						top_00.a = 0.95;
						bottom_00.a = 0.95;
						Wardraft_Combat_FrostUi.RoundedRect(pUStack_48[1],w,h,r,bottom_00,top_00,0.002,0.12,6);
						if (pUStack_48 == null) goto LAB_0280492c;
						if (2 < (uint)pUStack_48.Length) {
							if ((pWVar7 == null) || (auVar3 = tint._0_12_, top_01.a = 0.9, top_01.r = (float)auVar3._0_4_, top_01.g = (float)auVar3._4_4_, top_01.b = (float)auVar3._8_4_, bottom_01.a = 0.55, bottom_01.b = fVar14, bottom_01.r = (float)(int)tint._0_8_, bottom_01.g = (float)(int)((ulong)tint._0_8_ >> 0x20), Wardraft_Combat_FrostUi.RoundedBorder(pUStack_48[2],w,h,r,pWVar7.borderWidth * 1.2,bottom_01,top_01,6), pUStack_48 == null)) goto LAB_0280492c;
							if (3 < (uint)pUStack_48.Length) {
								bottom_02.r = fVar12 + (1.0 - fVar12) * 0.35;
								bottom_02.g = fVar13 + (1.0 - fVar13) * 0.35;
								bottom_02.b = fVar14 + (1.0 - fVar14) * 0.35;
								top_02.g = bottom_02.g;
								top_02.r = bottom_02.r;
								top_02.b = bottom_02.b;
								top_02.a = fVar15 + (1.0 - fVar15) * 0.35;
								bottom_02.a = 0.75;
								Wardraft_Combat_FrostUi.RoundedBorder(pUStack_48[3],w,h,r,pWVar7.borderWidth * 1.5,bottom_02,top_02,6);
								if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 =  Wardraft_Match_MatchUi.tintedMeshes;
								if (pSVar6 != null) {
									System_Collections_Generic_Dictionary<long,_object>.set_Item(pSVar6,lVar1,&pUStack_48.obj,  Method_System_Collections_Generic_Dictionary<long,_Mesh[]>_set_Item__);
									return pUStack_48;
								}
								goto LAB_0280492c;
							}
						}
					}
				}
		LAB_02804c28:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_0280492c:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__object__o *this;
		Wardraft_Match_MatchUi_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_Mesh>__ctor__);
		Wardraft_Match_MatchUi.medals = this;
		pWVar4 = Wardraft_Match_MatchUi_TypeInfo.static_fields;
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

