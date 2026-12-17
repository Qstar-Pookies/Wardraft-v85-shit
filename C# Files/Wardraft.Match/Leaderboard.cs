// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class Leaderboard.<Build>d__176 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 504
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Leaderboard <>4__this; // 0x20
	private DeathScreenSettings <d>5__2; // 0x28
	private Vector2 <btn>5__3; // 0x30
	private Vector2 <rep>5__4; // 0x38
	private float <body>5__5; // 0x40
	private int <i>5__6; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int *piVar1;
		System_String_o **ppSVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		bool bVar12;
		int iVar13;
		Wardraft_Combat_DeathScreenSettings_o *pWVar14;
		UnityEngine_GameObject_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		TMPro_TextMeshPro_o *pTVar17;
		Wardraft_Match_UiButton_o *pWVar18;
		UnityEngine_Object_o *__this_00;
		UnityEngine_MeshFilter_o *pUVar19;
		System_String_o *pSVar20;
		long lVar21;
		undefined8 uVar22;
		MethodInfo *method_00;
		MethodInfo *pMVar23;
		System_Single_array *pSVar24;
		System_String_array *pSVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		Wardraft_Match_Leaderboard_o *__this_01;
		Wardraft_Combat_DeathScreenSettings_o **ppWVar30;
		UnityEngine_Mesh_o *pUVar31;
		UnityEngine_Transform_o **ppUVar32;
		UnityEngine_Transform_o *__this_02;
		TMPro_TextMeshPro_o **ppTVar33;
		TMPro_TextMeshPro_o **ppTVar34;
		Wardraft_Match_UiButton_o **ppWVar35;
		uint uVar36;
		UnityEngine_GameObject_array *pUVar37;
		UnityEngine_MeshFilter_array *pUVar38;
		Wardraft_Match_UiButton_array *pWVar39;
		TMPro_TextMeshPro_array *pTVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		UnityEngine_Color_o UVar44;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector2_o size_00;
		UnityEngine_Vector2_o UVar45;
		UnityEngine_Vector2_o box;
		UnityEngine_Color_o color_02;
		uint uStack_ac;
		undefined8 uStack_a8;

		uStack_a8 = 0;
		uStack_ac = 0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar13 = UnityEngine_Time.get_frameCount();
			if (__this_01 != null) {
				__this_01.buildBeat = iVar13;
				uVar36 = this._i_5__6;
				goto LAB_027c48c0;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_01 != null) {
				__this_01.buildTries = __this_01.buildTries + 1;
				iVar13 = UnityEngine_Time.get_frameCount();
				__this_01.buildBeat = iVar13;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
				ppWVar30 = &this._d_5__2;
				*ppWVar30 = pWVar14;
				func_0x026009b8(ppWVar30,pWVar14);
				pUVar15 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar15,"[Leaderboard]");
				if (pUVar15 != null) {
					pUVar16 = UnityEngine_GameObject.get_transform(pUVar15);
					ppUVar32 = &__this_01.root;
					*ppUVar32 = pUVar16;
					func_0x026009b8(ppUVar32,pUVar16);
					__this_02 = *ppUVar32;
					pUVar16 = UnityEngine_Component.get_transform(__this_01);
					if (__this_02 != null) {
						UnityEngine_Transform.SetParent(__this_02,pUVar16,false);
						if ((*ppUVar32 != null) && (pUVar15 = UnityEngine_Component.get_gameObject(*ppUVar32), pUVar15 != null)) {
							UnityEngine_GameObject.SetActive(pUVar15,false);
							pUVar16 = __this_01.root;
							if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchUi.Panel(pUVar16,0.6,0.3,0xfd2,&__this_01.glass,&__this_01.border);
							pUVar16 = *ppUVar32;
							pWVar14 = *ppWVar30;
							if (pWVar14 != null) {
								uVar26 = (pWVar14.titleColor).b;
								uVar4 = (pWVar14.titleColor).r;
								uVar5 = (pWVar14.titleColor).g;
								UVar44.g = (float)uVar5;
								UVar44.r = (float)uVar4;
								UVar44.b = (float)uVar26;
								UVar44.a = (pWVar14.titleColor).a;
								pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,"Title", UnityEngine_Vector3.zeroVector, (UnityEngine_Vector2_o)0x3d23d70a3eb851ec, pWVar14.causeSize * 0.9,pWVar14.causeSize * 0.6,UVar44,0x202, true,0);
								ppTVar33 = &__this_01.title;
								*ppTVar33 = pTVar17;
								func_0x026009b8(ppTVar33,pTVar17);
								if (*ppTVar33 != null) {
									TMPro_TMP_Text.set_characterSpacing(*ppTVar33,5.0);
									pTVar17 = *ppTVar33;
									if (pTVar17 != null) {
										(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"LEADERBOARD", (pTVar17.klass.vtable)._66_set_text.method);
										pUVar16 = *ppUVar32;
										pWVar14 = *ppWVar30;
										if (pWVar14 != null) {
											uVar27 = (pWVar14.titleColor).b;
											uVar6 = (pWVar14.titleColor).r;
											uVar7 = (pWVar14.titleColor).g;
											color.g = (float)uVar7;
											color.r = (float)uVar6;
											color.b = (float)uVar27;
											color.a = (pWVar14.titleColor).a;
											pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,"Timer", UnityEngine_Vector3.zeroVector, (UnityEngine_Vector2_o)0x3cd4fdf43f0a3d71, pWVar14.footerSize * 0.95,pWVar14.footerSize * 0.6,color, 0x202,true,0);
											ppTVar34 = &__this_01.timer;
											*ppTVar34 = pTVar17;
											func_0x026009b8(ppTVar34,pTVar17);
											if (*ppTVar34 != null) {
												TMPro_TMP_Text.set_characterSpacing(*ppTVar34,4.0);
												if (*ppWVar30 != null) {
													pUVar16 = __this_01.root;
													fVar42 = (*ppWVar30).footerSize;
													pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
													Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,"SelfMute", (UnityEngine_Vector2_o)0x3c9ba5e33e0a3d71,fVar42 * 0.6,0xfd5);
													ppWVar35 = &__this_01.selfMute;
													*ppWVar35 = pWVar18;
													func_0x026009b8(ppWVar35,pWVar18);
													if (*ppWVar35 != null) {
														Wardraft_Match_UiButton.Show(*ppWVar35,false);
														if (__this_01.planeMode == false) {
															if (*ppWVar30 == null) goto LAB_027c5090;
															pUVar16 = __this_01.root;
															fVar42 = (*ppWVar30).footerSize;
															pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
															Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,"LeaveMatch", (UnityEngine_Vector2_o)0x3cc49ba63e23d70a,fVar42 * 0.7,0xfd5);
															ppWVar35 = &__this_01.leave;
															*ppWVar35 = pWVar18;
															func_0x026009b8(ppWVar35,pWVar18);
															if ((*ppWVar35 == null) || (pTVar17 = (*ppWVar35).Label, pTVar17 == null)) goto LAB_027c5090;
															(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"LEAVE MATCH", (pTVar17.klass.vtable)._66_set_text.method);
															if ((*ppWVar35 == null) || ((pWVar14 = *ppWVar30, pWVar14 == 0x0 || (pTVar17 = (*ppWVar35).Label, pTVar17 == null)))) goto LAB_027c5090;
															(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar14.accentColor).r,(pWVar14.accentColor).g, (pWVar14.accentColor).b,(pWVar14.accentColor).a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
															if (*ppWVar35 == null) goto LAB_027c5090;
															Wardraft_Match_UiButton.Show(*ppWVar35,true);
														}
														pUVar16 = *ppUVar32;
														if (*ppWVar30 != null) {
															fVar42 = (*ppWVar30).footerSize;
															UVar3 = UnityEngine_Vector3.zeroVector;
															if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UVar44 = Wardraft_Match_MatchUi.get_Dim();
															pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,"Header",UVar3, (UnityEngine_Vector2_o)0x3ccccccd3f11eb86, fVar42 * 0.75,0.0,UVar44,0x201,false,0);
															ppTVar34 = &__this_01.header;
															*ppTVar34 = pTVar17;
															func_0x026009b8(ppTVar34,pTVar17);
															pTVar17 = *ppTVar34;
															if (pTVar17 != null) {
																ppSVar2 = &"<pos=0%>#<pos=8.9%>NAME<pos=53.3%>K<pos=60.7%>D";
																if (__this_01.planeMode != false) {
																	ppSVar2 = &"<pos=6.6%>NAME";
																}
																(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,*ppSVar2, (pTVar17.klass.vtable)._66_set_text.method);
																if (__this_01.planeMode != false) {
																	pTVar17 = *ppTVar33;
																	if (pTVar17 == null) goto LAB_027c5090;
																	(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"PLANE", (pTVar17.klass.vtable)._66_set_text.method);
																}
																if (*ppTVar34 != null) {
																	TMPro_TMP_Text.set_characterSpacing(*ppTVar34,2.0);
																	pUVar16 = *ppUVar32;
																	if (*ppWVar30 != null) {
																		fVar42 = (*ppWVar30).footerSize;
																		UVar3 = UnityEngine_Vector3.zeroVector;
																		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UVar44 = Wardraft_Match_MatchUi.get_Dim();
																		pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,"Empty",UVar3, (UnityEngine_Vector2_o)0x3ccccccd3f0a3d71, fVar42 * 0.8,0.0,UVar44,0x202,false,0);
																		ppTVar33 = &__this_01.empty;
																		*ppTVar33 = pTVar17;
																		func_0x026009b8(ppTVar33,pTVar17);
																		pTVar17 = *ppTVar33;
																		if (pTVar17 != null) {
																			(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"NO PLAYERS YET", (pTVar17.klass.vtable)._66_set_text.method);
																			__this_00 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
																			UnityEngine_Mesh.ctor(__this_00);
																			if (__this_00 != null) {
																				UnityEngine_Object.set_name(__this_00,"LbMe");
																				__this_01.plateMe = __this_00;
																				func_0x026009b8(&__this_01.plateMe,__this_00);
																				pUVar31 = __this_01.plateMe;
																				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				color_02.b = 1.0;
																				color_02.a = 0.07;
																				color_02.r = 1.0;
																				color_02.g = 1.0;
																				Wardraft_Combat_FrostUi.Quad(pUVar31,0.58000004,0.023,color_02);
																				pWVar14 = this._d_5__2;
																				(this._rep_5__4).x = 0.066;
																				(this._rep_5__4).y = 0.019;
																				(this._btn_5__3).x = 0.062;
																				(this._btn_5__3).y = 0.019;
																				if (pWVar14 != null) {
																					fVar42 = pWVar14.footerSize;
																					uVar36 = 0;
																					this._i_5__6 = 0;
																					this._body_5__5 = fVar42 * 0.85;
																					while ((int)uVar36 < 0x10) {
																						pUVar38 = __this_01.plate;
																						pUVar16 = __this_01.root;
																						piVar1 = &this._i_5__6;
																						iVar13 = (int)piVar1;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Me",pSVar20);
																						pUVar31 = __this_01.plateMe;
																						UVar3 = UnityEngine_Vector3. zeroVector;
																						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31,UVar3,0xfd4);
																						if (pUVar38 == null) goto LAB_027c5090;
																						if ((uint)pUVar38.Length <= uVar36) goto LAB_027c5094;
																						pUVar38[(int)uVar36] = pUVar19;
																						func_0x026009b8();
																						pUVar38 = __this_01.medal;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Medal",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.MedalMesh(1);
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd6);
																						if (pUVar38 == null) goto LAB_027c5090;
																						if ((uint)pUVar38.Length <= uVar36) goto LAB_027c5094;
																						pUVar38[(int)uVar36] = pUVar19;
																						func_0x026009b8();
																						pUVar38 = __this_01.crown;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Crown",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.get_Crown();
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd6);
																						if (pUVar38 == null) goto LAB_027c5090;
																						if ((uint)pUVar38.Length <= uVar36) goto LAB_027c5094;
																						pUVar38[(int)uVar36] = pUVar19;
																						func_0x026009b8();
																						pUVar37 = __this_01.ring;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Ring",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.get_MedalRing();
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd7);
																						if ((pUVar19 == null) || (pUVar15 = UnityEngine_Component.get_gameObject( pUVar19), pUVar37 == null)) goto LAB_027c5090;
																						if ((uint)pUVar37.Length <= uVar36) goto LAB_027c5094;
																						pUVar37[(int)uVar36] = pUVar15;
																						func_0x026009b8();
																						pUVar38 = __this_01.speaker;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Voice",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.Speaker(false);
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd6);
																						if (pUVar38 == null) goto LAB_027c5090;
																						if ((uint)pUVar38.Length <= uVar36) goto LAB_027c5094;
																						pUVar38[(int)uVar36] = pUVar19;
																						func_0x026009b8();
																						pUVar37 = __this_01.waves;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("VoiceWaves",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.get_Waves();
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd7);
																						if ((pUVar19 == null) || (pUVar15 = UnityEngine_Component.get_gameObject( pUVar19), pUVar37 == null)) goto LAB_027c5090;
																						if ((uint)pUVar37.Length <= uVar36) goto LAB_027c5094;
																						pUVar37[(int)uVar36] = pUVar15;
																						func_0x026009b8();
																						pUVar37 = __this_01.muteX;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("VoiceMuted",pSVar20);
																						pUVar31 = Wardraft_Match_MatchUi.get_MuteX();
																						pUVar19 = Wardraft_Match_MatchUi.Icon(pUVar16,pSVar20,pUVar31, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector,0xfd7);
																						if ((pUVar19 == null) || (pUVar15 = UnityEngine_Component.get_gameObject( pUVar19), pUVar37 == null)) goto LAB_027c5090;
																						if ((uint)pUVar37.Length <= uVar36) goto LAB_027c5094;
																						pUVar37[(int)uVar36] = pUVar15;
																						func_0x026009b8();
																						pTVar40 = __this_01.placeT;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Place",pSVar20);
																						if (this._d_5__2 == null) goto LAB_027c5090;
																						fVar42 = this._body_5__5;
																						fVar43 = *(float *)(&UNK_01157df8 /* constant table: float[] {0.03, 0.022, 1, 0.05} or int[] {1022739087, 1018444120, 1065353216, 1028443341} */ + (ulong)(__this_01.planeMode == false) * 4);
																						UVar3 = UnityEngine_Vector3. zeroVector;
																						UVar44 = this._d_5__2.subColor;
																						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						UVar45.y = 0.026;
																						UVar45.x = fVar43;
																						pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20,UVar3,UVar45,fVar42, fVar42 * 0.6,UVar44,0x202,false,0);
																						if (pTVar40 == null) goto LAB_027c5090;
																						if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) goto LAB_027c5098;
																						if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																						pTVar40[(int)uVar36] = pTVar17;
																						func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																						pTVar40 = __this_01.nameT;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Name",pSVar20);
																						if (this._d_5__2 == null) goto LAB_027c5090;
																						fVar42 = this._body_5__5;
																						fVar43 = *(float *)(&UNK_01156bb8 /* constant table: float[] {0.18, 0.164, 0.08, 0.13} or int[] {1043878380, 1042804638, 1034147594, 1040522936} */ + (ulong)(__this_01.planeMode == false) * 4);
																						UVar3 = UnityEngine_Vector3. zeroVector;
																						UVar44 = this._d_5__2.titleColor;
																						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						box.y = 0.026;
																						box.x = fVar43;
																						pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20,UVar3,box,fVar42, fVar42 * 0.65,UVar44,0x201,false,0);
																						if (pTVar40 == null) goto LAB_027c5090;
																						if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) goto LAB_027c5098;
																						if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																						pTVar40[(int)uVar36] = pTVar17;
																						func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																						pTVar40 = __this_01.kT;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("K",pSVar20);
																						pWVar14 = this._d_5__2;
																						if ((pWVar14 == null) || (uVar28 = (pWVar14.titleColor).b, uVar8 = (pWVar14.titleColor).r, uVar9 = (pWVar14.titleColor).g, color_00.g = (float)uVar9, color_00.r = (float)uVar8, color_00.b = (float)uVar28, color_00.a = (pWVar14.titleColor).a, pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector, (UnityEngine_Vector2_o) 0x3cd4fdf43d23d70a, this._body_5__5, this._body_5__5 * 0.6,color_00, 0x202,true,0), pTVar40 == null)) goto LAB_027c5090;
																						if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) goto LAB_027c5098;
																						if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																						pTVar40[(int)uVar36] = pTVar17;
																						func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																						pTVar40 = __this_01.dT;
																						uVar36 = *piVar1;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("D",pSVar20);
																						pWVar14 = this._d_5__2;
																						if ((pWVar14 == null) || (uVar29 = (pWVar14.subColor).b, uVar10 = (pWVar14.subColor).r, uVar11 = (pWVar14.subColor).g, color_01.g = (float)uVar11, color_01.r = (float)uVar10, color_01.b = (float)uVar29, color_01.a = (pWVar14.subColor).a, pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20, UnityEngine_Vector3_TypeInfo. static_fields.zeroVector, (UnityEngine_Vector2_o) 0x3cd4fdf43d23d70a, this._body_5__5, this._body_5__5 * 0.6,color_01, 0x202,false,0), pTVar40 == null)) goto LAB_027c5090;
																						if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) goto LAB_027c5098;
																						if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																						pTVar40[(int)uVar36] = pTVar17;
																						func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																						pWVar39 = __this_01.mute;
																						uVar36 = this._i_5__6;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Mute",pSVar20);
																						if (this._d_5__2 == null) goto LAB_027c5090;
																						UVar45 = this._btn_5__3;
																						fVar42 = this._d_5__2.footerSize;
																						pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																						Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20,UVar45,fVar42 * 0.6, 0xfd5);
																						if (pWVar39 == null) goto LAB_027c5090;
																						if ((uint)pWVar39.Length <= uVar36) goto LAB_027c5094;
																						pWVar39[(int)uVar36] = pWVar18;
																						func_0x026009b8(pWVar39.m_Items + (int)uVar36,pWVar18);
																						pWVar39 = __this_01.report;
																						uVar36 = this._i_5__6;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Report",pSVar20);
																						if (this._d_5__2 == null) goto LAB_027c5090;
																						UVar45 = this._rep_5__4;
																						fVar42 = this._d_5__2.footerSize;
																						pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																						Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20,UVar45,fVar42 * 0.6, 0xfd5);
																						if (pWVar39 == null) goto LAB_027c5090;
																						if ((uint)pWVar39.Length <= uVar36) goto LAB_027c5094;
																						pWVar39[(int)uVar36] = pWVar18;
																						func_0x026009b8(pWVar39.m_Items + (int)uVar36,pWVar18);
																						pWVar39 = __this_01.handoff;
																						uVar36 = this._i_5__6;
																						pUVar16 = __this_01.root;
																						pSVar20 = System_Int32.ToString(iVar13);
																						pSVar20 = System_String.Concat("Handoff",pSVar20);
																						if (this._d_5__2 == null) goto LAB_027c5090;
																						fVar41 = this._d_5__2.footerSize;
																						bVar12 = __this_01.planeMode == false;
																						fVar43 = *(float *)(&UNK_01157090 /* constant table: float[] {0.085, 0.062, 0.0006, -0.0052} or int[] {1034818683, 1031664566, 974997842, -1146460989} */ + (ulong)bVar12 * 4);
																						fVar42 = 0.5;
																						if (!bVar12) {
																							fVar42 = 0.55;
																						}
																						pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																						size.y = 0.019;
																						size.x = fVar43;
																						Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20,size,fVar42 * fVar41, 0xfd5);
																						if (pWVar39 == null) goto LAB_027c5090;
																						if ((uint)pWVar39.Length <= uVar36) goto LAB_027c5094;
																						pWVar39[(int)uVar36] = pWVar18;
																						func_0x026009b8(pWVar39.m_Items + (int)uVar36,pWVar18);
																						pSVar24 = __this_01.reportedAt;
																						if (pSVar24 == null) goto LAB_027c5090;
																						uVar36 = *piVar1;
																						if ((uint)pSVar24.Length <= uVar36) goto LAB_027c5094;
																						pSVar24[(int)uVar36] = -9.0;
																						Wardraft_Match_Leaderboard.HideRow(__this_01,uVar36,pSVar20);
																						uVar36 = *piVar1;
																						if ((uVar36 & 1) != 0) {
																							this.__2__current = 0x0;
																							func_0x026009b8(&this.__2__current,0);
																							this.__1__state = 1;
																							return true;
																						}
		LAB_027c48c0:
																						uVar36 = uVar36 + 1;
																						this._i_5__6 = uVar36;
																					}
																					if (this._d_5__2 != null) {
																						pUVar16 = __this_01.root;
																						fVar42 = this._d_5__2.footerSize;
																						pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																						Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,"Settings", (UnityEngine_Vector2_o)0x3cc49ba63e23d70a, fVar42 * 0.7,0xfd5);
																						__this_01.settingsBtn = pWVar18;
																						func_0x026009b8(&__this_01.settingsBtn,pWVar18);
																						if ((__this_01.settingsBtn != null) && (pTVar17 = __this_01.settingsBtn.Label, pTVar17 != null)) {
																							(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"SETTINGS", (pTVar17.klass.vtable)._66_set_text.method);
																							uStack_a8 = uStack_a8 & 0xffffffff;
																							uVar36 = 0;
																							do {
																								pTVar40 = __this_01.setLabel;
																								pUVar16 = __this_01.root;
																								pSVar20 = System_Int32.ToString((int)&uStack_a8 + 4);
																								pSVar20 = System_String.Concat("SetName",pSVar20);
																								if (this._d_5__2 == null) goto LAB_027c5090;
																								fVar42 = this._body_5__5;
																								UVar3 = UnityEngine_Vector3. zeroVector;
																								UVar44 = this._d_5__2.titleColor;
																								if ((Wardraft_Match_MatchUi_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20,UVar3, (UnityEngine_Vector2_o) 0x3cd4fdf43e3851ec,fVar42, fVar42 * 0.65,UVar44,0x201,false, 0);
																								if (pTVar40 == null) goto LAB_027c5090;
																								if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) goto LAB_027c5098;
																								if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																								pTVar40[(int)uVar36] = pTVar17;
																								func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																								pTVar40 = __this_01.setLabel;
																								if (pTVar40 == null) goto LAB_027c5090;
																								if ((uint)pTVar40.Length <= uStack_a8._4_4_) goto LAB_027c5094;
																								pTVar17 = pTVar40[(int)uStack_a8._4_4_];
																								if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								pSVar25 = Wardraft_Match_Leaderboard_TypeInfo. static_fields.SettingNames;
																								if (pSVar25 == null) goto LAB_027c5090;
																								if ((uint)pSVar25.Length <= uStack_a8._4_4_) goto LAB_027c5094;
																								if (pTVar17 == null) goto LAB_027c5090;
																								pMVar23 = (pTVar17.klass.vtable)._66_set_text.method;
																								(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,pSVar25.m_Items [(int)uStack_a8._4_4_]);
																								pTVar40 = __this_01.setLabel;
																								if (pTVar40 == null) goto LAB_027c5090;
																								if ((uint)pTVar40.Length <= uStack_a8._4_4_) goto LAB_027c5094;
																								if (pTVar40[(int)uStack_a8._4_4_] == null) goto LAB_027c5090;
																								pUVar15 = UnityEngine_Component.get_gameObject( pTVar40.m_Items [(int)uStack_a8._4_4_]);
																								Wardraft_Match_Leaderboard.SetActive(pUVar15,false,pMVar23);
																								uVar36 = uStack_a8._4_4_ + 1;
																								uStack_a8 = CONCAT44(uVar36,(uint)uStack_a8);
																							} while ((int)uVar36 < 8);
																							uStack_a8 = (ulong)uVar36 << 0x20;
																							uVar36 = 0;
																							do {
																								pTVar40 = __this_01.setValue;
																								pUVar16 = __this_01.root;
																								pSVar20 = System_Int32.ToString((int)&uStack_a8);
																								pSVar20 = System_String.Concat("SetValue",pSVar20);
																								fVar42 = this._body_5__5;
																								UVar3 = UnityEngine_Vector3. zeroVector;
																								if ((Wardraft_Match_MatchUi_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								UVar44 = Wardraft_Match_MatchUi.get_Accent();
																								pMVar23 = 0x202;
																								pTVar17 = Wardraft_Match_MatchUi.Text(pUVar16,pSVar20,UVar3, (UnityEngine_Vector2_o) 0x3cd4fdf43d4ccccd,fVar42, fVar42 * 0.6,UVar44,0x202,true,0);
																								if (pTVar40 == null) goto LAB_027c5090;
																								if ((pTVar17 != null) && (lVar21 = func_0x02600b70(pTVar17,(((pTVar40.obj). klass)._1). element_class), lVar21 == 0)) {
		LAB_027c5098:
																									uVar22 = func_0x02600cac();
																									FUN_02600b5c(uVar22,0);
																								}
																								if ((uint)pTVar40.Length <= uVar36) goto LAB_027c5094;
																								pTVar40[(int)uVar36] = pTVar17;
																								func_0x026009b8(pTVar40.m_Items + (int)uVar36,pTVar17);
																								pTVar40 = __this_01.setValue;
																								if (pTVar40 == null) goto LAB_027c5090;
																								if ((uint)pTVar40.Length <= (uint)uStack_a8) goto LAB_027c5094;
																								if (pTVar40[(int)(uint)uStack_a8] == null) goto LAB_027c5090;
																								pUVar15 = UnityEngine_Component.get_gameObject( pTVar40.m_Items [(int)(uint)uStack_a8]);
																								if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																								}
																								Wardraft_Match_Leaderboard.SetActive(pUVar15,false,pMVar23);
																								pWVar39 = __this_01.minus;
																								uVar36 = (uint)uStack_a8;
																								lVar21 = (long)(int)(uint)uStack_a8;
																								pUVar16 = __this_01.root;
																								pSVar20 = System_Int32.ToString((int)&uStack_a8);
																								pSVar20 = System_String.Concat("Minus",pSVar20);
																								if (this._d_5__2 == null) goto LAB_027c5090;
																								fVar42 = this._d_5__2.footerSize;
																								pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																								Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20, (UnityEngine_Vector2_o)0x3c9ba5e33d3851ec, fVar42 * 0.8,0xfd5);
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= uVar36) goto LAB_027c5094;
																								pWVar39[lVar21] = pWVar18;
																								func_0x026009b8(pWVar39.m_Items + lVar21,pWVar18);
																								pWVar39 = __this_01.minus;
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= (uint)uStack_a8) goto LAB_027c5094;
																								if ((pWVar39[(int)(uint)uStack_a8] == null) || (pTVar17 = pWVar39[(int)(uint)uStack_a8]. Label, pTVar17 == null)) goto LAB_027c5090;
																								(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"-", (pTVar17.klass.vtable)._66_set_text. method);
																								pWVar39 = __this_01.minus;
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= (uint)uStack_a8) goto LAB_027c5094;
																								if (pWVar39[(int)(uint)uStack_a8] == null) goto LAB_027c5090;
																								Wardraft_Match_UiButton.Show(pWVar39[(int)(uint)uStack_a8], false);
																								pWVar39 = __this_01.plus;
																								uVar36 = (uint)uStack_a8;
																								lVar21 = (long)(int)(uint)uStack_a8;
																								pUVar16 = __this_01.root;
																								pSVar20 = System_Int32.ToString((int)&uStack_a8);
																								pSVar20 = System_String.Concat("Plus",pSVar20);
																								if (this._d_5__2 == null) goto LAB_027c5090;
																								fVar42 = this._d_5__2.footerSize;
																								pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																								Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20, (UnityEngine_Vector2_o)0x3c9ba5e33d3851ec, fVar42 * 0.8,0xfd5);
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= uVar36) goto LAB_027c5094;
																								pWVar39[lVar21] = pWVar18;
																								func_0x026009b8(pWVar39.m_Items + lVar21,pWVar18);
																								pWVar39 = __this_01.plus;
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= (uint)uStack_a8) goto LAB_027c5094;
																								if ((pWVar39[(int)(uint)uStack_a8] == null) || (pTVar17 = pWVar39[(int)(uint)uStack_a8]. Label, pTVar17 == null)) goto LAB_027c5090;
																								(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"+", (pTVar17.klass.vtable)._66_set_text. method);
																								pWVar39 = __this_01.plus;
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= (uint)uStack_a8) goto LAB_027c5094;
																								if (pWVar39[(int)(uint)uStack_a8] == null) goto LAB_027c5090;
																								Wardraft_Match_UiButton.Show(pWVar39[(int)(uint)uStack_a8], false);
																								uVar36 = (uint)uStack_a8 + 1;
																								uStack_a8 = CONCAT44(uStack_a8._4_4_,uVar36);
																							} while ((int)uVar36 < 4);
																							uStack_ac = 0;
																							do {
																								uVar36 = uStack_ac;
																								pWVar39 = __this_01.toggle;
																								pUVar16 = __this_01.root;
																								pSVar20 = System_Int32.ToString((int)&uStack_ac);
																								pSVar20 = System_String.Concat("Toggle",pSVar20);
																								if (this._d_5__2 == null) goto LAB_027c5090;
																								fVar43 = this._d_5__2.footerSize;
																								fVar42 = *(float *)(&UNK_01156ce8 /* constant table: float[] {0.2, 0.075, 1, 0.08} or int[] {1045220557, 1033476506, 1065353216, 1034147594} */ + (ulong)(uStack_ac == 0) * 4);
																								pWVar18 =  func_0x02600c80(Wardraft_Match_UiButton_TypeInfo);
																								size_00.y = 0.019;
																								size_00.x = fVar42;
																								Wardraft_Match_UiButton.ctor(pWVar18,pUVar16,pSVar20,size_00, fVar43 * 0.6,0xfd5);
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= uVar36) {
		LAB_027c5094:
																									ThrowIndexOutOfRangeException();
																								}
																								pWVar39[(int)uVar36] = pWVar18;
																								func_0x026009b8(pWVar39.m_Items + (int)uVar36,pWVar18);
																								pWVar39 = __this_01.toggle;
																								if (pWVar39 == null) goto LAB_027c5090;
																								if ((uint)pWVar39.Length <= uStack_ac) goto LAB_027c5094;
																								if (pWVar39[(int)uStack_ac] == null) goto LAB_027c5090;
																								Wardraft_Match_UiButton.Show(pWVar39[(int)uStack_ac],false);
																								uStack_ac = uStack_ac + 1;
																							} while ((int)uStack_ac < 5);
																							iVar13 = UnityEngine_Time.get_frameCount();
																							__this_01.buildBeat = iVar13;
																							__this_01.rows = 0;
																							Wardraft_Match_Leaderboard.Shape(__this_01,method_00);
																							if ((__this_01.root != null) && (pUVar15 = UnityEngine_Component.get_gameObject( __this_01.root), pUVar15 != null)) {
																								UnityEngine_GameObject.SetActive(pUVar15,false);
																								__this_01.built = true;
																								return false;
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
		LAB_027c5090:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_Leaderboard_<Build>d__176_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Match
public sealed class Leaderboard : MonoBehaviour, ILaserPanel, ILaserPanelExtras // TypeDefIndex: 505
{
	// Fields
	private const int MaxRows = 16;
	private const float W = 0.6;
	private const float RowStep = 0.026;
	private const float Top = 0.11;
	private const float Bottom = 0.03;
	private const float PlaceX = 0.016;
	private const float PlaceW = 0.022;
	private const float MedalX = 0.036;
	private const float CrownX = 0.055;
	private const float NameLeft = 0.066;
	private const float NameW = 0.164;
	private const float OldSlotX = 0.025;
	private const float OldNameX = 0.14;
	private const float OldNameW = 0.18;
	private const string HeaderMatch = "<pos=0%>#<pos=8.9%>NAME<pos=53.3%>K<pos=60.7%>D";
	private const string HeaderPlane = "<pos=6.6%>NAME";
	private const float Distance = 0.7;
	private const float DownDeg = 14;
	private const float DeadZone = 14;
	private const float FollowRate = 6;
	private const float VoiceEvery = 0.14;
	private readonly MeshFilter[] speaker; // 0x20
	private readonly GameObject[] waves; // 0x28
	private readonly GameObject[] muteX; // 0x30
	private float followYaw; // 0x38
	private float followPitch; // 0x3C
	private float nextVoice; // 0x40
	private bool followInit; // 0x44
	private int placedFrame; // 0x48
	private Transform root; // 0x50
	private MeshRenderer glass; // 0x58
	private MeshRenderer border; // 0x60
	private TextMeshPro title; // 0x68
	private TextMeshPro header; // 0x70
	private TextMeshPro empty; // 0x78
	private TextMeshPro timer; // 0x80
	private string shownTitle; // 0x88
	private UiButton selfMute; // 0x90
	private UiButton leave; // 0x98
	private int selfRow; // 0xA0
	private int shownTimer; // 0xA4
	private int shownSelfMute; // 0xA8
	private MatchPhase shownTimerPhase; // 0xAC
	private const int SelfButton = 1000;
	private const int LeaveButton = 1001;
	private const float LeaveRow = 0.034;
	private readonly TextMeshPro[] nameT; // 0xB0
	private readonly TextMeshPro[] kT; // 0xB8
	private readonly TextMeshPro[] dT; // 0xC0
	private readonly TextMeshPro[] placeT; // 0xC8
	private readonly MeshFilter[] medal; // 0xD0
	private readonly MeshFilter[] plate; // 0xD8
	private readonly GameObject[] ring; // 0xE0
	private readonly UiButton[] mute; // 0xE8
	private readonly UiButton[] report; // 0xF0
	private readonly UiButton[] handoff; // 0xF8
	private const int HandoffButton = 2000;
	private readonly int[] rowActor; // 0x100
	private readonly float[] reportedAt; // 0x108
	private static readonly HashSet<int> muted; // 0x0
	private readonly StringBuilder sb; // 0x110
	private Mesh plateMe; // 0x118
	private int rows; // 0x120
	private int shownVersion; // 0x124
	private int shownMutes; // 0x128
	private int hovered; // 0x12C
	private int shownReported; // 0x130
	private float height; // 0x134
	private bool menuWasDown; // 0x138
	private bool open; // 0x139
	private InputDevice left; // 0x140
	public bool planeMode; // 0x150
	public static Func<int, bool> Crown; // 0x8
	private readonly MeshFilter[] crown; // 0x158
	private string shownLabel; // 0x160
	private int shownNames; // 0x168
	private static readonly HashSet<string> mutedUids; // 0x10
	private static string mutedRoom; // 0x18
	private static float nextMuteSync; // 0x20
	public static int TestMenuPresses; // 0x24
	public static readonly List<Leaderboard> All; // 0x28
	private int testPressesSeen; // 0x16C
	private const int SettingsButton = 4000;
	private const int MinusButton = 4100;
	private const int PlusButton = 4110;
	private const int ToggleButton = 4120;
	private const int SettingRows = 8;
	private const int Toggles = 5;
	private static readonly string[] SettingNames; // 0x30
	private bool settingsPage; // 0x170
	private UiButton settingsBtn; // 0x178
	private readonly UiButton[] minus; // 0x180
	private readonly UiButton[] plus; // 0x188
	private readonly UiButton[] toggle; // 0x190
	private readonly TextMeshPro[] setLabel; // 0x198
	private readonly TextMeshPro[] setValue; // 0x1A0
	private int shownSettings; // 0x1A8
	[CompilerGenerated]
	private static bool <PlaneBoardOpen>k__BackingField; // 0x38
	private int shownParty; // 0x1AC
	private float handoffArmedAt; // 0x1B0
	private int handoffArmedRow; // 0x1B4
	private readonly string[] rowUid; // 0x1B8
	private bool anyKills; // 0x1C0
	private bool built; // 0x1C1
	private int buildBeat; // 0x1C4
	private int buildTries; // 0x1C8

	// Properties
	public bool IsOpen { get; }
	private static DeathScreenSettings D { get; }
	private bool Usable { get; }
	public static int MutedUidCount { get; }
	public static int MutedActorCount { get; }
	public bool Built { get; }
	public bool SettingsShown { get; }
	public static int TestSettings { get; }
	public static int TestLeave { get; }
	public bool LaserVisible { get; }
	public static bool PlaneBoardOpen { get; set; }
	public bool LaserSelfGated { get; }

	// Methods

	private static int DeadSignature()
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_Combat_CombatNetwork_o *this;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		int iVar2;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_48;

		SStack_48._dictionary = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._currentValue = 0x0;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (this == null) {
			iVar2 = 0;
		}
		else {
			__this_00 =  Wardraft_Combat_CombatNetwork.get_Players(this);
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
			iVar2 = 0;
			while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), x = SStack_48._currentValue, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					iVar2 = iVar2 * 0x1f + *(int *)&(((long)x + 0x48)).monitor * 4 + (uint)*(byte *)((long)&(((long)x + 0x48)).m_CachedPtr + 4) + (uint)*(byte *)((long)&(((long)x + 0x60)).m_CachedPtr + 2) * 2;
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
		}
		return iVar2;
	}

	public bool get_IsOpen()
	{
		return this.open;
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

	private bool get_Usable()
	{
		bool bVar1;
		byte bVar2;
		Wardraft_Match_MatchDirector_c *pWVar3;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneParty_o *pWVar4;
		Wardraft_Match_MatchDirector_o *x;
		Wardraft_Maps_MapDefinition_o *pWVar5;

		if (this.planeMode == false) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			bVar1 = Wardraft_Match_MatchDirector.get_ModeActive();
			if (bVar1) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Match_MatchDirector._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Match_MatchDirector._Instance_k__BackingField != null) {
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar5 = Wardraft_Match_MatchDirector.TestMap;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
						if (bVar1) {
							bVar1 = true;
						}
						else {
							pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								pWVar3 = func_0x02600b6c();
							}
							bVar1 = Wardraft_Match_MatchDirector.get_ModeActive(pWVar3);
							if (bVar1) {
								pWVar5 = Wardraft_Maps_MapState._Current_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
								if ((bVar1) && (Wardraft_Maps_MapState.Pending == false)) {
									if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (Wardraft_Match_MatchDirector.SessionSwitching == false)
									{
										pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											pWVar3 = func_0x02600b6c();
										}
										bVar1 = Wardraft_Match_MatchDirector.get_Rejoining(pWVar3);
										return !bVar1;
									}
								}
							}
							bVar1 = false;
						}
						return bVar1;
					}
					ThrowNullReferenceException();
				}
			}
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar1) {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pWVar4,0);
				return (bool)(~bVar2 & 1);
			}
		}
		return false;
	}

	public static bool IsMuted(int actor)
	{
		undefined4 uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		int iVar5;
		System_Collections_Generic_HashSet_int__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		int iVar16;
		uint uVar17;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo,method);
		}
		pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
		pSVar6 = Wardraft_Match_Leaderboard.muted;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_04683804(pSVar6,actor, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_0467f0dc:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar16 = 0;
			if (uVar17 != 0) {
				iVar16 = iVar5 / (int)uVar17;
			}
			uVar3 = iVar5 - iVar16 * uVar17;
			if (uVar17 <= uVar3) {
		LAB_0467f09c:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar3] - 1;
			if (-1 < (int)uVar17) {
				pSVar15 = pSVar6._slots;
				if (pSVar15 == null) goto LAB_0467f0dc;
				uVar10 = pSVar15.Length;
				iVar16 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					if ((&pSVar15[0].hashCode)[(ulong)uVar17 * 3] == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_0467f0dc;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
						uVar1 = *(undefined4 *)((long)&pSVar15[0].value + (ulong)uVar17 * 0xc);
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar2._0_1_ = (pSVar11._2).rank;
						uVar2._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar2;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_0467f038;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_0467f038:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,uVar1,actor,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar15.Length;
					}
					if ((int)(uint)uVar10 <= iVar16) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar4);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					uVar17 = (&pSVar15[0].next)[(ulong)uVar17 * 3];
					iVar16 = iVar16 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}

	private static string UidOf(int actor)
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_int__string__o *pSVar3;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar3 = Wardraft_CargoPlane_PlaneParty.ActorToUid;
		pSVar2 = "";
		if (pSVar3 != null) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
				pSVar3 = Wardraft_CargoPlane_PlaneParty.ActorToUid;
			}
			pSVar1 =  (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,actor,pSVar3.method);
			pSVar2 = "";
			if (pSVar1 != null) {
				pSVar2 = pSVar1;
			}
		}
		return pSVar2;
	}

	private static void ToggleMute(int actor)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		bool bVar4;
		System_String_o *item;
		System_Collections_Generic_HashSet_object__o *this;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Collections_Generic_HashSet_int__o *pSVar7;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		item = Wardraft_Match_Leaderboard.UidOf(actor,method);
		pSVar7 = Wardraft_Match_Leaderboard.muted;
		pSVar5 = item;
		if (pSVar7 != null) {
			bVar3 = System_Collections_Generic_HashSet<int>.Contains(pSVar7,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			pSVar7 = Wardraft_Match_Leaderboard.muted;
			pSVar5 = 0x0;
			if (pSVar7 != null) {
				if (bVar3) {
					bVar4 = System_Collections_Generic_HashSet<int>.Remove(pSVar7,actor,  Method_System_Collections_Generic_HashSet<int>_Remove__);
				}
				else {
					bVar4 = System_Collections_Generic_HashSet<int>.Add(pSVar7,actor,  Method_System_Collections_Generic_HashSet<int>_Add__);
				}
				pSVar5 = (ulong)bVar4;
				if (item != null) {
					if (0 < item._stringLength) {
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this =  Wardraft_Match_Leaderboard.mutedUids;
						pSVar5 = 0x0;
						if (this == null) goto LAB_027b91a4;
						if (bVar3) {
							System_Collections_Generic_HashSet<object>.Remove(this,item,  Method_System_Collections_Generic_HashSet<string>_Remove__);
						}
						else {
							System_Collections_Generic_HashSet<object>.Add(this,item, Method_System_Collections_Generic_HashSet<string>_Add__);
						}
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					pSVar5 = "";
					if (__this_00 != null) {
						pSVar5 = Wardraft_Combat_CombatNetwork.get_RoomInstanceId(__this_00);
					}
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_Match_Leaderboard.mutedRoom;
					*ppSVar6 = pSVar5;
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar2 = '\x01';
							bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar3) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
								cVar2 = ExclusiveMonitorsStatus();
							}
						} while (cVar2 != '\0');
					}
					return;
				}
			}
		}
		LAB_027b91a4:
		ThrowNullReferenceException(pSVar5);
	}

	public static int get_MutedUidCount()
	{
		System_Collections_Generic_HashSet_string__o *pSVar1;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Match_Leaderboard.mutedUids;
		if (pSVar1 != null) {
			return pSVar1._count;
		}
		ThrowNullReferenceException();
	}

	public static int get_MutedActorCount()
	{
		System_Collections_Generic_HashSet_int__o *pSVar1;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Match_Leaderboard.muted;
		if (pSVar1 != null) {
			return pSVar1._count;
		}
		ThrowNullReferenceException();
	}

	private static void SyncMutes()
	{
		int actor;
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		Wardraft_Match_Leaderboard_StaticFields *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_HashSet_int__o *pSVar5;
		System_String_o **ppSVar6;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *this;
		System_Collections_Generic_HashSet_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Collections_Generic_HashSet_string__o *pSVar7;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		float fVar8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._dictionary = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._currentValue = 0x0;
		fVar8 = UnityEngine_Time.get_unscaledTime();
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Match_Leaderboard.nextMuteSync <= fVar8) {
			fVar8 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.nextMuteSync = fVar8 + 0.5;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
			}
			pWVar3 = Wardraft_Match_Leaderboard_TypeInfo.static_fields;
			if (pWVar3.muted == null) {
		LAB_027b971c:
				ThrowNullReferenceException();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar3.muted._count == 0) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
					pWVar3 = Wardraft_Match_Leaderboard_TypeInfo.static_fields;
				}
				if (pWVar3.mutedUids == null) goto LAB_027b971c;
				if (pWVar3.mutedUids._count == 0) {
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
						pWVar3 = Wardraft_Match_Leaderboard_TypeInfo.static_fields;
					}
					pWVar3.mutedRoom = 0x0;
					func_0x026009b8(&pWVar3.mutedRoom,0);
					return;
				}
			}
			pSVar4 = "";
			if (__this_01 != null) {
				pSVar4 = Wardraft_Combat_CombatNetwork.get_RoomInstanceId(__this_01);
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			bVar2 = System_String.Equals(pSVar4,Wardraft_Match_Leaderboard.mutedRoom,4);
			if (!bVar2) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Match_Leaderboard.mutedRoom != null) {
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Match_Leaderboard.muted;
					if (pSVar5 == null) goto LAB_027b971c;
					System_Collections_Generic_HashSet<int>.Clear(pSVar5, Method_System_Collections_Generic_HashSet<int>_Clear__);
				}
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar6 = &Wardraft_Match_Leaderboard.mutedRoom;
				*ppSVar6 = pSVar4;
				func_0x026009b8(ppSVar6,pSVar4);
			}
			if (__this_01 != null) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Match_Leaderboard.mutedUids;
				if (pSVar7 == null) goto LAB_027b971c;
				if (pSVar7._count != 0) {
					this =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
					if (this == null) goto LAB_027b971c;
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_88,this,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					SStack_70._index = SStack_88._index;
					SStack_70._version = SStack_88._version;
					SStack_70._dictionary = SStack_88._dictionary;
					SStack_70._currentValue = SStack_88._currentValue;
					while (bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), x = SStack_70._currentValue, bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							if ((*(char *)((long)&(((long)x + 0x48)).monitor + 4) == '\0') && (actor = *(int *)&(((long)x + 0x48)).monitor, 0 < actor))
							{
								method_00 = extraout_x1;
								if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									method_00 = extraout_x1_00;
								}
								pSVar4 = Wardraft_Match_Leaderboard.UidOf(actor,method_00);
								if (pSVar4._stringLength != 0) {
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_00 =  Wardraft_Match_Leaderboard.mutedUids;
									bVar2 = System_Collections_Generic_HashSet<object>.Contains(__this_00,pSVar4,  Method_System_Collections_Generic_HashSet<string>_Contains__);
									uVar1 = (Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished;
									if (bVar2) {
										if (uVar1 == 0) {
											func_0x02600b6c();
										}
										pSVar5 = Wardraft_Match_Leaderboard.muted;
										System_Collections_Generic_HashSet<int>.Add(pSVar5,*(int *)&(((long)x + 0x48)).monitor,  Method_System_Collections_Generic_HashSet<int>_Add__);
									}
									else {
										if (uVar1 == 0) {
											func_0x02600b6c();
										}
										pSVar5 = Wardraft_Match_Leaderboard.muted;
										System_Collections_Generic_HashSet<int>.Remove(pSVar5,*(int *)&(((long)x + 0x48)).monitor,  Method_System_Collections_Generic_HashSet<int>_Remove__);
									}
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				}
			}
		}
		return;
	}

	private void Start()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *routine;
		System_Func_int__bool__o *__this_00;
		System_Func_int__bool__o **ppSVar2;
		UnityEngine_Events_UnityAction_o *__this_01;
		System_Action_o *__this_02;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		routine = Wardraft_Match_Leaderboard.Build(this,method);
		UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
		__this_00 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
		System_Func<int,_bool>.ctor(__this_00,0x0,(longlong)Method_Wardraft_Match_Leaderboard_IsMuted__, 0x0);
		ppSVar2 = &Wardraft_Voice_VoiceSpeakerSetup.LocallyMuted;
		*ppSVar2 = __this_00;
		func_0x026009b8(ppSVar2,__this_00);
		__this_01 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
		UnityEngine_Events_UnityAction.ctor(__this_01,this, (longlong)Method_Wardraft_Match_Leaderboard_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.add_onBeforeRender(__this_01);
		__this_02 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_02,this, (longlong)Method_Wardraft_Match_Leaderboard_OnRecentered__);
		a = Wardraft_Player_XrRecenter.Recentered;
		while ((pSVar3 = System_Delegate.Combine(a,__this_02), pSVar3 == 0x0 || (pSVar3.klass == System_Action_TypeInfo))) {
			pSVar4 =  func_0x025c3720(Wardraft_Player_XrRecenter_TypeInfo.static_fields,pSVar3,a);
			bVar1 = a == pSVar4;
			a = pSVar4;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar3);
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Match_Leaderboard_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Match_Leaderboard_OnRecentered__);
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

	private void OnRecentered()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Transform_o *x;

		if (this.open != false) {
			x = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				this.followInit = false;
				Wardraft_Match_Leaderboard.Place(this,0.0,method_00);
				this.placedFrame = -1;
				this.followInit = false;
			}
		}
		return;
	}

	[BeforeRenderOrder(2050)]
	private void OnBeforeRender()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Camera_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined8 in_d2;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		uVar10 = (undefined4)((ulong)in_d2 >> 0x20);
		if (this.open != false) {
			pUVar5 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if ((!bVar1) && (iVar3 = this.placedFrame, iVar2 = UnityEngine_Time.get_frameCount(), iVar3 != iVar2)) {
				iVar3 = UnityEngine_Time.get_frameCount();
				this.placedFrame = iVar3;
				fVar8 = UnityEngine_Time.get_unscaledDeltaTime();
				x = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					return;
				}
				if ((x != null) && (pUVar5 = UnityEngine_Component.get_transform(x), pUVar5 != null)) {
					UVar13 = UnityEngine_Transform.get_forward(pUVar5);
					fVar6 = (float)func_0x05699b90(UVar13.x,CONCAT44(uVar10,UVar13.z));
					fVar9 = UVar13.y;
					if (UVar13.y < -1.0) {
						fVar9 = -1.0;
					}
					fVar7 = (float)func_0x05699bc0(fVar9);
					fVar7 = fVar7 * -57.29578;
					fVar9 = fVar7;
					if (50.0 < fVar7) {
						fVar9 = 50.0;
					}
					if (fVar7 < -50.0) {
						fVar9 = -50.0;
					}
					if (this.followInit == false) {
						this.followInit = true;
						fVar7 = fVar6 * 57.29578;
						fVar12 = fVar9;
					}
					else {
						fVar7 = this.followYaw;
						fVar12 = this.followPitch;
					}
					fVar11 = fVar8 * -6.0;
					if (fVar8 < 0.0) {
						fVar11 = -0.0;
					}
					fVar8 = (float)func_0x05699b80(fVar11);
					fVar6 = fVar6 * 57.29578 - fVar7;
					fVar8 = 1.0 - fVar8;
					fVar6 = fVar6 + (float)(int)(fVar6 / 360.0) * -360.0;
					if (fVar6 < 0.0) {
						fVar6 = 0.0;
					}
					fVar11 = fVar6 + -360.0;
					if (fVar6 <= 180.0) {
						fVar11 = fVar6;
					}
					fVar6 = 14.0;
					fVar9 = fVar9 - fVar12;
					if (ABS(fVar11) <= 14.0) {
						fVar6 = fVar8 * fVar11 * 0.15;
					}
					else {
						if (fVar11 < 0.0) {
							fVar6 = -14.0;
						}
						fVar6 = fVar8 * (fVar11 - fVar6) + fVar8 * fVar6 * 0.15;
					}
					fVar11 = 14.0;
					this.followYaw = fVar7 + fVar6;
					if (ABS(fVar9) <= 14.0) {
						fVar8 = fVar8 * fVar9 * 0.15;
					}
					else {
						if (fVar9 < 0.0) {
							fVar11 = -14.0;
						}
						fVar8 = fVar8 * (fVar9 - fVar11) + fVar8 * fVar11 * 0.15;
					}
					this.followPitch = fVar12 + fVar8;
					UVar13.x = (fVar12 + fVar8 + 14.0) * 0.017453292;
					UVar13.y = (fVar7 + fVar6) * 0.017453292;
					UVar13.z = 0.0;
					rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar13);
					UVar13 = UnityEngine_Transform.get_position(pUVar5);
					UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
					pUVar4 = this.root;
					UVar15 = UnityEngine_Transform.get_position(pUVar5);
					forward.y = (UVar13.y + UVar14.y * 0.7) - UVar15.y;
					forward.x = (UVar13.x + UVar14.x * 0.7) - UVar15.x;
					forward.z = (UVar13.z + UVar14.z * 0.7) - UVar15.z;
					UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
					if (pUVar4 != null) {
						if (pcRam0000000005e1b380 == (code *)0x0) {
							pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Place(float dt)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined8 in_d2;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		uVar7 = (undefined4)((ulong)in_d2 >> 0x20);
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if ((x != null) && (__this_00 = UnityEngine_Component.get_transform(x), __this_00 != null)) {
			UVar10 = UnityEngine_Transform.get_forward(__this_00);
			fVar3 = (float)func_0x05699b90(UVar10.x,CONCAT44(uVar7,UVar10.z));
			fVar6 = UVar10.y;
			if (UVar10.y < -1.0) {
				fVar6 = -1.0;
			}
			fVar4 = (float)func_0x05699bc0(fVar6);
			fVar4 = fVar4 * -57.29578;
			fVar6 = fVar4;
			if (50.0 < fVar4) {
				fVar6 = 50.0;
			}
			if (fVar4 < -50.0) {
				fVar6 = -50.0;
			}
			if (this.followInit == false) {
				this.followInit = true;
				fVar4 = fVar3 * 57.29578;
				fVar9 = fVar6;
			}
			else {
				fVar4 = this.followYaw;
				fVar9 = this.followPitch;
			}
			fVar5 = dt * -6.0;
			if (dt < 0.0) {
				fVar5 = -0.0;
			}
			fVar5 = (float)func_0x05699b80(fVar5);
			fVar3 = fVar3 * 57.29578 - fVar4;
			fVar5 = 1.0 - fVar5;
			fVar3 = fVar3 + (float)(int)(fVar3 / 360.0) * -360.0;
			if (fVar3 < 0.0) {
				fVar3 = 0.0;
			}
			fVar8 = fVar3 + -360.0;
			if (fVar3 <= 180.0) {
				fVar8 = fVar3;
			}
			fVar3 = 14.0;
			fVar6 = fVar6 - fVar9;
			if (ABS(fVar8) <= 14.0) {
				fVar3 = fVar5 * fVar8 * 0.15;
			}
			else {
				if (fVar8 < 0.0) {
					fVar3 = -14.0;
				}
				fVar3 = fVar5 * (fVar8 - fVar3) + fVar5 * fVar3 * 0.15;
			}
			fVar8 = 14.0;
			this.followYaw = fVar4 + fVar3;
			if (ABS(fVar6) <= 14.0) {
				fVar6 = fVar5 * fVar6 * 0.15;
			}
			else {
				if (fVar6 < 0.0) {
					fVar8 = -14.0;
				}
				fVar6 = fVar5 * (fVar6 - fVar8) + fVar5 * fVar8 * 0.15;
			}
			this.followPitch = fVar9 + fVar6;
			UVar10.x = (fVar9 + fVar6 + 14.0) * 0.017453292;
			UVar10.y = (fVar4 + fVar3) * 0.017453292;
			UVar10.z = 0.0;
			rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar10);
			UVar10 = UnityEngine_Transform.get_position(__this_00);
			UVar11 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			pUVar2 = this.root;
			UVar12 = UnityEngine_Transform.get_position(__this_00);
			forward.y = (UVar10.y + UVar11.y * 0.7) - UVar12.y;
			forward.x = (UVar10.x + UVar11.x * 0.7) - UVar12.x;
			forward.z = (UVar10.z + UVar11.z * 0.7) - UVar12.z;
			UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
			if (pUVar2 != null) {
				if (pcRam0000000005e1b380 == (code *)0x0) {
					pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Toggle()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Camera_o *x;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		System_String_array *values;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar5;
		UnityEngine_Transform_o *pUVar6;

		if (this.open != false) {
			this.open = false;
			this.hovered = -1;
			pUVar6 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (!bVar1) {
				return;
			}
			if ((this.root != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.root), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,0);
				return;
			}
			ThrowNullReferenceException();
		}
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			pUVar6 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar5 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
			if ((!bVar1) && (this.built != false)) {
				this.open = true;
				if (this.settingsPage != false) {
					Wardraft_Match_Leaderboard.ShowSettings(this,false,pMVar5);
				}
				this.shownVersion = -1;
				this.shownTimer = -0x80000000;
				this.shownLabel = 0x0;
				func_0x026009b8(&this.shownLabel,0);
				this.nextVoice = 0.0;
				this.followInit = false;
				Wardraft_Match_Leaderboard.Place(this,0.0,method_00);
				if ((this.root != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.root), pUVar2 != null)) {
					pMVar5 = 0x0;
					UnityEngine_GameObject.SetActive(pUVar2,true);
					Wardraft_Match_Leaderboard.Refresh(this,true,pMVar5);
					Wardraft_Match_Leaderboard.RefreshTimer(this,method_01);
					pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar3 != null) {
						Wardraft_Audio_SfxPool.Play2D(pWVar3.uiHover,1.0,2);
						return;
					}
				}
				goto LAB_027ba370;
			}
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[Leaderboard] menu pressed but the board can't open yet (cam ";
				func_0x026009b8();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.op_Inequality(x,null);
				if ((bool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(bool_TypeInfo);
				}
				pSVar4 = System_Boolean.ToString(true);
				if (1 < (uint)values.Length) {
					values[1] = pSVar4;
					func_0x026009b8(values.m_Items + 1,pSVar4);
					if (2 < (uint)values.Length) {
						values[2] = ", built ";
						func_0x026009b8(values.m_Items + 2);
						pSVar4 = System_Boolean.ToString((bool)((char)this + -0x3f));
						if (3 < (uint)values.Length) {
							values[3] = pSVar4;
							func_0x026009b8(values.m_Items + 3,pSVar4);
							if (4 < (uint)values.Length) {
								values[4] = ").";
								func_0x026009b8();
								pSVar4 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar4);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_027ba370:
		ThrowNullReferenceException();
	}

	private void Open()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		System_String_array *values;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar4;
		UnityEngine_Transform_o *x_00;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			x_00 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if ((!bVar1) && (this.built != false)) {
				this.open = true;
				if (this.settingsPage != false) {
					Wardraft_Match_Leaderboard.ShowSettings(this,false,pMVar4);
				}
				this.shownVersion = -1;
				this.shownTimer = -0x80000000;
				this.shownLabel = 0x0;
				func_0x026009b8(&this.shownLabel,0);
				this.nextVoice = 0.0;
				this.followInit = false;
				Wardraft_Match_Leaderboard.Place(this,0.0,method_00);
				if ((this.root != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.root), __this_00 != null)) {
					pMVar4 = 0x0;
					UnityEngine_GameObject.SetActive(__this_00,true);
					Wardraft_Match_Leaderboard.Refresh(this,true,pMVar4);
					Wardraft_Match_Leaderboard.RefreshTimer(this,method_01);
					pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar2 != null) {
						Wardraft_Audio_SfxPool.Play2D(pWVar2.uiHover,1.0,2);
						return;
					}
				}
				goto LAB_027ba370;
			}
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[Leaderboard] menu pressed but the board can't open yet (cam ";
				func_0x026009b8();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.op_Inequality(x,null);
				if ((bool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(bool_TypeInfo);
				}
				pSVar3 = System_Boolean.ToString(true);
				if (1 < (uint)values.Length) {
					values[1] = pSVar3;
					func_0x026009b8(values.m_Items + 1,pSVar3);
					if (2 < (uint)values.Length) {
						values[2] = ", built ";
						func_0x026009b8(values.m_Items + 2);
						pSVar3 = System_Boolean.ToString((bool)((char)this + -0x3f));
						if (3 < (uint)values.Length) {
							values[3] = pSVar3;
							func_0x026009b8(values.m_Items + 3,pSVar3);
							if (4 < (uint)values.Length) {
								values[4] = ").";
								func_0x026009b8();
								pSVar3 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar3);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_027ba370:
		ThrowNullReferenceException();
	}

	private void Close()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		this.open = false;
		this.hovered = -1;
		x = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.root != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.root), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,0);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public bool get_Built()
	{
		return this.built;
	}

	public bool get_SettingsShown()
	{
		return this.settingsPage;
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *pSVar4;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar5;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo,method);
		}
		pSVar4 =  Wardraft_Match_Leaderboard.All;
		if (pSVar4 != null) {
			bVar3 = System_Collections_Generic_List<object>.Contains(pSVar4,this,  Method_System_Collections_Generic_List<Leaderboard>_Contains__);
			if (bVar3) {
		LAB_027bc144:
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.testPressesSeen = Wardraft_Match_Leaderboard.TestMenuPresses;
				return;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = Method_System_Collections_Generic_List<Leaderboard>_Add__;
			pSVar4 =  Wardraft_Match_Leaderboard.All;
			if (pSVar4 != null) {
				pSVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pSVar5 != null) {
					uVar1 = pSVar4._size;
					if (uVar1 < (uint)pSVar5.Length) {
						pSVar4._size = uVar1 + 1;
						pSVar5[(int)uVar1] = this;
						func_0x026009b8(pSVar5.m_Items + (int)uVar1,this);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar4,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					goto LAB_027bc144;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo,method);
		}
		__this_00 =  Wardraft_Match_Leaderboard.All;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Leaderboard>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Match_Leaderboard_c *method_00;
		System_String_o *message;
		UnityEngine_Object_o *obj;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar5;
		MethodInfo *method_03;
		MethodInfo *in_x2;
		byte bVar6;
		UnityEngine_Transform_o **ppUVar7;
		UnityEngine_Transform_o *x;
		UnityEngine_XR_InputDevice_o UVar8;
		MethodInfo aMStack_34 [4];

		aMStack_34[0] = (MethodInfo)0x0;
		method_00 = Wardraft_Match_Leaderboard_TypeInfo;
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo,method);
		}
		Wardraft_Match_Leaderboard.SyncMutes(method_00);
		if ((((this.built == false) && (-1 < this.buildBeat)) && (iVar4 = UnityEngine_Time.get_frameCount(), 0x1e < iVar4 - this.buildBeat)) && (this.buildTries < 3)) {
			ppSVar1 = &"match";
			if (this.planeMode != false) {
				ppSVar1 = &"plane";
			}
			message = System_String.Concat("[Leaderboard] the menu board's build stopped (see the exception above): rebuilding (",*ppSVar1,").");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogError(message);
			ppUVar7 = &this.root;
			x = *ppUVar7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				obj =  UnityEngine_Component.get_gameObject(*ppUVar7);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(obj);
			}
			this.root = 0x0;
			func_0x026009b8(ppUVar7,0);
			routine = Wardraft_Match_Leaderboard.Build(this,method_02);
			in_x2 = 0x0;
			UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
		}
		__this_00 = &this.left;
		bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
		if (!bVar3) {
			UVar8 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
			this.left = UVar8;
		}
		aMStack_34[0] = (MethodInfo)0x0;
		bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
		pMVar5 = extraout_x1_00;
		if (bVar3) {
			if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = aMStack_34;
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.menuButton). _name_k__BackingField,(bool *)in_x2);
			pMVar5 = extraout_x1_01;
		}
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar5 = extraout_x1_02;
		}
		iVar4 = this.testPressesSeen;
		iVar2 = Wardraft_Match_Leaderboard.TestMenuPresses;
		this.testPressesSeen = iVar2;
		bVar6 = 0;
		if (aMStack_34[0] != (MethodInfo)0x0) {
			bVar6 = this.menuWasDown ^ 1;
		}
		if (bVar6 != 0 || iVar2 != iVar4) {
			if (this.planeMode == false) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Match_MatchDirector.get_ModeActive();
				pMVar5 = extraout_x1_06;
			}
			else {
				bVar3 = Wardraft_Match_Leaderboard.get_Usable(this,pMVar5);
				pMVar5 = extraout_x1_03;
			}
			if (bVar3) {
				Wardraft_Match_Leaderboard.Toggle(this,pMVar5);
				pMVar5 = extraout_x1_04;
			}
		}
		this.menuWasDown = (bool)aMStack_34[0];
		if ((this.open != false) && (bVar3 = Wardraft_Match_Leaderboard.get_Usable(this,pMVar5), !bVar3)) {
			Wardraft_Match_Leaderboard.Close(this,method_01);
		}
		if (this.planeMode != false) {
			bVar3 = this.open;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard._PlaneBoardOpen_k__BackingField = bVar3;
		}
		if (this.open != false) {
			if (this.settingsPage == false) {
				Wardraft_Match_Leaderboard.Refresh(this,false,in_x2);
				pMVar5 = extraout_x1_07;
			}
			else {
				Wardraft_Match_Leaderboard.RefreshSettings(this,false,in_x2);
				pMVar5 = extraout_x1_05;
			}
			Wardraft_Match_Leaderboard.RefreshTimer(this,pMVar5);
			if (this.settingsPage == false) {
				Wardraft_Match_Leaderboard.RefreshVoice(this,method_03);
			}
		}
		return;
	}

	public void TestPress(int button)
	{
		float *pfVar1;
		void **ppvVar2;
		System_String_o **ppSVar3;
		undefined1 uVar4;
		ushort uVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		UnityEngine_Color_o *pUVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		uint uVar12;
		int iVar13;
		int iVar14;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *pWVar15;
		UnityEngine_GameObject_o *pUVar16;
		TMPro_TextMeshPro_o *pTVar17;
		Wardraft_CargoPlane_Party_c *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *ranked;
		VirtualInvokeData *pVVar18;
		long *plVar19;
		undefined8 *puVar20;
		Il2CppClass *pIVar21;
		System_Text_StringBuilder_o *pSVar22;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar23;
		Wardraft_Match_UiButton_o *pWVar24;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_01;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar25;
		System_Collections_IEnumerator_o *pSVar26;
		Wardraft_CargoPlane_Destinations_c *pWVar27;
		ulong uVar28;
		undefined8 uVar29;
		undefined8 uVar30;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_08;
		Il2CppClass *uid;
		MethodInfo *pMVar31;
		MethodInfo *in_x3;
		int iVar32;
		MethodInfo *in_x5;
		MethodInfo *in_x6;
		System_Single_array *pSVar33;
		System_String_array *pSVar34;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar35;
		TMPro_TextMeshPro_array *pTVar36;
		System_Collections_Generic_HashSet_int__o *pSVar37;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar38;
		UnityEngine_MeshFilter_array *pUVar39;
		UnityEngine_GameObject_array *pUVar40;
		UnityEngine_Color_o *pUVar41;
		System_Int32_array *pSVar42;
		Wardraft_Match_UiButton_array *pWVar43;
		System_Action_o *pSVar44;
		ulong uVar45;
		System_Func_string__int__o *pSVar46;
		int *piVar47;
		Wardraft_Voice_VoiceTransmitGate_o *__this_01;
		System_String_o *pSVar48;
		UnityEngine_Transform_o *__this_02;
		Photon_Voice_Unity_Recorder_o **ppPVar49;
		Wardraft_CargoPlane_PlaneFlow_o *__this_03;
		uint uVar50;
		Wardraft_Match_MatchDirector_o *x_00;
		System_Collections_Generic_List_PartyMember__o *__this_04;
		Wardraft_Voice_VoiceTransmitState_o *pWVar51;
		Photon_Voice_Unity_Recorder_o *pPVar52;
		Wardraft_Maps_MapDefinition_o *pWVar53;
		long lVar54;
		uint uVar55;
		float fVar56;
		float extraout_s0;
		float fVar57;
		double dVar58;
		Il2CppObject *pIVar59;
		float fVar60;
		Il2CppObject *pIVar61;
		double dVar62;
		UnityEngine_Vector3_o UVar63;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;

		if (button != 4000) {
			if (button == 0x3e9) {
				if (this.leave == null) {
					return;
				}
				if (this.leave.On == false) {
					return;
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (bVar11) {
					return;
				}
				if (this.leave == null) goto LAB_027bd440;
				Wardraft_Match_UiButton.Pressed(this.leave);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Match] LEAVE MATCH pressed: back to the plane.");
				Wardraft_Match_Leaderboard.Close(this,method_03);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar27 = func_0x02600b6c();
				}
				iVar14 = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar27);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_03 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar31 = 0x0;
				bVar11 = UnityEngine_Object.op_Equality(__this_03,null);
				if (bVar11) {
					return;
				}
				if (__this_03 == null) {
		LAB_02cc02d4:
					ThrowNullReferenceException();
				}
				if (__this_03.travelling != false) {
					return;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar27 = func_0x02600b6c();
					}
					iVar13 = Wardraft_CargoPlane_Destinations.get_Current(pWVar27);
					if ((iVar14 != 3) && (iVar13 == iVar14)) {
						return;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar27 = func_0x02600b6c();
					}
					bVar11 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar27);
					if (bVar11) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((iVar14 != 2) && (iVar14 != 4)) {
							pWVar53 = Wardraft_Maps_MapState._Current_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar31 = 0x0;
							bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
							if (bVar11) {
								pWVar53 = Wardraft_Maps_MapState._Current_k__BackingField;
								if (pWVar53 == null) goto LAB_02cc02d4;
								if ((pWVar53.noDamage != false) && (__this_03.waitingForPlace == false)) {
									pSVar26 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_03,iVar14,false,in_x3);
									goto LAB_02cc02a4;
								}
							}
						}
					}
				}
				pSVar26 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_03,iVar14,pMVar31);
		LAB_02cc02a4:
				if (pSVar26 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar29 = func_0x02600c80();
					uVar30 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar29,uVar30,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar28 = (*pcRam0000000005e1aed0)(__this_03);
					if ((uVar28 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(__this_03,pSVar26);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar29 = func_0x02600c80();
					uVar30 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar29,uVar30,0);
				}
				uVar30 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar29,uVar30);
			}
			if (this.settingsPage == false) {
				uVar50 = button - 2000;
				if (button < 2000) {
					if (button == 1000) {
						if (this.selfMute == null) goto LAB_027bd440;
						Wardraft_Match_UiButton.Pressed(this.selfMute);
						if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
						Wardraft_Voice_VoiceSelfMute.set_Muted((bool)(~bVar11 & 1));
						goto LAB_027bd218;
					}
					if (button < -1) {
						return;
					}
					iVar14 = this.rows;
					uVar50 = (int)((button + ((button & 0x8000U) >> 0xf)) * 0x10000) >> 0x11;
				}
				else {
					iVar14 = this.rows;
					if ((int)uVar50 < iVar14) {
						pWVar43 = this.handoff;
						if (pWVar43 != null) {
							if (uVar50 < (uint)pWVar43.Length) {
								pWVar24 = pWVar43[uVar50];
								if (pWVar24 != null) {
									if (pWVar24.On == false) {
										return;
									}
									Wardraft_Match_UiButton.Pressed(pWVar24);
									if ((this.handoffArmedRow != uVar50) || (fVar57 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar57 - this.handoffArmedAt)) {
										this.handoffArmedRow = uVar50;
										fVar57 = UnityEngine_Time.get_unscaledTime();
										this.handoffArmedAt = fVar57;
									}
									else {
										pSVar34 = this.rowUid;
										this.handoffArmedRow = -1;
										if (pSVar34 == null) goto LAB_027bd440;
										if ((uint)pSVar34.Length <= uVar50) goto LAB_027bd444;
										pSVar48 = pSVar34[uVar50];
										if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_Party.HandOff(pSVar48);
									}
									this.shownParty = -1;
									return;
								}
								goto LAB_027bd440;
							}
							goto LAB_027bd444;
						}
						goto LAB_027bd440;
					}
					uVar50 = (uint)button >> 1;
				}
				if (iVar14 <= (int)uVar50) {
					return;
				}
				pSVar42 = this.rowActor;
				if (pSVar42 == null) goto LAB_027bd440;
				if ((uint)pSVar42.Length <= uVar50) goto LAB_027bd444;
				if (pSVar42[uVar50] < 1) {
					return;
				}
				if ((button & 1U) == 0) {
					pWVar43 = this.mute;
					if (pWVar43 != null) {
						if ((uint)pWVar43.Length <= uVar50) {
		LAB_027bd444:
							ThrowIndexOutOfRangeException();
						}
						if (pWVar43[uVar50] != null) {
							Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
							pSVar42 = this.rowActor;
							if (pSVar42 != null) {
								if (uVar50 < (uint)pSVar42.Length) {
									iVar14 = pSVar42[uVar50];
									pMVar31 = extraout_x1_05;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar31 = extraout_x1_06;
									}
									Wardraft_Match_Leaderboard.ToggleMute(iVar14,pMVar31);
		LAB_027bd218:
									this.shownVersion = -1;
									return;
								}
								goto LAB_027bd444;
							}
						}
					}
				}
				else {
					pWVar43 = this.report;
					if (pWVar43 != null) {
						if ((uint)pWVar43.Length <= uVar50) goto LAB_027bd444;
						if (pWVar43[uVar50] != null) {
							Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
							pSVar33 = this.reportedAt;
							fVar57 = UnityEngine_Time.get_unscaledTime();
							if (pSVar33 != null) {
								if (uVar50 < (uint)pSVar33.Length) {
									pSVar33[uVar50] = fVar57;
									pSVar42 = this.rowActor;
									if (pSVar42 == null) goto LAB_027bd440;
									if (uVar50 < (uint)pSVar42.Length) {
										Wardraft_Backend_PlayerReports.Report(pSVar42[uVar50],0x0, "player_report");
										goto LAB_027bd218;
									}
								}
								goto LAB_027bd444;
							}
						}
					}
				}
		LAB_027bd440:
				ThrowNullReferenceException();
			}
			if ((button & 0xfffffffcU) == 0x1004) {
				pWVar43 = this.minus;
				if (pWVar43 == null) goto LAB_027be510;
				uVar55 = (uint)pWVar43.Length;
				uVar50 = button - 0x1004;
			}
			else {
				uVar50 = button - 0x100e;
				if (3 < uVar50) {
					uVar50 = button - 0x1018;
					if (4 < uVar50) {
						return;
					}
					pWVar43 = this.toggle;
					if (pWVar43 != null) {
						if (uVar50 < (uint)pWVar43.Length) {
							if (pWVar43[uVar50] != null) {
								Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
								switch(button) {
								case 0x1018:
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_TabletSettings.musicOn = ~(uint)bVar11 & 1;
									UnityEngine_PlayerPrefs.SetInt("wd_music_on",~(uint)bVar11 & 1);
									break;
								case 0x1019:
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
									if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar50 = ~(~(uint)bVar11 & 1) & 1;
									if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Voice_VoiceSelfMute.cached = uVar50;
									UnityEngine_PlayerPrefs.SetInt("wd_self_mute",uVar50);
									UnityEngine_PlayerPrefs.Save();
									__this_01 = Wardraft_Voice_VoiceTransmitGate. _Main_k__BackingField;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar31 = 0x0;
									bVar11 = UnityEngine_Object.op_Inequality(__this_01,null);
									if (!bVar11) {
										return;
									}
									method_04 = extraout_x1_08;
									net = Wardraft_Voice_VoiceTransmitGate.get_Network(__this_01,method_04);
									if (net != __this_01.subscribed) {
										Wardraft_Voice_VoiceTransmitGate.Subscribe(__this_01,net,pMVar31);
									}
									pWVar51 = __this_01.State;
									if ((net == null) || (net._LocalDead_k__BackingField == false)) {
										method_01 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
										if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
											method_01 = func_0x02600b6c();
										}
										bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_01);
									}
									else {
										bVar11 = true;
									}
									if (pWVar51 != null) {
										pWVar51._Blocked_k__BackingField = bVar11;
										ppPVar49 = &__this_01.recorder;
										pPVar52 = *ppPVar49;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar11 = UnityEngine_Object.op_Equality(pPVar52,null);
										if (bVar11) {
											pPVar52 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<Recorder>__);
											__this_01.recorder = pPVar52;
											func_0x026009b8(ppPVar49,pPVar52);
										}
										pPVar52 = *ppPVar49;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar11 = UnityEngine_Object.op_Equality(pPVar52,null);
										if (bVar11) {
											return;
										}
										pPVar52 = __this_01.recorder;
										if ((pPVar52 != null) && (pWVar51 = __this_01.State, pWVar51 != null)) {
											bVar11 = pPVar52.transmitEnabled;
											uVar4 = bVar11;
											if (pWVar51.initialized == false) {
												pWVar51._Wanted_k__BackingField = bVar11;
												pWVar51.initialized = true;
											}
											else if (pWVar51.lastApplied == bVar11) {
												uVar4 = pWVar51._Wanted_k__BackingField;
											}
											else {
												pWVar51._Wanted_k__BackingField = bVar11;
											}
											if ((bool)uVar4 == false) {
												fVar57 = 0.0;
												pWVar51.lastApplied = false;
												if (bVar11 != false) {
													Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar52,false);
												}
											}
											else {
												bVar9 = pWVar51._Blocked_k__BackingField;
												pWVar51.lastApplied = (bool)(bVar9 ^ 1);
												if ((bVar11 != false) == (bVar9 == false)) {
													fVar57 = 0.0;
													if (bVar9 != false) goto LAB_029c1cc0;
												}
												else {
													Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar52,bVar9 == false);
													fVar57 = 0.0;
													if (bVar9 != false) goto LAB_029c1cc0;
													pPVar52 = *ppPVar49;
													if (pPVar52 == null) goto LAB_029c1c34;
												}
												fVar57 = 0.0;
												if ((pPVar52.recordingEnabled != false) && (pPVar25 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar52), pPVar25 != null)) {
													lVar54 = *(long *)pPVar25;
													uVar28 = (ulong)*(ushort *)(lVar54 + 0x12e);
													if (uVar28 != 0) {
														piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
														do {
															if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar47 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
																puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
																goto LAB_029c1cb0;
															}
															uVar28 = uVar28 - 1;
															piVar47 = piVar47 + 4;
														} while (uVar28 != 0);
													}
													puVar20 = (undefined8 *) func_0x025e35b8(pPVar25, Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
													fVar57 = (float)(*(code *)*puVar20)(pPVar25,puVar20[1]);
												}
											}
		LAB_029c1cc0:
											if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Voice_VoiceActivity.LocalLevel = fVar57;
											return;
										}
									}
		LAB_029c1c34:
									ThrowNullReferenceException();
								case 0x101a:
									bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
									if (!bVar11) {
										return;
									}
									bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
									UnityEngine_PlayerPrefs.SetInt("wd_gore_on",~(uint)bVar11 & 1);
									UnityEngine_PlayerPrefs.Save();
									pSVar44 = Wardraft_Arsenal_GorePackEntitlement.Changed;
									if (pSVar44 != null) {
										(*(code *)pSVar44.invoke_impl)(pSVar44.method_code,pSVar44.method);
										return;
									}
									return;
								case 0x101b:
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_HearOthers();
									UnityEngine_PlayerPrefs.SetInt("wd_sb_hear",~(uint)bVar11 & 1);
									break;
								case 0x101c:
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_Owned();
									if (!bVar11) {
										return;
									}
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_MineOn();
									UnityEngine_PlayerPrefs.SetInt("wd_sb_mine",~(uint)bVar11 & 1);
									break;
								default:
									return;
								}
								if (pcRam0000000005e1ac40 == (code *)0x0) {
									pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
								}
								(*pcRam0000000005e1ac40)();
								return;
							}
							goto LAB_027be510;
						}
						goto LAB_027be514;
					}
					goto LAB_027be510;
				}
				pWVar43 = this.plus;
				if (pWVar43 == null) goto LAB_027be510;
				uVar55 = (uint)pWVar43.Length;
			}
			if (uVar55 <= uVar50) {
		LAB_027be514:
				ThrowIndexOutOfRangeException();
			}
			if (pWVar43[uVar50] == null) {
		LAB_027be510:
				ThrowNullReferenceException();
			}
			Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get(uVar50);
			if ((button & 0xfffffffcU) == 0x1004) {
				fVar60 = -0.001;
				fVar56 = -1.0;
			}
			else {
				fVar60 = 0.001;
				fVar56 = 1.0;
			}
			fVar57 = ((float)(int)(fVar57 * 10.0 + fVar60) + fVar56) / 10.0;
			if (fVar57 < 0.0) {
				fVar57 = 0.0;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar57 < 0.0) {
				fVar57 = 0.0;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			pSVar33 = Wardraft_CargoPlane_TabletSettings.values;
			if (pSVar33 == null) {
		LAB_027040c0:
				ThrowNullReferenceException();
			}
			if (uVar50 < (uint)pSVar33.Length) {
				pSVar33[(int)uVar50] = fVar57;
				if ((pWVar15._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				}
				pSVar34 = pWVar15.static_fields.Keys;
				if (pSVar34 == null) goto LAB_027040c0;
				if (uVar50 < (uint)pSVar34.Length) {
					UnityEngine_PlayerPrefs.SetFloat(pSVar34[(int)uVar50],fVar57);
					UnityEngine_PlayerPrefs.Save();
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Audio_AudioMix.get_Mixer();
					pMVar31 = extraout_x1;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
						pMVar31 = extraout_x1_00;
					}
					fVar57 = Wardraft_CargoPlane_TabletSettings.Get(uVar50,pMVar31);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(x,null);
					if (bVar11) {
						if (uVar50 != 0) {
							return;
						}
		LAB_027041ac:
						if (pcRam0000000005e19700 == (code *)0x0) {
							pcRam0000000005e19700 = (code *)func_0x026009d0(&UNK_01186aa8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
						}
						(*pcRam0000000005e19700)(fVar57);
						return;
					}
					pMVar31 = extraout_x1_01;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar31 = extraout_x1_02;
					}
					Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar31);
					if (uVar50 == 0) {
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						if (pWVar35.haveMaster == false) goto LAB_027041ac;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						fVar56 = pWVar35.masterBase;
						if (fVar57 <= 0.0001) {
							fVar57 = -80.0;
						}
						else {
							fVar57 = (float)func_0x05699bb0(fVar57);
							fVar57 = fVar57 * 20.0;
						}
						if (x != null) {
							fVar56 = fVar56 + fVar57;
							pSVar48 = "WD_Master";
							if (fVar56 <= -80.0) {
								fVar56 = -80.0;
							}
							goto LAB_02704460;
						}
					}
					else {
						if (uVar50 != 2) {
							if (uVar50 != 1) {
								return;
							}
							fVar56 = (float)func_0x05699bb0(fVar57);
							fVar56 = fVar56 * 20.0;
							uVar28 = 0;
							if (fVar57 <= 0.0001) {
								fVar56 = -80.0;
							}
							do {
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
								if (pWVar35.SfxParams == null) goto LAB_02704480;
								if ((long)(int)pWVar35.SfxParams.Length <= (long)uVar28) {
									return;
								}
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
								}
								pSVar33 = pWVar35.sfxBase;
								if (pSVar33 == null) goto LAB_02704480;
								if ((uint)pSVar33.Length <= uVar28) goto LAB_02704484;
								if ((uint)ABS(pSVar33[uVar28]) < 0x7f800001) {
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
									}
									pSVar34 = pWVar35.SfxParams;
									if (pSVar34 == null) goto LAB_02704480;
									if ((uint)pSVar34.Length <= uVar28) {
		LAB_02704484:
										ThrowIndexOutOfRangeException();
									}
									pSVar33 = pWVar35.sfxBase;
									if (pSVar33 == null) goto LAB_02704480;
									if ((uint)pSVar33.Length <= uVar28) goto LAB_02704484;
									pSVar48 = pSVar34[uVar28];
									fVar60 = pSVar33[uVar28];
									fVar57 = 1.0;
									if (uVar28 != 2) {
										if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
										}
										fVar57 = pWVar35.loadGate;
									}
									pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										pWVar15 = func_0x02600b6c();
									}
									fVar57 = Wardraft_CargoPlane_TabletSettings.Gated(fVar60 + fVar56,fVar57,pWVar15);
									if (x == null) goto LAB_02704480;
									UnityEngine_Audio_AudioMixer.SetFloat(x,pSVar48,fVar57);
								}
								uVar28 = uVar28 + 1;
							} while( true );
						}
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						if (0x7f800000 < (uint)ABS(pWVar35.voiceBase)) {
							return;
						}
						pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							pWVar15 = func_0x02600b6c();
							pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						fVar56 = pWVar35.voiceBase;
						if (fVar57 <= 0.0001) {
							fVar57 = -80.0;
						}
						else {
							pWVar15 = func_0x05699bb0(fVar57);
							fVar57 = extraout_s0 * 20.0;
						}
						fVar56 = Wardraft_CargoPlane_TabletSettings.Gated(fVar56 + fVar57,pWVar35.loadGate,pWVar15);
						pSVar48 = "WD_Voice";
						if (x != null) {
		LAB_02704460:
							if (pcRam0000000005e198f8 == (code *)0x0) {
								pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam0000000005e198f8)(fVar56,x,pSVar48);
							return;
						}
					}
		LAB_02704480:
					ThrowNullReferenceException();
				}
			}
			ThrowIndexOutOfRangeException();
		}
		if (this.settingsBtn == null) goto LAB_027bd440;
		Wardraft_Match_UiButton.Pressed(this.settingsBtn);
		bVar11 = this.settingsPage == false;
		uVar50 = 0;
		this.settingsPage = bVar11;
		this.shownSettings = -1;
		this.hovered = -1;
		do {
			pTVar36 = this.setLabel;
			if (pTVar36 == null) goto LAB_027ba744;
			if ((uint)pTVar36.Length <= uVar50) goto LAB_027ba748;
			if (pTVar36[(int)uVar50] == null) goto LAB_027ba744;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[(int)uVar50]);
			if (bVar11) {
				if (uVar50 == 7) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar9 = true;
				}
			}
			else {
				bVar9 = false;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar9,method);
			uVar50 = uVar50 + 1;
		} while (uVar50 != 8);
		lVar54 = 0;
		do {
			pTVar36 = this.setValue;
			if (pTVar36 == null) goto LAB_027ba744;
			uVar50 = (uint)lVar54;
			if ((uint)pTVar36.Length <= uVar50) goto LAB_027ba748;
			if (pTVar36[lVar54] == null) goto LAB_027ba744;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[lVar54]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar11,method);
			pWVar43 = this.minus;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar50) goto LAB_027ba748;
			if (pWVar43[lVar54] == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(pWVar43[lVar54],bVar11);
			pWVar43 = this.plus;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar50) goto LAB_027ba748;
			if (pWVar43[lVar54] == null) goto LAB_027ba744;
			method = 0x0;
			Wardraft_Match_UiButton.Show(pWVar43[lVar54],bVar11);
			lVar54 = lVar54 + 1;
		} while ((int)lVar54 != 4);
		uVar28 = 0;
		do {
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar28) {
		LAB_027ba748:
				ThrowIndexOutOfRangeException();
			}
			pWVar24 = pWVar43[uVar28];
			if (bVar11) {
				if (uVar28 == 4) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar9 = true;
				}
			}
			else {
				bVar9 = false;
			}
			if (pWVar24 == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(pWVar24,bVar9);
			uVar28 = uVar28 + 1;
		} while (uVar28 != 5);
		if ((this.settingsBtn == null) || (pTVar17 = this.settingsBtn.Label, pTVar17 == null)) {
		LAB_027ba744:
			ThrowNullReferenceException();
		}
		ppSVar3 = &"BACK";
		if (!bVar11) {
			ppSVar3 = &"SETTINGS";
		}
		(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,*ppSVar3,(pTVar17.klass.vtable)._66_set_text.method);
		pTVar17 = this.header;
		if (!bVar11) {
			if (pTVar17 != null) {
				pMVar31 = (pTVar17.klass.vtable)._66_set_text.method;
				ppSVar3 = &"<pos=0%>#<pos=8.9%>NAME<pos=53.3%>K<pos=60.7%>D";
				if (this.planeMode != false) {
					ppSVar3 = &"<pos=6.6%>NAME";
				}
				(*(pTVar17.klass.vtable)._66_set_text.methodPtr)(pTVar17,*ppSVar3);
				this.shownVersion = -1;
				this.shownParty = -1;
				if (this.planeMode != false) {
					Wardraft_Match_Leaderboard.RefreshPlane(this,true,pMVar31);
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				uid = 0x0;
				bVar11 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar11) {
					return;
				}
				if (this.rows < 1) {
					uVar50 = 0;
				}
				else {
					uVar28 = 0;
					uVar50 = 0;
					do {
						fVar57 = UnityEngine_Time.get_unscaledTime();
						pSVar33 = this.reportedAt;
						if (pSVar33 == null) goto LAB_027bb5ac;
						if ((uint)pSVar33.Length <= uVar28) goto LAB_027bb5b0;
						pfVar1 = pSVar33.m_Items + uVar28;
						uVar55 = 1 << (ulong)((uint)uVar28 & 0x1f);
						uVar28 = uVar28 + 1;
						if (2.0 <= fVar57 - *pfVar1) {
							uVar55 = 0;
						}
						uVar50 = uVar55 | uVar50;
					} while ((long)uVar28 < (long)this.rows);
				}
				if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
				if ((this.handoffArmedRow < 0) || (fVar57 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar57 - this.handoffArmedAt)) {
					uVar55 = 0;
				}
				else {
					uVar55 = this.handoffArmedRow << 2 | 2;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				method_00 = Wardraft_CargoPlane_Party_TypeInfo;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
				}
				iVar13 = Wardraft_Match_Leaderboard.DeadSignature(method_00);
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar32 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
				this.shownParty = iVar13 + iVar14 * 0x1f;
				this.shownNames = iVar32;
				if ((x_00 != null) && (x_00.Roster != null)) {
					iVar14 = Wardraft_Match_MatchRoster.get_Version(x_00.Roster);
					this.shownVersion = iVar14;
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar37 = Wardraft_Match_Leaderboard.muted;
					if (pSVar37 != null) {
						iVar14 = pSVar37._count;
						this.shownReported = uVar50;
						this.shownSelfMute = uVar55 + bVar11;
						this.shownMutes = iVar14;
						if (x_00.Roster != null) {
							ranked = Wardraft_Match_MatchRoster.get_Ranked(x_00.Roster);
							if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
							}
							bVar11 = Wardraft_Match_MatchRoster.AnyKills(ranked);
							this.anyKills = bVar11;
							this.selfRow = -1;
							if (ranked != null) {
								pSVar38 = ranked.klass;
								uVar5._0_1_ = (pSVar38._2).rank;
								uVar5._1_1_ = (pSVar38._2).minimumAlignment;
								uVar28 = (ulong)uVar5;
								if (uVar28 != 0) {
									piVar47 = &((pSVar38._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar47 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar18 = pSVar38.vtable + *piVar47;
											goto LAB_027baca0;
										}
										uVar28 = uVar28 - 1;
										piVar47 = piVar47 + 4;
									} while (uVar28 != 0);
								}
								uid = 0x0;
								pVVar18 = (VirtualInvokeData *)func_0x025e35b8(ranked);
		LAB_027baca0:
								plVar19 = (long *)(*pVVar18.methodPtr)(ranked,pVVar18.method);
								uVar28 = 0;
								do {
									lVar54 = *plVar19;
									uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
									if (uVar45 != 0) {
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar47 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
												goto LAB_027bad14;
											}
											uVar45 = uVar45 - 1;
											piVar47 = piVar47 + 4;
										} while (uVar45 != 0);
									}
									uid = 0x0;
									puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027bad14:
									uVar45 = (*(code *)*puVar20)(plVar19,puVar20[1]);
									if ((uVar45 & 1) == 0) {
		LAB_027bae4c:
										if (plVar19 == (long *)0x0) goto LAB_027baebc;
										lVar54 = *plVar19;
										uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
										if (uVar45 == 0) goto LAB_027bae94;
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										goto LAB_027bae7c;
									}
									lVar54 = *plVar19;
									uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
									if (uVar45 != 0) {
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar47 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
												goto LAB_027bad70;
											}
											uVar45 = uVar45 - 1;
											piVar47 = piVar47 + 4;
										} while (uVar45 != 0);
									}
									uid = 0x0;
									puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027bad70:
									pIVar21 = (*(code *)*puVar20)(plVar19,puVar20[1]);
									if (0xf < uVar28) goto LAB_027bae4c;
									bVar11 = Wardraft_Match_RosterEntry.get_Connected(pIVar21);
									if ((((bVar11) || (*(bool *)((long)&(pIVar21._1).byval_arg.bits + 1) != false)) || (*(int *)&(pIVar21._1).byval_arg.data != 0)) || (*(int *)((long)&(pIVar21._1).byval_arg.data + 4) != 0)) {
										iVar14 = *(int *)&(pIVar21._1).name;
										iVar13 = x_00._LocalUid_k__BackingField;
										bVar11 = Wardraft_Match_RosterEntry.get_Connected(pIVar21);
										if (bVar11) {
											iVar32 = *(int *)((long)&(pIVar21._1).name + 4);
										}
										else {
											iVar32 = 0;
										}
										pSVar42 = this.rowActor;
										if (pSVar42[uVar28] != iVar32) {
											pSVar33 = this.reportedAt;
											pSVar33[uVar28] = -9.0;
										}
										pSVar42[uVar28] = iVar32;
										if (iVar14 == iVar13) {
											this.selfRow = (int)uVar28;
										}
										in_x3 = (ulong)(iVar14 == iVar13);
										Wardraft_Match_Leaderboard.SetRow(this,(int)uVar28,pIVar21, iVar14 == iVar13,iVar32,in_x5);
										uVar28 = uVar28 + 1;
										uid = pIVar21;
									}
								} while( true );
							}
						}
					}
				}
				goto LAB_027bb5ac;
			}
			goto LAB_027ba744;
		}
		if (pTVar17 == null) goto LAB_027ba744;
		pMVar31 = (pTVar17.klass.vtable)._66_set_text.method;
		(*(pTVar17.klass.vtable)._66_set_text.methodPtr)(pTVar17,"");
		iVar14 = 0;
		do {
			Wardraft_Match_Leaderboard.HideRow(this,iVar14,pMVar31);
			iVar14 = iVar14 + 1;
		} while (iVar14 != 0x10);
		if (this.selfMute == null) goto LAB_027ba744;
		pMVar31 = 0x0;
		Wardraft_Match_UiButton.Show(this.selfMute,false);
		if (this.empty == null) goto LAB_027ba744;
		pUVar16 = UnityEngine_Component.get_gameObject(this.empty);
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
		}
		Wardraft_Match_Leaderboard.SetActive(pUVar16,false,pMVar31);
		this.rows = 8;
		Wardraft_Match_Leaderboard.Shape(this,method_02);
		SStack_a8._version = 1;
		iVar14 = 0;
		iVar13 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar14 == 4) break;
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get(iVar14);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar62 = (double)(fVar57 * 100.0);
			dVar58 = (double)func_0x05699b50(dVar62,&SStack_a8._current);
			if (0.0 <= fVar57 * 100.0) {
				if (dVar58 == 0.5) {
					pIVar61 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc748;
				}
				pIVar59 = (long)(dVar62 + 0.5);
			}
			else if (dVar58 == -0.5) {
				pIVar61 = ((double)SStack_a8._current + -1.0);
		LAB_027bc748:
				pIVar59 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar59 = pIVar61;
				}
			}
			else {
				pIVar59 = (long)(dVar62 + -0.5);
			}
			iVar32 = 0;
			if ((double)pIVar59 != INFINITY) {
				iVar32 = (int)(double)pIVar59;
			}
			iVar13 = iVar32 + iVar13 * 0x65;
			iVar14 = iVar14 + 1;
		}
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
		}
		bVar9 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		uVar55 = 2;
		uVar50 = 2;
		if (!bVar11) {
			uVar50 = 0;
		}
		bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar11) {
			bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			uVar55 = (uint)bVar11;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar10 = Wardraft_Soundboard_Soundboard.get_Owned();
		if (bVar10) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
			uVar12 = (uint)bVar10;
		}
		else {
			uVar12 = 2;
		}
		iVar14 = uVar12 + ((uint)bVar11 | (uVar55 + (uVar50 | iVar13 << 2 | (uint)bVar9) * 3) * 2) * 3;
		if (((SStack_a8._version & 1U) == 0) && (iVar14 == this.shownSettings)) {
			return;
		}
		uVar28 = 0;
		this.shownSettings = iVar14;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (uVar28 == 4) break;
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get((int)uVar28);
			pTVar36 = this.setValue;
			if (pTVar36 == null) goto LAB_027bccc0;
			if ((uint)pTVar36.Length <= uVar28) goto LAB_027bccc4;
			pTVar17 = pTVar36[uVar28];
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar62 = (double)(fVar57 * 100.0);
			dVar58 = (double)func_0x05699b50(dVar62,&SStack_a8._current);
			if (0.0 <= fVar57 * 100.0) {
				if (dVar58 == 0.5) {
					pIVar61 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc978;
				}
				pIVar59 = (long)(dVar62 + 0.5);
			}
			else if (dVar58 == -0.5) {
				pIVar61 = ((double)SStack_a8._current + -1.0);
		LAB_027bc978:
				pIVar59 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar59 = pIVar61;
				}
			}
			else {
				pIVar59 = (long)(dVar62 + -0.5);
			}
			if (pTVar17 == null) goto LAB_027bccc0;
			fVar57 = -2.1474836e+09;
			if ((double)pIVar59 != INFINITY) {
				fVar57 = (float)(int)(double)pIVar59;
			}
			TMPro_TMP_Text.SetText(pTVar17,"{0}%",fVar57);
			uVar28 = uVar28 + 1;
		}
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,0,bVar11,"ON","OFF",false,in_x6);
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,1,bVar11,"MIC ON","MIC OFF",false,in_x6);
		bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar11) {
			bVar9 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			Wardraft_Match_Leaderboard.SetToggle(this,2,bVar9,"GORE: ON","GORE: OFF",false,in_x6);
		}
		else {
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 3) goto LAB_027bccc4;
			if ((pWVar43[2] == null) || (pTVar17 = pWVar43[2].Label, pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"GET THE GORE BUNDLE",(pTVar17.klass.vtable)._66_set_text.method);
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 3) goto LAB_027bccc4;
			if (pWVar43[2] == null) goto LAB_027bccc0;
			pTVar17 = pWVar43[2].Label;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar23 == null) || (pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar23.subColor).r,(pWVar23.subColor).g,(pWVar23.subColor).b, (pWVar23.subColor).a,pTVar17,(pTVar17.klass.vtable)._23_set_color.method);
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		Wardraft_Match_Leaderboard.SetToggle(this,3,bVar9,"ON","OFF",false,in_x6);
		bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
		bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
		pMVar31 = (ulong)bVar10;
		Wardraft_Match_Leaderboard.SetToggle(this,4,bVar10,"ON","OFF",false,in_x6);
		if (this.settingsPage != false) {
			pTVar36 = this.setLabel;
			if (pTVar36 == null) goto LAB_027bccc0;
			if ((uint)pTVar36.Length < 8) goto LAB_027bccc4;
			if (pTVar36[7] == null) goto LAB_027bccc0;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[7]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar9,pMVar31);
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 5) goto LAB_027bccc4;
			if (pWVar43[4] == null) goto LAB_027bccc0;
			Wardraft_Match_UiButton.Show(pWVar43[4],bVar9);
		}
		pTVar36 = this.setLabel;
		if (pTVar36 != null) {
			if ((uint)pTVar36.Length < 6) {
		LAB_027bccc4:
				ThrowIndexOutOfRangeException();
			}
			pTVar17 = pTVar36[5];
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar23 != null) {
				if (bVar11) {
					pUVar41 = &pWVar23.titleColor;
					pUVar6 = &pWVar23.titleColor;
					pUVar7 = &pWVar23.titleColor;
					pUVar8 = &pWVar23.titleColor;
				}
				else {
					pUVar41 = &pWVar23.subColor;
					pUVar6 = &pWVar23.subColor;
					pUVar7 = &pWVar23.subColor;
					pUVar8 = &pWVar23.subColor;
				}
				if (pTVar17 != null) {
					(*(pTVar17.klass.vtable)._23_set_color.methodPtr) (pUVar41.r,pUVar6.g,pUVar7.b,pUVar8.a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
					return;
				}
			}
		}
		LAB_027bccc0:
		ThrowNullReferenceException();
		LAB_027bb39c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_Dispose__);
		uVar28 = uVar28 & 0xffffffff;
		pMVar31 = extraout_x1_04;
		goto LAB_027bb3bc;
		while( true ) {
			uVar45 = uVar45 - 1;
			piVar47 = piVar47 + 4;
			if (uVar45 == 0) break;
		LAB_027bae7c:
			if (*(System_IDisposable_c **)(piVar47 + -2) == System_IDisposable_TypeInfo) {
				puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
				goto LAB_027baeb0;
			}
		}
		LAB_027bae94:
		uid = 0x0;
		puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027baeb0:
		(*(code *)*puVar20)(plVar19,puVar20[1]);
		LAB_027baebc:
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_04 = Wardraft_CargoPlane_Party.Members;
		bVar11 = Wardraft_CargoPlane_Party.get_Synced();
		pMVar31 = extraout_x1_03;
		if (bVar11) {
			if (__this_04 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_04,  Method_System_Collections_Generic_List<PartyMember>_GetEnumerator__);
				uVar28 = uVar28 & 0xffffffff;
		LAB_027baf38:
				do {
					bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_MoveNext__);
					if ((!bVar11) || (0xf < uVar28)) goto LAB_027bb39c;
					pIVar21 = SStack_a8._current[1].klass;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar48 = Wardraft_CargoPlane_Party.get_LocalUid();
					uid = 0x0;
					bVar11 = System_String.op_Equality(pIVar21,pSVar48);
				} while (bVar11);
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				pSVar46 = Wardraft_CargoPlane_PlaneParty.UidToActor;
				if (pSVar46 != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
						pSVar46 = Wardraft_CargoPlane_PlaneParty.UidToActor;
					}
					uid = pSVar46.method;
					iVar14 = (*(code *)pSVar46.invoke_impl)(pSVar46.method_code,SStack_a8._current[1].klass);
					if (0 < iVar14) goto LAB_027baf38;
				}
				pSVar42 = this.rowActor;
				if (pSVar42[uVar28] != -1) {
					pSVar33 = this.reportedAt;
					pSVar33[uVar28] = -9.0;
				}
				pSVar42[uVar28] = -1;
				pSVar34 = this.rowUid;
				pSVar34[uVar28] = SStack_a8._current[1].klass;
				func_0x026009b8();
				pTVar36 = this.nameT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_Leaderboard.SetActive(pUVar16,true,uid);
				pTVar36 = this.kT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pTVar36 = this.dT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar39 = this.medal;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar40 = this.ring;
				Wardraft_Match_Leaderboard.SetActive(pUVar40[uVar28],false,uid);
				pTVar36 = this.placeT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar39 = this.crown;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				pIVar21 = SStack_a8._current[1].klass;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_CargoPlane_Party.IsLeader(pIVar21);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar11,uid);
				pSVar22 = System_Text_StringBuilder.Clear(this.sb);
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,"<noparse>");
				bVar11 = System_String.IsNullOrEmpty(SStack_a8._current[1].monitor);
				ppvVar2 = &"PLAYER";
				if (!bVar11) {
					ppvVar2 = &SStack_a8._current[1].monitor;
				}
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,*ppvVar2);
				System_Text_StringBuilder.Append(pSVar22,"</noparse>");
				pMVar31 = 0x0;
				pSVar48 = Wardraft_CargoPlane_PartyRules.StatusText(*(byte *)((long)&SStack_a8._current[2].klass + 4), *(byte *)((long)&SStack_a8._current[2].klass + 5));
				Wardraft_Match_Leaderboard.AppendStatus(this,pSVar48,pMVar31);
				pTVar36 = this.nameT;
				pMVar31 = 0x0;
				TMPro_TMP_Text.SetText(pTVar36[uVar28],this.sb);
				pTVar36 = this.nameT;
				pTVar17 = pTVar36[uVar28];
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
				(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar23.subColor).r,(pWVar23.subColor).g,(pWVar23.subColor).b, (pWVar23.subColor).a,pTVar17,(pTVar17.klass.vtable)._23_set_color.method);
				pUVar39 = this.plate;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,pMVar31);
				pWVar43 = this.mute;
				Wardraft_Match_UiButton.Show(pWVar43[uVar28],false);
				pWVar43 = this.report;
				Wardraft_Match_UiButton.Show(pWVar43[uVar28],false);
				uid = SStack_a8._current[1].klass;
				Wardraft_Match_Leaderboard.ShowHandoff(this,(int)uVar28,uid,in_x3);
				uVar28 = uVar28 + 1;
				goto LAB_027baf38;
			}
			goto LAB_027bb5ac;
		}
		LAB_027bb3bc:
		iVar14 = (int)uVar28;
		this.rows = iVar14;
		Wardraft_Match_Leaderboard.Shape(this,pMVar31);
		if (iVar14 < 0x10) {
			uVar28 = uVar28 & 0xffffffff;
			do {
				Wardraft_Match_Leaderboard.HideRow(this,(int)uVar28,uid);
				uVar50 = (int)uVar28 + 1;
				uVar28 = (ulong)uVar50;
			} while (uVar50 != 0x10);
		}
		if (this.empty != null) {
			pUVar16 = UnityEngine_Component.get_gameObject(this.empty);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,iVar14 == 0,uid);
			if (this.selfMute != null) {
				Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
				uVar50 = this.selfRow;
				if ((int)uVar50 < 0) {
					return;
				}
				if ((this.selfMute != null) && (pWVar43 = this.mute, pWVar43 != null)) {
					if ((uint)pWVar43.Length <= uVar50) {
		LAB_027bb5b0:
						ThrowIndexOutOfRangeException();
					}
					if ((pWVar43[uVar50] != null) && (__this_00 = pWVar43[uVar50].Root, __this_00 != null)) {
						__this_02 = this.selfMute.Root;
						UVar63 = UnityEngine_Transform.get_localPosition(__this_00);
						if (__this_02 != null) {
							UVar63.x = 0.22000001;
							UVar63.z = 0.0;
							UnityEngine_Transform.set_localPosition(__this_02,UVar63);
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if ((this.selfMute != null) && (pTVar17 = this.selfMute.Label, pTVar17 != null)) {
								ppSVar3 = &"UNMUTE YOURSELF";
								if (!bVar11) {
									ppSVar3 = &"MUTE YOURSELF";
								}
								(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,*ppSVar3,(pTVar17.klass.vtable)._66_set_text.method);
								if (this.selfMute != null) {
									pTVar17 = this.selfMute.Label;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
									if (pWVar23 != null) {
										if (bVar11) {
											pUVar41 = &pWVar23.accentColor;
											pUVar6 = &pWVar23.accentColor;
											pUVar7 = &pWVar23.accentColor;
											pUVar8 = &pWVar23.accentColor;
										}
										else {
											pUVar41 = &pWVar23.titleColor;
											pUVar6 = &pWVar23.titleColor;
											pUVar7 = &pWVar23.titleColor;
											pUVar8 = &pWVar23.titleColor;
										}
										if (pTVar17 != null) {
											(*(pTVar17.klass.vtable)._23_set_color.methodPtr) (pUVar41.r,pUVar6.g,pUVar7.b,pUVar8.a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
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
		LAB_027bb5ac:
		ThrowNullReferenceException();
	}

	public static int TestMinus(int ch)
	{
		return ch + 0x1004;
	}

	public static int TestPlus(int ch)
	{
		return ch + 0x100e;
	}

	public static int TestToggle(int k)
	{
		return k + 0x1018;
	}

	public static int get_TestSettings()
	{
		return 4000;
	}

	public static int get_TestLeave()
	{
		return 0x3e9;
	}

	private void ShowSettings(bool on)
	{
		float *pfVar1;
		void **ppvVar2;
		System_String_o **ppSVar3;
		ushort uVar4;
		UnityEngine_Color_o *pUVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		int iVar12;
		uint uVar13;
		UnityEngine_GameObject_o *pUVar14;
		TMPro_TextMeshPro_o *pTVar15;
		Wardraft_CargoPlane_Party_c *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *ranked;
		VirtualInvokeData *pVVar16;
		long *plVar17;
		undefined8 *puVar18;
		Il2CppClass *pIVar19;
		System_String_o *pSVar20;
		System_Text_StringBuilder_o *pSVar21;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar22;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar23;
		Il2CppClass *uid;
		MethodInfo *in_x3;
		int iVar24;
		MethodInfo *in_x5;
		MethodInfo *in_x6;
		TMPro_TextMeshPro_array *pTVar25;
		Wardraft_Match_UiButton_array *pWVar26;
		System_Single_array *pSVar27;
		System_Collections_Generic_HashSet_int__o *pSVar28;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar29;
		System_Int32_array *pSVar30;
		System_String_array *pSVar31;
		UnityEngine_MeshFilter_array *pUVar32;
		UnityEngine_GameObject_array *pUVar33;
		UnityEngine_Color_o *pUVar34;
		ulong uVar35;
		System_Func_string__int__o *pSVar36;
		int *piVar37;
		UnityEngine_Transform_o *__this_01;
		uint uVar38;
		Wardraft_Match_UiButton_o *__this_02;
		Wardraft_Match_MatchDirector_o *x;
		System_Collections_Generic_List_PartyMember__o *__this_03;
		long lVar39;
		ulong uVar40;
		uint uVar41;
		float fVar42;
		double dVar43;
		Il2CppObject *pIVar44;
		Il2CppObject *pIVar45;
		double dVar46;
		UnityEngine_Vector3_o UVar47;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;

		uVar38 = 0;
		this.settingsPage = on;
		this.shownSettings = -1;
		this.hovered = -1;
		do {
			pTVar25 = this.setLabel;
			if (pTVar25 == null) goto LAB_027ba744;
			if ((uint)pTVar25.Length <= uVar38) goto LAB_027ba748;
			if (pTVar25[(int)uVar38] == null) goto LAB_027ba744;
			pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[(int)uVar38]);
			if (on) {
				if (uVar38 == 7) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar8 = true;
				}
			}
			else {
				bVar8 = false;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar14,bVar8,method);
			uVar38 = uVar38 + 1;
		} while (uVar38 != 8);
		lVar39 = 0;
		do {
			pTVar25 = this.setValue;
			if (pTVar25 == null) goto LAB_027ba744;
			uVar38 = (uint)lVar39;
			if ((uint)pTVar25.Length <= uVar38) goto LAB_027ba748;
			if (pTVar25[lVar39] == null) goto LAB_027ba744;
			pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[lVar39]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar14,on,method);
			pWVar26 = this.minus;
			if (pWVar26 == null) goto LAB_027ba744;
			if ((uint)pWVar26.Length <= uVar38) goto LAB_027ba748;
			if (pWVar26[lVar39] == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(pWVar26[lVar39],on);
			pWVar26 = this.plus;
			if (pWVar26 == null) goto LAB_027ba744;
			if ((uint)pWVar26.Length <= uVar38) goto LAB_027ba748;
			if (pWVar26[lVar39] == null) goto LAB_027ba744;
			method = 0x0;
			Wardraft_Match_UiButton.Show(pWVar26[lVar39],on);
			lVar39 = lVar39 + 1;
		} while ((int)lVar39 != 4);
		uVar40 = 0;
		do {
			pWVar26 = this.toggle;
			if (pWVar26 == null) goto LAB_027ba744;
			if ((uint)pWVar26.Length <= uVar40) {
		LAB_027ba748:
				ThrowIndexOutOfRangeException();
			}
			__this_02 = pWVar26[uVar40];
			if (on) {
				if (uVar40 == 4) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar8 = true;
				}
			}
			else {
				bVar8 = false;
			}
			if (__this_02 == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(__this_02,bVar8);
			uVar40 = uVar40 + 1;
		} while (uVar40 != 5);
		if ((this.settingsBtn == null) || (pTVar15 = this.settingsBtn.Label, pTVar15 == null)) {
		LAB_027ba744:
			ThrowNullReferenceException();
		}
		ppSVar3 = &"BACK";
		if (!on) {
			ppSVar3 = &"SETTINGS";
		}
		(*(pTVar15.klass.vtable)._66_set_text.methodPtr) (pTVar15,*ppSVar3,(pTVar15.klass.vtable)._66_set_text.method);
		pTVar15 = this.header;
		if (!on) {
			if (pTVar15 != null) {
				pMVar23 = (pTVar15.klass.vtable)._66_set_text.method;
				ppSVar3 = &"<pos=0%>#<pos=8.9%>NAME<pos=53.3%>K<pos=60.7%>D";
				if (this.planeMode != false) {
					ppSVar3 = &"<pos=6.6%>NAME";
				}
				(*(pTVar15.klass.vtable)._66_set_text.methodPtr)(pTVar15,*ppSVar3);
				this.shownVersion = -1;
				this.shownParty = -1;
				if (this.planeMode != false) {
					Wardraft_Match_Leaderboard.RefreshPlane(this,true,pMVar23);
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Match_MatchDirector._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				uid = 0x0;
				bVar8 = UnityEngine_Object.op_Equality(x,null);
				if (bVar8) {
					return;
				}
				if (this.rows < 1) {
					uVar38 = 0;
				}
				else {
					uVar40 = 0;
					uVar38 = 0;
					do {
						fVar42 = UnityEngine_Time.get_unscaledTime();
						pSVar27 = this.reportedAt;
						if (pSVar27 == null) goto LAB_027bb5ac;
						if ((uint)pSVar27.Length <= uVar40) goto LAB_027bb5b0;
						pfVar1 = pSVar27.m_Items + uVar40;
						uVar41 = 1 << (ulong)((uint)uVar40 & 0x1f);
						uVar40 = uVar40 + 1;
						if (2.0 <= fVar42 - *pfVar1) {
							uVar41 = 0;
						}
						uVar38 = uVar41 | uVar38;
					} while ((long)uVar40 < (long)this.rows);
				}
				if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_Voice_VoiceSelfMute.get_Muted();
				if ((this.handoffArmedRow < 0) || (fVar42 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar42 - this.handoffArmedAt)) {
					uVar41 = 0;
				}
				else {
					uVar41 = this.handoffArmedRow << 2 | 2;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar12 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				method_00 = Wardraft_CargoPlane_Party_TypeInfo;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
				}
				iVar11 = Wardraft_Match_Leaderboard.DeadSignature(method_00);
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar24 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
				this.shownParty = iVar11 + iVar12 * 0x1f;
				this.shownNames = iVar24;
				if ((x != null) && (x.Roster != null)) {
					iVar12 = Wardraft_Match_MatchRoster.get_Version(x.Roster);
					this.shownVersion = iVar12;
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar28 = Wardraft_Match_Leaderboard.muted;
					if (pSVar28 != null) {
						iVar12 = pSVar28._count;
						this.shownReported = uVar38;
						this.shownSelfMute = uVar41 + bVar8;
						this.shownMutes = iVar12;
						if (x.Roster != null) {
							ranked = Wardraft_Match_MatchRoster.get_Ranked(x.Roster);
							if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
							}
							bVar8 = Wardraft_Match_MatchRoster.AnyKills(ranked);
							this.anyKills = bVar8;
							this.selfRow = -1;
							if (ranked != null) {
								pSVar29 = ranked.klass;
								uVar4._0_1_ = (pSVar29._2).rank;
								uVar4._1_1_ = (pSVar29._2).minimumAlignment;
								uVar40 = (ulong)uVar4;
								if (uVar40 != 0) {
									piVar37 = &((pSVar29._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar16 = pSVar29.vtable + *piVar37;
											goto LAB_027baca0;
										}
										uVar40 = uVar40 - 1;
										piVar37 = piVar37 + 4;
									} while (uVar40 != 0);
								}
								uid = 0x0;
								pVVar16 = (VirtualInvokeData *)func_0x025e35b8(ranked);
		LAB_027baca0:
								plVar17 = (long *)(*pVVar16.methodPtr)(ranked,pVVar16.method);
								uVar40 = 0;
								do {
									lVar39 = *plVar17;
									uVar35 = (ulong)*(ushort *)(lVar39 + 0x12e);
									if (uVar35 != 0) {
										piVar37 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar37 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar18 = (undefined8 *)(lVar39 + (long)*piVar37 * 0x10 + 0x138);
												goto LAB_027bad14;
											}
											uVar35 = uVar35 - 1;
											piVar37 = piVar37 + 4;
										} while (uVar35 != 0);
									}
									uid = 0x0;
									puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027bad14:
									uVar35 = (*(code *)*puVar18)(plVar17,puVar18[1]);
									if ((uVar35 & 1) == 0) {
		LAB_027bae4c:
										if (plVar17 == (long *)0x0) goto LAB_027baebc;
										lVar39 = *plVar17;
										uVar35 = (ulong)*(ushort *)(lVar39 + 0x12e);
										if (uVar35 == 0) goto LAB_027bae94;
										piVar37 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										goto LAB_027bae7c;
									}
									lVar39 = *plVar17;
									uVar35 = (ulong)*(ushort *)(lVar39 + 0x12e);
									if (uVar35 != 0) {
										piVar37 = (int *)(*(long *)(lVar39 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar37 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar18 = (undefined8 *)(lVar39 + (long)*piVar37 * 0x10 + 0x138);
												goto LAB_027bad70;
											}
											uVar35 = uVar35 - 1;
											piVar37 = piVar37 + 4;
										} while (uVar35 != 0);
									}
									uid = 0x0;
									puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027bad70:
									pIVar19 = (*(code *)*puVar18)(plVar17,puVar18[1]);
									if (0xf < uVar40) goto LAB_027bae4c;
									bVar8 = Wardraft_Match_RosterEntry.get_Connected(pIVar19);
									if ((((bVar8) || (*(bool *)((long)&(pIVar19._1).byval_arg.bits + 1) != false)) || (*(int *)&(pIVar19._1).byval_arg.data != 0)) || (*(int *)((long)&(pIVar19._1).byval_arg.data + 4) != 0)) {
										iVar12 = *(int *)&(pIVar19._1).name;
										iVar11 = x._LocalUid_k__BackingField;
										bVar8 = Wardraft_Match_RosterEntry.get_Connected(pIVar19);
										if (bVar8) {
											iVar24 = *(int *)((long)&(pIVar19._1).name + 4);
										}
										else {
											iVar24 = 0;
										}
										pSVar30 = this.rowActor;
										if (pSVar30[uVar40] != iVar24) {
											pSVar27 = this.reportedAt;
											pSVar27[uVar40] = -9.0;
										}
										pSVar30[uVar40] = iVar24;
										if (iVar12 == iVar11) {
											this.selfRow = (int)uVar40;
										}
										in_x3 = (ulong)(iVar12 == iVar11);
										Wardraft_Match_Leaderboard.SetRow(this,(int)uVar40,pIVar19, iVar12 == iVar11,iVar24,in_x5);
										uVar40 = uVar40 + 1;
										uid = pIVar19;
									}
								} while( true );
							}
						}
					}
				}
				goto LAB_027bb5ac;
			}
			goto LAB_027ba744;
		}
		if (pTVar15 == null) goto LAB_027ba744;
		pMVar23 = (pTVar15.klass.vtable)._66_set_text.method;
		(*(pTVar15.klass.vtable)._66_set_text.methodPtr)(pTVar15,"");
		iVar12 = 0;
		do {
			Wardraft_Match_Leaderboard.HideRow(this,iVar12,pMVar23);
			iVar12 = iVar12 + 1;
		} while (iVar12 != 0x10);
		if (this.selfMute == null) goto LAB_027ba744;
		pMVar23 = 0x0;
		Wardraft_Match_UiButton.Show(this.selfMute,false);
		if (this.empty == null) goto LAB_027ba744;
		pUVar14 = UnityEngine_Component.get_gameObject(this.empty);
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
		}
		Wardraft_Match_Leaderboard.SetActive(pUVar14,false,pMVar23);
		this.rows = 8;
		Wardraft_Match_Leaderboard.Shape(this,method_01);
		SStack_a8._version = 1;
		iVar12 = 0;
		iVar11 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar12 == 4) break;
			fVar42 = Wardraft_CargoPlane_TabletSettings.Get(iVar12);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar46 = (double)(fVar42 * 100.0);
			dVar43 = (double)func_0x05699b50(dVar46,&SStack_a8._current);
			if (0.0 <= fVar42 * 100.0) {
				if (dVar43 == 0.5) {
					pIVar45 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc748;
				}
				pIVar44 = (long)(dVar46 + 0.5);
			}
			else if (dVar43 == -0.5) {
				pIVar45 = ((double)SStack_a8._current + -1.0);
		LAB_027bc748:
				pIVar44 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar44 = pIVar45;
				}
			}
			else {
				pIVar44 = (long)(dVar46 + -0.5);
			}
			iVar24 = 0;
			if ((double)pIVar44 != INFINITY) {
				iVar24 = (int)(double)pIVar44;
			}
			iVar11 = iVar24 + iVar11 * 0x65;
			iVar12 = iVar12 + 1;
		}
		bVar8 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
		}
		bVar9 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		uVar41 = 2;
		uVar38 = 2;
		if (!bVar8) {
			uVar38 = 0;
		}
		bVar8 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar8) {
			bVar8 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			uVar41 = (uint)bVar8;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar10 = Wardraft_Soundboard_Soundboard.get_Owned();
		if (bVar10) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
			uVar13 = (uint)bVar10;
		}
		else {
			uVar13 = 2;
		}
		iVar12 = uVar13 + ((uint)bVar8 | (uVar41 + (uVar38 | iVar11 << 2 | (uint)bVar9) * 3) * 2) * 3;
		if (((SStack_a8._version & 1U) == 0) && (iVar12 == this.shownSettings)) {
			return;
		}
		uVar40 = 0;
		this.shownSettings = iVar12;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (uVar40 == 4) break;
			fVar42 = Wardraft_CargoPlane_TabletSettings.Get((int)uVar40);
			pTVar25 = this.setValue;
			if (pTVar25 == null) goto LAB_027bccc0;
			if ((uint)pTVar25.Length <= uVar40) goto LAB_027bccc4;
			pTVar15 = pTVar25[uVar40];
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar46 = (double)(fVar42 * 100.0);
			dVar43 = (double)func_0x05699b50(dVar46,&SStack_a8._current);
			if (0.0 <= fVar42 * 100.0) {
				if (dVar43 == 0.5) {
					pIVar45 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc978;
				}
				pIVar44 = (long)(dVar46 + 0.5);
			}
			else if (dVar43 == -0.5) {
				pIVar45 = ((double)SStack_a8._current + -1.0);
		LAB_027bc978:
				pIVar44 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar44 = pIVar45;
				}
			}
			else {
				pIVar44 = (long)(dVar46 + -0.5);
			}
			if (pTVar15 == null) goto LAB_027bccc0;
			fVar42 = -2.1474836e+09;
			if ((double)pIVar44 != INFINITY) {
				fVar42 = (float)(int)(double)pIVar44;
			}
			TMPro_TMP_Text.SetText(pTVar15,"{0}%",fVar42);
			uVar40 = uVar40 + 1;
		}
		bVar8 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,0,bVar8,"ON","OFF",false,in_x6);
		bVar8 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,1,bVar8,"MIC ON","MIC OFF",false,in_x6);
		bVar8 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar8) {
			bVar9 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			Wardraft_Match_Leaderboard.SetToggle(this,2,bVar9,"GORE: ON","GORE: OFF",false,in_x6);
		}
		else {
			pWVar26 = this.toggle;
			if (pWVar26 == null) goto LAB_027bccc0;
			if ((uint)pWVar26.Length < 3) goto LAB_027bccc4;
			if ((pWVar26[2] == null) || (pTVar15 = pWVar26[2].Label, pTVar15 == null)) goto LAB_027bccc0;
			(*(pTVar15.klass.vtable)._66_set_text.methodPtr) (pTVar15,"GET THE GORE BUNDLE",(pTVar15.klass.vtable)._66_set_text.method);
			pWVar26 = this.toggle;
			if (pWVar26 == null) goto LAB_027bccc0;
			if ((uint)pWVar26.Length < 3) goto LAB_027bccc4;
			if (pWVar26[2] == null) goto LAB_027bccc0;
			pTVar15 = pWVar26[2].Label;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar22 == null) || (pTVar15 == null)) goto LAB_027bccc0;
			(*(pTVar15.klass.vtable)._23_set_color.methodPtr) ((pWVar22.subColor).r,(pWVar22.subColor).g,(pWVar22.subColor).b, (pWVar22.subColor).a,pTVar15,(pTVar15.klass.vtable)._23_set_color.method);
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		Wardraft_Match_Leaderboard.SetToggle(this,3,bVar9,"ON","OFF",false,in_x6);
		bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
		bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
		pMVar23 = (ulong)bVar10;
		Wardraft_Match_Leaderboard.SetToggle(this,4,bVar10,"ON","OFF",false,in_x6);
		if (this.settingsPage != false) {
			pTVar25 = this.setLabel;
			if (pTVar25 == null) goto LAB_027bccc0;
			if ((uint)pTVar25.Length < 8) goto LAB_027bccc4;
			if (pTVar25[7] == null) goto LAB_027bccc0;
			pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[7]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar14,bVar9,pMVar23);
			pWVar26 = this.toggle;
			if (pWVar26 == null) goto LAB_027bccc0;
			if ((uint)pWVar26.Length < 5) goto LAB_027bccc4;
			if (pWVar26[4] == null) goto LAB_027bccc0;
			Wardraft_Match_UiButton.Show(pWVar26[4],bVar9);
		}
		pTVar25 = this.setLabel;
		if (pTVar25 != null) {
			if ((uint)pTVar25.Length < 6) {
		LAB_027bccc4:
				ThrowIndexOutOfRangeException();
			}
			pTVar15 = pTVar25[5];
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar22 != null) {
				if (bVar8) {
					pUVar34 = &pWVar22.titleColor;
					pUVar5 = &pWVar22.titleColor;
					pUVar6 = &pWVar22.titleColor;
					pUVar7 = &pWVar22.titleColor;
				}
				else {
					pUVar34 = &pWVar22.subColor;
					pUVar5 = &pWVar22.subColor;
					pUVar6 = &pWVar22.subColor;
					pUVar7 = &pWVar22.subColor;
				}
				if (pTVar15 != null) {
					(*(pTVar15.klass.vtable)._23_set_color.methodPtr) (pUVar34.r,pUVar5.g,pUVar6.b,pUVar7.a,pTVar15, (pTVar15.klass.vtable)._23_set_color.method);
					return;
				}
			}
		}
		LAB_027bccc0:
		ThrowNullReferenceException();
		LAB_027bb39c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_Dispose__);
		uVar40 = uVar40 & 0xffffffff;
		pMVar23 = extraout_x1_00;
		goto LAB_027bb3bc;
		while( true ) {
			uVar35 = uVar35 - 1;
			piVar37 = piVar37 + 4;
			if (uVar35 == 0) break;
		LAB_027bae7c:
			if (*(System_IDisposable_c **)(piVar37 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar39 + (long)*piVar37 * 0x10 + 0x138);
				goto LAB_027baeb0;
			}
		}
		LAB_027bae94:
		uid = 0x0;
		puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027baeb0:
		(*(code *)*puVar18)(plVar17,puVar18[1]);
		LAB_027baebc:
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_03 = Wardraft_CargoPlane_Party.Members;
		bVar8 = Wardraft_CargoPlane_Party.get_Synced();
		pMVar23 = extraout_x1;
		if (bVar8) {
			if (__this_03 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_03,  Method_System_Collections_Generic_List<PartyMember>_GetEnumerator__);
				uVar40 = uVar40 & 0xffffffff;
		LAB_027baf38:
				do {
					bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_MoveNext__);
					if ((!bVar8) || (0xf < uVar40)) goto LAB_027bb39c;
					pIVar19 = SStack_a8._current[1].klass;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar20 = Wardraft_CargoPlane_Party.get_LocalUid();
					uid = 0x0;
					bVar8 = System_String.op_Equality(pIVar19,pSVar20);
				} while (bVar8);
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				pSVar36 = Wardraft_CargoPlane_PlaneParty.UidToActor;
				if (pSVar36 != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
						pSVar36 = Wardraft_CargoPlane_PlaneParty.UidToActor;
					}
					uid = pSVar36.method;
					iVar12 = (*(code *)pSVar36.invoke_impl)(pSVar36.method_code,SStack_a8._current[1].klass);
					if (0 < iVar12) goto LAB_027baf38;
				}
				pSVar30 = this.rowActor;
				if (pSVar30[uVar40] != -1) {
					pSVar27 = this.reportedAt;
					pSVar27[uVar40] = -9.0;
				}
				pSVar30[uVar40] = -1;
				pSVar31 = this.rowUid;
				pSVar31[uVar40] = SStack_a8._current[1].klass;
				func_0x026009b8();
				pTVar25 = this.nameT;
				pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[uVar40]);
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_Leaderboard.SetActive(pUVar14,true,uid);
				pTVar25 = this.kT;
				pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[uVar40]);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,false,uid);
				pTVar25 = this.dT;
				pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[uVar40]);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,false,uid);
				pUVar32 = this.medal;
				pUVar14 = UnityEngine_Component.get_gameObject(pUVar32[uVar40]);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,false,uid);
				pUVar33 = this.ring;
				Wardraft_Match_Leaderboard.SetActive(pUVar33[uVar40],false,uid);
				pTVar25 = this.placeT;
				pUVar14 = UnityEngine_Component.get_gameObject(pTVar25[uVar40]);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,false,uid);
				pUVar32 = this.crown;
				pUVar14 = UnityEngine_Component.get_gameObject(pUVar32[uVar40]);
				pIVar19 = SStack_a8._current[1].klass;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_CargoPlane_Party.IsLeader(pIVar19);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,bVar8,uid);
				pSVar21 = System_Text_StringBuilder.Clear(this.sb);
				pSVar21 = System_Text_StringBuilder.Append(pSVar21,"<noparse>");
				bVar8 = System_String.IsNullOrEmpty(SStack_a8._current[1].monitor);
				ppvVar2 = &"PLAYER";
				if (!bVar8) {
					ppvVar2 = &SStack_a8._current[1].monitor;
				}
				pSVar21 = System_Text_StringBuilder.Append(pSVar21,*ppvVar2);
				System_Text_StringBuilder.Append(pSVar21,"</noparse>");
				pMVar23 = 0x0;
				pSVar20 = Wardraft_CargoPlane_PartyRules.StatusText(*(byte *)((long)&SStack_a8._current[2].klass + 4), *(byte *)((long)&SStack_a8._current[2].klass + 5));
				Wardraft_Match_Leaderboard.AppendStatus(this,pSVar20,pMVar23);
				pTVar25 = this.nameT;
				pMVar23 = 0x0;
				TMPro_TMP_Text.SetText(pTVar25[uVar40],this.sb);
				pTVar25 = this.nameT;
				pTVar15 = pTVar25[uVar40];
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
				(*(pTVar15.klass.vtable)._23_set_color.methodPtr) ((pWVar22.subColor).r,(pWVar22.subColor).g,(pWVar22.subColor).b, (pWVar22.subColor).a,pTVar15,(pTVar15.klass.vtable)._23_set_color.method);
				pUVar32 = this.plate;
				pUVar14 = UnityEngine_Component.get_gameObject(pUVar32[uVar40]);
				Wardraft_Match_Leaderboard.SetActive(pUVar14,false,pMVar23);
				pWVar26 = this.mute;
				Wardraft_Match_UiButton.Show(pWVar26[uVar40],false);
				pWVar26 = this.report;
				Wardraft_Match_UiButton.Show(pWVar26[uVar40],false);
				uid = SStack_a8._current[1].klass;
				Wardraft_Match_Leaderboard.ShowHandoff(this,(int)uVar40,uid,in_x3);
				uVar40 = uVar40 + 1;
				goto LAB_027baf38;
			}
			goto LAB_027bb5ac;
		}
		LAB_027bb3bc:
		iVar12 = (int)uVar40;
		this.rows = iVar12;
		Wardraft_Match_Leaderboard.Shape(this,pMVar23);
		if (iVar12 < 0x10) {
			uVar40 = uVar40 & 0xffffffff;
			do {
				Wardraft_Match_Leaderboard.HideRow(this,(int)uVar40,uid);
				uVar38 = (int)uVar40 + 1;
				uVar40 = (ulong)uVar38;
			} while (uVar38 != 0x10);
		}
		if (this.empty != null) {
			pUVar14 = UnityEngine_Component.get_gameObject(this.empty);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar14,iVar12 == 0,uid);
			if (this.selfMute != null) {
				Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
				uVar38 = this.selfRow;
				if ((int)uVar38 < 0) {
					return;
				}
				if ((this.selfMute != null) && (pWVar26 = this.mute, pWVar26 != null)) {
					if ((uint)pWVar26.Length <= uVar38) {
		LAB_027bb5b0:
						ThrowIndexOutOfRangeException();
					}
					if ((pWVar26[uVar38] != null) && (__this_00 = pWVar26[uVar38].Root, __this_00 != null)) {
						__this_01 = this.selfMute.Root;
						UVar47 = UnityEngine_Transform.get_localPosition(__this_00);
						if (__this_01 != null) {
							UVar47.x = 0.22000001;
							UVar47.z = 0.0;
							UnityEngine_Transform.set_localPosition(__this_01,UVar47);
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if ((this.selfMute != null) && (pTVar15 = this.selfMute.Label, pTVar15 != null)) {
								ppSVar3 = &"UNMUTE YOURSELF";
								if (!bVar8) {
									ppSVar3 = &"MUTE YOURSELF";
								}
								(*(pTVar15.klass.vtable)._66_set_text.methodPtr) (pTVar15,*ppSVar3,(pTVar15.klass.vtable)._66_set_text.method);
								if (this.selfMute != null) {
									pTVar15 = this.selfMute.Label;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar22 = Wardraft_Combat_DeathScreenSettings.Get();
									if (pWVar22 != null) {
										if (bVar8) {
											pUVar34 = &pWVar22.accentColor;
											pUVar5 = &pWVar22.accentColor;
											pUVar6 = &pWVar22.accentColor;
											pUVar7 = &pWVar22.accentColor;
										}
										else {
											pUVar34 = &pWVar22.titleColor;
											pUVar5 = &pWVar22.titleColor;
											pUVar6 = &pWVar22.titleColor;
											pUVar7 = &pWVar22.titleColor;
										}
										if (pTVar15 != null) {
											(*(pTVar15.klass.vtable)._23_set_color.methodPtr) (pUVar34.r,pUVar5.g,pUVar6.b,pUVar7.a,pTVar15, (pTVar15.klass.vtable)._23_set_color.method);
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
		LAB_027bb5ac:
		ThrowNullReferenceException();
	}

	private void RefreshSettings(bool force)
	{
		int iVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		UnityEngine_Color_o *pUVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		uint uVar8;
		MethodInfo *method_00;
		UnityEngine_GameObject_o *go;
		Wardraft_Combat_DeathScreenSettings_o *pWVar9;
		MethodInfo *in_x6;
		TMPro_TextMeshPro_array *pTVar10;
		Wardraft_Match_UiButton_array *pWVar11;
		UnityEngine_Color_o *pUVar12;
		uint uVar13;
		uint uVar14;
		ulong uVar15;
		int iVar16;
		TMPro_TextMeshPro_o *pTVar17;
		int iVar18;
		float fVar19;
		double dVar20;
		double dVar21;
		double dStack_98;

		iVar16 = 0;
		iVar18 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar16 == 4) break;
			fVar19 = Wardraft_CargoPlane_TabletSettings.Get(iVar16);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar21 = (double)(fVar19 * 100.0);
			dVar20 = (double)func_0x05699b50(dVar21,&dStack_98);
			if (0.0 <= fVar19 * 100.0) {
				if (dVar20 == 0.5) {
					dVar20 = dStack_98 + 1.0;
					goto LAB_027bc748;
				}
				dVar21 = (double)(long)(dVar21 + 0.5);
			}
			else if (dVar20 == -0.5) {
				dVar20 = dStack_98 + -1.0;
		LAB_027bc748:
				dVar21 = dStack_98;
				if (((long)dStack_98 & 1U) != 0) {
					dVar21 = dVar20;
				}
			}
			else {
				dVar21 = (double)(long)(dVar21 + -0.5);
			}
			iVar1 = 0;
			if (dVar21 != INFINITY) {
				iVar1 = (int)dVar21;
			}
			iVar18 = iVar1 + iVar18 * 0x65;
			iVar16 = iVar16 + 1;
		}
		bVar5 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
		}
		bVar6 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		uVar13 = 2;
		uVar14 = 2;
		if (!bVar5) {
			uVar14 = 0;
		}
		bVar5 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar5) {
			bVar5 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			uVar13 = (uint)bVar5;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar7 = Wardraft_Soundboard_Soundboard.get_Owned();
		if (bVar7) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = Wardraft_Soundboard_Soundboard.get_MineOn();
			uVar8 = (uint)bVar7;
		}
		else {
			uVar8 = 2;
		}
		iVar16 = uVar8 + ((uint)bVar5 | (uVar13 + (uVar14 | iVar18 << 2 | (uint)bVar6) * 3) * 2) * 3;
		if ((!force) && (iVar16 == this.shownSettings)) {
			return;
		}
		uVar15 = 0;
		this.shownSettings = iVar16;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (uVar15 == 4) break;
			fVar19 = Wardraft_CargoPlane_TabletSettings.Get((int)uVar15);
			pTVar10 = this.setValue;
			if (pTVar10 == null) goto LAB_027bccc0;
			if ((uint)pTVar10.Length <= uVar15) goto LAB_027bccc4;
			pTVar17 = pTVar10[uVar15];
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar21 = (double)(fVar19 * 100.0);
			dVar20 = (double)func_0x05699b50(dVar21,&dStack_98);
			if (0.0 <= fVar19 * 100.0) {
				if (dVar20 == 0.5) {
					dVar20 = dStack_98 + 1.0;
					goto LAB_027bc978;
				}
				dVar21 = (double)(long)(dVar21 + 0.5);
			}
			else if (dVar20 == -0.5) {
				dVar20 = dStack_98 + -1.0;
		LAB_027bc978:
				dVar21 = dStack_98;
				if (((long)dStack_98 & 1U) != 0) {
					dVar21 = dVar20;
				}
			}
			else {
				dVar21 = (double)(long)(dVar21 + -0.5);
			}
			if (pTVar17 == null) goto LAB_027bccc0;
			fVar19 = -2.1474836e+09;
			if (dVar21 != INFINITY) {
				fVar19 = (float)(int)dVar21;
			}
			TMPro_TMP_Text.SetText(pTVar17,"{0}%",fVar19);
			uVar15 = uVar15 + 1;
		}
		bVar5 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,0,bVar5,"ON","OFF",false,in_x6);
		bVar5 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,1,bVar5,"MIC ON","MIC OFF",false,in_x6);
		bVar5 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar5) {
			bVar6 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			Wardraft_Match_Leaderboard.SetToggle(this,2,bVar6,"GORE: ON","GORE: OFF",false,in_x6);
		}
		else {
			pWVar11 = this.toggle;
			if (pWVar11 == null) goto LAB_027bccc0;
			if ((uint)pWVar11.Length < 3) goto LAB_027bccc4;
			if ((pWVar11[2] == null) || (pTVar17 = pWVar11[2].Label, pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"GET THE GORE BUNDLE",(pTVar17.klass.vtable)._66_set_text.method);
			pWVar11 = this.toggle;
			if (pWVar11 == null) goto LAB_027bccc0;
			if ((uint)pWVar11.Length < 3) goto LAB_027bccc4;
			if (pWVar11[2] == null) goto LAB_027bccc0;
			pTVar17 = pWVar11[2].Label;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar9 == null) || (pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar9.subColor).r,(pWVar9.subColor).g,(pWVar9.subColor).b,(pWVar9.subColor).a, pTVar17,(pTVar17.klass.vtable)._23_set_color.method);
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		Wardraft_Match_Leaderboard.SetToggle(this,3,bVar6,"ON","OFF",false,in_x6);
		bVar6 = Wardraft_Soundboard_Soundboard.get_Owned();
		bVar7 = Wardraft_Soundboard_Soundboard.get_MineOn();
		method_00 = (ulong)bVar7;
		Wardraft_Match_Leaderboard.SetToggle(this,4,bVar7,"ON","OFF",false,in_x6);
		if (this.settingsPage != false) {
			pTVar10 = this.setLabel;
			if (pTVar10 == null) goto LAB_027bccc0;
			if ((uint)pTVar10.Length < 8) goto LAB_027bccc4;
			if (pTVar10[7] == null) goto LAB_027bccc0;
			go = UnityEngine_Component.get_gameObject(pTVar10[7]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(go,bVar6,method_00);
			pWVar11 = this.toggle;
			if (pWVar11 == null) goto LAB_027bccc0;
			if ((uint)pWVar11.Length < 5) goto LAB_027bccc4;
			if (pWVar11[4] == null) goto LAB_027bccc0;
			Wardraft_Match_UiButton.Show(pWVar11[4],bVar6);
		}
		pTVar10 = this.setLabel;
		if (pTVar10 != null) {
			if ((uint)pTVar10.Length < 6) {
		LAB_027bccc4:
				ThrowIndexOutOfRangeException();
			}
			pTVar17 = pTVar10[5];
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar9 != null) {
				if (bVar5) {
					pUVar12 = &pWVar9.titleColor;
					pUVar2 = &pWVar9.titleColor;
					pUVar3 = &pWVar9.titleColor;
					pUVar4 = &pWVar9.titleColor;
				}
				else {
					pUVar12 = &pWVar9.subColor;
					pUVar2 = &pWVar9.subColor;
					pUVar3 = &pWVar9.subColor;
					pUVar4 = &pWVar9.subColor;
				}
				if (pTVar17 != null) {
					(*(pTVar17.klass.vtable)._23_set_color.methodPtr) (pUVar12.r,pUVar2.g,pUVar3.b,pUVar4.a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
					return;
				}
			}
		}
		LAB_027bccc0:
		ThrowNullReferenceException();
	}

	private void SetToggle(int k, bool on, string onText, string offText, bool usable)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		TMPro_TextMeshPro_o *pTVar4;
		Wardraft_Combat_DeathScreenSettings_o *pWVar5;
		Wardraft_Match_UiButton_array *pWVar6;
		UnityEngine_Color_o *pUVar7;

		pWVar6 = this.toggle;
		if (pWVar6 != null) {
			if ((uint)pWVar6.Length <= (uint)k) {
		LAB_027be1fc:
				ThrowIndexOutOfRangeException();
			}
			if ((pWVar6[k] != null) && (pTVar4 = pWVar6[k].Label, pTVar4 != null)) {
				if (!on) {
					onText = offText;
				}
				(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,onText,(pTVar4.klass.vtable)._66_set_text.method);
				pWVar6 = this.toggle;
				if (pWVar6 != null) {
					if ((uint)pWVar6.Length <= (uint)k) goto LAB_027be1fc;
					if (pWVar6[k] != null) {
						pTVar4 = pWVar6[k].Label;
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar5 = Wardraft_Combat_DeathScreenSettings.Get();
						if (pWVar5 != null) {
							if (on) {
								pUVar7 = &pWVar5.titleColor;
								pUVar1 = &pWVar5.titleColor;
								pUVar2 = &pWVar5.titleColor;
								pUVar3 = &pWVar5.titleColor;
							}
							else {
								pUVar7 = &pWVar5.accentColor;
								pUVar1 = &pWVar5.accentColor;
								pUVar2 = &pWVar5.accentColor;
								pUVar3 = &pWVar5.accentColor;
							}
							if (pTVar4 != null) {
								(*(pTVar4.klass.vtable)._23_set_color.methodPtr) (pUVar7.r,pUVar1.g,pUVar2.b,pUVar3.a,pTVar4, (pTVar4.klass.vtable)._23_set_color.method);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void PressSetting(int button)
	{
		uint uVar1;
		char cVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *pWVar5;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar8;
		System_Single_array *pSVar9;
		System_String_array *pSVar10;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar11;
		Wardraft_Match_UiButton_array *pWVar12;
		long lVar13;
		System_Action_o *pSVar14;
		uint uVar15;
		int *piVar16;
		Wardraft_Voice_VoiceTransmitGate_o *__this_00;
		System_String_o *pSVar17;
		Photon_Voice_Unity_Recorder_o **ppPVar18;
		Wardraft_Voice_VoiceTransmitState_o *pWVar19;
		Photon_Voice_Unity_Recorder_o *pPVar20;
		ulong uVar21;
		float extraout_s0;
		float fVar22;
		float fVar23;
		float fVar24;

		if ((button & 0xfffffffcU) == 0x1004) {
			pWVar12 = this.minus;
			if (pWVar12 == null) goto LAB_027be510;
			uVar15 = (uint)pWVar12.Length;
			uVar1 = button - 0x1004;
		}
		else {
			uVar1 = button - 0x100e;
			if (3 < uVar1) {
				uVar1 = button - 0x1018;
				if (4 < uVar1) {
					return;
				}
				pWVar12 = this.toggle;
				if (pWVar12 != null) {
					if (uVar1 < (uint)pWVar12.Length) {
						if (pWVar12[uVar1] != null) {
							Wardraft_Match_UiButton.Pressed(pWVar12[uVar1]);
							switch(button) {
							case 0x1018:
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_CargoPlane_TabletSettings.musicOn = ~(uint)bVar4 & 1;
								UnityEngine_PlayerPrefs.SetInt("wd_music_on",~(uint)bVar4 & 1);
								break;
							case 0x1019:
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
								if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar1 = ~(~(uint)bVar4 & 1) & 1;
								if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Voice_VoiceSelfMute.cached = uVar1;
								UnityEngine_PlayerPrefs.SetInt("wd_self_mute",uVar1);
								UnityEngine_PlayerPrefs.Save();
								__this_00 = Wardraft_Voice_VoiceTransmitGate. _Main_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar8 = 0x0;
								bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
								if (!bVar4) {
									return;
								}
								method_01 = extraout_x1_04;
								net = Wardraft_Voice_VoiceTransmitGate.get_Network(__this_00,method_01);
								if (net != __this_00.subscribed) {
									Wardraft_Voice_VoiceTransmitGate.Subscribe(__this_00,net,pMVar8);
								}
								pWVar19 = __this_00.State;
								if ((net == null) || (net._LocalDead_k__BackingField == false)) {
									method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
									if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									bVar4 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
								}
								else {
									bVar4 = true;
								}
								if (pWVar19 != null) {
									pWVar19._Blocked_k__BackingField = bVar4;
									ppPVar18 = &__this_00.recorder;
									pPVar20 = *ppPVar18;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pPVar20,null);
									if (bVar4) {
										pPVar20 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<Recorder>__);
										__this_00.recorder = pPVar20;
										func_0x026009b8(ppPVar18,pPVar20);
									}
									pPVar20 = *ppPVar18;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pPVar20,null);
									if (bVar4) {
										return;
									}
									pPVar20 = __this_00.recorder;
									if ((pPVar20 != null) && (pWVar19 = __this_00.State, pWVar19 != null)) {
										bVar4 = pPVar20.transmitEnabled;
										cVar2 = bVar4;
										if (pWVar19.initialized == false) {
											pWVar19._Wanted_k__BackingField = bVar4;
											pWVar19.initialized = true;
										}
										else if (pWVar19.lastApplied == bVar4) {
											cVar2 = pWVar19._Wanted_k__BackingField;
										}
										else {
											pWVar19._Wanted_k__BackingField = bVar4;
										}
										if (cVar2 == '\0') {
											fVar22 = 0.0;
											pWVar19.lastApplied = false;
											if (bVar4 != false) {
												Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar20,false);
											}
										}
										else {
											bVar3 = pWVar19._Blocked_k__BackingField;
											pWVar19.lastApplied = (bool)(bVar3 ^ 1);
											if ((bVar4 != false) == (bVar3 == false)) {
												fVar22 = 0.0;
												if (bVar3 != false) goto LAB_029c1cc0;
											}
											else {
												Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar20,bVar3 == false);
												fVar22 = 0.0;
												if (bVar3 != false) goto LAB_029c1cc0;
												pPVar20 = *ppPVar18;
												if (pPVar20 == null) goto LAB_029c1c34;
											}
											fVar22 = 0.0;
											if ((pPVar20.recordingEnabled != false) && (pPVar6 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar20), pPVar6 != null)) {
												lVar13 = *(long *)pPVar6;
												uVar21 = (ulong)*(ushort *)(lVar13 + 0x12e);
												if (uVar21 != 0) {
													piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
													do {
														if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar16 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
															puVar7 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
															goto LAB_029c1cb0;
														}
														uVar21 = uVar21 - 1;
														piVar16 = piVar16 + 4;
													} while (uVar21 != 0);
												}
												puVar7 = (undefined8 *) func_0x025e35b8(pPVar6,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
												fVar22 = (float)(*(code *)*puVar7)(pPVar6,puVar7[1]);
											}
										}
		LAB_029c1cc0:
										if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Voice_VoiceActivity.LocalLevel = fVar22;
										return;
									}
								}
		LAB_029c1c34:
								ThrowNullReferenceException();
							case 0x101a:
								bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
								if (!bVar4) {
									return;
								}
								bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
								UnityEngine_PlayerPrefs.SetInt("wd_gore_on",~(uint)bVar4 & 1);
								UnityEngine_PlayerPrefs.Save();
								pSVar14 = Wardraft_Arsenal_GorePackEntitlement.Changed;
								if (pSVar14 != null) {
									(*(code *)pSVar14.invoke_impl)(pSVar14.method_code,pSVar14.method);
									return;
								}
								return;
							case 0x101b:
								if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Soundboard_Soundboard.get_HearOthers();
								UnityEngine_PlayerPrefs.SetInt("wd_sb_hear",~(uint)bVar4 & 1);
								break;
							case 0x101c:
								if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Soundboard_Soundboard.get_Owned();
								if (!bVar4) {
									return;
								}
								if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Soundboard_Soundboard.get_MineOn();
								UnityEngine_PlayerPrefs.SetInt("wd_sb_mine",~(uint)bVar4 & 1);
								break;
							default:
								return;
							}
							if (pcRam0000000005e1ac40 == (code *)0x0) {
								pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
							}
							(*pcRam0000000005e1ac40)();
							return;
						}
						goto LAB_027be510;
					}
					goto LAB_027be514;
				}
				goto LAB_027be510;
			}
			pWVar12 = this.plus;
			if (pWVar12 == null) goto LAB_027be510;
			uVar15 = (uint)pWVar12.Length;
		}
		if (uVar15 <= uVar1) {
		LAB_027be514:
			ThrowIndexOutOfRangeException();
		}
		if (pWVar12[uVar1] == null) {
		LAB_027be510:
			ThrowNullReferenceException();
		}
		Wardraft_Match_UiButton.Pressed(pWVar12[uVar1]);
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar22 = Wardraft_CargoPlane_TabletSettings.Get(uVar1);
		if ((button & 0xfffffffcU) == 0x1004) {
			fVar23 = -0.001;
			fVar24 = -1.0;
		}
		else {
			fVar23 = 0.001;
			fVar24 = 1.0;
		}
		fVar22 = ((float)(int)(fVar22 * 10.0 + fVar23) + fVar24) / 10.0;
		if (fVar22 < 0.0) {
			fVar22 = 0.0;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (fVar22 < 0.0) {
			fVar22 = 0.0;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		pSVar9 = Wardraft_CargoPlane_TabletSettings.values;
		if (pSVar9 == null) {
		LAB_027040c0:
			ThrowNullReferenceException();
		}
		if (uVar1 < (uint)pSVar9.Length) {
			pSVar9[(int)uVar1] = fVar22;
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			}
			pSVar10 = pWVar5.static_fields.Keys;
			if (pSVar10 == null) goto LAB_027040c0;
			if (uVar1 < (uint)pSVar10.Length) {
				UnityEngine_PlayerPrefs.SetFloat(pSVar10[(int)uVar1],fVar22);
				UnityEngine_PlayerPrefs.Save();
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Audio_AudioMix.get_Mixer();
				pMVar8 = extraout_x1;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
					pMVar8 = extraout_x1_00;
				}
				fVar22 = Wardraft_CargoPlane_TabletSettings.Get(uVar1,pMVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (bVar4) {
					if (uVar1 != 0) {
						return;
					}
		LAB_027041ac:
					if (pcRam0000000005e19700 == (code *)0x0) {
						pcRam0000000005e19700 = (code *)func_0x026009d0(&UNK_01186aa8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19700)(fVar22);
					return;
				}
				pMVar8 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar8);
				if (uVar1 == 0) {
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					if (pWVar11.haveMaster == false) goto LAB_027041ac;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar23 = pWVar11.masterBase;
					if (fVar22 <= 0.0001) {
						fVar22 = -80.0;
					}
					else {
						fVar22 = (float)func_0x05699bb0(fVar22);
						fVar22 = fVar22 * 20.0;
					}
					if (x != null) {
						fVar23 = fVar23 + fVar22;
						pSVar17 = "WD_Master";
						if (fVar23 <= -80.0) {
							fVar23 = -80.0;
						}
						goto LAB_02704460;
					}
				}
				else {
					if (uVar1 != 2) {
						if (uVar1 != 1) {
							return;
						}
						fVar23 = (float)func_0x05699bb0(fVar22);
						fVar23 = fVar23 * 20.0;
						uVar21 = 0;
						if (fVar22 <= 0.0001) {
							fVar23 = -80.0;
						}
						do {
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
							if (pWVar11.SfxParams == null) goto LAB_02704480;
							if ((long)(int)pWVar11.SfxParams.Length <= (long)uVar21) {
								return;
							}
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
							}
							pSVar9 = pWVar11.sfxBase;
							if (pSVar9 == null) goto LAB_02704480;
							if ((uint)pSVar9.Length <= uVar21) goto LAB_02704484;
							if ((uint)ABS(pSVar9[uVar21]) < 0x7f800001) {
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
								}
								pSVar10 = pWVar11.SfxParams;
								if (pSVar10 == null) goto LAB_02704480;
								if ((uint)pSVar10.Length <= uVar21) {
		LAB_02704484:
									ThrowIndexOutOfRangeException();
								}
								pSVar9 = pWVar11.sfxBase;
								if (pSVar9 == null) goto LAB_02704480;
								if ((uint)pSVar9.Length <= uVar21) goto LAB_02704484;
								pSVar17 = pSVar10[uVar21];
								fVar24 = pSVar9[uVar21];
								fVar22 = 1.0;
								if (uVar21 != 2) {
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
									}
									fVar22 = pWVar11.loadGate;
								}
								pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									pWVar5 = func_0x02600b6c();
								}
								fVar22 = Wardraft_CargoPlane_TabletSettings.Gated(fVar24 + fVar23,fVar22,pWVar5);
								if (x == null) goto LAB_02704480;
								UnityEngine_Audio_AudioMixer.SetFloat(x,pSVar17,fVar22);
							}
							uVar21 = uVar21 + 1;
						} while( true );
					}
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					if (0x7f800000 < (uint)ABS(pWVar11.voiceBase)) {
						return;
					}
					pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
						pWVar11 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar23 = pWVar11.voiceBase;
					if (fVar22 <= 0.0001) {
						fVar22 = -80.0;
					}
					else {
						pWVar5 = func_0x05699bb0(fVar22);
						fVar22 = extraout_s0 * 20.0;
					}
					fVar23 = Wardraft_CargoPlane_TabletSettings.Gated(fVar23 + fVar22,pWVar11.loadGate,pWVar5);
					pSVar17 = "WD_Voice";
					if (x != null) {
		LAB_02704460:
						if (pcRam0000000005e198f8 == (code *)0x0) {
							pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
						}
						(*pcRam0000000005e198f8)(fVar23,x,pSVar17);
						return;
					}
				}
		LAB_02704480:
				ThrowNullReferenceException();
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private UiButton SettingsButtonOf(int button)
	{
		uint uVar1;
		Wardraft_Match_UiButton_array *pWVar2;
		uint uVar3;

		if ((uint)button >> 2 == 0x401) {
			pWVar2 = this.minus;
			if (pWVar2 == null) {
		LAB_027be594:
				ThrowNullReferenceException();
			}
			uVar3 = (uint)pWVar2.Length;
			uVar1 = button - 0x1004;
		}
		else {
			uVar1 = button - 0x100e;
			if (uVar1 < 4) {
				pWVar2 = this.plus;
			}
			else {
				uVar1 = button - 0x1018;
				if (4 < uVar1) {
					return 0x0;
				}
				pWVar2 = this.toggle;
			}
			if (pWVar2 == null) goto LAB_027be594;
			uVar3 = (uint)pWVar2.Length;
		}
		if (uVar1 < uVar3) {
			return pWVar2[uVar1];
		}
		ThrowIndexOutOfRangeException();
	}

	private void RefreshVoice()
	{
		uint uVar1;
		int actor;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Object_o *y;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		System_Int32_array *pSVar5;
		UnityEngine_MeshFilter_array *pUVar6;
		UnityEngine_GameObject_array *pUVar7;
		uint uVar8;
		float fVar9;

		fVar9 = UnityEngine_Time.get_unscaledTime();
		if (this.nextVoice <= fVar9) {
			fVar9 = UnityEngine_Time.get_unscaledTime();
			this.nextVoice = fVar9 + 0.14;
			if (0 < this.rows) {
				uVar8 = 0;
				do {
					pSVar5 = this.rowActor;
					if (pSVar5 == null) goto LAB_027bd044;
					if ((uint)pSVar5.Length <= uVar8) goto LAB_027bd048;
					uVar1 = this.selfRow;
					actor = pSVar5[(int)uVar8];
					pUVar6 = this.speaker;
					if (pUVar6 == null) goto LAB_027bd044;
					if ((uint)pUVar6.Length <= uVar8) goto LAB_027bd048;
					if (pUVar6[(int)uVar8] == null) goto LAB_027bd044;
					pUVar4 = UnityEngine_Component.get_gameObject(pUVar6[(int)uVar8]);
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
					}
					Wardraft_Match_Leaderboard.SetActive(pUVar4,0 < actor || uVar8 == uVar1,in_x2);
					if (actor < 1 && uVar8 != uVar1) {
						pUVar7 = this.waves;
						if (pUVar7 == null) goto LAB_027bd044;
						if ((uint)pUVar7.Length <= uVar8) goto LAB_027bd048;
						pUVar4 = pUVar7[(int)uVar8];
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Match_Leaderboard.SetActive(pUVar4,false,in_x2);
						pUVar7 = this.muteX;
						if (pUVar7 == null) goto LAB_027bd044;
						if ((uint)pUVar7.Length <= uVar8) goto LAB_027bd048;
						bVar2 = false;
					}
					else {
						if (uVar8 == uVar1) {
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if (bVar2) goto LAB_027bce48;
		LAB_027bcec4:
							if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (uVar8 == uVar1) {
								fVar9 = Wardraft_Voice_VoiceActivity.LocalLevel;
							}
							else {
								fVar9 = Wardraft_Voice_VoiceActivity.Level(actor);
							}
							bVar2 = false;
						}
						else {
							method_00 = extraout_x1;
							if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_00;
							}
							bVar2 = Wardraft_Match_Leaderboard.IsMuted(actor,method_00);
							if (!bVar2) goto LAB_027bcec4;
		LAB_027bce48:
							fVar9 = 0.0;
							bVar2 = true;
						}
						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						y =  Wardraft_Match_MatchUi.Speaker(0.012 < fVar9);
						pUVar6 = this.speaker;
						if (pUVar6 == null) goto LAB_027bd044;
						if ((uint)pUVar6.Length <= uVar8) goto LAB_027bd048;
						if (pUVar6[(int)uVar8] == null) {
		LAB_027bd044:
							ThrowNullReferenceException();
						}
						x =  UnityEngine_MeshFilter.get_sharedMesh(pUVar6[(int)uVar8]);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						in_x2 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(x,y);
						if (bVar3) {
							pUVar6 = this.speaker;
							if (pUVar6 == null) goto LAB_027bd044;
							if ((uint)pUVar6.Length <= uVar8) goto LAB_027bd048;
							if (pUVar6[(int)uVar8] == null) goto LAB_027bd044;
							in_x2 = 0x0;
							UnityEngine_MeshFilter.set_sharedMesh(pUVar6[(int)uVar8],y);
						}
						pUVar7 = this.waves;
						if (pUVar7 == null) goto LAB_027bd044;
						if ((uint)pUVar7.Length <= uVar8) {
		LAB_027bd048:
							ThrowIndexOutOfRangeException();
						}
						pUVar4 = pUVar7[(int)uVar8];
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Match_Leaderboard.SetActive(pUVar4,0.012 < fVar9,in_x2);
						pUVar7 = this.muteX;
						if (pUVar7 == null) goto LAB_027bd044;
						if ((uint)pUVar7.Length <= uVar8) goto LAB_027bd048;
					}
					Wardraft_Match_Leaderboard.SetActive(pUVar7[(int)uVar8],bVar2,in_x2);
					uVar8 = uVar8 + 1;
				} while ((int)uVar8 < this.rows);
			}
		}
		return;
	}

	private void LateUpdate()
	{
		ulong uVar1;
		Wardraft_Match_UiButton_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		uint uVar5;
		long lVar6;
		int iVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		if (this.open == false) {
			return;
		}
		if (this.settingsBtn != null) {
			Wardraft_Match_UiButton.SetHover(this.settingsBtn,this.hovered == 4000);
			if (this.settingsBtn != null) {
				Wardraft_Match_UiButton.Tick(this.settingsBtn);
				if (this.settingsPage == false) {
					if (0 < this.rows) {
						uVar5 = 0;
						iVar7 = 1;
						do {
							pWVar4 = this.mute;
							if (pWVar4 == null) goto LAB_027be918;
							if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
							if (pWVar4[(int)uVar5] == null) goto LAB_027be918;
							Wardraft_Match_UiButton.SetHover(pWVar4[(int)uVar5],iVar7 + -1 == this.hovered);
							pWVar4 = this.mute;
							if (pWVar4 == null) goto LAB_027be918;
							if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
							if (pWVar4[(int)uVar5] == null) goto LAB_027be918;
							Wardraft_Match_UiButton.Tick(pWVar4[(int)uVar5]);
							pWVar4 = this.report;
							if (pWVar4 == null) goto LAB_027be918;
							if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
							if (pWVar4[(int)uVar5] == null) goto LAB_027be918;
							Wardraft_Match_UiButton.SetHover(pWVar4[(int)uVar5],iVar7 == this.hovered);
							pWVar4 = this.report;
							if (pWVar4 == null) goto LAB_027be918;
							if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
							if (pWVar4[(int)uVar5] == null) goto LAB_027be918;
							Wardraft_Match_UiButton.Tick(pWVar4[(int)uVar5]);
							pWVar4 = this.handoff;
							if (pWVar4 == null) goto LAB_027be918;
							if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
							pWVar2 = pWVar4[(int)uVar5];
							if (pWVar2 == null) goto LAB_027be918;
							if (pWVar2.On != false) {
								Wardraft_Match_UiButton.SetHover(pWVar2,uVar5 + 2000 == this.hovered);
								pWVar4 = this.handoff;
								if (pWVar4 == null) goto LAB_027be918;
								if ((uint)pWVar4.Length <= uVar5) goto LAB_027be91c;
								if (pWVar4[(int)uVar5] == null) goto LAB_027be918;
								Wardraft_Match_UiButton.Tick(pWVar4[(int)uVar5]);
							}
							uVar5 = uVar5 + 1;
							iVar7 = iVar7 + 2;
						} while ((int)uVar5 < this.rows);
					}
					if (this.selfMute == null) goto LAB_027be918;
					Wardraft_Match_UiButton.SetHover(this.selfMute,this.hovered == 1000);
					if (this.selfMute == null) goto LAB_027be918;
					Wardraft_Match_UiButton.Tick(this.selfMute);
				}
				else {
					lVar6 = 4;
					do {
						pWVar4 = this.toggle;
						if (pWVar4 == null) goto LAB_027be918;
						if ((ulong)(uint)pWVar4.Length <= lVar6 - 4U) goto LAB_027be91c;
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.SetHover(pWVar4[lVar6 + -4],lVar6 + 0x1014U == (ulong)(uint)this.hovered);
						pWVar4 = this.toggle;
						if (pWVar4 == null) goto LAB_027be918;
						uVar1 = lVar6 - 4;
						if ((uint)pWVar4.Length <= uVar1) goto LAB_027be91c;
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.Tick(pWVar4[lVar6 + -4]);
						lVar6 = lVar6 + 1;
					} while (uVar1 != 4);
					lVar6 = 4;
					do {
						pWVar4 = this.minus;
						if (pWVar4 == null) goto LAB_027be918;
						if ((ulong)(uint)pWVar4.Length <= lVar6 - 4U) {
		LAB_027be91c:
							ThrowIndexOutOfRangeException();
						}
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.SetHover(pWVar4[lVar6 + -4],lVar6 + 0x1000U == (ulong)(uint)this.hovered);
						pWVar4 = this.minus;
						if (pWVar4 == null) goto LAB_027be918;
						if ((ulong)(uint)pWVar4.Length <= lVar6 - 4U) goto LAB_027be91c;
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.Tick(pWVar4[lVar6 + -4]);
						pWVar4 = this.plus;
						if (pWVar4 == null) goto LAB_027be918;
						if ((ulong)(uint)pWVar4.Length <= lVar6 - 4U) goto LAB_027be91c;
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.SetHover(pWVar4[lVar6 + -4],lVar6 + 0x100aU == (ulong)(uint)this.hovered);
						pWVar4 = this.plus;
						if (pWVar4 == null) goto LAB_027be918;
						uVar1 = lVar6 - 4;
						if ((uint)pWVar4.Length <= uVar1) goto LAB_027be91c;
						if (pWVar4[lVar6 + -4] == null) goto LAB_027be918;
						Wardraft_Match_UiButton.Tick(pWVar4[lVar6 + -4]);
						lVar6 = lVar6 + 1;
					} while (uVar1 != 3);
				}
				pWVar2 = this.leave;
				if (pWVar2 == null) {
					return;
				}
				if (pWVar2.On == false) {
					return;
				}
				Wardraft_Match_UiButton.SetHover(pWVar2,this.hovered == 0x3e9);
				pWVar2 = this.leave;
				if (pWVar2 != null) {
					fVar8 = UnityEngine_Time.get_unscaledTime();
					fVar9 = pWVar2.pressedAt;
					fVar10 = 1.0;
					fVar8 = (fVar8 - fVar9) / 0.16;
					if ((0.0 <= fVar8) && (fVar8 < 1.0)) {
						fVar8 = (float)func_0x05699af0(fVar8 * -3.1415927);
						fVar9 = 0.06;
						fVar8 = fVar8 * 0.06;
						fVar10 = fVar8 + 1.0;
					}
					if (pWVar2.Root != null) {
						UVar11 = UnityEngine_Transform.get_localScale(pWVar2.Root);
						fVar9 = UVar11.y;
						fVar8 = UVar11.x;
						if (fVar8 == fVar10) {
							return;
						}
						pUVar3 = pWVar2.Root;
						if (pUVar3 != null) {
							if (pcRam0000000005e1b368 == (code *)0x0) {
								pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b368)(pUVar3,&stack0xffffffffffffffd0);
							return;
						}
					}
					ThrowNullReferenceException(fVar8,fVar9);
				}
			}
		}
		LAB_027be918:
		ThrowNullReferenceException();
	}

	private void RefreshTimer()
	{
		uint uVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		UnityEngine_Color_o *pUVar4;
		bool bVar5;
		int iVar6;
		System_String_o *pSVar7;
		Wardraft_Combat_DeathScreenSettings_o *pWVar8;
		Wardraft_Match_DeathmatchSettings_o *pWVar9;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		code *UNRECOVERED_JUMPTABLE;
		System_String_o **ppSVar11;
		TMPro_TextMeshPro_c *pTVar12;
		UnityEngine_Color_o *pUVar13;
		Wardraft_Match_MatchDirector_o *__this_00;
		byte bVar14;
		uint uVar15;
		TMPro_TextMeshPro_o *pTVar16;
		uint uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;

		bVar5 = this.planeMode;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			if (bVar5 != false) goto LAB_027bb9c8;
		LAB_027bb9e4:
			pSVar7 = Wardraft_CargoPlane_Destinations.CurrentPubCode;
		}
		else {
			if (bVar5 == false) goto LAB_027bb9e4;
		LAB_027bb9c8:
			pSVar7 = Wardraft_CargoPlane_Destinations.get_PlanePubCode();
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
		if (this.planeMode == false) {
			bVar14 = 1;
			if (iVar6 == 2) {
				bVar14 = 2;
			}
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar14 = Wardraft_CargoPlane_Destinations.PubTargetMode;
		}
		if (this.settingsPage == false) {
			bVar5 = System_String.IsNullOrEmpty(pSVar7);
			if (bVar5) {
				if (this.planeMode == false) {
					ppSVar11 = &"LEADERBOARD";
				}
				else {
					ppSVar11 = &"PLANE";
				}
				goto LAB_027bba54;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Destinations.PubLabel(pSVar7,bVar14);
		}
		else {
			ppSVar11 = &"SETTINGS";
		LAB_027bba54:
			pSVar7 = *ppSVar11;
		}
		pTVar16 = this.title;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pTVar16,null);
		if ((bVar5) && (pSVar7 != this.shownTitle)) {
			this.shownTitle = pSVar7;
			func_0x026009b8(&this.shownTitle,pSVar7);
			if (this.title == null) goto LAB_027bc028;
			TMPro_TMP_Text.SetText(this.title,pSVar7,true);
		}
		if (this.planeMode == false) {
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
			bVar5 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar5) {
				return;
			}
			if (__this_00 == null) goto LAB_027bc028;
			bVar14 = __this_00._Phase_k__BackingField;
			if (bVar14 == 0) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_Match_MatchDirector.get_PubDraftZone();
				if (!bVar5) goto LAB_027bbccc;
				bVar5 = __this_00._PhaseEndMs_k__BackingField != 0;
			}
			else {
		LAB_027bbccc:
				bVar5 = false;
			}
			uVar15 = (uint)bVar14;
			uVar17 = 0xffffffff;
			if ((uVar15 != 4) && (bVar14 != 0 || bVar5)) {
				fVar18 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_00);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar17 = 0x80000000;
				if ((float)(int)fVar18 != INFINITY) {
					uVar17 = (int)fVar18;
				}
			}
			if (bVar5) {
				iVar6 = Wardraft_Match_MatchDirector.get_ConnectedCount(__this_00);
				uVar17 = uVar17 + iVar6 * 1000;
			}
			if ((uVar17 == this.shownTimer) && (uVar15 == this.shownTimerPhase)) {
				return;
			}
			this.shownTimer = uVar17;
			this.shownTimerPhase = bVar14;
			if (3 < uVar15 - 1) {
				if (!bVar5) {
					pTVar16 = this.timer;
					if (pTVar16 == null) goto LAB_027bc028;
					ppSVar11 = &"WAITING FOR PLAYERS";
					goto code_r0x027bc01c;
				}
				fVar18 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_00);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pTVar16 = this.timer;
				uVar17 = 0x80000000;
				if ((float)(int)fVar18 != INFINITY) {
					uVar17 = (int)fVar18;
				}
				iVar6 = Wardraft_Match_MatchDirector.get_ConnectedCount(__this_00);
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
				}
				if (pTVar16 == null) goto LAB_027bc028;
				uVar17 = uVar17 & ((int)uVar17 >> 0x1f ^ 0xffffffffU);
				TMPro_TMP_Text.SetText(pTVar16,"WAITING FOR PLAYERS {0}/{1}  -  {2}:{3:00}",(float)iVar6, (float)Wardraft_Match_MatchDirector.Capacity, (float)(uVar17 / 0x3c),(float)(uVar17 % 0x3c));
				goto LAB_027bbb50;
			}
			uVar1 = uVar17 & ((int)uVar17 >> 0x1f ^ 0xffffffffU);
			switch(uVar15) {
			case 1:
				if (this.timer == null) goto LAB_027bc028;
				TMPro_TMP_Text.SetText(this.timer,"MATCH STARTS IN  {0}:{1:00}",(float)(uVar1 / 0x3c), (float)(uVar1 % 0x3c));
				pTVar16 = this.timer;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_Combat_DeathScreenSettings.Get();
				if ((pWVar8 == null) || (pTVar16 == null)) goto LAB_027bc028;
				fVar21 = (pWVar8.titleColor).a;
				pTVar12 = pTVar16.klass;
				fVar20 = (pWVar8.titleColor).b;
				fVar19 = (pWVar8.titleColor).g;
				fVar18 = (pWVar8.titleColor).r;
				break;
			case 2:
				if (this.timer == null) goto LAB_027bc028;
				TMPro_TMP_Text.SetText(this.timer,"TIME LEFT  {0}:{1:00}",(float)(uVar1 / 0x3c), (float)(uVar1 % 0x3c));
				pTVar16 = this.timer;
				pWVar9 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar9 == null) goto LAB_027bc028;
				iVar6 = pWVar9.finalCountdown;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
				}
				pWVar8 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar8 == null) goto LAB_027bc028;
				if (iVar6 < (int)uVar17) {
					pUVar13 = &pWVar8.titleColor;
					pUVar2 = &pWVar8.titleColor;
					pUVar3 = &pWVar8.titleColor;
					pUVar4 = &pWVar8.titleColor;
				}
				else {
					pUVar13 = &pWVar8.accentColor;
					pUVar2 = &pWVar8.accentColor;
					pUVar3 = &pWVar8.accentColor;
					pUVar4 = &pWVar8.accentColor;
				}
				if (pTVar16 == null) goto LAB_027bc028;
				fVar21 = pUVar4.a;
				fVar20 = pUVar3.b;
				fVar19 = pUVar2.g;
				fVar18 = pUVar13.r;
				UNRECOVERED_JUMPTABLE = (pTVar16.klass.vtable)._23_set_color.methodPtr;
				pMVar10 = (pTVar16.klass.vtable)._23_set_color.method;
				goto code_r0x027bbb98;
			case 3:
				if (this.timer == null) goto LAB_027bc028;
				TMPro_TMP_Text.SetText(this.timer,"MATCH OVER  -  RESULTS IN  {0}",(float)(int)uVar1);
				goto LAB_027bbb50;
			case 4:
				pTVar16 = this.timer;
				if (pTVar16 == null) goto LAB_027bc028;
				ppSVar11 = &"MATCH RESULTS";
		code_r0x027bc01c:
				pSVar7 = *ppSVar11;
				goto LAB_027bbb48;
			}
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Destinations.get_PlaneLabel();
			if (pSVar7 == this.shownLabel) {
				return;
			}
			this.shownLabel = pSVar7;
			func_0x026009b8(&this.shownLabel,pSVar7);
			if (this.timer == null) goto LAB_027bc028;
			TMPro_TMP_Text.set_enableAutoSizing(this.timer,true);
			pTVar16 = this.timer;
			if (pTVar16 == null) goto LAB_027bc028;
			TMPro_TMP_Text.set_fontSizeMin(pTVar16,*(float *)&(pTVar16.m_FontWeightStack).field_0x1c * 0.5);
			if (this.timer == null) goto LAB_027bc028;
			TMPro_TMP_Text.set_overflowMode(this.timer,1);
			pTVar16 = this.timer;
			if (pTVar16 == null) goto LAB_027bc028;
		LAB_027bbb48:
			TMPro_TMP_Text.SetText(pTVar16,pSVar7,true);
		LAB_027bbb50:
			pTVar16 = this.timer;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar8 == null) || (pTVar16 == null)) {
		LAB_027bc028:
				ThrowNullReferenceException();
			}
			fVar21 = (pWVar8.subColor).a;
			pTVar12 = pTVar16.klass;
			fVar20 = (pWVar8.subColor).b;
			fVar19 = (pWVar8.subColor).g;
			fVar18 = (pWVar8.subColor).r;
		}
		UNRECOVERED_JUMPTABLE = (pTVar12.vtable)._23_set_color.methodPtr;
		pMVar10 = (pTVar12.vtable)._23_set_color.method;
		code_r0x027bbb98:
		(*UNRECOVERED_JUMPTABLE)(fVar18,fVar19,fVar20,fVar21,pTVar16,pMVar10);
		return;
	}

	public bool get_LaserVisible()
	{
		return this.open;
	}

	[CompilerGenerated]
	public static bool get_PlaneBoardOpen()
	{
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_Leaderboard._PlaneBoardOpen_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PlaneBoardOpen(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo,method);
		}
		Wardraft_Match_Leaderboard._PlaneBoardOpen_k__BackingField = value;
		return;
	}

	public void LaserHover(int button)
	{
		this.hovered = button;
		return;
	}

	public bool get_LaserSelfGated()
	{
		return this.planeMode;
	}

	public bool LaserIsBack(int button)
	{
		return false;
	}

	public bool LaserButtonPoint(int button, out Vector3 world)
	{
		Wardraft_Match_UiButton_o *pWVar1;
		ulong uVar2;
		int iVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		UnityEngine_Vector3_o UVar5;

		world.z = 0.0;
		world.x = 0.0;
		world.y = 0.0;
		if (button == 4000) {
			pWVar1 = this.settingsBtn;
			if (pWVar1 == null) {
				return false;
			}
		}
		else if (this.settingsPage == false) {
			if (button == 0x3e9) {
		LAB_027bea54:
				pWVar1 = this.leave;
				if (pWVar1 == null) {
					return false;
				}
			}
			else {
				if (button == 1000) {
					pWVar1 = this.selfMute;
					if (pWVar1 == null) {
						return false;
					}
					goto LAB_027bea5c;
				}
				uVar2 = (ulong)(button - 2000U);
				if (button < 2000) {
					if (button < 0) {
						return false;
					}
					iVar3 = this.rows;
		LAB_027beac8:
					uVar2 = (ulong)((uint)button >> 1);
					if (iVar3 <= (int)((uint)button >> 1)) {
						return false;
					}
					if ((button & 1U) == 0) {
						pWVar4 = this.mute;
					}
					else {
						pWVar4 = this.report;
					}
				}
				else {
					iVar3 = this.rows;
					if (iVar3 <= (int)(button - 2000U)) goto LAB_027beac8;
					pWVar4 = this.handoff;
				}
				if (pWVar4 == null) goto LAB_027beaf8;
				pWVar1 = pWVar4[uVar2];
				if (pWVar1 == null) {
					return false;
				}
			}
		}
		else {
			if (button == 0x3e9) goto LAB_027bea54;
			pWVar1 = Wardraft_Match_Leaderboard.SettingsButtonOf(this,button,world);
			if (pWVar1 == null) {
				return false;
			}
		}
		LAB_027bea5c:
		if (pWVar1.On == false) {
			return false;
		}
		if (pWVar1.Root != null) {
			UVar5 = UnityEngine_Transform.get_position(pWVar1.Root);
			world.x = UVar5.x;
			world.y = UVar5.y;
			world.z = UVar5.z;
			return true;
		}
		LAB_027beaf8:
		ThrowNullReferenceException();
	}

	public bool LaserRaycast(Ray ray, out Vector3 point, out int button)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Match_UiButton_o *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Match_UiButton_array *pWVar5;
		uint uVar6;
		int iVar7;
		ulong uVar8;
		int iVar9;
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
		UnityEngine_Vector3_o UVar20;

		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		*button = -1;
		if (this.open == false) {
			return false;
		}
		if (this.root != null) {
			UVar20 = UnityEngine_Transform.get_forward(this.root);
			fVar15 = UVar20.z;
			fVar17 = UVar20.y;
			fVar16 = UVar20.x;
			if (this.root != null) {
				UVar20 = UnityEngine_Transform.get_position(this.root);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar10 = SQRT(fVar15 * fVar15 + fVar16 * fVar16 + fVar17 * fVar17);
				if (fVar10 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = (pUVar4.zeroVector).x;
					fVar17 = (pUVar4.zeroVector).y;
					fVar10 = (pUVar4.zeroVector).z;
				}
				else {
					fVar16 = -fVar16 / fVar10;
					fVar17 = -fVar17 / fVar10;
					fVar10 = -fVar15 / fVar10;
				}
				fVar18 = (ray.m_Origin).z;
				fVar19 = (ray.m_Origin).x;
				fVar14 = (ray.m_Origin).y;
				fVar15 = fVar10 * (ray.m_Direction).z + fVar16 * (ray.m_Direction).x + fVar17 * (ray.m_Direction).y;
				fVar12 = ABS(fVar15);
				if (fVar12 <= 0.0) {
					fVar12 = 0.0;
				}
				fVar13 = UnityEngine_Mathf.Epsilon * 8.0;
				fVar11 = fVar12 * 1e-06;
				if (fVar12 * 1e-06 <= fVar13) {
					fVar11 = fVar13;
				}
				if ((ABS(0.0 - fVar15) < fVar11) || (fVar15 = ((UVar20.z * fVar10 + UVar20.x * fVar16 + UVar20.y * fVar17) - (fVar10 * fVar18 + fVar16 * fVar19 + fVar17 * fVar14)) / fVar15, fVar15 <= 0.0))
				{
					return false;
				}
				UVar20 = UnityEngine_Ray.GetPoint(ray,fVar15);
				point.x = UVar20.x;
				point.y = UVar20.y;
				point.z = UVar20.z;
				if (this.root != null) {
					UVar20 = UnityEngine_Transform.InverseTransformPoint(this.root,UVar20);
					if (0.3 < ABS(UVar20.x)) {
						return false;
					}
					if (this.height * 0.5 < ABS(UVar20.y)) {
						return false;
					}
					pWVar3 = this.settingsBtn;
					if (pWVar3 != null) {
						if ((pWVar3.On == false) || (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), !bVar2)) {
							pWVar3 = this.leave;
							if ((pWVar3 == null) || ((pWVar3.On == false || (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), !bVar2)))) {
								if (this.settingsPage == false) {
									pWVar3 = this.selfMute;
									if (pWVar3 != null) {
										if ((pWVar3.On != false) && (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), bVar2)) {
											iVar9 = 1000;
											goto LAB_027bf018;
										}
										if (this.rows < 1) {
											return true;
										}
										iVar7 = 1;
										iVar9 = 2000;
										while (pWVar5 = this.handoff, pWVar5 != null) {
											uVar6 = iVar9 - 2000;
											if ((uint)pWVar5.Length <= uVar6) {
		LAB_027bf030:
												ThrowIndexOutOfRangeException();
											}
											pWVar3 = pWVar5[(int)uVar6];
											if (pWVar3 == null) break;
											if ((pWVar3.On != false) && (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), bVar2)) {
		LAB_027bf004:
												*button = iVar9;
												return true;
											}
											pWVar5 = this.mute;
											if (pWVar5 == null) break;
											if ((uint)pWVar5.Length <= uVar6) goto LAB_027bf030;
											if (pWVar5[(int)uVar6] == null) break;
											bVar2 = Wardraft_Match_UiButton.Contains(pWVar5[(int)uVar6],UVar20);
											if (bVar2) {
												iVar9 = iVar7 + -1;
												goto LAB_027bf018;
											}
											pWVar5 = this.report;
											if (pWVar5 == null) break;
											if ((uint)pWVar5.Length <= uVar6) goto LAB_027bf030;
											if (pWVar5[(int)uVar6] == null) break;
											bVar2 = Wardraft_Match_UiButton.Contains(pWVar5[(int)uVar6],UVar20);
											if (bVar2) {
												*button = iVar7;
												return true;
											}
											iVar1 = iVar9 + -1999;
											iVar7 = iVar7 + 2;
											iVar9 = iVar9 + 1;
											if (this.rows <= iVar1) {
												return true;
											}
										}
									}
								}
								else {
									uVar8 = 0;
									do {
										if (-1 < *button) break;
										pWVar5 = this.toggle;
										if (pWVar5 == null) goto LAB_027bf02c;
										if ((uint)pWVar5.Length <= uVar8) goto LAB_027bf030;
										pWVar3 = pWVar5[uVar8];
										if (pWVar3 == null) goto LAB_027bf02c;
										if ((pWVar3.On != false) && (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), bVar2)) {
											*button = (int)uVar8 + 0x1018;
										}
										uVar8 = uVar8 + 1;
									} while (uVar8 != 5);
									uVar6 = 0;
									iVar9 = 0x100e;
									while (pWVar5 = this.minus, pWVar5 != null) {
										if ((uint)pWVar5.Length <= uVar6) goto LAB_027bf030;
										pWVar3 = pWVar5[(int)uVar6];
										if (pWVar3 == null) break;
										if ((pWVar3.On != false) && (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), bVar2)) {
											iVar9 = iVar9 + -10;
											goto LAB_027bf018;
										}
										pWVar5 = this.plus;
										if (pWVar5 == null) break;
										if ((uint)pWVar5.Length <= uVar6) goto LAB_027bf030;
										pWVar3 = pWVar5[(int)uVar6];
										if (pWVar3 == null) break;
										if ((pWVar3.On != false) && (bVar2 = Wardraft_Match_UiButton.Contains(pWVar3,UVar20), bVar2)) goto LAB_027bf004;
										uVar6 = uVar6 + 1;
										iVar9 = iVar9 + 1;
										if (uVar6 == 4) {
											return true;
										}
									}
								}
								goto LAB_027bf02c;
							}
							iVar9 = 0x3e9;
						}
						else {
							iVar9 = 4000;
						}
		LAB_027bf018:
						*button = iVar9;
						return true;
					}
				}
			}
		}
		LAB_027bf02c:
		ThrowNullReferenceException();
	}

	public void LaserPress(int button)
	{
		float *pfVar1;
		void **ppvVar2;
		System_String_o **ppSVar3;
		undefined1 uVar4;
		ushort uVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		UnityEngine_Color_o *pUVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		uint uVar12;
		int iVar13;
		int iVar14;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *pWVar15;
		UnityEngine_GameObject_o *pUVar16;
		TMPro_TextMeshPro_o *pTVar17;
		Wardraft_CargoPlane_Party_c *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *ranked;
		VirtualInvokeData *pVVar18;
		long *plVar19;
		undefined8 *puVar20;
		Il2CppClass *pIVar21;
		System_Text_StringBuilder_o *pSVar22;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar23;
		Wardraft_Match_UiButton_o *pWVar24;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_01;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar25;
		System_Collections_IEnumerator_o *pSVar26;
		Wardraft_CargoPlane_Destinations_c *pWVar27;
		ulong uVar28;
		undefined8 uVar29;
		undefined8 uVar30;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_08;
		Il2CppClass *uid;
		MethodInfo *pMVar31;
		MethodInfo *in_x3;
		int iVar32;
		MethodInfo *in_x5;
		MethodInfo *in_x6;
		System_Single_array *pSVar33;
		System_String_array *pSVar34;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar35;
		TMPro_TextMeshPro_array *pTVar36;
		System_Collections_Generic_HashSet_int__o *pSVar37;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar38;
		UnityEngine_MeshFilter_array *pUVar39;
		UnityEngine_GameObject_array *pUVar40;
		UnityEngine_Color_o *pUVar41;
		System_Int32_array *pSVar42;
		Wardraft_Match_UiButton_array *pWVar43;
		System_Action_o *pSVar44;
		ulong uVar45;
		System_Func_string__int__o *pSVar46;
		int *piVar47;
		Wardraft_Voice_VoiceTransmitGate_o *__this_01;
		System_String_o *pSVar48;
		UnityEngine_Transform_o *__this_02;
		Photon_Voice_Unity_Recorder_o **ppPVar49;
		Wardraft_CargoPlane_PlaneFlow_o *__this_03;
		uint uVar50;
		Wardraft_Match_MatchDirector_o *x_00;
		System_Collections_Generic_List_PartyMember__o *__this_04;
		Wardraft_Voice_VoiceTransmitState_o *pWVar51;
		Photon_Voice_Unity_Recorder_o *pPVar52;
		Wardraft_Maps_MapDefinition_o *pWVar53;
		long lVar54;
		uint uVar55;
		float fVar56;
		float extraout_s0;
		float fVar57;
		double dVar58;
		Il2CppObject *pIVar59;
		float fVar60;
		Il2CppObject *pIVar61;
		double dVar62;
		UnityEngine_Vector3_o UVar63;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;

		if (button != 4000) {
			if (button == 0x3e9) {
				if (this.leave == null) {
					return;
				}
				if (this.leave.On == false) {
					return;
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (bVar11) {
					return;
				}
				if (this.leave == null) goto LAB_027bd440;
				Wardraft_Match_UiButton.Pressed(this.leave);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Match] LEAVE MATCH pressed: back to the plane.");
				Wardraft_Match_Leaderboard.Close(this,method_03);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar27 = func_0x02600b6c();
				}
				iVar14 = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar27);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_03 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar31 = 0x0;
				bVar11 = UnityEngine_Object.op_Equality(__this_03,null);
				if (bVar11) {
					return;
				}
				if (__this_03 == null) {
		LAB_02cc02d4:
					ThrowNullReferenceException();
				}
				if (__this_03.travelling != false) {
					return;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar27 = func_0x02600b6c();
					}
					iVar13 = Wardraft_CargoPlane_Destinations.get_Current(pWVar27);
					if ((iVar14 != 3) && (iVar13 == iVar14)) {
						return;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar27 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar27 = func_0x02600b6c();
					}
					bVar11 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar27);
					if (bVar11) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((iVar14 != 2) && (iVar14 != 4)) {
							pWVar53 = Wardraft_Maps_MapState._Current_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar31 = 0x0;
							bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
							if (bVar11) {
								pWVar53 = Wardraft_Maps_MapState._Current_k__BackingField;
								if (pWVar53 == null) goto LAB_02cc02d4;
								if ((pWVar53.noDamage != false) && (__this_03.waitingForPlace == false)) {
									pSVar26 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_03,iVar14,false,in_x3);
									goto LAB_02cc02a4;
								}
							}
						}
					}
				}
				pSVar26 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_03,iVar14,pMVar31);
		LAB_02cc02a4:
				if (pSVar26 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar29 = func_0x02600c80();
					uVar30 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar29,uVar30,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar28 = (*pcRam0000000005e1aed0)(__this_03);
					if ((uVar28 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(__this_03,pSVar26);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar29 = func_0x02600c80();
					uVar30 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar29,uVar30,0);
				}
				uVar30 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar29,uVar30);
			}
			if (this.settingsPage == false) {
				uVar50 = button - 2000;
				if (button < 2000) {
					if (button == 1000) {
						if (this.selfMute == null) goto LAB_027bd440;
						Wardraft_Match_UiButton.Pressed(this.selfMute);
						if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
						Wardraft_Voice_VoiceSelfMute.set_Muted((bool)(~bVar11 & 1));
						goto LAB_027bd218;
					}
					if (button < -1) {
						return;
					}
					iVar14 = this.rows;
					uVar50 = (int)((button + ((button & 0x8000U) >> 0xf)) * 0x10000) >> 0x11;
				}
				else {
					iVar14 = this.rows;
					if ((int)uVar50 < iVar14) {
						pWVar43 = this.handoff;
						if (pWVar43 != null) {
							if (uVar50 < (uint)pWVar43.Length) {
								pWVar24 = pWVar43[uVar50];
								if (pWVar24 != null) {
									if (pWVar24.On == false) {
										return;
									}
									Wardraft_Match_UiButton.Pressed(pWVar24);
									if ((this.handoffArmedRow != uVar50) || (fVar57 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar57 - this.handoffArmedAt)) {
										this.handoffArmedRow = uVar50;
										fVar57 = UnityEngine_Time.get_unscaledTime();
										this.handoffArmedAt = fVar57;
									}
									else {
										pSVar34 = this.rowUid;
										this.handoffArmedRow = -1;
										if (pSVar34 == null) goto LAB_027bd440;
										if ((uint)pSVar34.Length <= uVar50) goto LAB_027bd444;
										pSVar48 = pSVar34[uVar50];
										if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_Party.HandOff(pSVar48);
									}
									this.shownParty = -1;
									return;
								}
								goto LAB_027bd440;
							}
							goto LAB_027bd444;
						}
						goto LAB_027bd440;
					}
					uVar50 = (uint)button >> 1;
				}
				if (iVar14 <= (int)uVar50) {
					return;
				}
				pSVar42 = this.rowActor;
				if (pSVar42 == null) goto LAB_027bd440;
				if ((uint)pSVar42.Length <= uVar50) goto LAB_027bd444;
				if (pSVar42[uVar50] < 1) {
					return;
				}
				if ((button & 1U) == 0) {
					pWVar43 = this.mute;
					if (pWVar43 != null) {
						if ((uint)pWVar43.Length <= uVar50) {
		LAB_027bd444:
							ThrowIndexOutOfRangeException();
						}
						if (pWVar43[uVar50] != null) {
							Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
							pSVar42 = this.rowActor;
							if (pSVar42 != null) {
								if (uVar50 < (uint)pSVar42.Length) {
									iVar14 = pSVar42[uVar50];
									pMVar31 = extraout_x1_05;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar31 = extraout_x1_06;
									}
									Wardraft_Match_Leaderboard.ToggleMute(iVar14,pMVar31);
		LAB_027bd218:
									this.shownVersion = -1;
									return;
								}
								goto LAB_027bd444;
							}
						}
					}
				}
				else {
					pWVar43 = this.report;
					if (pWVar43 != null) {
						if ((uint)pWVar43.Length <= uVar50) goto LAB_027bd444;
						if (pWVar43[uVar50] != null) {
							Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
							pSVar33 = this.reportedAt;
							fVar57 = UnityEngine_Time.get_unscaledTime();
							if (pSVar33 != null) {
								if (uVar50 < (uint)pSVar33.Length) {
									pSVar33[uVar50] = fVar57;
									pSVar42 = this.rowActor;
									if (pSVar42 == null) goto LAB_027bd440;
									if (uVar50 < (uint)pSVar42.Length) {
										Wardraft_Backend_PlayerReports.Report(pSVar42[uVar50],0x0, "player_report");
										goto LAB_027bd218;
									}
								}
								goto LAB_027bd444;
							}
						}
					}
				}
		LAB_027bd440:
				ThrowNullReferenceException();
			}
			if ((button & 0xfffffffcU) == 0x1004) {
				pWVar43 = this.minus;
				if (pWVar43 == null) goto LAB_027be510;
				uVar55 = (uint)pWVar43.Length;
				uVar50 = button - 0x1004;
			}
			else {
				uVar50 = button - 0x100e;
				if (3 < uVar50) {
					uVar50 = button - 0x1018;
					if (4 < uVar50) {
						return;
					}
					pWVar43 = this.toggle;
					if (pWVar43 != null) {
						if (uVar50 < (uint)pWVar43.Length) {
							if (pWVar43[uVar50] != null) {
								Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
								switch(button) {
								case 0x1018:
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_TabletSettings.musicOn = ~(uint)bVar11 & 1;
									UnityEngine_PlayerPrefs.SetInt("wd_music_on",~(uint)bVar11 & 1);
									break;
								case 0x1019:
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
									if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar50 = ~(~(uint)bVar11 & 1) & 1;
									if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Voice_VoiceSelfMute.cached = uVar50;
									UnityEngine_PlayerPrefs.SetInt("wd_self_mute",uVar50);
									UnityEngine_PlayerPrefs.Save();
									__this_01 = Wardraft_Voice_VoiceTransmitGate. _Main_k__BackingField;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar31 = 0x0;
									bVar11 = UnityEngine_Object.op_Inequality(__this_01,null);
									if (!bVar11) {
										return;
									}
									method_04 = extraout_x1_08;
									net = Wardraft_Voice_VoiceTransmitGate.get_Network(__this_01,method_04);
									if (net != __this_01.subscribed) {
										Wardraft_Voice_VoiceTransmitGate.Subscribe(__this_01,net,pMVar31);
									}
									pWVar51 = __this_01.State;
									if ((net == null) || (net._LocalDead_k__BackingField == false)) {
										method_01 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
										if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
											method_01 = func_0x02600b6c();
										}
										bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_01);
									}
									else {
										bVar11 = true;
									}
									if (pWVar51 != null) {
										pWVar51._Blocked_k__BackingField = bVar11;
										ppPVar49 = &__this_01.recorder;
										pPVar52 = *ppPVar49;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar11 = UnityEngine_Object.op_Equality(pPVar52,null);
										if (bVar11) {
											pPVar52 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<Recorder>__);
											__this_01.recorder = pPVar52;
											func_0x026009b8(ppPVar49,pPVar52);
										}
										pPVar52 = *ppPVar49;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar11 = UnityEngine_Object.op_Equality(pPVar52,null);
										if (bVar11) {
											return;
										}
										pPVar52 = __this_01.recorder;
										if ((pPVar52 != null) && (pWVar51 = __this_01.State, pWVar51 != null)) {
											bVar11 = pPVar52.transmitEnabled;
											uVar4 = bVar11;
											if (pWVar51.initialized == false) {
												pWVar51._Wanted_k__BackingField = bVar11;
												pWVar51.initialized = true;
											}
											else if (pWVar51.lastApplied == bVar11) {
												uVar4 = pWVar51._Wanted_k__BackingField;
											}
											else {
												pWVar51._Wanted_k__BackingField = bVar11;
											}
											if ((bool)uVar4 == false) {
												fVar57 = 0.0;
												pWVar51.lastApplied = false;
												if (bVar11 != false) {
													Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar52,false);
												}
											}
											else {
												bVar9 = pWVar51._Blocked_k__BackingField;
												pWVar51.lastApplied = (bool)(bVar9 ^ 1);
												if ((bVar11 != false) == (bVar9 == false)) {
													fVar57 = 0.0;
													if (bVar9 != false) goto LAB_029c1cc0;
												}
												else {
													Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar52,bVar9 == false);
													fVar57 = 0.0;
													if (bVar9 != false) goto LAB_029c1cc0;
													pPVar52 = *ppPVar49;
													if (pPVar52 == null) goto LAB_029c1c34;
												}
												fVar57 = 0.0;
												if ((pPVar52.recordingEnabled != false) && (pPVar25 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar52), pPVar25 != null)) {
													lVar54 = *(long *)pPVar25;
													uVar28 = (ulong)*(ushort *)(lVar54 + 0x12e);
													if (uVar28 != 0) {
														piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
														do {
															if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar47 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
																puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
																goto LAB_029c1cb0;
															}
															uVar28 = uVar28 - 1;
															piVar47 = piVar47 + 4;
														} while (uVar28 != 0);
													}
													puVar20 = (undefined8 *) func_0x025e35b8(pPVar25, Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
													fVar57 = (float)(*(code *)*puVar20)(pPVar25,puVar20[1]);
												}
											}
		LAB_029c1cc0:
											if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Voice_VoiceActivity.LocalLevel = fVar57;
											return;
										}
									}
		LAB_029c1c34:
									ThrowNullReferenceException();
								case 0x101a:
									bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
									if (!bVar11) {
										return;
									}
									bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
									UnityEngine_PlayerPrefs.SetInt("wd_gore_on",~(uint)bVar11 & 1);
									UnityEngine_PlayerPrefs.Save();
									pSVar44 = Wardraft_Arsenal_GorePackEntitlement.Changed;
									if (pSVar44 != null) {
										(*(code *)pSVar44.invoke_impl)(pSVar44.method_code,pSVar44.method);
										return;
									}
									return;
								case 0x101b:
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_HearOthers();
									UnityEngine_PlayerPrefs.SetInt("wd_sb_hear",~(uint)bVar11 & 1);
									break;
								case 0x101c:
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_Owned();
									if (!bVar11) {
										return;
									}
									if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Soundboard_Soundboard.get_MineOn();
									UnityEngine_PlayerPrefs.SetInt("wd_sb_mine",~(uint)bVar11 & 1);
									break;
								default:
									return;
								}
								if (pcRam0000000005e1ac40 == (code *)0x0) {
									pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
								}
								(*pcRam0000000005e1ac40)();
								return;
							}
							goto LAB_027be510;
						}
						goto LAB_027be514;
					}
					goto LAB_027be510;
				}
				pWVar43 = this.plus;
				if (pWVar43 == null) goto LAB_027be510;
				uVar55 = (uint)pWVar43.Length;
			}
			if (uVar55 <= uVar50) {
		LAB_027be514:
				ThrowIndexOutOfRangeException();
			}
			if (pWVar43[uVar50] == null) {
		LAB_027be510:
				ThrowNullReferenceException();
			}
			Wardraft_Match_UiButton.Pressed(pWVar43[uVar50]);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get(uVar50);
			if ((button & 0xfffffffcU) == 0x1004) {
				fVar60 = -0.001;
				fVar56 = -1.0;
			}
			else {
				fVar60 = 0.001;
				fVar56 = 1.0;
			}
			fVar57 = ((float)(int)(fVar57 * 10.0 + fVar60) + fVar56) / 10.0;
			if (fVar57 < 0.0) {
				fVar57 = 0.0;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar57 < 0.0) {
				fVar57 = 0.0;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			pSVar33 = Wardraft_CargoPlane_TabletSettings.values;
			if (pSVar33 == null) {
		LAB_027040c0:
				ThrowNullReferenceException();
			}
			if (uVar50 < (uint)pSVar33.Length) {
				pSVar33[(int)uVar50] = fVar57;
				if ((pWVar15._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				}
				pSVar34 = pWVar15.static_fields.Keys;
				if (pSVar34 == null) goto LAB_027040c0;
				if (uVar50 < (uint)pSVar34.Length) {
					UnityEngine_PlayerPrefs.SetFloat(pSVar34[(int)uVar50],fVar57);
					UnityEngine_PlayerPrefs.Save();
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Audio_AudioMix.get_Mixer();
					pMVar31 = extraout_x1;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
						pMVar31 = extraout_x1_00;
					}
					fVar57 = Wardraft_CargoPlane_TabletSettings.Get(uVar50,pMVar31);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(x,null);
					if (bVar11) {
						if (uVar50 != 0) {
							return;
						}
		LAB_027041ac:
						if (pcRam0000000005e19700 == (code *)0x0) {
							pcRam0000000005e19700 = (code *)func_0x026009d0(&UNK_01186aa8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
						}
						(*pcRam0000000005e19700)(fVar57);
						return;
					}
					pMVar31 = extraout_x1_01;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar31 = extraout_x1_02;
					}
					Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar31);
					if (uVar50 == 0) {
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						if (pWVar35.haveMaster == false) goto LAB_027041ac;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						fVar56 = pWVar35.masterBase;
						if (fVar57 <= 0.0001) {
							fVar57 = -80.0;
						}
						else {
							fVar57 = (float)func_0x05699bb0(fVar57);
							fVar57 = fVar57 * 20.0;
						}
						if (x != null) {
							fVar56 = fVar56 + fVar57;
							pSVar48 = "WD_Master";
							if (fVar56 <= -80.0) {
								fVar56 = -80.0;
							}
							goto LAB_02704460;
						}
					}
					else {
						if (uVar50 != 2) {
							if (uVar50 != 1) {
								return;
							}
							fVar56 = (float)func_0x05699bb0(fVar57);
							fVar56 = fVar56 * 20.0;
							uVar28 = 0;
							if (fVar57 <= 0.0001) {
								fVar56 = -80.0;
							}
							do {
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
								if (pWVar35.SfxParams == null) goto LAB_02704480;
								if ((long)(int)pWVar35.SfxParams.Length <= (long)uVar28) {
									return;
								}
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
								}
								pSVar33 = pWVar35.sfxBase;
								if (pSVar33 == null) goto LAB_02704480;
								if ((uint)pSVar33.Length <= uVar28) goto LAB_02704484;
								if ((uint)ABS(pSVar33[uVar28]) < 0x7f800001) {
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
									}
									pSVar34 = pWVar35.SfxParams;
									if (pSVar34 == null) goto LAB_02704480;
									if ((uint)pSVar34.Length <= uVar28) {
		LAB_02704484:
										ThrowIndexOutOfRangeException();
									}
									pSVar33 = pWVar35.sfxBase;
									if (pSVar33 == null) goto LAB_02704480;
									if ((uint)pSVar33.Length <= uVar28) goto LAB_02704484;
									pSVar48 = pSVar34[uVar28];
									fVar60 = pSVar33[uVar28];
									fVar57 = 1.0;
									if (uVar28 != 2) {
										if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
										}
										fVar57 = pWVar35.loadGate;
									}
									pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
									if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
										pWVar15 = func_0x02600b6c();
									}
									fVar57 = Wardraft_CargoPlane_TabletSettings.Gated(fVar60 + fVar56,fVar57,pWVar15);
									if (x == null) goto LAB_02704480;
									UnityEngine_Audio_AudioMixer.SetFloat(x,pSVar48,fVar57);
								}
								uVar28 = uVar28 + 1;
							} while( true );
						}
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						if (0x7f800000 < (uint)ABS(pWVar35.voiceBase)) {
							return;
						}
						pWVar15 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							pWVar15 = func_0x02600b6c();
							pWVar35 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						fVar56 = pWVar35.voiceBase;
						if (fVar57 <= 0.0001) {
							fVar57 = -80.0;
						}
						else {
							pWVar15 = func_0x05699bb0(fVar57);
							fVar57 = extraout_s0 * 20.0;
						}
						fVar56 = Wardraft_CargoPlane_TabletSettings.Gated(fVar56 + fVar57,pWVar35.loadGate,pWVar15);
						pSVar48 = "WD_Voice";
						if (x != null) {
		LAB_02704460:
							if (pcRam0000000005e198f8 == (code *)0x0) {
								pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam0000000005e198f8)(fVar56,x,pSVar48);
							return;
						}
					}
		LAB_02704480:
					ThrowNullReferenceException();
				}
			}
			ThrowIndexOutOfRangeException();
		}
		if (this.settingsBtn == null) goto LAB_027bd440;
		Wardraft_Match_UiButton.Pressed(this.settingsBtn);
		bVar11 = this.settingsPage == false;
		uVar50 = 0;
		this.settingsPage = bVar11;
		this.shownSettings = -1;
		this.hovered = -1;
		do {
			pTVar36 = this.setLabel;
			if (pTVar36 == null) goto LAB_027ba744;
			if ((uint)pTVar36.Length <= uVar50) goto LAB_027ba748;
			if (pTVar36[(int)uVar50] == null) goto LAB_027ba744;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[(int)uVar50]);
			if (bVar11) {
				if (uVar50 == 7) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar9 = true;
				}
			}
			else {
				bVar9 = false;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar9,method);
			uVar50 = uVar50 + 1;
		} while (uVar50 != 8);
		lVar54 = 0;
		do {
			pTVar36 = this.setValue;
			if (pTVar36 == null) goto LAB_027ba744;
			uVar50 = (uint)lVar54;
			if ((uint)pTVar36.Length <= uVar50) goto LAB_027ba748;
			if (pTVar36[lVar54] == null) goto LAB_027ba744;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[lVar54]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar11,method);
			pWVar43 = this.minus;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar50) goto LAB_027ba748;
			if (pWVar43[lVar54] == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(pWVar43[lVar54],bVar11);
			pWVar43 = this.plus;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar50) goto LAB_027ba748;
			if (pWVar43[lVar54] == null) goto LAB_027ba744;
			method = 0x0;
			Wardraft_Match_UiButton.Show(pWVar43[lVar54],bVar11);
			lVar54 = lVar54 + 1;
		} while ((int)lVar54 != 4);
		uVar28 = 0;
		do {
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027ba744;
			if ((uint)pWVar43.Length <= uVar28) {
		LAB_027ba748:
				ThrowIndexOutOfRangeException();
			}
			pWVar24 = pWVar43[uVar28];
			if (bVar11) {
				if (uVar28 == 4) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
				}
				else {
					bVar9 = true;
				}
			}
			else {
				bVar9 = false;
			}
			if (pWVar24 == null) goto LAB_027ba744;
			Wardraft_Match_UiButton.Show(pWVar24,bVar9);
			uVar28 = uVar28 + 1;
		} while (uVar28 != 5);
		if ((this.settingsBtn == null) || (pTVar17 = this.settingsBtn.Label, pTVar17 == null)) {
		LAB_027ba744:
			ThrowNullReferenceException();
		}
		ppSVar3 = &"BACK";
		if (!bVar11) {
			ppSVar3 = &"SETTINGS";
		}
		(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,*ppSVar3,(pTVar17.klass.vtable)._66_set_text.method);
		pTVar17 = this.header;
		if (!bVar11) {
			if (pTVar17 != null) {
				pMVar31 = (pTVar17.klass.vtable)._66_set_text.method;
				ppSVar3 = &"<pos=0%>#<pos=8.9%>NAME<pos=53.3%>K<pos=60.7%>D";
				if (this.planeMode != false) {
					ppSVar3 = &"<pos=6.6%>NAME";
				}
				(*(pTVar17.klass.vtable)._66_set_text.methodPtr)(pTVar17,*ppSVar3);
				this.shownVersion = -1;
				this.shownParty = -1;
				if (this.planeMode != false) {
					Wardraft_Match_Leaderboard.RefreshPlane(this,true,pMVar31);
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				uid = 0x0;
				bVar11 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar11) {
					return;
				}
				if (this.rows < 1) {
					uVar50 = 0;
				}
				else {
					uVar28 = 0;
					uVar50 = 0;
					do {
						fVar57 = UnityEngine_Time.get_unscaledTime();
						pSVar33 = this.reportedAt;
						if (pSVar33 == null) goto LAB_027bb5ac;
						if ((uint)pSVar33.Length <= uVar28) goto LAB_027bb5b0;
						pfVar1 = pSVar33.m_Items + uVar28;
						uVar55 = 1 << (ulong)((uint)uVar28 & 0x1f);
						uVar28 = uVar28 + 1;
						if (2.0 <= fVar57 - *pfVar1) {
							uVar55 = 0;
						}
						uVar50 = uVar55 | uVar50;
					} while ((long)uVar28 < (long)this.rows);
				}
				if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
				if ((this.handoffArmedRow < 0) || (fVar57 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar57 - this.handoffArmedAt)) {
					uVar55 = 0;
				}
				else {
					uVar55 = this.handoffArmedRow << 2 | 2;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				method_00 = Wardraft_CargoPlane_Party_TypeInfo;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
				}
				iVar13 = Wardraft_Match_Leaderboard.DeadSignature(method_00);
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar32 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
				this.shownParty = iVar13 + iVar14 * 0x1f;
				this.shownNames = iVar32;
				if ((x_00 != null) && (x_00.Roster != null)) {
					iVar14 = Wardraft_Match_MatchRoster.get_Version(x_00.Roster);
					this.shownVersion = iVar14;
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar37 = Wardraft_Match_Leaderboard.muted;
					if (pSVar37 != null) {
						iVar14 = pSVar37._count;
						this.shownReported = uVar50;
						this.shownSelfMute = uVar55 + bVar11;
						this.shownMutes = iVar14;
						if (x_00.Roster != null) {
							ranked = Wardraft_Match_MatchRoster.get_Ranked(x_00.Roster);
							if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
							}
							bVar11 = Wardraft_Match_MatchRoster.AnyKills(ranked);
							this.anyKills = bVar11;
							this.selfRow = -1;
							if (ranked != null) {
								pSVar38 = ranked.klass;
								uVar5._0_1_ = (pSVar38._2).rank;
								uVar5._1_1_ = (pSVar38._2).minimumAlignment;
								uVar28 = (ulong)uVar5;
								if (uVar28 != 0) {
									piVar47 = &((pSVar38._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar47 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar18 = pSVar38.vtable + *piVar47;
											goto LAB_027baca0;
										}
										uVar28 = uVar28 - 1;
										piVar47 = piVar47 + 4;
									} while (uVar28 != 0);
								}
								uid = 0x0;
								pVVar18 = (VirtualInvokeData *)func_0x025e35b8(ranked);
		LAB_027baca0:
								plVar19 = (long *)(*pVVar18.methodPtr)(ranked,pVVar18.method);
								uVar28 = 0;
								do {
									lVar54 = *plVar19;
									uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
									if (uVar45 != 0) {
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar47 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
												goto LAB_027bad14;
											}
											uVar45 = uVar45 - 1;
											piVar47 = piVar47 + 4;
										} while (uVar45 != 0);
									}
									uid = 0x0;
									puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027bad14:
									uVar45 = (*(code *)*puVar20)(plVar19,puVar20[1]);
									if ((uVar45 & 1) == 0) {
		LAB_027bae4c:
										if (plVar19 == (long *)0x0) goto LAB_027baebc;
										lVar54 = *plVar19;
										uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
										if (uVar45 == 0) goto LAB_027bae94;
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										goto LAB_027bae7c;
									}
									lVar54 = *plVar19;
									uVar45 = (ulong)*(ushort *)(lVar54 + 0x12e);
									if (uVar45 != 0) {
										piVar47 = (int *)(*(long *)(lVar54 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar47 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
												goto LAB_027bad70;
											}
											uVar45 = uVar45 - 1;
											piVar47 = piVar47 + 4;
										} while (uVar45 != 0);
									}
									uid = 0x0;
									puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027bad70:
									pIVar21 = (*(code *)*puVar20)(plVar19,puVar20[1]);
									if (0xf < uVar28) goto LAB_027bae4c;
									bVar11 = Wardraft_Match_RosterEntry.get_Connected(pIVar21);
									if ((((bVar11) || (*(bool *)((long)&(pIVar21._1).byval_arg.bits + 1) != false)) || (*(int *)&(pIVar21._1).byval_arg.data != 0)) || (*(int *)((long)&(pIVar21._1).byval_arg.data + 4) != 0)) {
										iVar14 = *(int *)&(pIVar21._1).name;
										iVar13 = x_00._LocalUid_k__BackingField;
										bVar11 = Wardraft_Match_RosterEntry.get_Connected(pIVar21);
										if (bVar11) {
											iVar32 = *(int *)((long)&(pIVar21._1).name + 4);
										}
										else {
											iVar32 = 0;
										}
										pSVar42 = this.rowActor;
										if (pSVar42[uVar28] != iVar32) {
											pSVar33 = this.reportedAt;
											pSVar33[uVar28] = -9.0;
										}
										pSVar42[uVar28] = iVar32;
										if (iVar14 == iVar13) {
											this.selfRow = (int)uVar28;
										}
										in_x3 = (ulong)(iVar14 == iVar13);
										Wardraft_Match_Leaderboard.SetRow(this,(int)uVar28,pIVar21, iVar14 == iVar13,iVar32,in_x5);
										uVar28 = uVar28 + 1;
										uid = pIVar21;
									}
								} while( true );
							}
						}
					}
				}
				goto LAB_027bb5ac;
			}
			goto LAB_027ba744;
		}
		if (pTVar17 == null) goto LAB_027ba744;
		pMVar31 = (pTVar17.klass.vtable)._66_set_text.method;
		(*(pTVar17.klass.vtable)._66_set_text.methodPtr)(pTVar17,"");
		iVar14 = 0;
		do {
			Wardraft_Match_Leaderboard.HideRow(this,iVar14,pMVar31);
			iVar14 = iVar14 + 1;
		} while (iVar14 != 0x10);
		if (this.selfMute == null) goto LAB_027ba744;
		pMVar31 = 0x0;
		Wardraft_Match_UiButton.Show(this.selfMute,false);
		if (this.empty == null) goto LAB_027ba744;
		pUVar16 = UnityEngine_Component.get_gameObject(this.empty);
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
		}
		Wardraft_Match_Leaderboard.SetActive(pUVar16,false,pMVar31);
		this.rows = 8;
		Wardraft_Match_Leaderboard.Shape(this,method_02);
		SStack_a8._version = 1;
		iVar14 = 0;
		iVar13 = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar14 == 4) break;
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get(iVar14);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar62 = (double)(fVar57 * 100.0);
			dVar58 = (double)func_0x05699b50(dVar62,&SStack_a8._current);
			if (0.0 <= fVar57 * 100.0) {
				if (dVar58 == 0.5) {
					pIVar61 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc748;
				}
				pIVar59 = (long)(dVar62 + 0.5);
			}
			else if (dVar58 == -0.5) {
				pIVar61 = ((double)SStack_a8._current + -1.0);
		LAB_027bc748:
				pIVar59 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar59 = pIVar61;
				}
			}
			else {
				pIVar59 = (long)(dVar62 + -0.5);
			}
			iVar32 = 0;
			if ((double)pIVar59 != INFINITY) {
				iVar32 = (int)(double)pIVar59;
			}
			iVar13 = iVar32 + iVar13 * 0x65;
			iVar14 = iVar14 + 1;
		}
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
		}
		bVar9 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		uVar55 = 2;
		uVar50 = 2;
		if (!bVar11) {
			uVar50 = 0;
		}
		bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar11) {
			bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			uVar55 = (uint)bVar11;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar10 = Wardraft_Soundboard_Soundboard.get_Owned();
		if (bVar10) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
			uVar12 = (uint)bVar10;
		}
		else {
			uVar12 = 2;
		}
		iVar14 = uVar12 + ((uint)bVar11 | (uVar55 + (uVar50 | iVar13 << 2 | (uint)bVar9) * 3) * 2) * 3;
		if (((SStack_a8._version & 1U) == 0) && (iVar14 == this.shownSettings)) {
			return;
		}
		uVar28 = 0;
		this.shownSettings = iVar14;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (uVar28 == 4) break;
			fVar57 = Wardraft_CargoPlane_TabletSettings.Get((int)uVar28);
			pTVar36 = this.setValue;
			if (pTVar36 == null) goto LAB_027bccc0;
			if ((uint)pTVar36.Length <= uVar28) goto LAB_027bccc4;
			pTVar17 = pTVar36[uVar28];
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar62 = (double)(fVar57 * 100.0);
			dVar58 = (double)func_0x05699b50(dVar62,&SStack_a8._current);
			if (0.0 <= fVar57 * 100.0) {
				if (dVar58 == 0.5) {
					pIVar61 = ((double)SStack_a8._current + 1.0);
					goto LAB_027bc978;
				}
				pIVar59 = (long)(dVar62 + 0.5);
			}
			else if (dVar58 == -0.5) {
				pIVar61 = ((double)SStack_a8._current + -1.0);
		LAB_027bc978:
				pIVar59 = SStack_a8._current;
				if (((long)(double)SStack_a8._current & 1U) != 0) {
					pIVar59 = pIVar61;
				}
			}
			else {
				pIVar59 = (long)(dVar62 + -0.5);
			}
			if (pTVar17 == null) goto LAB_027bccc0;
			fVar57 = -2.1474836e+09;
			if ((double)pIVar59 != INFINITY) {
				fVar57 = (float)(int)(double)pIVar59;
			}
			TMPro_TMP_Text.SetText(pTVar17,"{0}%",fVar57);
			uVar28 = uVar28 + 1;
		}
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,0,bVar11,"ON","OFF",false,in_x6);
		bVar11 = Wardraft_CargoPlane_TabletSettings.get_MicOn();
		Wardraft_Match_Leaderboard.SetToggle(this,1,bVar11,"MIC ON","MIC OFF",false,in_x6);
		bVar11 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar11) {
			bVar9 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
			Wardraft_Match_Leaderboard.SetToggle(this,2,bVar9,"GORE: ON","GORE: OFF",false,in_x6);
		}
		else {
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 3) goto LAB_027bccc4;
			if ((pWVar43[2] == null) || (pTVar17 = pWVar43[2].Label, pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,"GET THE GORE BUNDLE",(pTVar17.klass.vtable)._66_set_text.method);
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 3) goto LAB_027bccc4;
			if (pWVar43[2] == null) goto LAB_027bccc0;
			pTVar17 = pWVar43[2].Label;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar23 == null) || (pTVar17 == null)) goto LAB_027bccc0;
			(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar23.subColor).r,(pWVar23.subColor).g,(pWVar23.subColor).b, (pWVar23.subColor).a,pTVar17,(pTVar17.klass.vtable)._23_set_color.method);
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		Wardraft_Match_Leaderboard.SetToggle(this,3,bVar9,"ON","OFF",false,in_x6);
		bVar9 = Wardraft_Soundboard_Soundboard.get_Owned();
		bVar10 = Wardraft_Soundboard_Soundboard.get_MineOn();
		pMVar31 = (ulong)bVar10;
		Wardraft_Match_Leaderboard.SetToggle(this,4,bVar10,"ON","OFF",false,in_x6);
		if (this.settingsPage != false) {
			pTVar36 = this.setLabel;
			if (pTVar36 == null) goto LAB_027bccc0;
			if ((uint)pTVar36.Length < 8) goto LAB_027bccc4;
			if (pTVar36[7] == null) goto LAB_027bccc0;
			pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[7]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar9,pMVar31);
			pWVar43 = this.toggle;
			if (pWVar43 == null) goto LAB_027bccc0;
			if ((uint)pWVar43.Length < 5) goto LAB_027bccc4;
			if (pWVar43[4] == null) goto LAB_027bccc0;
			Wardraft_Match_UiButton.Show(pWVar43[4],bVar9);
		}
		pTVar36 = this.setLabel;
		if (pTVar36 != null) {
			if ((uint)pTVar36.Length < 6) {
		LAB_027bccc4:
				ThrowIndexOutOfRangeException();
			}
			pTVar17 = pTVar36[5];
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar23 != null) {
				if (bVar11) {
					pUVar41 = &pWVar23.titleColor;
					pUVar6 = &pWVar23.titleColor;
					pUVar7 = &pWVar23.titleColor;
					pUVar8 = &pWVar23.titleColor;
				}
				else {
					pUVar41 = &pWVar23.subColor;
					pUVar6 = &pWVar23.subColor;
					pUVar7 = &pWVar23.subColor;
					pUVar8 = &pWVar23.subColor;
				}
				if (pTVar17 != null) {
					(*(pTVar17.klass.vtable)._23_set_color.methodPtr) (pUVar41.r,pUVar6.g,pUVar7.b,pUVar8.a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
					return;
				}
			}
		}
		LAB_027bccc0:
		ThrowNullReferenceException();
		LAB_027bb39c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_Dispose__);
		uVar28 = uVar28 & 0xffffffff;
		pMVar31 = extraout_x1_04;
		goto LAB_027bb3bc;
		while( true ) {
			uVar45 = uVar45 - 1;
			piVar47 = piVar47 + 4;
			if (uVar45 == 0) break;
		LAB_027bae7c:
			if (*(System_IDisposable_c **)(piVar47 + -2) == System_IDisposable_TypeInfo) {
				puVar20 = (undefined8 *)(lVar54 + (long)*piVar47 * 0x10 + 0x138);
				goto LAB_027baeb0;
			}
		}
		LAB_027bae94:
		uid = 0x0;
		puVar20 = (undefined8 *)func_0x025e35b8(plVar19);
		LAB_027baeb0:
		(*(code *)*puVar20)(plVar19,puVar20[1]);
		LAB_027baebc:
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_04 = Wardraft_CargoPlane_Party.Members;
		bVar11 = Wardraft_CargoPlane_Party.get_Synced();
		pMVar31 = extraout_x1_03;
		if (bVar11) {
			if (__this_04 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_04,  Method_System_Collections_Generic_List<PartyMember>_GetEnumerator__);
				uVar28 = uVar28 & 0xffffffff;
		LAB_027baf38:
				do {
					bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffff70,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_MoveNext__);
					if ((!bVar11) || (0xf < uVar28)) goto LAB_027bb39c;
					pIVar21 = SStack_a8._current[1].klass;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar48 = Wardraft_CargoPlane_Party.get_LocalUid();
					uid = 0x0;
					bVar11 = System_String.op_Equality(pIVar21,pSVar48);
				} while (bVar11);
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				pSVar46 = Wardraft_CargoPlane_PlaneParty.UidToActor;
				if (pSVar46 != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
						pSVar46 = Wardraft_CargoPlane_PlaneParty.UidToActor;
					}
					uid = pSVar46.method;
					iVar14 = (*(code *)pSVar46.invoke_impl)(pSVar46.method_code,SStack_a8._current[1].klass);
					if (0 < iVar14) goto LAB_027baf38;
				}
				pSVar42 = this.rowActor;
				if (pSVar42[uVar28] != -1) {
					pSVar33 = this.reportedAt;
					pSVar33[uVar28] = -9.0;
				}
				pSVar42[uVar28] = -1;
				pSVar34 = this.rowUid;
				pSVar34[uVar28] = SStack_a8._current[1].klass;
				func_0x026009b8();
				pTVar36 = this.nameT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_Leaderboard.SetActive(pUVar16,true,uid);
				pTVar36 = this.kT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pTVar36 = this.dT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar39 = this.medal;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar40 = this.ring;
				Wardraft_Match_Leaderboard.SetActive(pUVar40[uVar28],false,uid);
				pTVar36 = this.placeT;
				pUVar16 = UnityEngine_Component.get_gameObject(pTVar36[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,uid);
				pUVar39 = this.crown;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				pIVar21 = SStack_a8._current[1].klass;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_CargoPlane_Party.IsLeader(pIVar21);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,bVar11,uid);
				pSVar22 = System_Text_StringBuilder.Clear(this.sb);
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,"<noparse>");
				bVar11 = System_String.IsNullOrEmpty(SStack_a8._current[1].monitor);
				ppvVar2 = &"PLAYER";
				if (!bVar11) {
					ppvVar2 = &SStack_a8._current[1].monitor;
				}
				pSVar22 = System_Text_StringBuilder.Append(pSVar22,*ppvVar2);
				System_Text_StringBuilder.Append(pSVar22,"</noparse>");
				pMVar31 = 0x0;
				pSVar48 = Wardraft_CargoPlane_PartyRules.StatusText(*(byte *)((long)&SStack_a8._current[2].klass + 4), *(byte *)((long)&SStack_a8._current[2].klass + 5));
				Wardraft_Match_Leaderboard.AppendStatus(this,pSVar48,pMVar31);
				pTVar36 = this.nameT;
				pMVar31 = 0x0;
				TMPro_TMP_Text.SetText(pTVar36[uVar28],this.sb);
				pTVar36 = this.nameT;
				pTVar17 = pTVar36[uVar28];
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
				(*(pTVar17.klass.vtable)._23_set_color.methodPtr) ((pWVar23.subColor).r,(pWVar23.subColor).g,(pWVar23.subColor).b, (pWVar23.subColor).a,pTVar17,(pTVar17.klass.vtable)._23_set_color.method);
				pUVar39 = this.plate;
				pUVar16 = UnityEngine_Component.get_gameObject(pUVar39[uVar28]);
				Wardraft_Match_Leaderboard.SetActive(pUVar16,false,pMVar31);
				pWVar43 = this.mute;
				Wardraft_Match_UiButton.Show(pWVar43[uVar28],false);
				pWVar43 = this.report;
				Wardraft_Match_UiButton.Show(pWVar43[uVar28],false);
				uid = SStack_a8._current[1].klass;
				Wardraft_Match_Leaderboard.ShowHandoff(this,(int)uVar28,uid,in_x3);
				uVar28 = uVar28 + 1;
				goto LAB_027baf38;
			}
			goto LAB_027bb5ac;
		}
		LAB_027bb3bc:
		iVar14 = (int)uVar28;
		this.rows = iVar14;
		Wardraft_Match_Leaderboard.Shape(this,pMVar31);
		if (iVar14 < 0x10) {
			uVar28 = uVar28 & 0xffffffff;
			do {
				Wardraft_Match_Leaderboard.HideRow(this,(int)uVar28,uid);
				uVar50 = (int)uVar28 + 1;
				uVar28 = (ulong)uVar50;
			} while (uVar50 != 0x10);
		}
		if (this.empty != null) {
			pUVar16 = UnityEngine_Component.get_gameObject(this.empty);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar16,iVar14 == 0,uid);
			if (this.selfMute != null) {
				Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
				uVar50 = this.selfRow;
				if ((int)uVar50 < 0) {
					return;
				}
				if ((this.selfMute != null) && (pWVar43 = this.mute, pWVar43 != null)) {
					if ((uint)pWVar43.Length <= uVar50) {
		LAB_027bb5b0:
						ThrowIndexOutOfRangeException();
					}
					if ((pWVar43[uVar50] != null) && (__this_00 = pWVar43[uVar50].Root, __this_00 != null)) {
						__this_02 = this.selfMute.Root;
						UVar63 = UnityEngine_Transform.get_localPosition(__this_00);
						if (__this_02 != null) {
							UVar63.x = 0.22000001;
							UVar63.z = 0.0;
							UnityEngine_Transform.set_localPosition(__this_02,UVar63);
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if ((this.selfMute != null) && (pTVar17 = this.selfMute.Label, pTVar17 != null)) {
								ppSVar3 = &"UNMUTE YOURSELF";
								if (!bVar11) {
									ppSVar3 = &"MUTE YOURSELF";
								}
								(*(pTVar17.klass.vtable)._66_set_text.methodPtr) (pTVar17,*ppSVar3,(pTVar17.klass.vtable)._66_set_text.method);
								if (this.selfMute != null) {
									pTVar17 = this.selfMute.Label;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar23 = Wardraft_Combat_DeathScreenSettings.Get();
									if (pWVar23 != null) {
										if (bVar11) {
											pUVar41 = &pWVar23.accentColor;
											pUVar6 = &pWVar23.accentColor;
											pUVar7 = &pWVar23.accentColor;
											pUVar8 = &pWVar23.accentColor;
										}
										else {
											pUVar41 = &pWVar23.titleColor;
											pUVar6 = &pWVar23.titleColor;
											pUVar7 = &pWVar23.titleColor;
											pUVar8 = &pWVar23.titleColor;
										}
										if (pTVar17 != null) {
											(*(pTVar17.klass.vtable)._23_set_color.methodPtr) (pUVar41.r,pUVar6.g,pUVar7.b,pUVar8.a,pTVar17, (pTVar17.klass.vtable)._23_set_color.method);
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
		LAB_027bb5ac:
		ThrowNullReferenceException();
	}

	private static string Hex(Color c)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		long *plVar4;
		long lVar5;
		long lVar6;
		System_String_o *pSVar7;
		undefined8 uVar8;
		double dVar9;
		double dVar10;
		float fVar11;
		byte abStack_60 [4];
		byte abStack_5c [4];
		byte bStack_58;
		undefined7 uStack_57;

		fVar11 = c.r * 255.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = (double)fVar11;
		dVar9 = (double)func_0x05699b50(dVar10,&bStack_58);
		if (0.0 <= fVar11) {
			if (dVar9 == 0.5) {
				dVar9 = 1.0;
				goto LAB_0545522c;
			}
			dVar10 = (double)(long)(dVar10 + 0.5);
		}
		else if (dVar9 == -0.5) {
			dVar9 = -1.0;
		LAB_0545522c:
			dVar10 = (double)CONCAT71(uStack_57,bStack_58);
			if (((long)dVar10 & 1U) != 0) {
				dVar10 = dVar10 + dVar9;
			}
		}
		else {
			dVar10 = (double)(long)(dVar10 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dVar10 != INFINITY) {
			iVar1 = (int)dVar10;
		}
		if (0xfe < iVar1) {
			iVar1 = 0xff;
		}
		fVar11 = c.g * 255.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = (double)fVar11;
		dVar9 = (double)func_0x05699b50(dVar10,&bStack_58);
		if (0.0 <= fVar11) {
			if (dVar9 == 0.5) {
				dVar9 = 1.0;
				goto LAB_054552f4;
			}
			dVar10 = (double)(long)(dVar10 + 0.5);
		}
		else if (dVar9 == -0.5) {
			dVar9 = -1.0;
		LAB_054552f4:
			dVar10 = (double)CONCAT71(uStack_57,bStack_58);
			if (((long)dVar10 & 1U) != 0) {
				dVar10 = dVar10 + dVar9;
			}
		}
		else {
			dVar10 = (double)(long)(dVar10 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dVar10 != INFINITY) {
			iVar2 = (int)dVar10;
		}
		if (0xfe < iVar2) {
			iVar2 = 0xff;
		}
		fVar11 = c.b * 255.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = (double)fVar11;
		dVar9 = (double)func_0x05699b50(dVar10,&bStack_58);
		if (0.0 <= fVar11) {
			if (dVar9 == 0.5) {
				dVar9 = 1.0;
				goto LAB_054553d0;
			}
			dVar10 = (double)(long)(dVar10 + 0.5);
		}
		else if (dVar9 == -0.5) {
			dVar9 = -1.0;
		LAB_054553d0:
			dVar10 = (double)CONCAT71(uStack_57,bStack_58);
			if (((long)dVar10 & 1U) != 0) {
				dVar10 = dVar10 + dVar9;
			}
		}
		else {
			dVar10 = (double)(long)(dVar10 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dVar10 != INFINITY) {
			iVar3 = (int)dVar10;
		}
		if (0xfe < iVar3) {
			iVar3 = 0xff;
		}
		plVar4 = (long *)func_0x02600adc(object___TypeInfo,3);
		bStack_58 = (byte)iVar1 & ((byte)(iVar1 >> 0x1f) ^ 0xff);
		lVar5 = func_0x02600b74(byte_TypeInfo,&bStack_58);
		if ((lVar5 != 0) && (lVar6 = func_0x02600b70(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		{
		LAB_05455544:
			uVar8 = func_0x02600cac();
			FUN_02600b5c(uVar8,0);
		}
		if ((int)plVar4[3] != 0) {
			plVar4[4] = lVar5;
			func_0x026009b8(plVar4 + 4,lVar5);
			abStack_5c[0] = (byte)iVar2 & ((byte)(iVar2 >> 0x1f) ^ 0xff);
			lVar5 = func_0x02600b74(byte_TypeInfo,abStack_5c);
			if ((lVar5 != 0) && (lVar6 = func_0x02600b70(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) goto LAB_05455544;
			if (1 < *(uint *)(plVar4 + 3)) {
				plVar4[5] = lVar5;
				func_0x026009b8(plVar4 + 5,lVar5);
				abStack_60[0] = (byte)iVar3 & ((byte)(iVar3 >> 0x1f) ^ 0xff);
				lVar5 = func_0x02600b74(byte_TypeInfo,abStack_60);
				if ((lVar5 != 0) && (lVar6 = func_0x02600b70(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) goto LAB_05455544;
				if (2 < *(uint *)(plVar4 + 3)) {
					plVar4[6] = lVar5;
					func_0x026009b8(plVar4 + 6,lVar5);
					pSVar7 = FUN_054b816c("{0:X2}{1:X2}{2:X2}",plVar4,0);
					return pSVar7;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static string LocalStatusOf(int actor)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_CombatNetwork_o *this;
		Wardraft_Combat_PlayerCombatState_o *x;
		MethodInfo *extraout_x1;
		int iVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (bVar1) {
			ppSVar4 = &"IN PLANE";
		LAB_027bf250:
			return *ppSVar4;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (this == null) {
			x = 0x0;
		}
		else {
			x = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor);
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
		iVar3 = 1;
		if (iVar2 == 2) {
			iVar3 = 2;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_027bf264;
			if (x._IsDead_k__BackingField != false) {
				ppSVar4 = &"DEAD";
				goto LAB_027bf250;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) {
		LAB_027bf264:
				ThrowNullReferenceException();
			}
			if (x._Spectator_k__BackingField != false) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (bVar1) {
					ppSVar4 = &"SPECTATING";
				}
				else {
					ppSVar4 = &"IN LOBBY";
				}
				goto LAB_027bf250;
			}
		}
		ppSVar4 = &"PLAYING DRAFT ZONE";
		if (iVar3 != 2) {
			ppSVar4 = &"PLAYING DEATHMATCH";
		}
		return *ppSVar4;
	}

	private void AppendStatus(string status)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		ushort uVar4;
		int iVar5;
		System_Text_StringBuilder_o *pSVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		System_String_o *pSVar8;
		System_Char_array *pSVar9;

		bVar3 = System_String.IsNullOrEmpty(status);
		if (bVar3) {
			return;
		}
		if (this.sb != null) {
			pSVar6 = System_Text_StringBuilder.Append(this.sb,"  <size=72%><color=#");
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			pWVar7 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((((pWVar7 != null) && (pSVar8 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar7.subColor), pSVar6 != null)) && (pSVar6 = System_Text_StringBuilder.Append(pSVar6,pSVar8), pSVar6 != null)) && ((pSVar6 = System_Text_StringBuilder.Append(pSVar6,0x3e), pSVar6 != 0x0 && (pSVar6 = System_Text_StringBuilder.Append(pSVar6,status), pSVar8 = "</color></size>", pSVar6 != null)))) {
				if ("</color></size>" != null) {
					pSVar9 = pSVar6.m_ChunkChars;
					if (pSVar9 == null) {
						ThrowNullReferenceException(pSVar6,"</color></size>",0);
					}
					uVar2 = pSVar6.m_ChunkLength;
					iVar1 = "</color></size>"._stringLength;
					if ((int)(iVar1 + uVar2) < (int)pSVar9.Length) {
						if (iVar1 < 3) {
							if (0 < iVar1) {
								uVar4 = System_String.get_Chars("</color></size>",0);
								if ((uint)pSVar9.Length <= uVar2) {
		LAB_049bf2fc:
									ThrowIndexOutOfRangeException();
								}
								pSVar9[(int)uVar2] = uVar4;
								if (1 < iVar1) {
									uVar4 = System_String.get_Chars(pSVar8,1);
									if ((uint)pSVar9.Length <= uVar2 + 1) goto LAB_049bf2fc;
									pSVar9[(int)(uVar2 + 1)] = uVar4;
								}
							}
						}
						else {
							iVar5 = FUN_04a69330(0);
							if ((uint)pSVar9.Length <= uVar2) goto LAB_049bf2fc;
						}
						pSVar6.m_ChunkLength = iVar1 + uVar2;
					}
					else {
						FUN_049bf300(pSVar6,"</color></size>");
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void ShowHandoff(int row, string uid)
	{
		bool bVar1;
		int d;
		System_String_o *b;
		TMPro_TextMeshPro_o *pTVar2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		System_String_o **ppSVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Color_o UVar10;

		if (this.planeMode == false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.MatchPrivate != false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				d = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
				if (bVar1) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Party.get_Synced();
					if (bVar1) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PartyCode);
						if (!bVar1) goto LAB_027bf414;
					}
				}
			}
		LAB_027bf4fc:
			bVar1 = false;
		}
		else {
		LAB_027bf414:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
			if ((!bVar1) || (bVar1 = System_String.IsNullOrEmpty(uid), bVar1)) goto LAB_027bf4fc;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			b = Wardraft_CargoPlane_Party.get_LocalUid();
			bVar1 = System_String.op_Inequality(uid,b);
		}
		pWVar4 = this.handoff;
		if (pWVar4 != null) {
			if ((uint)pWVar4.Length <= (uint)row) {
		LAB_027bf684:
				ThrowIndexOutOfRangeException();
			}
			if (pWVar4[row] != null) {
				Wardraft_Match_UiButton.Show(pWVar4[row],bVar1);
				if (bVar1 == false) {
					return;
				}
				if (this.handoffArmedRow == row) {
					fVar6 = UnityEngine_Time.get_unscaledTime();
					bVar1 = 3.0 <= fVar6 - this.handoffArmedAt;
				}
				else {
					bVar1 = true;
				}
				pWVar4 = this.handoff;
				if (pWVar4 != null) {
					if ((uint)pWVar4.Length <= (uint)row) goto LAB_027bf684;
					if (pWVar4[row] != null) {
						pTVar2 = pWVar4[row].Label;
						if (bVar1) {
							ppSVar5 = &"LEADER";
							if (this.planeMode != false) {
								ppSVar5 = &"MAKE LEADER";
							}
						}
						else {
							ppSVar5 = &"CONFIRM?";
						}
						if (pTVar2 != null) {
							(*(pTVar2.klass.vtable)._66_set_text.methodPtr) (pTVar2,*ppSVar5,(pTVar2.klass.vtable)._66_set_text.method);
							pWVar4 = this.handoff;
							if (pWVar4 != null) {
								if ((uint)pWVar4.Length <= (uint)row) goto LAB_027bf684;
								if (pWVar4[row] != null) {
									pTVar2 = pWVar4[row].Label;
									if (bVar1) {
										if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
										if (pWVar3 == null) goto LAB_027bf680;
										fVar6 = (pWVar3.titleColor).r;
										fVar7 = (pWVar3.titleColor).g;
										fVar8 = (pWVar3.titleColor).b;
										fVar9 = (pWVar3.titleColor).a;
									}
									else {
										if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar10 = Wardraft_Match_MatchUi.get_Accent();
										fVar9 = UVar10.a;
										fVar8 = UVar10.b;
										fVar7 = UVar10.g;
										fVar6 = UVar10.r;
									}
									if (pTVar2 != null) {
										(*(pTVar2.klass.vtable)._23_set_color.methodPtr) (fVar6,fVar7,fVar8,fVar9,pTVar2, (pTVar2.klass.vtable)._23_set_color.method);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027bf680:
		ThrowNullReferenceException();
	}

	private void RefreshPartyPlane(bool force)
	{
		float *pfVar1;
		System_String_o *value;
		System_String_o **ppSVar2;
		int iVar3;
		byte s;
		UnityEngine_Color_o *pUVar4;
		UnityEngine_Color_o *pUVar5;
		UnityEngine_Color_o *pUVar6;
		Il2CppObject *pIVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		System_String_o *b;
		System_String_o *b_00;
		UnityEngine_GameObject_o *pUVar11;
		System_String_o *pSVar12;
		System_Text_StringBuilder_o *pSVar13;
		Wardraft_Combat_DeathScreenSettings_o *pWVar14;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar15;
		MethodInfo *in_x3;
		System_Single_array *pSVar16;
		System_Collections_Generic_HashSet_int__o *pSVar17;
		System_Func_string__int__o *pSVar18;
		System_Int32_array *pSVar19;
		System_String_array *pSVar20;
		TMPro_TextMeshPro_array *pTVar21;
		UnityEngine_MeshFilter_array *pUVar22;
		UnityEngine_GameObject_array *pUVar23;
		UnityEngine_Color_o *pUVar24;
		Wardraft_Match_UiButton_array *pWVar25;
		System_Collections_Generic_List_PartyMember__o *__this_00;
		ulong uVar26;
		uint uVar27;
		uint uVar28;
		TMPro_TextMeshPro_o *pTVar29;
		long lVar30;
		float fVar31;
		float fVar32;
		ulong uVar33;
		float fVar35;
		ulong uVar36;
		float fVar38;
		ulong uVar39;
		UnityEngine_Color_o UVar41;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		undefined4 uVar34;
		undefined4 uVar37;
		undefined4 uVar40;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_Party.Members;
		if (this.rows < 1) {
			uVar27 = 0;
		}
		else {
			uVar26 = 0;
			uVar27 = 0;
			do {
				fVar31 = UnityEngine_Time.get_unscaledTime();
				pSVar16 = this.reportedAt;
				if (pSVar16 == null) goto LAB_027c03e0;
				pfVar1 = pSVar16.m_Items + uVar26;
				uVar28 = 1 << (ulong)((uint)uVar26 & 0x1f);
				uVar26 = uVar26 + 1;
				if (2.0 <= fVar31 - *pfVar1) {
					uVar28 = 0;
				}
				uVar27 = uVar28 | uVar27;
			} while ((long)uVar26 < (long)this.rows);
		}
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		if ((this.handoffArmedRow < 0) || (fVar31 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar31 - this.handoffArmedAt)) {
			uVar28 = 0;
		}
		else {
			uVar28 = this.handoffArmedRow << 2 | 2;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar10 = Wardraft_CargoPlane_Party._Version_k__BackingField;
		if ((!force) && (iVar10 == this.shownParty)) {
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = Wardraft_Match_Leaderboard.muted;
			if (pSVar17 == null) goto LAB_027c03e0;
			if (((pSVar17._count == this.shownMutes) && (uVar27 == this.shownReported)) && (uVar28 + bVar8 == this.shownSelfMute)) {
				iVar3 = this.shownNames;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar3 == Wardraft_Combat_PlayerNames._Version_k__BackingField) {
					return;
				}
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		this.shownParty = iVar10;
		this.shownNames = iVar3;
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_Leaderboard.muted;
		if (pSVar17 != null) {
			iVar10 = pSVar17._count;
			this.shownReported = uVar27;
			this.shownSelfMute = uVar28 + bVar8;
			this.shownMutes = iVar10;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			b = Wardraft_CargoPlane_Party.get_LeaderUid();
			b_00 = Wardraft_CargoPlane_Party.get_LocalUid();
			this.selfRow = -1;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,__this_00,  Method_System_Collections_Generic_List<PartyMember>_GetEnumerator__);
				uVar26 = 0;
				lVar30 = 0x20;
				SStack_b0._index = SStack_c8._index;
				SStack_b0._version = SStack_c8._version;
				SStack_b0._list = SStack_c8._list;
				SStack_b0._current = SStack_c8._current;
				while( true ) {
					bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_MoveNext__);
					pIVar7 = SStack_b0._current;
					uVar27 = (uint)uVar26;
					if ((!bVar8) || (uVar26 == 0x10)) break;
					pMVar15 = 0x0;
					bVar8 = System_String.op_Equality(SStack_b0._current[1].klass,b_00);
					if (bVar8) {
		LAB_027bfb84:
						iVar10 = 0;
					}
					else {
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar18 = Wardraft_CargoPlane_PlaneParty.UidToActor;
						if (pSVar18 == null) goto LAB_027bfb84;
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar18 = Wardraft_CargoPlane_PlaneParty.UidToActor;
						}
						pMVar15 = pSVar18.method;
						iVar10 = (*(code *)pSVar18.invoke_impl)(pSVar18.method_code,pIVar7[1].klass);
					}
					pSVar19 = this.rowActor;
					if (pSVar19[uVar26] != iVar10) {
						pSVar16 = this.reportedAt;
						pSVar16[uVar26] = -9.0;
					}
					pSVar19[uVar26] = iVar10;
					pSVar20 = this.rowUid;
					pSVar20[uVar26] = pIVar7[1].klass;
					func_0x026009b8((long)pSVar20.m_Items + lVar30 + -0x20);
					if (bVar8) {
						this.selfRow = uVar27;
					}
					pTVar21 = this.nameT;
					pUVar11 = UnityEngine_Component.get_gameObject(pTVar21[uVar26]);
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_Leaderboard.SetActive(pUVar11,true,pMVar15);
					pTVar21 = this.kT;
					pUVar11 = UnityEngine_Component.get_gameObject(pTVar21[uVar26]);
					Wardraft_Match_Leaderboard.SetActive(pUVar11,false,pMVar15);
					pTVar21 = this.dT;
					pUVar11 = UnityEngine_Component.get_gameObject(pTVar21[uVar26]);
					Wardraft_Match_Leaderboard.SetActive(pUVar11,false,pMVar15);
					pUVar22 = this.medal;
					pUVar11 = UnityEngine_Component.get_gameObject(pUVar22[uVar26]);
					Wardraft_Match_Leaderboard.SetActive(pUVar11,false,pMVar15);
					pUVar23 = this.ring;
					Wardraft_Match_Leaderboard.SetActive(pUVar23[uVar26],false,pMVar15);
					pTVar21 = this.placeT;
					pUVar11 = UnityEngine_Component.get_gameObject(pTVar21[uVar26]);
					Wardraft_Match_Leaderboard.SetActive(pUVar11,false,pMVar15);
					pUVar22 = this.crown;
					pUVar11 = UnityEngine_Component.get_gameObject(pUVar22[uVar26]);
					pMVar15 = 0x0;
					bVar9 = System_String.op_Equality(pIVar7[1].klass,b);
					Wardraft_Match_Leaderboard.SetActive(pUVar11,bVar9,pMVar15);
					bVar9 = System_String.op_Equality(pIVar7[1].klass,b_00);
					if (bVar9) {
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar12 = Wardraft_Combat_PlayerNames.Local();
					}
					else {
						pSVar12 = pIVar7[1].monitor;
					}
					pSVar13 = System_Text_StringBuilder.Clear(this.sb);
					pSVar13 = System_Text_StringBuilder.Append(pSVar13,"<noparse>");
					bVar9 = System_String.IsNullOrEmpty(pSVar12);
					value = "PLAYER";
					if (!bVar9) {
						value = pSVar12;
					}
					pSVar13 = System_Text_StringBuilder.Append(pSVar13,value);
					System_Text_StringBuilder.Append(pSVar13,"</noparse>");
					if (bVar8) {
						pSVar13 = System_Text_StringBuilder.Append(this.sb,"  <color=#");
						if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar41 = Wardraft_Match_MatchUi.get_Accent();
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar12 = UnityEngine_ColorUtility.ToHtmlStringRGB(UVar41);
						pSVar13 = System_Text_StringBuilder.Append(pSVar13,pSVar12);
						System_Text_StringBuilder.Append(pSVar13,">YOU</color>");
					}
					else {
						s = *(byte *)((long)&pIVar7[2].klass + 4);
						if (s != 1) {
							pMVar15 = 0x0;
							pSVar12 = Wardraft_CargoPlane_PartyRules.StatusText(s,*(byte *)((long)&pIVar7[2].klass + 5));
							Wardraft_Match_Leaderboard.AppendStatus(this,pSVar12,pMVar15);
						}
					}
					pTVar21 = this.nameT;
					pMVar15 = 0x0;
					TMPro_TMP_Text.SetText(pTVar21[uVar26],this.sb);
					pTVar21 = this.nameT;
					pTVar29 = pTVar21[uVar26];
					fVar38 = 1.0;
					fVar35 = 1.0;
					fVar32 = 1.0;
					fVar31 = 1.0;
					if (!bVar8) {
						uVar28 = (Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished;
						if (iVar10 < 1) {
							if (uVar28 == 0) {
								func_0x02600b6c(0x3f800000,0x3f800000,0x3f800000,0x3f800000);
							}
							pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
							pUVar24 = &pWVar14.subColor;
							pUVar4 = &pWVar14.subColor;
							pUVar5 = &pWVar14.subColor;
							pUVar6 = &pWVar14.subColor;
						}
						else {
							if (uVar28 == 0) {
								func_0x02600b6c(0x3f800000,0x3f800000,0x3f800000,0x3f800000);
							}
							pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
							pUVar24 = &pWVar14.titleColor;
							pUVar4 = &pWVar14.titleColor;
							pUVar5 = &pWVar14.titleColor;
							pUVar6 = &pWVar14.titleColor;
						}
						fVar31 = pUVar24.r;
						fVar32 = pUVar4.g;
						fVar35 = pUVar5.b;
						fVar38 = pUVar6.a;
					}
					if (pTVar29 == null) {
						ThrowNullReferenceException(fVar31,fVar32,fVar35,fVar38);
					}
					(*(pTVar29.klass.vtable)._23_set_color.methodPtr) (pTVar29,(pTVar29.klass.vtable)._23_set_color.method);
					pUVar22 = this.plate;
					pUVar11 = UnityEngine_Component.get_gameObject(pUVar22[uVar26]);
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_Leaderboard.SetActive(pUVar11,bVar8,pMVar15);
					pWVar25 = this.mute;
					bVar9 = 0 < iVar10 && !bVar8;
					Wardraft_Match_UiButton.Show(pWVar25[uVar26],bVar9);
					pWVar25 = this.report;
					Wardraft_Match_UiButton.Show(pWVar25[uVar26],bVar9);
					if (0 < iVar10 && !bVar8) {
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar17 = Wardraft_Match_Leaderboard.muted;
						bVar8 = System_Collections_Generic_HashSet<int>.Contains(pSVar17,iVar10,  Method_System_Collections_Generic_HashSet<int>_Contains__);
						pWVar25 = this.mute;
						pTVar29 = pWVar25[uVar26].Label;
						ppSVar2 = &"UNMUTE";
						if (!bVar8) {
							ppSVar2 = &"MUTE";
						}
						(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,*ppSVar2,(pTVar29.klass.vtable)._66_set_text.method);
						pWVar25 = this.mute;
						pTVar29 = pWVar25[uVar26].Label;
						uVar28 = (Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished;
						if (bVar8) {
							if (uVar28 == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
							pUVar24 = &pWVar14.accentColor;
							pUVar4 = &pWVar14.accentColor;
							pUVar5 = &pWVar14.accentColor;
							pUVar6 = &pWVar14.accentColor;
						}
						else {
							if (uVar28 == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
							pUVar24 = &pWVar14.titleColor;
							pUVar4 = &pWVar14.titleColor;
							pUVar5 = &pWVar14.titleColor;
							pUVar6 = &pWVar14.titleColor;
						}
						uVar36 = (ulong)(uint)pUVar6.a;
						uVar33 = (ulong)(uint)pUVar5.b;
						(*(pTVar29.klass.vtable)._23_set_color.methodPtr) (pUVar24.r,pUVar4.g,uVar33,uVar36,pTVar29, (pTVar29.klass.vtable)._23_set_color.method);
						uVar40 = (undefined4)(uVar36 >> 0x20);
						uVar37 = (undefined4)(uVar33 >> 0x20);
						fVar31 = UnityEngine_Time.get_unscaledTime();
						pSVar16 = this.reportedAt;
						pWVar25 = this.report;
						pTVar29 = pWVar25[uVar26].Label;
						uVar34 = 0;
						fVar31 = fVar31 - pSVar16[uVar26];
						ppSVar2 = &"REPORTED";
						if (2.0 <= fVar31) {
							ppSVar2 = &"REPORT";
						}
						(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,*ppSVar2,(pTVar29.klass.vtable)._66_set_text.method);
						pWVar25 = this.report;
						pTVar29 = pWVar25[uVar26].Label;
						if (2.0 <= fVar31) {
							if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_Combat_DeathScreenSettings.Get();
							fVar31 = (pWVar14.titleColor).r;
							uVar33 = (ulong)(uint)(pWVar14.titleColor).g;
							uVar36 = (ulong)(uint)(pWVar14.titleColor).b;
							uVar39 = (ulong)(uint)(pWVar14.titleColor).a;
						}
						else {
							if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar41 = Wardraft_Match_MatchUi.get_Accent();
							uVar39 = CONCAT44(uVar40,UVar41.a);
							uVar36 = CONCAT44(uVar37,UVar41.b);
							uVar33 = CONCAT44(uVar34,UVar41.g);
							fVar31 = UVar41.r;
						}
						if (pTVar29 == null) {
							ThrowNullReferenceException(fVar31,uVar33,uVar36,uVar39);
						}
						(*(pTVar29.klass.vtable)._23_set_color.methodPtr) (pTVar29,(pTVar29.klass.vtable)._23_set_color.method);
					}
					method = pIVar7[1].klass;
					Wardraft_Match_Leaderboard.ShowHandoff(this,uVar27,method,in_x3);
					uVar26 = uVar26 + 1;
					lVar30 = lVar30 + 8;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_Dispose__);
				if ((this.rows != uVar27) || (force)) {
					this.rows = uVar27;
					Wardraft_Match_Leaderboard.Shape(this,method_00);
				}
				if (uVar27 < 0x10) {
					uVar26 = uVar26 & 0xffffffff;
					do {
						Wardraft_Match_Leaderboard.HideRow(this,(int)uVar26,method);
						uVar28 = (int)uVar26 + 1;
						uVar26 = (ulong)uVar28;
					} while (uVar28 != 0x10);
				}
				if (this.empty != null) {
					pUVar11 = UnityEngine_Component.get_gameObject(this.empty);
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
					}
					Wardraft_Match_Leaderboard.SetActive(pUVar11,uVar27 == 0,method);
					pTVar29 = this.empty;
					if (pTVar29 != null) {
						ppSVar2 = &"CONNECTING TO YOUR PARTY";
						if (uVar27 != 0) {
							ppSVar2 = &"NO PLAYERS YET";
						}
						(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,*ppSVar2,(pTVar29.klass.vtable)._66_set_text.method);
						Wardraft_Match_Leaderboard.ShowSelfMute(this,method_01);
						return;
					}
				}
			}
		}
		LAB_027c03e0:
		ThrowNullReferenceException();
	}

	private void ShowSelfMute()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		UnityEngine_Color_o *pUVar3;
		UnityEngine_Color_o *pUVar4;
		UnityEngine_Color_o *pUVar5;
		bool bVar6;
		UnityEngine_Transform_o *__this_00;
		TMPro_TextMeshPro_o *pTVar7;
		Wardraft_Combat_DeathScreenSettings_o *pWVar8;
		UnityEngine_Color_o *pUVar9;
		Wardraft_Match_UiButton_array *pWVar10;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar11;

		if (this.selfMute != null) {
			Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
			uVar2 = this.selfRow;
			if ((int)uVar2 < 0) {
				return;
			}
			if ((this.selfMute != null) && (pWVar10 = this.mute, pWVar10 != null)) {
				if ((pWVar10[uVar2] != null) && (__this_00 = pWVar10[uVar2].Root, __this_00 != null)) {
					__this_01 = this.selfMute.Root;
					UVar11 = UnityEngine_Transform.get_localPosition(__this_00);
					if (__this_01 != null) {
						UVar11.x = 0.22000001;
						UVar11.z = 0.0;
						UnityEngine_Transform.set_localPosition(__this_01,UVar11);
						if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = Wardraft_Voice_VoiceSelfMute.get_Muted();
						if ((this.selfMute != null) && (pTVar7 = this.selfMute.Label, pTVar7 != null)) {
							ppSVar1 = &"UNMUTE YOURSELF";
							if (!bVar6) {
								ppSVar1 = &"MUTE YOURSELF";
							}
							(*(pTVar7.klass.vtable)._66_set_text.methodPtr) (pTVar7,*ppSVar1,(pTVar7.klass.vtable)._66_set_text.method);
							if (this.selfMute != null) {
								pTVar7 = this.selfMute.Label;
								if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar8 = Wardraft_Combat_DeathScreenSettings.Get();
								if (pWVar8 != null) {
									if (bVar6) {
										pUVar9 = &pWVar8.accentColor;
										pUVar3 = &pWVar8.accentColor;
										pUVar4 = &pWVar8.accentColor;
										pUVar5 = &pWVar8.accentColor;
									}
									else {
										pUVar9 = &pWVar8.titleColor;
										pUVar3 = &pWVar8.titleColor;
										pUVar4 = &pWVar8.titleColor;
										pUVar5 = &pWVar8.titleColor;
									}
									if (pTVar7 != null) {
										(*(pTVar7.klass.vtable)._23_set_color.methodPtr) (pUVar9.r,pUVar3.g,pUVar4.b,pUVar5.a,pTVar7, (pTVar7.klass.vtable)._23_set_color.method);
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

	private void RefreshPlane(bool force)
	{
		float *pfVar1;
		int iVar2;
		System_String_o **ppSVar3;
		int iVar4;
		ushort uVar5;
		uint uVar6;
		UnityEngine_Color_o *pUVar7;
		UnityEngine_Color_o *pUVar8;
		UnityEngine_Color_o *pUVar9;
		bool bVar10;
		int iVar11;
		UnityEngine_GameObject_o *pUVar12;
		System_Text_StringBuilder_o *pSVar13;
		System_String_o *pSVar14;
		Wardraft_Combat_DeathScreenSettings_o *pWVar15;
		VirtualInvokeData *pVVar16;
		long *plVar17;
		undefined8 *puVar18;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *pMVar19;
		System_Single_array *pSVar20;
		System_Collections_Generic_HashSet_int__o *pSVar21;
		System_Int32_array *pSVar22;
		TMPro_TextMeshPro_array *pTVar23;
		UnityEngine_MeshFilter_array *pUVar24;
		UnityEngine_GameObject_array *pUVar25;
		Wardraft_Match_UiButton_array *pWVar26;
		UnityEngine_Color_o *pUVar27;
		System_Collections_Generic_List_string__c *pSVar28;
		long lVar29;
		ulong uVar30;
		int *piVar31;
		uint uVar32;
		UnityEngine_Transform_o *__this_01;
		Wardraft_CargoPlane_PlaneParty_o *__this_02;
		System_Collections_Generic_List_string__o *pSVar33;
		ulong uVar34;
		TMPro_TextMeshPro_o *pTVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		undefined1 auVar41 [16];
		UnityEngine_Color_o UVar42;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;

		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		pIStack_80 = 0x0;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		if (bVar10) {
			Wardraft_Match_Leaderboard.RefreshPartyPlane(this,force,method);
			return;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar19 = 0x0;
		bVar10 = UnityEngine_Object.op_Equality(__this_02,null);
		if (bVar10) {
			return;
		}
		if (this.rows < 1) {
			uVar32 = 0;
		}
		else {
			uVar34 = 0;
			uVar32 = 0;
			do {
				fVar36 = UnityEngine_Time.get_unscaledTime();
				pSVar20 = this.reportedAt;
				if (pSVar20 == null) goto LAB_027c1c38;
				if ((uint)pSVar20.Length <= uVar34) goto LAB_027c1c3c;
				pfVar1 = pSVar20.m_Items + uVar34;
				uVar6 = 1 << (ulong)((uint)uVar34 & 0x1f);
				uVar34 = uVar34 + 1;
				if (2.0 <= fVar36 - *pfVar1) {
					uVar6 = 0;
				}
				uVar32 = uVar6 | uVar32;
			} while ((long)uVar34 < (long)this.rows);
		}
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		if (__this_02 == null) goto LAB_027c1c38;
		iVar11 = Wardraft_CargoPlane_PlaneParty.get_Version(__this_02);
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo);
		}
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar11 = Wardraft_CargoPlane_CodeRoster._Version_k__BackingField + iVar11 * 0x3e5;
		if ((!force) && (iVar11 == this.shownVersion)) {
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar21 = Wardraft_Match_Leaderboard.muted;
			if (pSVar21 == null) goto LAB_027c1c38;
			if (((pSVar21._count == this.shownMutes) && (uVar32 == this.shownReported)) && (this.shownSelfMute == (uint)bVar10)) {
				iVar4 = this.shownNames;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar4 == Wardraft_Combat_PlayerNames._Version_k__BackingField) {
					return;
				}
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		this.shownVersion = iVar11;
		this.shownNames = iVar4;
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar21 = Wardraft_Match_Leaderboard.muted;
		if (pSVar21 == null) goto LAB_027c1c38;
		iVar11 = pSVar21._count;
		this.shownReported = uVar32;
		this.shownMutes = iVar11;
		this.shownSelfMute = (uint)bVar10;
		iVar11 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
		this.selfRow = -1;
		if (__this_02.Members == null) goto LAB_027c1c38;
		System_Collections_Generic_List<int>.GetEnumerator(&SStack_a8,__this_02.Members, Method_System_Collections_Generic_List<int>_GetEnumerator__);
		auStack_90._8_4_ = SStack_a8._index;
		auStack_90._12_4_ = SStack_a8._version;
		auStack_90._0_8_ = SStack_a8._list;
		pIStack_80 = SStack_a8._current;
		for (uVar34 = 0; (bVar10 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar10 && (uVar34 != 0x10)); uVar34 = uVar34 + 1) {
			pSVar22 = this.rowActor;
			iVar4 = (int)pIStack_80;
			if (pSVar22[uVar34] != (int)pIStack_80) {
				pSVar20 = this.reportedAt;
				pSVar20[uVar34] = -9.0;
			}
			iVar2 = 0;
			if ((int)pIStack_80 != iVar11) {
				iVar2 = (int)pIStack_80;
			}
			pSVar22[uVar34] = iVar2;
			if ((int)pIStack_80 == iVar11) {
				this.selfRow = (int)uVar34;
			}
			pTVar23 = this.nameT;
			pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar12,true,pMVar19);
			pTVar23 = this.kT;
			pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
			Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
			pTVar23 = this.dT;
			pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
			Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
			pUVar24 = this.medal;
			pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
			Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
			pUVar25 = this.ring;
			Wardraft_Match_Leaderboard.SetActive(pUVar25[uVar34],false,pMVar19);
			pTVar23 = this.placeT;
			pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
			Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
			pUVar24 = this.crown;
			pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
			Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
			pWVar26 = this.handoff;
			if (pWVar26[uVar34] != null) {
				Wardraft_Match_UiButton.Show(pWVar26[uVar34],false);
			}
			pSVar13 = System_Text_StringBuilder.Clear(this.sb);
			pSVar13 = System_Text_StringBuilder.Append(pSVar13,"<noparse>");
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_Combat_PlayerNames.Of(iVar4);
			pSVar13 = System_Text_StringBuilder.Append(pSVar13,pSVar14);
			System_Text_StringBuilder.Append(pSVar13,"</noparse>");
			if (iVar4 == iVar11) {
				pSVar13 = System_Text_StringBuilder.Append(this.sb,"  <color=#");
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar42 = Wardraft_Match_MatchUi.get_Accent();
				pSVar14 = UnityEngine_ColorUtility.ToHtmlStringRGB(UVar42);
				pSVar13 = System_Text_StringBuilder.Append(pSVar13,pSVar14);
				System_Text_StringBuilder.Append(pSVar13,">YOU</color>");
			}
			pTVar23 = this.nameT;
			pMVar19 = 0x0;
			TMPro_TMP_Text.SetText(pTVar23[uVar34],this.sb);
			pTVar23 = this.nameT;
			pTVar35 = pTVar23[uVar34];
			fVar39 = 1.0;
			fVar38 = 1.0;
			fVar37 = 1.0;
			fVar36 = 1.0;
			if (iVar4 != iVar11) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(0x3f800000,0x3f800000,0x3f800000,0x3f800000);
				}
				pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
				fVar36 = (pWVar15.titleColor).r;
				fVar37 = (pWVar15.titleColor).g;
				fVar38 = (pWVar15.titleColor).b;
				fVar39 = (pWVar15.titleColor).a;
			}
			if (pTVar35 == null) {
				ThrowNullReferenceException(fVar36,fVar37,fVar38,fVar39);
			}
			(*(pTVar35.klass.vtable)._23_set_color.methodPtr) (pTVar35,(pTVar35.klass.vtable)._23_set_color.method);
			pUVar24 = this.plate;
			pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar12,iVar4 == iVar11,pMVar19);
			pWVar26 = this.mute;
			Wardraft_Match_UiButton.Show(pWVar26[uVar34],iVar4 != iVar11);
			pWVar26 = this.report;
			pMVar19 = 0x0;
			Wardraft_Match_UiButton.Show(pWVar26[uVar34],iVar4 != iVar11);
			if (iVar4 != iVar11) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar21 = Wardraft_Match_Leaderboard.muted;
				bVar10 = System_Collections_Generic_HashSet<int>.Contains(pSVar21,iVar4,  Method_System_Collections_Generic_HashSet<int>_Contains__);
				pWVar26 = this.mute;
				pTVar35 = pWVar26[uVar34].Label;
				ppSVar3 = &"UNMUTE";
				if (!bVar10) {
					ppSVar3 = &"MUTE";
				}
				(*(pTVar35.klass.vtable)._66_set_text.methodPtr) (pTVar35,*ppSVar3,(pTVar35.klass.vtable)._66_set_text.method);
				pWVar26 = this.mute;
				pTVar35 = pWVar26[uVar34].Label;
				uVar32 = (Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished;
				if (bVar10) {
					if (uVar32 == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
					pUVar27 = &pWVar15.accentColor;
					pUVar7 = &pWVar15.accentColor;
					pUVar8 = &pWVar15.accentColor;
					pUVar9 = &pWVar15.accentColor;
				}
				else {
					if (uVar32 == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
					pUVar27 = &pWVar15.titleColor;
					pUVar7 = &pWVar15.titleColor;
					pUVar8 = &pWVar15.titleColor;
					pUVar9 = &pWVar15.titleColor;
				}
				(*(pTVar35.klass.vtable)._23_set_color.methodPtr) (pUVar27.r,pUVar7.g,pUVar8.b,pUVar9.a,pTVar35, (pTVar35.klass.vtable)._23_set_color.method);
				fVar36 = UnityEngine_Time.get_unscaledTime();
				pSVar20 = this.reportedAt;
				pWVar26 = this.report;
				pTVar35 = pWVar26[uVar34].Label;
				fVar36 = fVar36 - pSVar20[uVar34];
				pMVar19 = (pTVar35.klass.vtable)._66_set_text.method;
				ppSVar3 = &"REPORTED";
				if (2.0 <= fVar36) {
					ppSVar3 = &"REPORT";
				}
				(*(pTVar35.klass.vtable)._66_set_text.methodPtr)(pTVar35,*ppSVar3);
				pWVar26 = this.report;
				pTVar35 = pWVar26[uVar34].Label;
				if (2.0 <= fVar36) {
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
					fVar36 = (pWVar15.titleColor).r;
					fVar37 = (pWVar15.titleColor).g;
					fVar38 = (pWVar15.titleColor).b;
					fVar39 = (pWVar15.titleColor).a;
				}
				else {
					if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar42 = Wardraft_Match_MatchUi.get_Accent();
					fVar39 = UVar42.a;
					fVar38 = UVar42.b;
					fVar37 = UVar42.g;
					fVar36 = UVar42.r;
				}
				if (pTVar35 == null) {
					ThrowNullReferenceException(fVar36,fVar37,fVar38,fVar39);
				}
				(*(pTVar35.klass.vtable)._23_set_color.methodPtr) (pTVar35,(pTVar35.klass.vtable)._23_set_color.method);
			}
		}
		System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_90, Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar11 = Wardraft_CargoPlane_Destinations.get_Current();
		method_00 = extraout_x1;
		if (iVar11 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_CargoPlane_Destinations.JoinCode;
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo);
			}
			bVar10 = Wardraft_CargoPlane_CodeRoster.IsFor(pSVar14);
			method_00 = extraout_x1_00;
			if (bVar10) {
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar33 = Wardraft_CargoPlane_CodeRoster.away;
				if (pSVar33 != null) {
					pSVar28 = pSVar33.klass;
					uVar5._0_1_ = (pSVar28._2).rank;
					uVar5._1_1_ = (pSVar28._2).minimumAlignment;
					uVar30 = (ulong)uVar5;
					if (uVar30 != 0) {
						piVar31 = &((pSVar28._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar31 + -2)).interfaceType == System_Collections_Generic_IEnumerable<string>_TypeInfo) {
								pVVar16 = &(pSVar28.vtable)._0_Equals + *piVar31;
								goto LAB_027c158c;
							}
							uVar30 = uVar30 - 1;
							piVar31 = piVar31 + 4;
						} while (uVar30 != 0);
					}
					pMVar19 = 0x0;
					pVVar16 = (VirtualInvokeData *)func_0x025e35b8(pSVar33);
		LAB_027c158c:
					plVar17 = (long *)(*pVVar16.methodPtr)(pSVar33,pVVar16.method);
					do {
						lVar29 = *plVar17;
						uVar30 = (ulong)*(ushort *)(lVar29 + 0x12e);
						if (uVar30 != 0) {
							piVar31 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar31 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar18 = (undefined8 *)(lVar29 + (long)*piVar31 * 0x10 + 0x138);
									goto LAB_027c1610;
								}
								uVar30 = uVar30 - 1;
								piVar31 = piVar31 + 4;
							} while (uVar30 != 0);
						}
						pMVar19 = 0x0;
						puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027c1610:
						auVar41 = (*(code *)*puVar18)(plVar17,puVar18[1]);
						method_00 = auVar41._8_8_;
						if ((auVar41._0_8_ & 1) == 0) {
		LAB_027c19c8:
							if (plVar17 == (long *)0x0) goto LAB_027c1a48;
							lVar29 = *plVar17;
							uVar30 = (ulong)*(ushort *)(lVar29 + 0x12e);
							if (uVar30 == 0) goto LAB_027c1a10;
							piVar31 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
							goto LAB_027c19f8;
						}
						lVar29 = *plVar17;
						uVar30 = (ulong)*(ushort *)(lVar29 + 0x12e);
						if (uVar30 != 0) {
							piVar31 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar31 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
									puVar18 = (undefined8 *)(lVar29 + (long)*piVar31 * 0x10 + 0x138);
									goto LAB_027c166c;
								}
								uVar30 = uVar30 - 1;
								piVar31 = piVar31 + 4;
							} while (uVar30 != 0);
						}
						pMVar19 = 0x0;
						puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027c166c:
						auVar41 = (*(code *)*puVar18)(plVar17,puVar18[1]);
						method_00 = auVar41._8_8_;
						if (uVar34 == 0x10) goto LAB_027c19c8;
						pSVar22 = this.rowActor;
						if (pSVar22[uVar34] != -1) {
							pSVar20 = this.reportedAt;
							pSVar20[uVar34] = -9.0;
						}
						pSVar22[uVar34] = -1;
						pTVar23 = this.nameT;
						pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Match_Leaderboard.SetActive(pUVar12,true,pMVar19);
						pTVar23 = this.kT;
						pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pTVar23 = this.dT;
						pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pUVar24 = this.medal;
						if (pUVar24[uVar34] == null)
						{
							ThrowNullReferenceException();
						}
						pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pUVar25 = this.ring;
						Wardraft_Match_Leaderboard.SetActive(pUVar25[uVar34],false,pMVar19);
						pTVar23 = this.placeT;
						pUVar12 = UnityEngine_Component.get_gameObject(pTVar23[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pUVar24 = this.crown;
						if (pUVar24[uVar34] == null)
						{
							ThrowNullReferenceException();
						}
						pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pSVar13 = System_Text_StringBuilder.Clear(this.sb);
						pSVar13 = System_Text_StringBuilder.Append(pSVar13,"<noparse>");
						pSVar13 = System_Text_StringBuilder.Append(pSVar13,auVar41._0_8_);
						pSVar13 = System_Text_StringBuilder.Append(pSVar13,"</noparse>  <color=#");
						pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
						pSVar14 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar15.subColor);
						pSVar13 = System_Text_StringBuilder.Append(pSVar13,pSVar14);
						System_Text_StringBuilder.Append(pSVar13,">IN MATCH</color>");
						pTVar23 = this.nameT;
						pMVar19 = 0x0;
						TMPro_TMP_Text.SetText(pTVar23[uVar34],this.sb);
						pTVar23 = this.nameT;
						pTVar35 = pTVar23[uVar34];
						pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
						(*(pTVar35.klass.vtable)._23_set_color.methodPtr) ((pWVar15.subColor).r,(pWVar15.subColor).g,(pWVar15.subColor).b, (pWVar15.subColor).a,pTVar35,(pTVar35.klass.vtable)._23_set_color.method);
						pUVar24 = this.plate;
						if (pUVar24[uVar34] == null)
						{
							ThrowNullReferenceException();
						}
						pUVar12 = UnityEngine_Component.get_gameObject(pUVar24[uVar34]);
						Wardraft_Match_Leaderboard.SetActive(pUVar12,false,pMVar19);
						pWVar26 = this.mute;
						Wardraft_Match_UiButton.Show(pWVar26[uVar34],false);
						pWVar26 = this.report;
						pMVar19 = 0x0;
						Wardraft_Match_UiButton.Show(pWVar26[uVar34],false);
						uVar34 = uVar34 + 1;
					} while( true );
				}
				goto LAB_027c1c38;
			}
		}
		goto LAB_027c1a48;
		while( true ) {
			uVar30 = uVar30 - 1;
			piVar31 = piVar31 + 4;
			if (uVar30 == 0) break;
		LAB_027c19f8:
			if (*(System_IDisposable_c **)(piVar31 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar29 + (long)*piVar31 * 0x10 + 0x138);
				goto LAB_027c1a2c;
			}
		}
		LAB_027c1a10:
		pMVar19 = 0x0;
		puVar18 = (undefined8 *)func_0x025e35b8(plVar17);
		LAB_027c1a2c:
		(*(code *)*puVar18)(plVar17,puVar18[1]);
		method_00 = extraout_x1_01;
		LAB_027c1a48:
		iVar11 = (int)uVar34;
		if ((iVar11 != this.rows) || (force)) {
			this.rows = iVar11;
			Wardraft_Match_Leaderboard.Shape(this,method_00);
		}
		if (iVar11 < 0x10) {
			uVar34 = uVar34 & 0xffffffff;
			do {
				Wardraft_Match_Leaderboard.HideRow(this,(int)uVar34,pMVar19);
				uVar32 = (int)uVar34 + 1;
				uVar34 = (ulong)uVar32;
			} while (uVar32 != 0x10);
		}
		if (this.empty != null) {
			pUVar12 = UnityEngine_Component.get_gameObject(this.empty);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar12,iVar11 == 0,pMVar19);
			if (this.selfMute != null) {
				Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
				uVar32 = this.selfRow;
				if ((int)uVar32 < 0) {
					return;
				}
				if ((this.selfMute != null) && (pWVar26 = this.mute, pWVar26 != null)) {
					if ((uint)pWVar26.Length <= uVar32) {
		LAB_027c1c3c:
						ThrowIndexOutOfRangeException();
					}
					if ((pWVar26[uVar32] != null) && (__this_00 = pWVar26[uVar32].Root, __this_00 != null)) {
						__this_01 = this.selfMute.Root;
						UVar40 = UnityEngine_Transform.get_localPosition(__this_00);
						if (__this_01 != null) {
							UVar40.x = 0.22000001;
							UVar40.z = 0.0;
							UnityEngine_Transform.set_localPosition(__this_01,UVar40);
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if ((this.selfMute != null) && (pTVar35 = this.selfMute.Label, pTVar35 != null)) {
								ppSVar3 = &"UNMUTE YOURSELF";
								if (!bVar10) {
									ppSVar3 = &"MUTE YOURSELF";
								}
								(*(pTVar35.klass.vtable)._66_set_text.methodPtr) (pTVar35,*ppSVar3,(pTVar35.klass.vtable)._66_set_text.method);
								if (this.selfMute != null) {
									pTVar35 = this.selfMute.Label;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar15 = Wardraft_Combat_DeathScreenSettings.Get();
									if (pWVar15 != null) {
										if (bVar10) {
											pUVar27 = &pWVar15.accentColor;
											pUVar7 = &pWVar15.accentColor;
											pUVar8 = &pWVar15.accentColor;
											pUVar9 = &pWVar15.accentColor;
										}
										else {
											pUVar27 = &pWVar15.titleColor;
											pUVar7 = &pWVar15.titleColor;
											pUVar8 = &pWVar15.titleColor;
											pUVar9 = &pWVar15.titleColor;
										}
										if (pTVar35 != null) {
											(*(pTVar35.klass.vtable)._23_set_color.methodPtr) (pUVar27.r,pUVar7.g,pUVar8.b,pUVar9.a,pTVar35, (pTVar35.klass.vtable)._23_set_color.method);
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
		LAB_027c1c38:
		ThrowNullReferenceException();
	}

	private void Refresh(bool force)
	{
		float *pfVar1;
		void **ppvVar2;
		System_String_o **ppSVar3;
		ushort uVar4;
		UnityEngine_Color_o *pUVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		Il2CppObject *pIVar8;
		bool bVar9;
		int iVar10;
		int iVar11;
		Wardraft_CargoPlane_Party_c *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *ranked;
		VirtualInvokeData *pVVar12;
		long *plVar13;
		undefined8 *puVar14;
		Il2CppClass *pIVar15;
		System_String_o *pSVar16;
		UnityEngine_GameObject_o *pUVar17;
		System_Text_StringBuilder_o *pSVar18;
		Wardraft_Combat_DeathScreenSettings_o *pWVar19;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppClass *uid;
		MethodInfo *pMVar20;
		MethodInfo *in_x3;
		int actor;
		MethodInfo *in_x5;
		System_Single_array *pSVar21;
		System_Collections_Generic_HashSet_int__o *pSVar22;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar23;
		long lVar24;
		System_Int32_array *pSVar25;
		System_String_array *pSVar26;
		TMPro_TextMeshPro_array *pTVar27;
		UnityEngine_MeshFilter_array *pUVar28;
		UnityEngine_GameObject_array *pUVar29;
		Wardraft_Match_UiButton_array *pWVar30;
		UnityEngine_Color_o *pUVar31;
		ulong uVar32;
		System_Func_string__int__o *pSVar33;
		int *piVar34;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Match_MatchDirector_o *x;
		System_Collections_Generic_List_PartyMember__o *__this_02;
		ulong uVar35;
		TMPro_TextMeshPro_o *pTVar36;
		uint uVar37;
		uint uVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		if (this.planeMode != false) {
			Wardraft_Match_Leaderboard.RefreshPlane(this,force,method);
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		uid = 0x0;
		bVar9 = UnityEngine_Object.op_Equality(x,null);
		if (bVar9) {
			return;
		}
		if (this.rows < 1) {
			uVar37 = 0;
		}
		else {
			uVar35 = 0;
			uVar37 = 0;
			do {
				fVar39 = UnityEngine_Time.get_unscaledTime();
				pSVar21 = this.reportedAt;
				if (pSVar21 == null) goto LAB_027bb5ac;
				if ((uint)pSVar21.Length <= uVar35) goto LAB_027bb5b0;
				pfVar1 = pSVar21.m_Items + uVar35;
				uVar38 = 1 << (ulong)((uint)uVar35 & 0x1f);
				uVar35 = uVar35 + 1;
				if (2.0 <= fVar39 - *pfVar1) {
					uVar38 = 0;
				}
				uVar37 = uVar38 | uVar37;
			} while ((long)uVar35 < (long)this.rows);
		}
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		if ((this.handoffArmedRow < 0) || (fVar39 = UnityEngine_Time.get_unscaledTime(), 3.0 <= fVar39 - this.handoffArmedAt)) {
			uVar38 = 0;
		}
		else {
			uVar38 = this.handoffArmedRow << 2 | 2;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar11 = Wardraft_CargoPlane_Party._Version_k__BackingField;
		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
		}
		iVar10 = Wardraft_Match_Leaderboard.DeadSignature(method_00);
		iVar10 = iVar10 + iVar11 * 0x1f;
		if (!force) {
			if ((x == null) || (x.Roster == null)) goto LAB_027bb5ac;
			iVar11 = Wardraft_Match_MatchRoster.get_Version(x.Roster);
			if ((iVar11 == this.shownVersion) && (iVar10 == this.shownParty)) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar22 = Wardraft_Match_Leaderboard.muted;
				if (pSVar22 == null) goto LAB_027bb5ac;
				if (((pSVar22._count == this.shownMutes) && (uVar37 == this.shownReported)) && (uVar38 + bVar9 == this.shownSelfMute)) {
					iVar11 = this.shownNames;
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (iVar11 == Wardraft_Combat_PlayerNames._Version_k__BackingField)
					{
						return;
					}
				}
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar11 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		this.shownParty = iVar10;
		this.shownNames = iVar11;
		if ((x != null) && (x.Roster != null)) {
			iVar11 = Wardraft_Match_MatchRoster.get_Version(x.Roster);
			this.shownVersion = iVar11;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar22 = Wardraft_Match_Leaderboard.muted;
			if (pSVar22 != null) {
				iVar11 = pSVar22._count;
				this.shownReported = uVar37;
				this.shownSelfMute = uVar38 + bVar9;
				this.shownMutes = iVar11;
				if (x.Roster != null) {
					ranked = Wardraft_Match_MatchRoster.get_Ranked(x.Roster);
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
					}
					bVar9 = Wardraft_Match_MatchRoster.AnyKills(ranked);
					this.anyKills = bVar9;
					this.selfRow = -1;
					if (ranked != null) {
						pSVar23 = ranked.klass;
						uVar4._0_1_ = (pSVar23._2).rank;
						uVar4._1_1_ = (pSVar23._2).minimumAlignment;
						uVar35 = (ulong)uVar4;
						if (uVar35 != 0) {
							piVar34 = &((pSVar23._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
									pVVar12 = pSVar23.vtable + *piVar34;
									goto LAB_027baca0;
								}
								uVar35 = uVar35 - 1;
								piVar34 = piVar34 + 4;
							} while (uVar35 != 0);
						}
						uid = 0x0;
						pVVar12 = (VirtualInvokeData *)func_0x025e35b8(ranked);
		LAB_027baca0:
						plVar13 = (long *)(*pVVar12.methodPtr)(ranked,pVVar12.method);
						uVar35 = 0;
						do {
							lVar24 = *plVar13;
							uVar32 = (ulong)*(ushort *)(lVar24 + 0x12e);
							if (uVar32 != 0) {
								piVar34 = (int *)(*(long *)(lVar24 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar34 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar14 = (undefined8 *)(lVar24 + (long)*piVar34 * 0x10 + 0x138);
										goto LAB_027bad14;
									}
									uVar32 = uVar32 - 1;
									piVar34 = piVar34 + 4;
								} while (uVar32 != 0);
							}
							uid = 0x0;
							puVar14 = (undefined8 *)func_0x025e35b8(plVar13);
		LAB_027bad14:
							uVar32 = (*(code *)*puVar14)(plVar13,puVar14[1]);
							if ((uVar32 & 1) == 0) {
		LAB_027bae4c:
								if (plVar13 == (long *)0x0) goto LAB_027baebc;
								lVar24 = *plVar13;
								uVar32 = (ulong)*(ushort *)(lVar24 + 0x12e);
								if (uVar32 == 0) goto LAB_027bae94;
								piVar34 = (int *)(*(long *)(lVar24 + 0xb0) + 8);
								goto LAB_027bae7c;
							}
							lVar24 = *plVar13;
							uVar32 = (ulong)*(ushort *)(lVar24 + 0x12e);
							if (uVar32 != 0) {
								piVar34 = (int *)(*(long *)(lVar24 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar34 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
										puVar14 = (undefined8 *)(lVar24 + (long)*piVar34 * 0x10 + 0x138);
										goto LAB_027bad70;
									}
									uVar32 = uVar32 - 1;
									piVar34 = piVar34 + 4;
								} while (uVar32 != 0);
							}
							uid = 0x0;
							puVar14 = (undefined8 *)func_0x025e35b8(plVar13);
		LAB_027bad70:
							pIVar15 = (*(code *)*puVar14)(plVar13,puVar14[1]);
							if (0xf < uVar35) goto LAB_027bae4c;
							bVar9 = Wardraft_Match_RosterEntry.get_Connected(pIVar15);
							if ((((bVar9) || (*(bool *)((long)&(pIVar15._1).byval_arg.bits + 1) != false)) || (*(int *)&(pIVar15._1).byval_arg.data != 0)) || (*(int *)((long)&(pIVar15._1).byval_arg.data + 4) != 0)) {
								iVar11 = *(int *)&(pIVar15._1).name;
								iVar10 = x._LocalUid_k__BackingField;
								bVar9 = Wardraft_Match_RosterEntry.get_Connected(pIVar15);
								if (bVar9) {
									actor = *(int *)((long)&(pIVar15._1).name + 4);
								}
								else {
									actor = 0;
								}
								pSVar25 = this.rowActor;
								if (pSVar25[uVar35] != actor) {
									pSVar21 = this.reportedAt;
									pSVar21[uVar35] = -9.0;
								}
								pSVar25[uVar35] = actor;
								if (iVar11 == iVar10) {
									this.selfRow = (int)uVar35;
								}
								in_x3 = (ulong)(iVar11 == iVar10);
								Wardraft_Match_Leaderboard.SetRow(this,(int)uVar35,pIVar15,iVar11 == iVar10,actor,in_x5);
								uVar35 = uVar35 + 1;
								uid = pIVar15;
							}
						} while( true );
					}
				}
			}
		}
		goto LAB_027bb5ac;
		LAB_027bb39c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_Dispose__);
		uVar35 = uVar35 & 0xffffffff;
		pMVar20 = extraout_x1_00;
		goto LAB_027bb3bc;
		while( true ) {
			uVar32 = uVar32 - 1;
			piVar34 = piVar34 + 4;
			if (uVar32 == 0) break;
		LAB_027bae7c:
			if (*(System_IDisposable_c **)(piVar34 + -2) == System_IDisposable_TypeInfo) {
				puVar14 = (undefined8 *)(lVar24 + (long)*piVar34 * 0x10 + 0x138);
				goto LAB_027baeb0;
			}
		}
		LAB_027bae94:
		uid = 0x0;
		puVar14 = (undefined8 *)func_0x025e35b8(plVar13);
		LAB_027baeb0:
		(*(code *)*puVar14)(plVar13,puVar14[1]);
		LAB_027baebc:
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_CargoPlane_Party.Members;
		bVar9 = Wardraft_CargoPlane_Party.get_Synced();
		pMVar20 = extraout_x1;
		if (bVar9) {
			if (__this_02 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_02,  Method_System_Collections_Generic_List<PartyMember>_GetEnumerator__);
				uVar35 = uVar35 & 0xffffffff;
				SStack_90._index = SStack_a8._index;
				SStack_90._version = SStack_a8._version;
				SStack_90._list = SStack_a8._list;
				SStack_90._current = SStack_a8._current;
		LAB_027baf38:
				do {
					bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<PartyMember>_MoveNext__);
					pIVar8 = SStack_90._current;
					if ((!bVar9) || (0xf < uVar35)) goto LAB_027bb39c;
					pIVar15 = SStack_90._current[1].klass;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_CargoPlane_Party.get_LocalUid();
					uid = 0x0;
					bVar9 = System_String.op_Equality(pIVar15,pSVar16);
				} while (bVar9);
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				pSVar33 = Wardraft_CargoPlane_PlaneParty.UidToActor;
				if (pSVar33 != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
						pSVar33 = Wardraft_CargoPlane_PlaneParty.UidToActor;
					}
					uid = pSVar33.method;
					iVar11 = (*(code *)pSVar33.invoke_impl)(pSVar33.method_code,pIVar8[1].klass);
					if (0 < iVar11) goto LAB_027baf38;
				}
				pSVar25 = this.rowActor;
				if (pSVar25[uVar35] != -1) {
					pSVar21 = this.reportedAt;
					pSVar21[uVar35] = -9.0;
				}
				pSVar25[uVar35] = -1;
				pSVar26 = this.rowUid;
				pSVar26[uVar35] = pIVar8[1].klass;
				func_0x026009b8();
				pTVar27 = this.nameT;
				pUVar17 = UnityEngine_Component.get_gameObject(pTVar27[uVar35]);
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_Leaderboard.SetActive(pUVar17,true,uid);
				pTVar27 = this.kT;
				pUVar17 = UnityEngine_Component.get_gameObject(pTVar27[uVar35]);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,false,uid);
				pTVar27 = this.dT;
				pUVar17 = UnityEngine_Component.get_gameObject(pTVar27[uVar35]);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,false,uid);
				pUVar28 = this.medal;
				pUVar17 = UnityEngine_Component.get_gameObject(pUVar28[uVar35]);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,false,uid);
				pUVar29 = this.ring;
				Wardraft_Match_Leaderboard.SetActive(pUVar29[uVar35],false,uid);
				pTVar27 = this.placeT;
				pUVar17 = UnityEngine_Component.get_gameObject(pTVar27[uVar35]);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,false,uid);
				pUVar28 = this.crown;
				pUVar17 = UnityEngine_Component.get_gameObject(pUVar28[uVar35]);
				pIVar15 = pIVar8[1].klass;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = Wardraft_CargoPlane_Party.IsLeader(pIVar15);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,bVar9,uid);
				pSVar18 = System_Text_StringBuilder.Clear(this.sb);
				pSVar18 = System_Text_StringBuilder.Append(pSVar18,"<noparse>");
				bVar9 = System_String.IsNullOrEmpty(pIVar8[1].monitor);
				ppvVar2 = &"PLAYER";
				if (!bVar9) {
					ppvVar2 = &pIVar8[1].monitor;
				}
				pSVar18 = System_Text_StringBuilder.Append(pSVar18,*ppvVar2);
				System_Text_StringBuilder.Append(pSVar18,"</noparse>");
				pMVar20 = 0x0;
				pSVar16 = Wardraft_CargoPlane_PartyRules.StatusText(*(byte *)((long)&pIVar8[2].klass + 4), *(byte *)((long)&pIVar8[2].klass + 5));
				Wardraft_Match_Leaderboard.AppendStatus(this,pSVar16,pMVar20);
				pTVar27 = this.nameT;
				pMVar20 = 0x0;
				TMPro_TMP_Text.SetText(pTVar27[uVar35],this.sb);
				pTVar27 = this.nameT;
				pTVar36 = pTVar27[uVar35];
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar19 = Wardraft_Combat_DeathScreenSettings.Get();
				(*(pTVar36.klass.vtable)._23_set_color.methodPtr) ((pWVar19.subColor).r,(pWVar19.subColor).g,(pWVar19.subColor).b, (pWVar19.subColor).a,pTVar36,(pTVar36.klass.vtable)._23_set_color.method);
				pUVar28 = this.plate;
				pUVar17 = UnityEngine_Component.get_gameObject(pUVar28[uVar35]);
				Wardraft_Match_Leaderboard.SetActive(pUVar17,false,pMVar20);
				pWVar30 = this.mute;
				Wardraft_Match_UiButton.Show(pWVar30[uVar35],false);
				pWVar30 = this.report;
				Wardraft_Match_UiButton.Show(pWVar30[uVar35],false);
				uid = pIVar8[1].klass;
				Wardraft_Match_Leaderboard.ShowHandoff(this,(int)uVar35,uid,in_x3);
				uVar35 = uVar35 + 1;
				goto LAB_027baf38;
			}
			goto LAB_027bb5ac;
		}
		LAB_027bb3bc:
		iVar11 = (int)uVar35;
		if ((iVar11 != this.rows) || (force)) {
			this.rows = iVar11;
			Wardraft_Match_Leaderboard.Shape(this,pMVar20);
		}
		if (iVar11 < 0x10) {
			uVar35 = uVar35 & 0xffffffff;
			do {
				Wardraft_Match_Leaderboard.HideRow(this,(int)uVar35,uid);
				uVar37 = (int)uVar35 + 1;
				uVar35 = (ulong)uVar37;
			} while (uVar37 != 0x10);
		}
		if (this.empty != null) {
			pUVar17 = UnityEngine_Component.get_gameObject(this.empty);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar17,iVar11 == 0,uid);
			if (this.selfMute != null) {
				Wardraft_Match_UiButton.Show(this.selfMute,(bool)((byte)~(byte)((uint)this.selfRow >> 0x18) >> 7));
				uVar37 = this.selfRow;
				if ((int)uVar37 < 0) {
					return;
				}
				if ((this.selfMute != null) && (pWVar30 = this.mute, pWVar30 != null)) {
					if ((uint)pWVar30.Length <= uVar37) {
		LAB_027bb5b0:
						ThrowIndexOutOfRangeException();
					}
					if ((pWVar30[uVar37] != null) && (__this_00 = pWVar30[uVar37].Root, __this_00 != null)) {
						__this_01 = this.selfMute.Root;
						UVar40 = UnityEngine_Transform.get_localPosition(__this_00);
						if (__this_01 != null) {
							UVar40.x = 0.22000001;
							UVar40.z = 0.0;
							UnityEngine_Transform.set_localPosition(__this_01,UVar40);
							if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar9 = Wardraft_Voice_VoiceSelfMute.get_Muted();
							if ((this.selfMute != null) && (pTVar36 = this.selfMute.Label, pTVar36 != null)) {
								ppSVar3 = &"UNMUTE YOURSELF";
								if (!bVar9) {
									ppSVar3 = &"MUTE YOURSELF";
								}
								(*(pTVar36.klass.vtable)._66_set_text.methodPtr) (pTVar36,*ppSVar3,(pTVar36.klass.vtable)._66_set_text.method);
								if (this.selfMute != null) {
									pTVar36 = this.selfMute.Label;
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar19 = Wardraft_Combat_DeathScreenSettings.Get();
									if (pWVar19 != null) {
										if (bVar9) {
											pUVar31 = &pWVar19.accentColor;
											pUVar5 = &pWVar19.accentColor;
											pUVar6 = &pWVar19.accentColor;
											pUVar7 = &pWVar19.accentColor;
										}
										else {
											pUVar31 = &pWVar19.titleColor;
											pUVar5 = &pWVar19.titleColor;
											pUVar6 = &pWVar19.titleColor;
											pUVar7 = &pWVar19.titleColor;
										}
										if (pTVar36 != null) {
											(*(pTVar36.klass.vtable)._23_set_color.methodPtr) (pUVar31.r,pUVar5.g,pUVar6.b,pUVar7.a,pTVar36, (pTVar36.klass.vtable)._23_set_color.method);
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
		LAB_027bb5ac:
		ThrowNullReferenceException();
	}

	private void SetRow(int i, RosterEntry e, bool me, int actor)
	{
		System_String_o *value;
		System_String_o **ppSVar1;
		int place;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		UnityEngine_Color_o *pUVar4;
		bool bVar5;
		bool on;
		UnityEngine_GameObject_o *pUVar6;
		System_String_o *pSVar7;
		System_Text_StringBuilder_o *pSVar8;
		Wardraft_Combat_DeathScreenSettings_o *pWVar9;
		UnityEngine_Mesh_o *value_00;
		System_Collections_Generic_HashSet_int__o *__this_00;
		Wardraft_Match_RosterEntry_o *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar10;
		TMPro_TextMeshPro_array *pTVar11;
		System_Func_int__string__o *pSVar12;
		System_String_array *pSVar13;
		UnityEngine_MeshFilter_array *pUVar14;
		UnityEngine_GameObject_array *pUVar15;
		UnityEngine_Color_o *pUVar16;
		System_Single_array *pSVar17;
		Wardraft_Match_UiButton_array *pWVar18;
		UnityEngine_MeshFilter_o *__this_01;
		TMPro_TextMeshPro_o *pTVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Color_o UVar24;

		pMVar10 = (ulong)me;
		method_00 = e;
		pTVar11 = this.nameT;
		if (pTVar11 == null) goto LAB_027c2c48;
		if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
		if (pTVar11[i] != null) {
			pUVar6 = UnityEngine_Component.get_gameObject(pTVar11[i]);
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
			}
			Wardraft_Match_Leaderboard.SetActive(pUVar6,true,method_00);
			pTVar11 = this.kT;
			if (pTVar11 != null) {
				if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
				if (pTVar11[i] != null) {
					pUVar6 = UnityEngine_Component.get_gameObject(pTVar11[i]);
					Wardraft_Match_Leaderboard.SetActive(pUVar6,true,method_00);
					pTVar11 = this.dT;
					if (pTVar11 != null) {
						if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
						if (pTVar11[i] != null) {
							pUVar6 = UnityEngine_Component.get_gameObject(pTVar11[i]);
							Wardraft_Match_Leaderboard.SetActive(pUVar6,true,method_00);
							if (me) {
								if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Combat_PlayerNames.Local();
							}
							else if (actor < 1) {
								if (e == null) goto LAB_027c2c48;
								pSVar7 = e.name;
							}
							else {
								if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Combat_PlayerNames.Of(actor);
							}
							if ((this.sb != null) && (pSVar8 = System_Text_StringBuilder.Clear(this.sb), pSVar8 != null)) {
								pSVar8 = System_Text_StringBuilder.Append(pSVar8,"<noparse>");
								bVar5 = System_String.IsNullOrEmpty(pSVar7);
								if (pSVar8 != null) {
									value = "PLAYER";
									if (!bVar5) {
										value = pSVar7;
									}
									pSVar8 = System_Text_StringBuilder.Append(pSVar8,value);
									if (pSVar8 != null) {
										System_Text_StringBuilder.Append(pSVar8,"</noparse>");
										if (me) {
											if (this.sb == null) goto LAB_027c2c48;
											pSVar8 = System_Text_StringBuilder.Append(this.sb,"  <color=#");
											if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo);
											}
											UVar24 = Wardraft_Match_MatchUi.get_Accent();
											pSVar7 = UnityEngine_ColorUtility.ToHtmlStringRGB(UVar24);
											if ((pSVar8 == null) || (pSVar8 = System_Text_StringBuilder.Append(pSVar8,pSVar7), pSVar8 == null)) goto LAB_027c2c48;
											System_Text_StringBuilder.Append(pSVar8,">YOU</color>");
											if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar7 = Wardraft_CargoPlane_Party.get_LocalUid();
										}
										else {
											pSVar7 = "";
											if (0 < actor) {
												if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar12 = Wardraft_CargoPlane_PlaneParty.ActorToUid;
												pSVar7 = "";
												if (pSVar12 != null) {
													if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pSVar12 = Wardraft_CargoPlane_PlaneParty. ActorToUid;
														if (pSVar12 == null) goto LAB_027c2c48;
													}
													pSVar7 =  (*(code *)pSVar12.invoke_impl) (pSVar12.method_code,actor,pSVar12.method);
												}
											}
										}
										pSVar13 = this.rowUid;
										if (pSVar13 != null) {
											if ((uint)pSVar13.Length <= (uint)i) {
		LAB_027c2c4c:
												ThrowIndexOutOfRangeException();
											}
											pSVar13[i] = pSVar7;
											func_0x026009b8(pSVar13.m_Items + i,pSVar7);
											if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = Wardraft_CargoPlane_Party.get_Synced();
											if (bVar5) {
												if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar5 = Wardraft_CargoPlane_Party.IsLeader(pSVar7);
											}
											else {
												bVar5 = false;
											}
											pTVar11 = this.nameT;
											if (pTVar11 != null) {
												if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
												if (pTVar11[i] != null) {
													TMPro_TMP_Text.SetText(pTVar11[i],this.sb);
													pTVar11 = this.nameT;
													if (pTVar11 != null) {
														if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
														pTVar19 = pTVar11[i];
														fVar23 = 1.0;
														fVar22 = 1.0;
														fVar21 = 1.0;
														fVar20 = 1.0;
														if (!me) {
															if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(0x3f800000,0x3f800000,0x3f800000,0x3f800000);
															}
															pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
															if (pWVar9 == null) goto LAB_027c2c48;
															fVar20 = (pWVar9.titleColor).r;
															fVar21 = (pWVar9.titleColor).g;
															fVar22 = (pWVar9.titleColor).b;
															fVar23 = (pWVar9.titleColor).a;
														}
														if (pTVar19 != null) {
															(*(pTVar19.klass.vtable)._23_set_color.methodPtr) (fVar20,fVar21,fVar22,fVar23,pTVar19, (pTVar19.klass.vtable)._23_set_color.method);
															pTVar11 = this.kT;
															if (pTVar11 != null) {
																if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
																if ((e != null) && (pTVar11[i] != null)) {
																	TMPro_TMP_Text.SetText(pTVar11[i], "{0}",(float)e.kills);
																	pTVar11 = this.dT;
																	if (pTVar11 != null) {
																		if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
																		if (pTVar11[i] != null) {
																			method_01 = 0x0;
																			TMPro_TMP_Text.SetText(pTVar11[i], "{0}",(float)e.deaths);
																			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			on = Wardraft_Match_MatchRoster.EarnsMedal(e);
																			pUVar14 = this.crown;
																			if (pUVar14 != null) {
																				if ((uint)pUVar14.Length <= (uint)i) goto LAB_027c2c4c;
																				if (pUVar14[i] != null) {
																					pUVar6 = UnityEngine_Component.get_gameObject( pUVar14[i]);
																					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																					}
																					Wardraft_Match_Leaderboard.SetActive(pUVar6,bVar5,method_01);
																					if ((actor < 1) || (me)) {
																						pWVar18 = this.handoff;
																						if (pWVar18 == null) goto LAB_027c2c48;
																						if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																						if (pWVar18[i] == null) goto LAB_027c2c48;
																						pSVar7 = 0x0;
																						Wardraft_Match_UiButton.Show(pWVar18[i],false);
																					}
																					else {
																						Wardraft_Match_Leaderboard.ShowHandoff(this,i,pSVar7,pMVar10);
																					}
																					pUVar14 = this.medal;
																					if (pUVar14 != null) {
																						if ((uint)pUVar14.Length <= (uint)i) goto LAB_027c2c4c;
																						if (pUVar14[i] != null) {
																							pUVar6 = UnityEngine_Component.get_gameObject( pUVar14[i]);
																							if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																								func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																							}
																							Wardraft_Match_Leaderboard.SetActive(pUVar6,on,pSVar7);
																							pUVar15 = this.ring;
																							if (pUVar15 != null) {
																								if ((uint)pUVar15.Length <= (uint)i) goto LAB_027c2c4c;
																								Wardraft_Match_Leaderboard.SetActive(pUVar15[i],false, pSVar7);
																								if (on) {
																									pUVar14 = this.medal;
																									if (pUVar14 == null) goto LAB_027c2c48;
																									if ((uint)pUVar14.Length <= (uint)i) goto LAB_027c2c4c;
																									__this_01 = pUVar14[i];
																									place = e.place;
																									if ((Wardraft_Match_MatchUi_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									value_00 = Wardraft_Match_MatchUi.MedalMesh(place);
																									if (__this_01 == null) goto LAB_027c2c48;
																									UnityEngine_MeshFilter.set_sharedMesh(__this_01,value_00);
																								}
																								bVar5 = this.anyKills;
																								if ((Wardraft_Match_MatchRoster_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								pMVar10 = 0x0;
																								bVar5 = Wardraft_Match_MatchRoster.ShowsPlaceNumber(e,bVar5 != false);
																								pTVar11 = this.placeT;
																								if (pTVar11 != null) {
																									if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
																									if (pTVar11[i] != null) {
																										pUVar6 = UnityEngine_Component.get_gameObject( pTVar11[i]);
																										if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																										}
																										Wardraft_Match_Leaderboard.SetActive(pUVar6,bVar5,pMVar10);
																										if (bVar5) {
																											pTVar11 = this.placeT;
																											if (pTVar11 == null) goto LAB_027c2c48;
																											if ((uint)pTVar11.Length <= (uint)i) goto LAB_027c2c4c;
																											if (pTVar11[i] == null) goto LAB_027c2c48;
																											pMVar10 = 0x0;
																											TMPro_TMP_Text.SetText( pTVar11[i], "{0}",(float)e.place);
																										}
																										pUVar14 = this.plate;
																										if (pUVar14 != null) {
																											if ((uint)pUVar14.Length <= (uint)i) goto LAB_027c2c4c;
																											if ( pUVar14[i] != null) {
																												pUVar6 = UnityEngine_Component.get_gameObject(pUVar14[i]);
																												if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																													func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																										}
																										Wardraft_Match_Leaderboard.SetActive(pUVar6,me,pMVar10);
																										pWVar18 = this.mute;
																										if (pWVar18 != null) {
																											if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																											if (pWVar18[i] != null) {
																												bVar5 = 0 < actor && !me;
																												Wardraft_Match_UiButton.Show(pWVar18[i],bVar5);
																												pWVar18 = this.report;
																												if (pWVar18 != null) {
																													if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																													if (pWVar18[i] != null) {
																														Wardraft_Match_UiButton.Show(pWVar18[i],bVar5);
																														if (0 >= actor || me) {
																															return;
																														}
																														if ((Wardraft_Match_Leaderboard_TypeInfo. _2).cctor_finished == 0) {
																															func_0x02600b6c();
																														}
																														__this_00 = Wardraft_Match_Leaderboard_TypeInfo.static_fields .muted;
																										if (__this_00 !=  0x0) {
																											bVar5 = System_Collections_Generic_HashSet<int>.Contains(__this_00,actor, 

																										Method_System_Collections_Generic_HashSet<int>_Contains__);
																										pWVar18 = this.mute;
																										if (pWVar18 != null) {
																											if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																											if ((pWVar18[i] != null) && (pTVar19 = pWVar18[i].Label, pTVar19 != null)) {
																												ppSVar1 = &"UNMUTE";
																												if (!bVar5) {
																													ppSVar1 = &"MUTE";
																												}
																												(*(pTVar19.klass.vtable)._66_set_text. methodPtr)(pTVar19,*ppSVar1, (pTVar19.klass.vtable). _66_set_text.method);
																												pWVar18 = this.mute;
																												if (pWVar18 != null) {
																													if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																													if (pWVar18[i] != null) {
																														pTVar19 = pWVar18[i].Label;
																														if ((Wardraft_Match_Leaderboard_TypeInfo. _2).cctor_finished == 0) {
																															func_0x02600b6c();
																														}
																														pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
																										if (pWVar9 != null) {
																											if (bVar5) {
																												pUVar16 = &pWVar9.accentColor;
																												pUVar2 = &pWVar9.accentColor;
																												pUVar3 = &pWVar9.accentColor;
																												pUVar4 = &pWVar9.accentColor;
																											}
																											else {
																												pUVar16 = &pWVar9.titleColor;
																												pUVar2 = &pWVar9.titleColor;
																												pUVar3 = &pWVar9.titleColor;
																												pUVar4 = &pWVar9.titleColor;
																											}
																											if (pTVar19 != null) {
																												(*(pTVar19.klass.vtable)._23_set_color. methodPtr)(pUVar16.r,pUVar2.g,pUVar3.b, pUVar4.a,pTVar19, (pTVar19.klass.vtable). _23_set_color.method);
																												fVar20 = UnityEngine_Time.get_unscaledTime();
																												pSVar17 = this.reportedAt;
																												if (pSVar17 != null) {
																													if ((uint)pSVar17.Length <= (uint)i) goto LAB_027c2c4c;
																													pWVar18 = this.report;
																													if (pWVar18 != null) {
																														if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																														if ((pWVar18[i] != null) && (pTVar19 = pWVar18[i].Label, pTVar19 != null))
																														{
																															fVar20 = fVar20 - pSVar17[i];
																															ppSVar1 = &"REPORTED";
																															if (2.0 <= fVar20) {
																																ppSVar1 = &"REPORT";
																															}
																															(*(pTVar19.klass.vtable)._66_set_text. methodPtr)(pTVar19,*ppSVar1, (pTVar19.klass.vtable). _66_set_text.method);
																															pWVar18 = this.report;
																															if (pWVar18 != null) {
																																if ((uint)pWVar18.Length <= (uint)i) goto LAB_027c2c4c;
																																if (pWVar18[i] != null)
																																{
																																	pTVar19 = pWVar18[i].Label;
																																	if (2.0 <= fVar20) {
																																		if ((Wardraft_Match_Leaderboard_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
																										if (pWVar9 == null) goto LAB_027c2c48;
																										fVar20 = (pWVar9.titleColor).r;
																										fVar21 = (pWVar9.titleColor).g;
																										fVar22 = (pWVar9.titleColor).b;
																										fVar23 = (pWVar9.titleColor).a;
																										}
																										else {
																											if ((Wardraft_Match_MatchUi_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											UVar24 = Wardraft_Match_MatchUi.get_Accent();
																											fVar23 = UVar24.a;
																											fVar22 = UVar24.b;
																											fVar21 = UVar24.g;
																											fVar20 = UVar24.r;
																										}
																										if (pTVar19 != null) {
																											(*(pTVar19.klass.vtable)._23_set_color. methodPtr)(fVar20,fVar21,fVar22,fVar23,pTVar19,(pTVar19.klass.vtable). _23_set_color.method);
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
		LAB_027c2c48:
		ThrowNullReferenceException();
	}

	private void HideRow(int i)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		Wardraft_Match_UiButton_o *pWVar3;
		UnityEngine_MeshFilter_o *pUVar4;
		UnityEngine_Mesh_o *pUVar5;
		MethodInfo *method_00;
		TMPro_TextMeshPro_array *pTVar6;
		UnityEngine_MeshFilter_array *pUVar7;
		UnityEngine_GameObject_array *pUVar8;
		Wardraft_Match_UiButton_array *pWVar9;
		UnityEngine_Mesh_array *pUVar10;
		UnityEngine_Object_o *x;

		pTVar6 = this.nameT;
		if (pTVar6 != null) {
			if ((uint)pTVar6.Length <= (uint)i) goto LAB_027bd828;
			if (pTVar6[i] != null) {
				pUVar2 = UnityEngine_Component.get_gameObject(pTVar6[i]);
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
				}
				Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
				pTVar6 = this.kT;
				if (pTVar6 != null) {
					if ((uint)pTVar6.Length <= (uint)i) goto LAB_027bd828;
					if (pTVar6[i] != null) {
						pUVar2 = UnityEngine_Component.get_gameObject(pTVar6[i]);
						Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
						pTVar6 = this.dT;
						if (pTVar6 != null) {
							if ((uint)pTVar6.Length <= (uint)i) goto LAB_027bd828;
							if (pTVar6[i] != null) {
								pUVar2 = UnityEngine_Component.get_gameObject(pTVar6[i]);
								Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
								pTVar6 = this.placeT;
								if (pTVar6 != null) {
									if ((uint)pTVar6.Length <= (uint)i) goto LAB_027bd828;
									if (pTVar6[i] != null) {
										pUVar2 = UnityEngine_Component.get_gameObject(pTVar6[i]);
										Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
										pUVar7 = this.medal;
										if (pUVar7 != null) {
											if ((uint)pUVar7.Length <= (uint)i) goto LAB_027bd828;
											if (pUVar7[i] != null) {
												pUVar2 = UnityEngine_Component.get_gameObject(pUVar7[i]);
												Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
												pUVar8 = this.ring;
												if (pUVar8 != null) {
													if ((uint)pUVar8.Length <= (uint)i) {
		LAB_027bd828:
														ThrowIndexOutOfRangeException();
													}
													Wardraft_Match_Leaderboard.SetActive(pUVar8[i],false,method);
													pUVar7 = this.plate;
													if (pUVar7 != null) {
														if ((uint)pUVar7.Length <= (uint)i) goto LAB_027bd828;
														if (pUVar7[i] != null) {
															pUVar2 = UnityEngine_Component.get_gameObject(pUVar7[i]);
															Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
															pUVar7 = this.speaker;
															if (pUVar7 != null) {
																if ((uint)pUVar7.Length <= (uint)i) goto LAB_027bd828;
																if (pUVar7[i] != null) {
																	pUVar2 = UnityEngine_Component.get_gameObject(pUVar7[i]);
																	Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method);
																	pUVar8 = this.waves;
																	if (pUVar8 != null) {
																		if ((uint)pUVar8.Length <= (uint)i) goto LAB_027bd828;
																		Wardraft_Match_Leaderboard.SetActive(pUVar8[i],false,method);
																		pUVar8 = this.muteX;
																		if (pUVar8 != null) {
																			if ((uint)pUVar8.Length <= (uint)i) goto LAB_027bd828;
																			Wardraft_Match_Leaderboard.SetActive(pUVar8[i],false,method);
																			pUVar7 = this.crown;
																			if (pUVar7 != null) {
																				if ((uint)pUVar7.Length <= (uint)i) goto LAB_027bd828;
																				x = pUVar7[i];
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				method_00 = 0x0;
																				bVar1 = UnityEngine_Object.op_Inequality(x,null);
																				if (bVar1) {
																					pUVar7 = this.crown;
																					if (pUVar7 == null) goto LAB_027bd824;
																					if ((uint)pUVar7.Length <= (uint)i) goto LAB_027bd828;
																					if (pUVar7[i] == null) goto LAB_027bd824;
																					pUVar2 = UnityEngine_Component.get_gameObject( pUVar7[i]);
																					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
																					}
																					Wardraft_Match_Leaderboard.SetActive(pUVar2,false,method_00);
																				}
																				pWVar9 = this.mute;
																				if (pWVar9 != null) {
																					if ((uint)pWVar9.Length <= (uint)i) goto LAB_027bd828;
																					if (pWVar9[i] != null)
																					{
																						Wardraft_Match_UiButton.Show(pWVar9[i],false);
																						pWVar9 = this.report;
																						if (pWVar9 != null) {
																							if ((uint)pWVar9.Length <= (uint)i) goto LAB_027bd828;
																							if (pWVar9[i] != null) {
																								Wardraft_Match_UiButton.Show(pWVar9[i],false);
																								pWVar9 = this.handoff;
																								if (pWVar9 != null) {
																									if ((uint)pWVar9.Length <= (uint)i) goto LAB_027bd828;
																									pWVar3 = pWVar9[i];
																									if (pWVar3 == null) {
																										return;
																									}
																									pWVar3.On = false;
																									if ((pWVar3.Root == null) || (pUVar2 = UnityEngine_Component.get_gameObject(pWVar3.Root), pUVar2 == null)) {
		LAB_028053c8:
																										ThrowNullReferenceException();
																									}
																									bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
																									if (bVar1) {
																										if ((pWVar3.Root == null) || (pUVar2 = UnityEngine_Component.get_gameObject(pWVar3.Root), pUVar2 == null)) goto LAB_028053c8;
																										UnityEngine_GameObject.SetActive(pUVar2,false);
																									}
																									if (pWVar3.hover == false) {
																										return;
																									}
																									pUVar10 = pWVar3.meshes;
																									pWVar3.hover = false;
																									if (pUVar10 != null) {
																										if ((int)pUVar10.Length == 0) {
		LAB_02805274:
																											ThrowIndexOutOfRangeException();
																										}
																										if (pWVar3.plate != null) {
																											UnityEngine_MeshFilter.set_sharedMesh(pWVar3.plate,pUVar10[0]);
																											pUVar10 = pWVar3.meshes;
																											if (pUVar10 != null) {
																												if ((uint)pUVar10.Length < 3) goto LAB_02805274;
																												pUVar4 = pWVar3.border;
																												if (pUVar4 != null)
																												{
																													pUVar5 = pUVar10[2];
																													if (pcRam0000000005e1a5b8 == (code *)0x0) {
																														pcRam0000000005e1a5b8 = (code *)func_0x026009d0(&UNK_0116ca23 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
																													}
																													(*pcRam0000000005e1a5b8)(pUVar4,pUVar5);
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
		LAB_027bd824:
		ThrowNullReferenceException();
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

	private void Shape()
	{
		uint uVar1;
		UnityEngine_MeshRenderer_o *glass;
		UnityEngine_MeshRenderer_o *border;
		int iVar2;
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		undefined1 auVar7 [12];
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_array *pTVar10;
		ulong uVar11;
		Wardraft_Match_UiButton_array *pWVar12;
		UnityEngine_MeshFilter_array *pUVar13;
		UnityEngine_GameObject_array *pUVar14;
		uint uVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o value_05;
		UnityEngine_Vector3_o value_06;
		UnityEngine_Vector3_o value_07;
		UnityEngine_Vector3_o value_08;
		UnityEngine_Vector3_o value_09;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o value_10;
		UnityEngine_Vector3_o value_11;
		UnityEngine_Vector3_o value_12;
		UnityEngine_Vector3_o value_13;

		iVar2 = this.rows;
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		fVar17 = (float)iVar2 * 0.026 + 0.11 + 0.03 + 0.034;
		this.height = fVar17;
		glass = this.glass;
		border = this.border;
		if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchUi_TypeInfo,method);
		}
		Wardraft_Match_MatchUi.Reshape(glass,border,0.6,fVar17);
		fVar18 = this.height * 0.5;
		fVar17 = (0.015 - fVar18) + 0.017;
		if (this.leave != null) {
			pUVar8 = this.leave.Root;
			if (pUVar8 == null) goto LAB_027be0c0;
			UVar19.y = fVar17;
			UVar19.x = 0.095;
			UVar19.z = 0.0;
			UnityEngine_Transform.set_localPosition(pUVar8,UVar19);
		}
		if ((this.settingsBtn != null) && (pUVar8 = this.settingsBtn.Root, pUVar8 != null)) {
			uVar16 = 0;
			if (this.leave != null) {
				uVar16 = 0xbdc28f5c;
			}
			value.y = fVar17;
			value.x = (float)uVar16;
			value.z = 0.0;
			UnityEngine_Transform.set_localPosition(pUVar8,value);
			uVar15 = 0xfffffffd;
			do {
				pTVar10 = this.setLabel;
				if (pTVar10 == null) goto LAB_027be0c0;
				uVar1 = uVar15 + 3;
				if ((uint)pTVar10.Length <= uVar1) goto LAB_027be0c4;
				if ((pTVar10[(int)uVar1] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[(int)uVar1]), pUVar8 == null)) goto LAB_027be0c0;
				fVar17 = fVar18 + -0.11 + ((float)(int)uVar1 + 0.5) * -0.026;
				value_00.y = fVar17;
				value_00.x = -0.16;
				value_00.z = 0.0;
				UnityEngine_Transform.set_localPosition(pUVar8,value_00);
				uVar11 = (ulong)uVar15;
				if (uVar1 < 4) {
					pTVar10 = this.setValue;
					if (pTVar10 == null) goto LAB_027be0c0;
					if ((uint)pTVar10.Length <= uVar1) goto LAB_027be0c4;
					if ((pTVar10[(int)uVar1] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[(int)uVar1]), pUVar8 == null)) goto LAB_027be0c0;
					auVar3._4_8_ = 0;
					auVar3._0_4_ = fVar17;
					UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar3 << 0x20));
					pWVar12 = this.minus;
					if (pWVar12 == null) goto LAB_027be0c0;
					if ((uint)pWVar12.Length <= uVar1) goto LAB_027be0c4;
					if ((pWVar12[(int)uVar1] == null) || (pUVar8 = pWVar12[(int)uVar1].Root, pUVar8 == null)) goto LAB_027be0c0;
					value_01.y = fVar17;
					value_01.x = 0.06;
					value_01.z = 0.0;
					UnityEngine_Transform.set_localPosition(pUVar8,value_01);
					pWVar12 = this.plus;
					if (pWVar12 == null) goto LAB_027be0c0;
					if ((uint)pWVar12.Length <= uVar1) goto LAB_027be0c4;
					if ((pWVar12[(int)uVar1] == null) || (pUVar8 = pWVar12[(int)uVar1].Root, pUVar8 == null)) goto LAB_027be0c0;
					value_02.y = fVar17;
					value_02.x = 0.115;
					value_02.z = 0.0;
					UnityEngine_Transform.set_localPosition(pUVar8,value_02);
					if (2 < uVar1) {
						uVar11 = 0;
						goto LAB_027bdad8;
					}
				}
				else {
		LAB_027bdad8:
					pWVar12 = this.toggle;
					if (pWVar12 == null) goto LAB_027be0c0;
					if ((uint)pWVar12.Length <= (uint)uVar11) goto LAB_027be0c4;
					if ((pWVar12[uVar11] == null) || (pUVar8 = pWVar12[uVar11].Root, pUVar8 == null)) goto LAB_027be0c0;
					value_03.x = *(undefined4 *)(&UNK_011564a8 /* constant table: float[] {0.12, 0.23, -0} or int[] {1039516303, 1047233824, -1, -2147483648} */ + (ulong)((uint)uVar11 == 0) * 4);
					value_03.y = fVar17;
					value_03.z = 0.0;
					UnityEngine_Transform.set_localPosition(pUVar8,value_03);
				}
				uVar15 = uVar15 + 1;
			} while (uVar15 != 5);
			if ((this.title != null) && (pUVar8 = TMPro_TextMeshPro.get_transform(this.title), pUVar8 != null)) {
				auVar4._4_8_ = 0;
				auVar4._0_4_ = fVar18 + -0.03;
				UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar4 << 0x20));
				if ((this.timer != null) && (pUVar8 = TMPro_TextMeshPro.get_transform(this.timer), pUVar8 != null)) {
					auVar5._4_8_ = 0;
					auVar5._0_4_ = fVar18 + -0.062;
					UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar5 << 0x20));
					if ((this.header != null) && (pUVar8 = TMPro_TextMeshPro.get_transform(this.header), pUVar8 != null)) {
						auVar6._4_8_ = 0;
						auVar6._0_4_ = fVar18 + -0.093;
						UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar6 << 0x20));
						uVar11 = 0;
						do {
							pTVar10 = this.nameT;
							if (pTVar10 == null) goto LAB_027be0c0;
							if ((uint)pTVar10.Length <= uVar11) {
		LAB_027be0c4:
								ThrowIndexOutOfRangeException();
							}
							if ((pTVar10[uVar11] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_04.x = *(undefined4 *)(&UNK_01157928 /* constant table: float[] {-0.16, -0.152, 12, 1} or int[] {-1104947445, -1105484316, 1094713344, 1065353216} */ + (ulong)(this.planeMode == false) * 4);
							fVar17 = fVar18 + -0.11 + ((float)(int)uVar11 + 0.5) * -0.026;
							value_04.y = fVar17;
							value_04.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_04);
							pTVar10 = this.kT;
							if (pTVar10 == null) goto LAB_027be0c0;
							if ((uint)pTVar10.Length <= uVar11) goto LAB_027be0c4;
							if ((pTVar10[uVar11] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_05.y = fVar17;
							value_05.x = 0.025;
							value_05.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_05);
							pTVar10 = this.dT;
							if (pTVar10 == null) goto LAB_027be0c0;
							if ((uint)pTVar10.Length <= uVar11) goto LAB_027be0c4;
							if ((pTVar10[uVar11] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_06.y = fVar17;
							value_06.x = 0.07;
							value_06.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_06);
							pTVar10 = this.placeT;
							if (pTVar10 == null) goto LAB_027be0c0;
							if ((uint)pTVar10.Length <= uVar11) goto LAB_027be0c4;
							if ((pTVar10[uVar11] == null) || (pUVar8 = TMPro_TextMeshPro.get_transform(pTVar10[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_07.x = *(undefined4 *)(&UNK_01157c28 /* constant table: float[] {-0.275, -0.284, 35, 60} or int[] {-1098068787, -1097766797, 1108082688, 1114636288} */ + (ulong)(this.planeMode == false) * 4);
							value_07.y = fVar17;
							value_07.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_07);
							pUVar13 = this.medal;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if ((pUVar13[uVar11] == null) || (pUVar8 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_08.x = *(undefined4 *)(&UNK_01157838 /* constant table: float[] {-0.275, -0.264, 0.04, 0.15} or int[] {-1098068787, -1098437886, 1025758986, 1041865114} */ + (ulong)(this.planeMode == false) * 4);
							value_08.y = fVar17;
							value_08.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_08);
							pUVar13 = this.crown;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if ((pUVar13[uVar11] == null) || (pUVar8 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_09.x = *(undefined4 *)(&UNK_01156390 /* constant table: float[] {-0.275, -0.245, -0.0035, -0.002} or int[] {-1098068787, -1099243192, -1150984126, -1157426577} */ + (ulong)(this.planeMode == false) * 4);
							value_09.y = fVar17;
							value_09.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_09);
							pUVar14 = this.ring;
							if (pUVar14 == null) goto LAB_027be0c0;
							if ((uint)pUVar14.Length <= uVar11) goto LAB_027be0c4;
							if (pUVar14[uVar11] == null) goto LAB_027be0c0;
							pUVar8 = UnityEngine_GameObject.get_transform(pUVar14[uVar11]);
							pUVar13 = this.medal;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if (((pUVar13[uVar11] == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar9 == null)) || (UVar19 = UnityEngine_Transform.get_localPosition(pUVar9), pUVar8 == null)) goto LAB_027be0c0;
							UnityEngine_Transform.set_localPosition(pUVar8,UVar19);
							pUVar13 = this.speaker;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if ((pUVar13[uVar11] == null) || (pUVar8 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							value_10.y = fVar17;
							value_10.x = -0.008;
							value_10.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_10);
							pUVar14 = this.waves;
							if (pUVar14 == null) goto LAB_027be0c0;
							if ((uint)pUVar14.Length <= uVar11) goto LAB_027be0c4;
							if (pUVar14[uVar11] == null) goto LAB_027be0c0;
							pUVar8 = UnityEngine_GameObject.get_transform(pUVar14[uVar11]);
							pUVar13 = this.speaker;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if (((pUVar13[uVar11] == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar9 == null)) || (UVar19 = UnityEngine_Transform.get_localPosition(pUVar9), pUVar8 == null)) goto LAB_027be0c0;
							UnityEngine_Transform.set_localPosition(pUVar8,UVar19);
							pUVar14 = this.muteX;
							if (pUVar14 == null) goto LAB_027be0c0;
							if ((uint)pUVar14.Length <= uVar11) goto LAB_027be0c4;
							if (pUVar14[uVar11] == null) goto LAB_027be0c0;
							pUVar8 = UnityEngine_GameObject.get_transform(pUVar14[uVar11]);
							pUVar13 = this.speaker;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if (((pUVar13[uVar11] == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar9 == null)) || (UVar19 = UnityEngine_Transform.get_localPosition(pUVar9), pUVar8 == null)) goto LAB_027be0c0;
							UnityEngine_Transform.set_localPosition(pUVar8,UVar19);
							pUVar13 = this.plate;
							if (pUVar13 == null) goto LAB_027be0c0;
							if ((uint)pUVar13.Length <= uVar11) goto LAB_027be0c4;
							if ((pUVar13[uVar11] == null) || (pUVar8 = UnityEngine_Component.get_transform(pUVar13[uVar11]), pUVar8 == null)) goto LAB_027be0c0;
							auVar7._4_8_ = 0;
							auVar7._0_4_ = fVar17;
							UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar7 << 0x20));
							pWVar12 = this.handoff;
							if (pWVar12 == null) goto LAB_027be0c0;
							if ((uint)pWVar12.Length <= uVar11) goto LAB_027be0c4;
							if ((pWVar12[uVar11] == null) || (pUVar8 = pWVar12[uVar11].Root, pUVar8 == null)) goto LAB_027be0c0;
							value_11.x = *(undefined4 *)(&UNK_01157318 /* constant table: float[] {0.045, 0.123, 0, 3.525391} or int[] {1027101164, 1039918957, 0, 1080139776} */ + (ulong)(this.planeMode == false) * 4);
							value_11.y = fVar17;
							value_11.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_11);
							pWVar12 = this.mute;
							if (pWVar12 == null) goto LAB_027be0c0;
							if ((uint)pWVar12.Length <= uVar11) goto LAB_027be0c4;
							if ((pWVar12[uVar11] == null) || (pUVar8 = pWVar12[uVar11].Root, pUVar8 == null)) goto LAB_027be0c0;
							value_12.y = fVar17;
							value_12.x = 0.187;
							value_12.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_12);
							pWVar12 = this.report;
							if (pWVar12 == null) goto LAB_027be0c0;
							if ((uint)pWVar12.Length <= uVar11) goto LAB_027be0c4;
							if ((pWVar12[uVar11] == null) || (pUVar8 = pWVar12[uVar11].Root, pUVar8 == null)) goto LAB_027be0c0;
							value_13.y = fVar17;
							value_13.x = 0.255;
							value_13.z = 0.0;
							UnityEngine_Transform.set_localPosition(pUVar8,value_13);
							uVar11 = uVar11 + 1;
						} while (uVar11 != 0x10);
						if ((this.empty != null) && (pUVar8 = TMPro_TextMeshPro.get_transform(this.empty), pUVar8 != null)) {
							if (pcRam0000000005e1b338 == (code *)0x0) {
								pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b338)(pUVar8,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
			}
		}
		LAB_027be0c0:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(Leaderboard.<Build>d__176))]
	private IEnumerator Build()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_Leaderboard_<Build>d__176_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		UnityEngine_MeshFilter_array *pUVar1;
		UnityEngine_GameObject_array *pUVar2;
		TMPro_TextMeshPro_array *pTVar3;
		Wardraft_Match_UiButton_array *pWVar4;
		System_Int32_array *pSVar5;
		System_Single_array *pSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_String_array *pSVar7;

		pUVar1 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.speaker = pUVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.waves = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.muteX = pUVar2;
		func_0x026009b8();
		this.placedFrame = -1;
		this.shownSelfMute = -1;
		this.selfRow = -1;
		this.shownTimer = -0x80000000;
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,0x10);
		this.nameT = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,0x10);
		this.kT = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,0x10);
		this.dT = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,0x10);
		this.placeT = pTVar3;
		func_0x026009b8();
		pUVar1 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.medal = pUVar1;
		func_0x026009b8();
		pUVar1 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.plate = pUVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0x10);
		this.ring = pUVar2;
		func_0x026009b8();
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,0x10);
		this.mute = pWVar4;
		func_0x026009b8();
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,0x10);
		this.report = pWVar4;
		func_0x026009b8();
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,0x10);
		this.handoff = pWVar4;
		func_0x026009b8();
		pSVar5 = func_0x02600adc(int___TypeInfo,0x10);
		this.rowActor = pSVar5;
		func_0x026009b8(&this.rowActor);
		pSVar6 = func_0x02600adc(float___TypeInfo,0x10);
		this.reportedAt = pSVar6;
		func_0x026009b8(&this.reportedAt);
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00,0x20);
		this.sb = __this_00;
		func_0x026009b8(&this.sb,__this_00);
		this.shownVersion = -1;
		this.shownMutes = -1;
		this.hovered = -1;
		this.shownReported = -1;
		pUVar1 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0x10);
		this.crown = pUVar1;
		func_0x026009b8(&this.crown);
		this.shownNames = -1;
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,4);
		this.minus = pWVar4;
		func_0x026009b8(&this.minus);
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,4);
		this.plus = pWVar4;
		func_0x026009b8(&this.plus);
		pWVar4 = func_0x02600adc(Wardraft_Match_UiButton___TypeInfo,5);
		this.toggle = pWVar4;
		func_0x026009b8(&this.toggle);
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,8);
		this.setLabel = pTVar3;
		func_0x026009b8(&this.setLabel);
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,4);
		this.setValue = pTVar3;
		func_0x026009b8(&this.setValue);
		this.shownSettings = -1;
		this.shownParty = -1;
		this.handoffArmedAt = -9.0;
		this.handoffArmedRow = -1;
		pSVar7 = func_0x02600adc(string___TypeInfo,0x10);
		this.rowUid = pSVar7;
		func_0x026009b8(&this.rowUid);
		this.buildBeat = -1;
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
		System_Collections_Generic_HashSet_int__o *this;
		Wardraft_Match_Leaderboard_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(this,Method_System_Collections_Generic_HashSet<int>__ctor__);
		Wardraft_Match_Leaderboard.muted = this;
		pWVar4 = Wardraft_Match_Leaderboard_TypeInfo.static_fields;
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

