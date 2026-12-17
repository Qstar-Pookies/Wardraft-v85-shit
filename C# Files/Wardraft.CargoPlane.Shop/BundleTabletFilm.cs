// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class BundleTabletFilm.<>c__DisplayClass80_0 // TypeDefIndex: 379
{
	// Fields
	public int k; // 0x10
	public BundleTabletFilm <>4__this; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <.ctor>b__0(VideoPlayer _)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *t;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		int iVar11;
		System_Int32_array *pSVar12;
		UnityEngine_Video_VideoPlayer_array *pUVar13;
		System_Boolean_array *pSVar14;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *__this_00;
		UnityEngine_Video_VideoPlayer_o *pUVar15;
		UnityEngine_RenderTexture_o *pUVar16;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar17;
		UnityEngine_Texture2D_o *pUVar18;
		uint uVar19;
		byte bVar20;
		float fVar21;

		__this_00 = this.__4__this;
		if (((__this_00.awake != false) && (__this_00.playSlot == this.k)) && (__this_00.paused == false)) {
			pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,(ulong)(uint)this.k);
			pMVar10 = extraout_x1_13;
			if (1 < (int)pWVar9.Length) {
				do {
					pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,pMVar10);
					if (pWVar9 == null) goto LAB_0272b2a0;
					if (pWVar9.Length == 0) {
						return;
					}
					if ((__this_00.holding == false) || (__this_00.heldFrame < 0)) {
		LAB_0272ae64:
						bVar20 = 0;
					}
					else {
						pUVar16 = __this_00.holdRt;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
						if (!bVar4) goto LAB_0272ae64;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar20 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
					}
					__this_00.holding = false;
					iVar3 = (int)pWVar9.Length;
					iVar11 = __this_00.entry + 1;
					iVar2 = 0;
					if (iVar3 != 0) {
						iVar2 = iVar11 / iVar3;
					}
					__this_00.entry = iVar11 - iVar2 * iVar3;
					fVar21 = UnityEngine_Time.get_unscaledTime();
					__this_00.entryAt = fVar21;
					if ((uint)pWVar9.Length <= (uint)__this_00.entry) goto LAB_0272b29c;
					pWVar17 = pWVar9[__this_00.entry];
					if (pWVar17 != null) {
						pUVar18 = pWVar17.image;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
						if (bVar4) {
							if (bVar20 == 0) {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,pWVar17.image,true,pWVar17.seconds, in_x3);
								pMVar10 = extraout_x1_06;
							}
							else {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,__this_00.holdRt,true,pWVar17.seconds, in_x3);
								__this_00._HeldStills_k__BackingField = __this_00._HeldStills_k__BackingField + 1;
								pMVar10 = extraout_x1_03;
							}
							uVar19 = __this_00.playSlot;
							if (-1 < (int)uVar19) {
								pUVar13 = __this_00.vp;
								if (pUVar13 == null) goto LAB_0272b2a0;
								if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
								pUVar15 = pUVar13[uVar19];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								method_02 = 0x0;
								bVar4 = UnityEngine_Object.op_Inequality(pUVar15,null);
								pMVar10 = extraout_x1_07;
								if (bVar4) {
									pUVar13 = __this_00.vp;
									if (pUVar13 == null) goto LAB_0272b2a0;
									if ((uint)pUVar13.Length <= (uint)__this_00.playSlot) goto LAB_0272b29c;
									if (pUVar13[__this_00.playSlot] == null) goto LAB_0272b2a0;
									UnityEngine_Video_VideoPlayer.Stop(pUVar13[__this_00.playSlot]);
									pMVar10 = extraout_x1_08;
								}
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(__this_00,pMVar10);
							__this_00.waitSlot = -1;
							__this_00.playSlot = -1;
							pMVar10 = extraout_x1_09;
							pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,pMVar10);
							if (pWVar9 != null) {
								uVar19 = (uint)pWVar9.Length;
								if ((int)uVar19 < 2) {
									return;
								}
								iVar11 = __this_00.entry + 1;
								iVar3 = 0;
								if (uVar19 != 0) {
									iVar3 = iVar11 / (int)uVar19;
								}
								uVar1 = iVar11 - iVar3 * uVar19;
								if (uVar1 < uVar19) {
									pWVar17 = pWVar9[(int)uVar1];
									pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(__this_00,pWVar17,method_02);
									if (pWVar17 == null) {
										return;
									}
									pUVar18 = pWVar17.image;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
									if (pSVar7 == null) {
										return;
									}
									if (bVar4) {
										return;
									}
									bVar4 = __this_00.playSlot == 0;
									if (__this_00.waitSlot == (uint)bVar4) {
										return;
									}
									pUVar13 = __this_00.vp;
									if (pUVar13 == null) goto LAB_0272b688;
									bVar5 = __this_00.playSlot == 0;
									if ((uint)bVar4 < (uint)pUVar13.Length) {
										pUVar15 = pUVar13[bVar5];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
										if (bVar6) {
											return;
										}
										pSVar12 = __this_00.vpEntry;
										if (pSVar12 == null) goto LAB_0272b688;
										uVar19 = (uint)bVar4;
										if (uVar19 < (uint)pSVar12.Length) {
											if (pSVar12[bVar5] == uVar1) {
												if (pUVar15 == null) goto LAB_0272b688;
												pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
												bVar6 = System_String.op_Equality(pSVar8,pSVar7);
												if (bVar6) {
													pSVar14 = __this_00.played;
													if (pSVar14 == null) goto LAB_0272b688;
													if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b68c;
													if (pSVar14[bVar5] == false) {
														return;
													}
												}
											}
											else if (pUVar15 == null) goto LAB_0272b688;
											UnityEngine_Video_VideoPlayer.Stop(pUVar15);
											pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
											pMVar10 = extraout_x1_11;
											if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
												pMVar10 = extraout_x1_12;
											}
											Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
											UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar7);
											pSVar12 = __this_00.vpEntry;
											if (pSVar12 == null) goto LAB_0272b688;
											if (uVar19 < (uint)pSVar12.Length) {
												pSVar12[bVar5] = uVar1;
												pSVar14 = __this_00.played;
												if (pSVar14 == null) goto LAB_0272b688;
												if (uVar19 < (uint)pSVar14.Length) {
													pSVar14[bVar5] = false;
													pSVar14 = __this_00.fresh;
													if (pSVar14 == null) goto LAB_0272b688;
													if ((uint)bVar4 < (uint)pSVar14.Length) {
														pSVar14[bVar5] = false;
														if (pcRam0000000005e1e4e0 == (code *)0x0) {
															pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
														}
														(*pcRam0000000005e1e4e0)(pUVar15);
														return;
													}
												}
											}
										}
									}
								}
		LAB_0272b68c:
								ThrowIndexOutOfRangeException();
							}
		LAB_0272b688:
							ThrowNullReferenceException();
						}
					}
					pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(__this_00,pWVar17,method);
					if (pSVar7 != null) {
						pSVar12 = __this_00.vpEntry;
						if (pSVar12 == null) goto LAB_0272b2a0;
						uVar19 = (uint)pSVar12.Length;
						if (uVar19 == 0) goto LAB_0272b29c;
						if ((pSVar12[0] == __this_00.entry) && (__this_00.playSlot != 0)) {
							uVar19 = 0;
						}
						else {
							if (uVar19 < 2) goto LAB_0272b29c;
							iVar11 = __this_00.playSlot;
							if (pSVar12[1] == __this_00.entry) {
								uVar19 = 1;
								bVar4 = iVar11 != 1;
								iVar11 = 1;
								if (bVar4) goto LAB_0272af58;
							}
							uVar19 = (uint)(iVar11 == 0);
						}
		LAB_0272af58:
						pUVar13 = __this_00.vp;
						if (pUVar13 == null) goto LAB_0272b2a0;
						if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
						pUVar15 = pUVar13[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
						if (bVar4) {
							return;
						}
						pMVar10 = extraout_x1_01;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar10 = extraout_x1_02;
						}
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(__this_00,pMVar10), !bVar4)) {
							bVar4 = false;
						}
						else {
							Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(__this_00,method_01);
							bVar4 = true;
						}
						pSVar12 = __this_00.vpEntry;
						if (pSVar12 == null) goto LAB_0272b2a0;
						if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
						if (pSVar12[uVar19] == __this_00.entry) {
							if (pUVar15 == null) goto LAB_0272b2a0;
							pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
							bVar5 = System_String.op_Inequality(pSVar8,pSVar7);
							if (bVar5) goto LAB_0272b07c;
							pSVar14 = __this_00.played;
							if (pSVar14 == null) goto LAB_0272b2a0;
							if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
							if (pSVar14[uVar19] != false) goto LAB_0272b07c;
						}
						else {
							if (pUVar15 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
							UnityEngine_Video_VideoPlayer.Stop(pUVar15);
							pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
							pMVar10 = extraout_x1_04;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
								pMVar10 = extraout_x1_05;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
							UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar7);
							pSVar12 = __this_00.vpEntry;
							if (pSVar12 == null) goto LAB_0272b2a0;
							if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
							pSVar12[uVar19] = __this_00.entry;
							UnityEngine_Video_VideoPlayer.Prepare(pUVar15);
							pSVar14 = __this_00.played;
							if (pSVar14 == null) goto LAB_0272b2a0;
							if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
							pSVar14[uVar19] = false;
						}
						UnityEngine_Video_VideoPlayer.set_isLooping(pUVar15,(int)pWVar9.Length == 1);
						pSVar14 = __this_00.fresh;
						if (pSVar14 != null) {
							if (uVar19 < (uint)pSVar14.Length) {
								pSVar14[uVar19] = false;
								if (!bVar4) {
									method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									t = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
									Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,t,true,2.0,in_x3);
								}
								UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar15,true);
								UnityEngine_Video_VideoPlayer.Play(pUVar15);
								pSVar14 = __this_00.played;
								if (pSVar14 == null) goto LAB_0272b2a0;
								if (uVar19 < (uint)pSVar14.Length) {
									pSVar14[uVar19] = true;
									pSVar12 = __this_00.playId;
									if (pSVar12 == null) goto LAB_0272b2a0;
									if (uVar19 < (uint)pSVar12.Length) {
										pSVar12[uVar19] = pSVar12[uVar19] + 1;
										__this_00.waitSlot = uVar19;
										return;
									}
								}
							}
		LAB_0272b29c:
							ThrowIndexOutOfRangeException();
						}
		LAB_0272b2a0:
						ThrowNullReferenceException();
					}
					pMVar10 = extraout_x1_00;
					if ((int)pWVar9.Length < 2) {
						return;
					}
				} while( true );
			}
			__this_00.audioEntry = -1;
		}
		return;
	}

	internal void <.ctor>b__1(VideoPlayer _, string msg)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_String_o *pSVar7;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *t;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar8;
		System_String_o *pSVar9;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *pMVar10;
		MethodInfo *pMVar11;
		int iVar12;
		System_Int32_array *pSVar13;
		UnityEngine_Video_VideoPlayer_array *pUVar14;
		System_Boolean_array *pSVar15;
		UnityEngine_Video_VideoPlayer_o *pUVar16;
		UnityEngine_RenderTexture_o *pUVar17;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar18;
		UnityEngine_Texture2D_o *pUVar19;
		uint uVar20;
		byte bVar21;
		float fVar22;

		pMVar11 = 0x0;
		pSVar9 = System_String.Concat("[BundleTablet] gore clip error: ",msg);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(pSVar9);
		__this_00 = this.__4__this;
		if (((__this_00.awake != false) && (__this_00.playSlot == this.k)) && (__this_00.paused == false)) {
			pWVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,(ulong)(uint)this.k);
			pMVar10 = extraout_x1_13;
			if (1 < (int)pWVar8.Length) {
				do {
					pWVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,pMVar10);
					if (pWVar8 == null) goto LAB_0272b2a0;
					if (pWVar8.Length == 0) {
						return;
					}
					if ((__this_00.holding == false) || (__this_00.heldFrame < 0)) {
		LAB_0272ae64:
						bVar21 = 0;
					}
					else {
						pUVar17 = __this_00.holdRt;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar11 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
						if (!bVar4) goto LAB_0272ae64;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
					}
					__this_00.holding = false;
					iVar3 = (int)pWVar8.Length;
					iVar12 = __this_00.entry + 1;
					iVar2 = 0;
					if (iVar3 != 0) {
						iVar2 = iVar12 / iVar3;
					}
					__this_00.entry = iVar12 - iVar2 * iVar3;
					fVar22 = UnityEngine_Time.get_unscaledTime();
					__this_00.entryAt = fVar22;
					if ((uint)pWVar8.Length <= (uint)__this_00.entry) goto LAB_0272b29c;
					pWVar18 = pWVar8[__this_00.entry];
					if (pWVar18 != null) {
						pUVar19 = pWVar18.image;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar11 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
						if (bVar4) {
							if (bVar21 == 0) {
								pMVar10 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,pWVar18.image,true,pWVar18.seconds, method);
								pMVar11 = extraout_x1_06;
							}
							else {
								pMVar10 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,__this_00.holdRt,true,pWVar18.seconds, method);
								__this_00._HeldStills_k__BackingField = __this_00._HeldStills_k__BackingField + 1;
								pMVar11 = extraout_x1_03;
							}
							uVar20 = __this_00.playSlot;
							if (-1 < (int)uVar20) {
								pUVar14 = __this_00.vp;
								if (pUVar14 == null) goto LAB_0272b2a0;
								if ((uint)pUVar14.Length <= uVar20) goto LAB_0272b29c;
								pUVar16 = pUVar14[uVar20];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar10 = 0x0;
								bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
								pMVar11 = extraout_x1_07;
								if (bVar4) {
									pUVar14 = __this_00.vp;
									if (pUVar14 == null) goto LAB_0272b2a0;
									if ((uint)pUVar14.Length <= (uint)__this_00.playSlot) goto LAB_0272b29c;
									if (pUVar14[__this_00.playSlot] == null) goto LAB_0272b2a0;
									UnityEngine_Video_VideoPlayer.Stop(pUVar14[__this_00.playSlot]);
									pMVar11 = extraout_x1_08;
								}
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(__this_00,pMVar11);
							__this_00.waitSlot = -1;
							__this_00.playSlot = -1;
							pMVar11 = extraout_x1_09;
							pWVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(__this_00,pMVar11);
							if (pWVar8 != null) {
								uVar20 = (uint)pWVar8.Length;
								if ((int)uVar20 < 2) {
									return;
								}
								iVar12 = __this_00.entry + 1;
								iVar3 = 0;
								if (uVar20 != 0) {
									iVar3 = iVar12 / (int)uVar20;
								}
								uVar1 = iVar12 - iVar3 * uVar20;
								if (uVar1 < uVar20) {
									pWVar18 = pWVar8[(int)uVar1];
									pSVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(__this_00,pWVar18,pMVar10);
									if (pWVar18 == null) {
										return;
									}
									pUVar19 = pWVar18.image;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
									if (pSVar9 == null) {
										return;
									}
									if (bVar4) {
										return;
									}
									bVar4 = __this_00.playSlot == 0;
									if (__this_00.waitSlot == (uint)bVar4) {
										return;
									}
									pUVar14 = __this_00.vp;
									if (pUVar14 == null) goto LAB_0272b688;
									bVar5 = __this_00.playSlot == 0;
									if ((uint)bVar4 < (uint)pUVar14.Length) {
										pUVar16 = pUVar14[bVar5];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Equality(pUVar16,null);
										if (bVar6) {
											return;
										}
										pSVar13 = __this_00.vpEntry;
										if (pSVar13 == null) goto LAB_0272b688;
										uVar20 = (uint)bVar4;
										if (uVar20 < (uint)pSVar13.Length) {
											if (pSVar13[bVar5] == uVar1) {
												if (pUVar16 == null) goto LAB_0272b688;
												pSVar7 = UnityEngine_Video_VideoPlayer.get_url(pUVar16);
												bVar6 = System_String.op_Equality(pSVar7,pSVar9);
												if (bVar6) {
													pSVar15 = __this_00.played;
													if (pSVar15 == null) goto LAB_0272b688;
													if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b68c;
													if (pSVar15[bVar5] == false) {
														return;
													}
												}
											}
											else if (pUVar16 == null) goto LAB_0272b688;
											UnityEngine_Video_VideoPlayer.Stop(pUVar16);
											pUVar17 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar16);
											pMVar11 = extraout_x1_11;
											if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
												pMVar11 = extraout_x1_12;
											}
											Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar17,pMVar11);
											UnityEngine_Video_VideoPlayer.set_url(pUVar16,pSVar9);
											pSVar13 = __this_00.vpEntry;
											if (pSVar13 == null) goto LAB_0272b688;
											if (uVar20 < (uint)pSVar13.Length) {
												pSVar13[bVar5] = uVar1;
												pSVar15 = __this_00.played;
												if (pSVar15 == null) goto LAB_0272b688;
												if (uVar20 < (uint)pSVar15.Length) {
													pSVar15[bVar5] = false;
													pSVar15 = __this_00.fresh;
													if (pSVar15 == null) goto LAB_0272b688;
													if ((uint)bVar4 < (uint)pSVar15.Length) {
														pSVar15[bVar5] = false;
														if (pcRam0000000005e1e4e0 == (code *)0x0) {
															pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
														}
														(*pcRam0000000005e1e4e0)(pUVar16);
														return;
													}
												}
											}
										}
									}
								}
		LAB_0272b68c:
								ThrowIndexOutOfRangeException();
							}
		LAB_0272b688:
							ThrowNullReferenceException();
						}
					}
					pSVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(__this_00,pWVar18,pMVar11);
					if (pSVar9 != null) {
						pSVar13 = __this_00.vpEntry;
						if (pSVar13 == null) goto LAB_0272b2a0;
						uVar20 = (uint)pSVar13.Length;
						if (uVar20 == 0) goto LAB_0272b29c;
						if ((pSVar13[0] == __this_00.entry) && (__this_00.playSlot != 0)) {
							uVar20 = 0;
						}
						else {
							if (uVar20 < 2) goto LAB_0272b29c;
							iVar12 = __this_00.playSlot;
							if (pSVar13[1] == __this_00.entry) {
								uVar20 = 1;
								bVar4 = iVar12 != 1;
								iVar12 = 1;
								if (bVar4) goto LAB_0272af58;
							}
							uVar20 = (uint)(iVar12 == 0);
						}
		LAB_0272af58:
						pUVar14 = __this_00.vp;
						if (pUVar14 == null) goto LAB_0272b2a0;
						if ((uint)pUVar14.Length <= uVar20) goto LAB_0272b29c;
						pUVar16 = pUVar14[uVar20];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
						if (bVar4) {
							return;
						}
						pMVar11 = extraout_x1_01;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar11 = extraout_x1_02;
						}
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(__this_00,pMVar11), !bVar4)) {
							bVar4 = false;
						}
						else {
							Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(__this_00,method_01);
							bVar4 = true;
						}
						pSVar13 = __this_00.vpEntry;
						if (pSVar13 == null) goto LAB_0272b2a0;
						if ((uint)pSVar13.Length <= uVar20) goto LAB_0272b29c;
						if (pSVar13[uVar20] == __this_00.entry) {
							if (pUVar16 == null) goto LAB_0272b2a0;
							pSVar7 = UnityEngine_Video_VideoPlayer.get_url(pUVar16);
							bVar5 = System_String.op_Inequality(pSVar7,pSVar9);
							if (bVar5) goto LAB_0272b07c;
							pSVar15 = __this_00.played;
							if (pSVar15 == null) goto LAB_0272b2a0;
							if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b29c;
							if (pSVar15[uVar20] != false) goto LAB_0272b07c;
						}
						else {
							if (pUVar16 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
							UnityEngine_Video_VideoPlayer.Stop(pUVar16);
							pUVar17 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar16);
							pMVar11 = extraout_x1_04;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
								pMVar11 = extraout_x1_05;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar17,pMVar11);
							UnityEngine_Video_VideoPlayer.set_url(pUVar16,pSVar9);
							pSVar13 = __this_00.vpEntry;
							if (pSVar13 == null) goto LAB_0272b2a0;
							if ((uint)pSVar13.Length <= uVar20) goto LAB_0272b29c;
							pSVar13[uVar20] = __this_00.entry;
							UnityEngine_Video_VideoPlayer.Prepare(pUVar16);
							pSVar15 = __this_00.played;
							if (pSVar15 == null) goto LAB_0272b2a0;
							if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b29c;
							pSVar15[uVar20] = false;
						}
						UnityEngine_Video_VideoPlayer.set_isLooping(pUVar16,(int)pWVar8.Length == 1);
						pSVar15 = __this_00.fresh;
						if (pSVar15 != null) {
							if (uVar20 < (uint)pSVar15.Length) {
								pSVar15[uVar20] = false;
								if (!bVar4) {
									method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									t = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
									Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(__this_00,t,true,2.0,method);
								}
								UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar16,true);
								UnityEngine_Video_VideoPlayer.Play(pUVar16);
								pSVar15 = __this_00.played;
								if (pSVar15 == null) goto LAB_0272b2a0;
								if (uVar20 < (uint)pSVar15.Length) {
									pSVar15[uVar20] = true;
									pSVar13 = __this_00.playId;
									if (pSVar13 == null) goto LAB_0272b2a0;
									if (uVar20 < (uint)pSVar13.Length) {
										pSVar13[uVar20] = pSVar13[uVar20] + 1;
										__this_00.waitSlot = uVar20;
										return;
									}
								}
							}
		LAB_0272b29c:
							ThrowIndexOutOfRangeException();
						}
		LAB_0272b2a0:
						ThrowNullReferenceException();
					}
					pMVar10 = extraout_x1_00;
					if ((int)pWVar8.Length < 2) {
						return;
					}
				} while( true );
			}
			__this_00.audioEntry = -1;
		}
		return;
	}

	internal void <.ctor>b__2(VideoPlayer src, long idx)
	{
		uint uVar1;
		bool bVar2;
		System_Boolean_array *pSVar3;
		UnityEngine_Video_VideoPlayer_array *pUVar4;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *pWVar5;
		UnityEngine_Video_VideoPlayer_o *pUVar6;
		double dVar7;

		pWVar5 = this.__4__this;
		uVar1 = this.k;
		if (idx < 4) {
		LAB_02729c3c:
			pSVar3 = pWVar5.fresh;
			if (pSVar3 == null) goto LAB_02729d94;
			if ((uint)pSVar3.Length <= uVar1) goto LAB_02729d98;
			pSVar3[(int)uVar1] = true;
		}
		else if (idx < 0xc) {
			pUVar4 = pWVar5.vp;
			if (pUVar4 == null) goto LAB_02729d94;
			if ((uint)pUVar4.Length <= uVar1) goto LAB_02729d98;
			pUVar6 = pUVar4[(int)uVar1];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				pUVar4 = pWVar5.vp;
				if (pUVar4 == null) goto LAB_02729d94;
				if ((uint)pUVar4.Length <= uVar1) goto LAB_02729d98;
				if (pUVar4[(int)uVar1] == null) goto LAB_02729d94;
				dVar7 = UnityEngine_Video_VideoPlayer.get_time(pUVar4[(int)uVar1]);
				if (dVar7 < 0.4) goto LAB_02729c3c;
			}
		}
		pSVar3 = pWVar5.fresh;
		if (pSVar3 != null) {
			if ((uint)pSVar3.Length <= uVar1) {
		LAB_02729d98:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar3[(int)uVar1] == false) {
				return;
			}
			pUVar4 = pWVar5.vp;
			if (pUVar4 != null) {
				if ((uint)pUVar4.Length <= uVar1) goto LAB_02729d98;
				pUVar6 = pUVar4[(int)uVar1];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (!bVar2) {
					return;
				}
				pUVar4 = pWVar5.vp;
				if (pUVar4 != null) {
					if ((uint)pUVar4.Length <= uVar1) goto LAB_02729d98;
					pUVar6 = pUVar4[(int)uVar1];
					if (pUVar6 != null) {
						if (pcRam0000000005e1e6d0 == (code *)0x0) {
							pcRam0000000005e1e6d0 = (code *)func_0x026009d0(&UNK_0115ec63 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
						}
						(*pcRam0000000005e1e6d0)(pUVar6,0);
						return;
					}
				}
			}
		}
		LAB_02729d94:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.CargoPlane.Shop
public sealed class BundleTabletFilm // TypeDefIndex: 380
{
	// Fields
	private readonly BundleTabletMediaSet set; // 0x10
	private readonly VideoPlayer[] vp; // 0x18
	private readonly int[] vpEntry; // 0x20
	private readonly bool[] played; // 0x28
	private readonly bool[] fresh; // 0x30
	private readonly int[] playId; // 0x38
	private int tile; // 0x40
	private int entry; // 0x44
	private int waitSlot; // 0x48
	private int playSlot; // 0x4C
	private bool awake; // 0x50
	private float entryAt; // 0x54
	private readonly AudioSource audio; // 0x58
	private int audioEntry; // 0x60
	[CompilerGenerated]
	private Texture <Shown>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <ShownIsImage>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <ShownAt>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <ShownSeconds>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <Version>k__BackingField; // 0x7C
	[CompilerGenerated]
	private long <LastTakeoverFrame>k__BackingField; // 0x80
	[CompilerGenerated]
	private double <LastTakeoverTime>k__BackingField; // 0x88
	[CompilerGenerated]
	private int <Takeovers>k__BackingField; // 0x90
	public const float GoreAudioFull = 1.45;
	public const float GoreAudioSilent = 2.4;
	private const int GoreCurveKeys = 17;
	private static AnimationCurve goreCurve; // 0x0
	public const float RugAudioFadeSeconds = 0.15;
	private float rugGain; // 0x94
	private bool paused; // 0x98
	private float pausedAt; // 0x9C
	private readonly bool[] pausedSlot; // 0xA0
	private long statLastFrame; // 0xA8
	public static long FramesAdvanced; // 0x8
	private static Texture2D blackTex; // 0x10
	[CompilerGenerated]
	private int <PosterShows>k__BackingField; // 0xB0
	public static bool NeverBlack; // 0x18
	[CompilerGenerated]
	private int <BlackAfterPicture>k__BackingField; // 0xB4
	private bool everPicture; // 0xB8
	private RenderTexture holdRt; // 0xC0
	private bool holding; // 0xC8
	private long heldFrame; // 0xD0
	[CompilerGenerated]
	private int <HeldEnds>k__BackingField; // 0xD8
	public static int OverdueEnds; // 0x1C
	[CompilerGenerated]
	private long <LastHeldFrame>k__BackingField; // 0xE0
	[CompilerGenerated]
	private long <LastHeldOf>k__BackingField; // 0xE8
	[CompilerGenerated]
	private int <HeldStills>k__BackingField; // 0xF0
	public const int HoldLastFrames = 4;
	public static bool TestHoldOff; // 0x20

	// Properties
	public Texture Shown { get; set; }
	public bool ShownIsImage { get; set; }
	public float ShownAt { get; set; }
	public float ShownSeconds { get; set; }
	public int Tile { get; }
	public int Entry { get; }
	public int Version { get; set; }
	public bool Decoding { get; }
	public long LastTakeoverFrame { get; set; }
	public double LastTakeoverTime { get; set; }
	public int Takeovers { get; set; }
	public AudioSource Audio { get; }
	public double VideoTime { get; }
	public static AnimationCurve GoreCurve { get; }
	public float RugGain { get; }
	public bool Paused { get; }
	private int TileCount { get; }
	private BundleTabletMediaSet.Entry[] Media { get; }
	private static Texture Black { get; }
	public bool ShowingBlack { get; }
	public int PosterShows { get; set; }
	public bool HasPicture { get; }
	public int BlackAfterPicture { get; set; }
	public int HeldEnds { get; set; }
	public long LastHeldFrame { get; set; }
	public long LastHeldOf { get; set; }
	public bool Holding { get; }
	public int HeldStills { get; set; }
	public bool ShowingHeld { get; }

	// Methods

	[CompilerGenerated]
	public Texture get_Shown()
	{
		return this._Shown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Shown(Texture value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Texture_o **ppUVar4;

		ppUVar4 = &this._Shown_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public bool get_ShownIsImage()
	{
		return this._ShownIsImage_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownIsImage(bool value)
	{
		this._ShownIsImage_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ShownAt()
	{
		return this._ShownAt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownAt(float value)
	{
		this._ShownAt_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ShownSeconds()
	{
		return this._ShownSeconds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownSeconds(float value)
	{
		this._ShownSeconds_k__BackingField = value;
		return;
	}

	public int get_Tile()
	{
		return this.tile;
	}

	public int get_Entry()
	{
		return this.entry;
	}

	[CompilerGenerated]
	public int get_Version()
	{
		return this._Version_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Version(int value)
	{
		this._Version_k__BackingField = value;
		return;
	}

	public bool get_Decoding()
	{
		bool bVar1;
		undefined1 uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Video_VideoPlayer_o *pUVar4;

		if (this.awake == false) {
			return false;
		}
		pUVar3 = this.vp;
		if (pUVar3 == null) goto LAB_02728668;
		if ((int)pUVar3.Length == 0) {
		LAB_0272866c:
			ThrowIndexOutOfRangeException();
		}
		pUVar4 = pUVar3[0];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			pUVar3 = this.vp;
			if (pUVar3 == null) goto LAB_02728668;
			if ((int)pUVar3.Length == 0) goto LAB_0272866c;
			if (pUVar3[0] == null) goto LAB_02728668;
			bVar1 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar3[0]);
			if (bVar1) {
				return true;
			}
		}
		pUVar3 = this.vp;
		if (pUVar3 != null) {
			if ((uint)pUVar3.Length < 2) goto LAB_0272866c;
			pUVar4 = pUVar3[1];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar1) {
				return false;
			}
			pUVar3 = this.vp;
			if (pUVar3 != null) {
				if ((uint)pUVar3.Length < 2) goto LAB_0272866c;
				pUVar4 = pUVar3[1];
				if (pUVar4 != null) {
					if (pcRam0000000005e1e528 == (code *)0x0) {
						pcRam0000000005e1e528 = (code *)func_0x026009d0(&UNK_0118958b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
					}
					uVar2 = (*pcRam0000000005e1e528)(pUVar4);
					return (bool)uVar2;
				}
			}
		}
		LAB_02728668:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public long get_LastTakeoverFrame()
	{
		return this._LastTakeoverFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastTakeoverFrame(long value)
	{
		this._LastTakeoverFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public double get_LastTakeoverTime()
	{
		return this._LastTakeoverTime_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastTakeoverTime(double value)
	{
		this._LastTakeoverTime_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Takeovers()
	{
		return this._Takeovers_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Takeovers(int value)
	{
		this._Takeovers_k__BackingField = value;
		return;
	}

	public AudioSource get_Audio()
	{
		return this.audio;
	}

	public double get_VideoTime()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Video_VideoPlayer_o *pUVar4;
		double dVar5;

		uVar1 = this.playSlot;
		if ((int)uVar1 < 0) {
			return -1.0;
		}
		pUVar3 = this.vp;
		if (pUVar3 != null) {
			if ((uint)pUVar3.Length <= uVar1) {
		LAB_0272876c:
				ThrowIndexOutOfRangeException();
			}
			pUVar4 = pUVar3[uVar1];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar2) {
				return -1.0;
			}
			pUVar3 = this.vp;
			if (pUVar3 != null) {
				if ((uint)pUVar3.Length <= (uint)this.playSlot) goto LAB_0272876c;
				pUVar4 = pUVar3[this.playSlot];
				if (pUVar4 != null) {
					if (pcRam0000000005e1e540 == (code *)0x0) {
						pcRam0000000005e1e540 = (code *)func_0x026009d0(&UNK_01183ff8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
					}
					dVar5 = (double)(*pcRam0000000005e1e540)(pUVar4);
					return dVar5;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AnimationCurve get_GoreCurve()
	{
		int iVar1;
		UnityEngine_Keyframe_array *keys;
		MethodInfo *method_00;
		UnityEngine_AnimationCurve_o *pUVar2;
		int i;
		ulong uVar3;
		UnityEngine_Keyframe_array *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Keyframe_o UStack_90;

		if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.goreCurve;
		if (pUVar2 == null) {
			keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,0x12);
			UStack_90.m_Time = 0.0;
			UStack_90.m_Value = 0.0;
			UStack_90.m_InTangent = 0.0;
			UStack_90.m_OutTangent = 0.0;
			UStack_90.m_OutWeight = 0.0;
			UStack_90.m_WeightedMode = 0;
			UStack_90.m_InWeight = 0.0;
			UnityEngine_Keyframe.ctor(&UStack_90,0.0,1.0);
			if (*(int *)(keys + 0x18) == 0) {
		LAB_02728a04:
				ThrowIndexOutOfRangeException();
			}
			uVar3 = 0;
			*(ulong *)(keys + 0x34) = CONCAT44(UStack_90.m_OutWeight,UStack_90.m_InWeight);
			*(ulong *)(keys + 0x2c) = CONCAT44(UStack_90.m_WeightedMode,UStack_90.m_OutTangent);
			*(ulong *)(keys + 0x28) = CONCAT44(UStack_90.m_OutTangent,UStack_90.m_InTangent);
			*(undefined8 *)(keys + 0x20) = UStack_90._0_8_;
			pUVar4 = keys + 0x3c;
			do {
				fVar5 = (float)(int)uVar3 * 0.0625;
				fVar7 = fVar5;
				if (1.0 < fVar5) {
					fVar7 = 1.0;
				}
				fVar7 = fVar7 * 0.3958333 + 0.6041667;
				if (fVar5 < 0.0) {
					fVar7 = 0.6041667;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = fVar7 * 2.4;
				fVar6 = 1.0;
				if ((1.45 < fVar5) && (fVar6 = 0.0, fVar5 < 2.4)) {
					fVar6 = (2.4 - fVar5) / 0.95000005;
					fVar6 = fVar6 * fVar6;
				}
				UStack_90.m_Time = 0.0;
				UStack_90.m_Value = 0.0;
				UStack_90.m_InTangent = 0.0;
				UStack_90.m_OutTangent = 0.0;
				UStack_90.m_OutWeight = 0.0;
				UStack_90.m_WeightedMode = 0;
				UStack_90.m_InWeight = 0.0;
				UnityEngine_Keyframe.ctor(&UStack_90,fVar7,fVar6);
				uVar3 = uVar3 + 1;
				if (*(uint *)(keys + 0x18) <= uVar3) goto LAB_02728a04;
				*(ulong *)(pUVar4 + 0x14) = CONCAT44(UStack_90.m_OutWeight,UStack_90.m_InWeight);
				*(ulong *)(pUVar4 + 0xc) = CONCAT44(UStack_90.m_WeightedMode,UStack_90.m_OutTangent);
				*(ulong *)(pUVar4 + 8) = CONCAT44(UStack_90.m_OutTangent,UStack_90.m_InTangent);
				*(undefined8 *)pUVar4 = UStack_90._0_8_;
				pUVar4 = pUVar4 + 0x1c;
			} while (uVar3 != 0x11);
			pUVar2 = func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
			method_00 = 0x0;
			UnityEngine_AnimationCurve.ctor(pUVar2,keys);
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleTabletFilm.goreCurve = pUVar2;
			func_0x026009b8(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo.static_fields,pUVar2);
			i = 0;
			while( true ) {
				iVar1 = *(int *)(keys + 0x18);
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.goreCurve;
				if (iVar1 <= i) break;
				Wardraft_CargoPlane_Shop_BundleTabletFilm.SetLinear(pUVar2,i,method_00);
				i = i + 1;
			}
		}
		else if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.goreCurve;
		}
		return pUVar2;
	}

	private static void SetLinear(AnimationCurve c, int i)
	{
		long lVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Keyframe_array *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Keyframe_o UStack_d0;
		UnityEngine_Keyframe_o UStack_b0;
		UnityEngine_Keyframe_o UStack_90;
		UnityEngine_Keyframe_o UStack_70;

		UStack_70.m_Time = 0.0;
		UStack_70.m_Value = 0.0;
		UStack_70.m_InTangent = 0.0;
		UStack_70.m_OutTangent = 0.0;
		UStack_70.m_OutWeight = 0.0;
		UStack_70.m_WeightedMode = 0;
		UStack_70.m_InWeight = 0.0;
		UStack_90.m_Time = 0.0;
		UStack_90.m_Value = 0.0;
		UStack_90.m_InTangent = 0.0;
		UStack_90.m_OutTangent = 0.0;
		UStack_90.m_OutWeight = 0.0;
		UStack_90.m_WeightedMode = 0;
		UStack_90.m_InWeight = 0.0;
		UStack_b0.m_Time = 0.0;
		UStack_b0.m_Value = 0.0;
		UStack_b0.m_InTangent = 0.0;
		UStack_b0.m_OutTangent = 0.0;
		UStack_b0.m_OutWeight = 0.0;
		UStack_b0.m_WeightedMode = 0;
		UStack_b0.m_InWeight = 0.0;
		if ((c != null) && (pUVar4 = UnityEngine_AnimationCurve.get_keys(c), pUVar4 != null)) {
			if (*(uint *)(pUVar4 + 0x18) <= (uint)i) {
		LAB_02728c80:
				ThrowIndexOutOfRangeException();
			}
			UStack_70.m_OutWeight = *(float *)(pUVar4 + (long)i * 0x1c + 0x38);
			UStack_70._0_8_ = *(undefined8 *)(pUVar4 + (long)i * 0x1c + 0x20);
			fVar9 = 0.0;
			uVar2 = i - 1;
			fVar10 = 0.0;
			UStack_70.m_WeightedMode = (int)*(undefined8 *)(pUVar4 + (long)i * 0x1c + 0x30);
			UStack_70.m_InWeight = (float)((ulong)*(undefined8 *)(pUVar4 + (long)i * 0x1c + 0x30) >> 0x20);
			UStack_70.m_InTangent = (float)*(undefined8 *)(pUVar4 + (long)i * 0x1c + 0x28);
			UStack_70.m_OutTangent = (float)((ulong)*(undefined8 *)(pUVar4 + (long)i * 0x1c + 0x28) >> 0x20);
			if (0 < i) {
				pUVar4 = UnityEngine_AnimationCurve.get_keys(c);
				if (pUVar4 == null) goto LAB_02728c7c;
				if (*(uint *)(pUVar4 + 0x18) <= uVar2) goto LAB_02728c80;
				UStack_90.m_OutWeight = *(float *)(pUVar4 + (ulong)uVar2 * 0x1c + 0x38);
				UStack_90._16_8_ = *(undefined8 *)(pUVar4 + (ulong)uVar2 * 0x1c + 0x30);
				UStack_90._8_8_ = *(undefined8 *)(pUVar4 + (ulong)uVar2 * 0x1c + 0x28);
				UStack_90._0_8_ = *(undefined8 *)(pUVar4 + (ulong)uVar2 * 0x1c + 0x20);
				fVar5 = UnityEngine_Keyframe.get_value(&UStack_70);
				fVar6 = UnityEngine_Keyframe.get_value(&UStack_90);
				fVar7 = UnityEngine_Keyframe.get_time(&UStack_70);
				fVar8 = UnityEngine_Keyframe.get_time(&UStack_90);
				fVar10 = fVar7 - fVar8;
				if (fVar7 - fVar8 <= 1e-05) {
					fVar10 = 1e-05;
				}
				fVar10 = (fVar5 - fVar6) / fVar10;
			}
			iVar3 = UnityEngine_AnimationCurve.get_length(c);
			if (i < iVar3 + -1) {
				pUVar4 = UnityEngine_AnimationCurve.get_keys(c);
				if (pUVar4 == null) goto LAB_02728c7c;
				lVar1 = (long)i + 1;
				if (*(uint *)(pUVar4 + 0x18) <= (uint)lVar1) goto LAB_02728c80;
				UStack_b0.m_OutWeight = *(float *)(pUVar4 + lVar1 * 0x1c + 0x38);
				UStack_b0._16_8_ = *(undefined8 *)(pUVar4 + lVar1 * 0x1c + 0x30);
				UStack_b0._8_8_ = *(undefined8 *)(pUVar4 + lVar1 * 0x1c + 0x28);
				UStack_b0._0_8_ = *(undefined8 *)(pUVar4 + lVar1 * 0x1c + 0x20);
				fVar5 = UnityEngine_Keyframe.get_value(&UStack_b0);
				fVar6 = UnityEngine_Keyframe.get_value(&UStack_70);
				fVar7 = UnityEngine_Keyframe.get_time(&UStack_b0);
				fVar8 = UnityEngine_Keyframe.get_time(&UStack_70);
				fVar9 = fVar7 - fVar8;
				if (fVar7 - fVar8 <= 1e-05) {
					fVar9 = 1e-05;
				}
				fVar9 = (fVar5 - fVar6) / fVar9;
			}
			UnityEngine_Keyframe.set_inTangent(&UStack_70,fVar10);
			UnityEngine_Keyframe.set_outTangent(&UStack_70,fVar9);
			UStack_d0.m_OutWeight = UStack_70.m_OutWeight;
			UStack_d0.m_InWeight = UStack_70.m_InWeight;
			UStack_d0.m_InTangent = UStack_70.m_InTangent;
			UStack_d0.m_Time = UStack_70.m_Time;
			UStack_d0.m_Value = UStack_70.m_Value;
			UStack_d0.m_OutTangent = UStack_70.m_OutTangent;
			UStack_d0.m_WeightedMode = UStack_70.m_WeightedMode;
			UnityEngine_AnimationCurve.MoveKey(c,i,&UStack_d0);
			return;
		}
		LAB_02728c7c:
		ThrowNullReferenceException();
	}

	private static float GoreGainFormula(float metres)
	{
		float fVar1;

		fVar1 = 1.0;
		if ((1.45 < metres) && (fVar1 = 0.0, metres < 2.4)) {
			fVar1 = (2.4 - metres) / 0.95000005;
			fVar1 = fVar1 * fVar1;
		}
		return fVar1;
	}

	public static float GoreVolumeAt(float metres)
	{
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_AnimationCurve_o *this;
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if (metres < 2.4) {
			method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			this = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_GoreCurve(method_00);
			if (metres <= 0.0) {
				metres = 0.0;
			}
			fVar1 = UnityEngine_AnimationCurve.Evaluate(this,metres / 2.4);
			fVar2 = 0.0;
			if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
				fVar2 = 1.0;
			}
		}
		return fVar2;
	}

	public void UseCloseAudio(Transform speaker)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_AnimationCurve_o *pUVar2;
		UnityEngine_AudioSource_o *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		x = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(speaker,null);
		if (bVar1) {
			if ((this.audio == null) || (__this_00 = UnityEngine_Component.get_transform(this.audio), speaker == null)) goto LAB_02728f20;
			position = UnityEngine_Transform.get_position(speaker);
			rotation = UnityEngine_Transform.get_rotation(speaker);
			if (__this_00 == null) goto LAB_02728f20;
			UnityEngine_Transform.SetPositionAndRotation(__this_00,position,rotation);
		}
		if (this.audio != null) {
			UnityEngine_AudioSource.set_spatialBlend(this.audio,1.0);
			if (this.audio != null) {
				UnityEngine_AudioSource.set_dopplerLevel(this.audio,0.0);
				if (this.audio != null) {
					UnityEngine_AudioSource.set_spread(this.audio,60.0);
					if (this.audio != null) {
						UnityEngine_AudioSource.set_rolloffMode(this.audio,2);
						if (this.audio != null) {
							UnityEngine_AudioSource.set_maxDistance(this.audio,2.4);
							if (this.audio != null) {
								UnityEngine_AudioSource.set_minDistance(this.audio,1.45);
								pUVar3 = this.audio;
								method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
								if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_GoreCurve(method_00);
								if (pUVar3 != null) {
									if (pcRam0000000005e19740 == (code *)0x0) {
										pcRam0000000005e19740 = (code *)func_0x026009d0(&UNK_011796bf /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
									}
									(*pcRam0000000005e19740)(pUVar3,0,pUVar2);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02728f20:
		ThrowNullReferenceException();
	}

	public void SetRugAudio(bool onRug, float dt)
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		UnityEngine_Object_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		x = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		fVar3 = this.rugGain;
		fVar5 = 1.0;
		if (!onRug) {
			fVar5 = 0.0;
		}
		fVar6 = dt / 0.15;
		fVar4 = fVar6;
		if (fVar5 - fVar3 < 0.0) {
			fVar4 = -fVar6;
		}
		fVar4 = fVar3 + fVar4;
		if (ABS(fVar5 - fVar3) <= fVar6) {
			fVar4 = fVar5;
		}
		this.rugGain = fVar4;
		if (this.audio != null) {
			UnityEngine_AudioSource.set_volume(this.audio,fVar4);
			pUVar2 = this.audio;
			if (pUVar2 != null) {
				fVar3 = this.rugGain;
				if (pcRam0000000005e19838 == (code *)0x0) {
					pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam0000000005e19838)(pUVar2,fVar3 <= 0.0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public float get_RugGain()
	{
		return this.rugGain;
	}

	public bool get_Paused()
	{
		return this.paused;
	}

	public void SetPaused(bool p)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_AudioSource_o *pUVar4;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Video_VideoPlayer_array *pUVar5;
		System_Boolean_array *pSVar6;
		UnityEngine_Video_VideoPlayer_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Texture_o *x_00;
		ulong uVar9;
		float fVar10;

		if (this.paused == p) {
			return;
		}
		this.paused = p;
		fVar10 = UnityEngine_Time.get_unscaledTime();
		if (p) {
			this.pausedAt = fVar10;
			uVar9 = 0;
			do {
				pUVar5 = this.vp;
				if (pUVar5 == null) goto LAB_027294f8;
				if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
				pUVar7 = pUVar5[uVar9];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					pUVar5 = this.vp;
					if (pUVar5 == null) goto LAB_027294f8;
					if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
					if (pUVar5[uVar9] == null) goto LAB_027294f8;
					bVar3 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar5[uVar9]);
					if (bVar3) {
		LAB_02729170:
						pUVar5 = this.vp;
						if (pUVar5 == null) goto LAB_027294f8;
						if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
						if (pUVar5[uVar9] == null) goto LAB_027294f8;
						UnityEngine_Video_VideoPlayer.Pause(pUVar5[uVar9]);
						pSVar6 = this.pausedSlot;
						if (pSVar6 == null) goto LAB_027294f8;
						if ((uint)pSVar6.Length <= uVar9) goto LAB_027294fc;
						pSVar6[uVar9] = true;
					}
					else {
						pSVar6 = this.played;
						if (pSVar6 == null) goto LAB_027294f8;
						if ((uint)pSVar6.Length <= uVar9) goto LAB_027294fc;
						if (pSVar6[uVar9] != false) {
							pUVar5 = this.vp;
							if (pUVar5 == null) goto LAB_027294f8;
							if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
							if (pUVar5[uVar9] == null) goto LAB_027294f8;
							bVar3 = UnityEngine_Video_VideoPlayer.get_isPrepared(pUVar5[uVar9]);
							if (!bVar3) goto LAB_02729170;
						}
					}
				}
				uVar9 = uVar9 + 1;
			} while (uVar9 != 2);
			pUVar8 = this.audio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (!bVar3) {
				return;
			}
			if (this.audio != null) {
				bVar3 = UnityEngine_AudioSource.get_isPlaying(this.audio);
				if (!bVar3) {
					return;
				}
				pUVar4 = this.audio;
				if (pUVar4 != null) {
					if (pcRam0000000005e197b0 == (code *)0x0) {
						pcRam0000000005e197b0 = (code *)func_0x026009d0(&UNK_0116af1f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e197b0)(pUVar4);
					return;
				}
			}
		}
		else {
			fVar10 = fVar10 - this.pausedAt;
			this.entryAt = this.entryAt + fVar10;
			x_00 = this._Shown_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				this._ShownAt_k__BackingField = fVar10 + this._ShownAt_k__BackingField;
				this._Version_k__BackingField = this._Version_k__BackingField + 1;
			}
			uVar9 = 0;
			bVar3 = true;
			do {
				bVar2 = bVar3;
				pSVar6 = this.pausedSlot;
				if (pSVar6 == null) goto LAB_027294f8;
				if ((uint)pSVar6.Length <= uVar9) goto LAB_027294fc;
				if (pSVar6[uVar9] != false) {
					pSVar6[uVar9] = false;
					pUVar5 = this.vp;
					if (pUVar5 == null) goto LAB_027294f8;
					if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
					pUVar7 = pUVar5[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar3) {
						pUVar5 = this.vp;
						if (pUVar5 == null) goto LAB_027294f8;
						if ((uint)pUVar5.Length <= uVar9) goto LAB_027294fc;
						if (pUVar5[uVar9] == null) goto LAB_027294f8;
						UnityEngine_Video_VideoPlayer.Play(pUVar5[uVar9]);
					}
				}
				uVar9 = 1;
				bVar3 = false;
			} while (bVar2);
			uVar1 = this.waitSlot;
			if (-1 < (int)uVar1) {
				pUVar5 = this.vp;
				if (pUVar5 == null) goto LAB_027294f8;
				if ((uint)pUVar5.Length <= uVar1) goto LAB_027294fc;
				pUVar7 = pUVar5[uVar1];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					pUVar5 = this.vp;
					if (pUVar5 == null) goto LAB_027294f8;
					if ((uint)pUVar5.Length <= (uint)this.waitSlot) goto LAB_027294fc;
					if (pUVar5[this.waitSlot] == null) goto LAB_027294f8;
					bVar3 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar5[this.waitSlot]);
					if (!bVar3) {
						pUVar5 = this.vp;
						if (pUVar5 == null) goto LAB_027294f8;
						if ((uint)pUVar5.Length <= (uint)this.waitSlot) goto LAB_027294fc;
						if (pUVar5[this.waitSlot] == null) goto LAB_027294f8;
						UnityEngine_Video_VideoPlayer.Play(pUVar5[this.waitSlot]);
					}
				}
			}
			uVar1 = this.playSlot;
			if (-1 < (int)uVar1) {
				pUVar5 = this.vp;
				if (pUVar5 == null) goto LAB_027294f8;
				if ((uint)pUVar5.Length <= uVar1) {
		LAB_027294fc:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = pUVar5[uVar1];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar3) {
					pUVar5 = this.vp;
					if (pUVar5 == null) goto LAB_027294f8;
					if ((uint)pUVar5.Length <= (uint)this.playSlot) goto LAB_027294fc;
					if (pUVar5[this.playSlot] == null) goto LAB_027294f8;
					bVar3 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar5[this.playSlot]);
					if ((!bVar3) && (this.holding == false)) {
						pUVar5 = this.vp;
						if (pUVar5 == null) goto LAB_027294f8;
						if ((uint)pUVar5.Length <= (uint)this.playSlot) goto LAB_027294fc;
						if (pUVar5[this.playSlot] == null) goto LAB_027294f8;
						UnityEngine_Video_VideoPlayer.Play(pUVar5[this.playSlot]);
					}
				}
			}
			pUVar8 = this.audio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (!bVar3) {
				return;
			}
			if (this.audio != null) {
				x = UnityEngine_AudioSource.get_clip(this.audio);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar3) {
					return;
				}
				if (this.audioEntry < 0) {
					return;
				}
				pUVar4 = this.audio;
				if (pUVar4 != null) {
					if (pcRam0000000005e197b8 == (code *)0x0) {
						pcRam0000000005e197b8 = (code *)func_0x026009d0(&UNK_011883da /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e197b8)(pUVar4);
					return;
				}
			}
		}
		LAB_027294f8:
		ThrowNullReferenceException();
	}

	private void ClearPause()
	{
		System_Boolean_array *pSVar1;

		pSVar1 = this.pausedSlot;
		this.paused = false;
		if (1 < (uint)pSVar1.Length) {
			pSVar1[0] = false;
			pSVar1[1] = false;
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	public void .ctor(BundleTabletMediaSet set, Transform host)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		System_Int32_array *pSVar4;
		System_Boolean_array *pSVar5;
		Il2CppObject *__this_00;
		System_String_o *pSVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Video_VideoPlayer_o *__this_01;
		UnityEngine_RenderTexture_o *__this_02;
		UnityEngine_Video_VideoPlayer_EventHandler_o *__this_03;
		UnityEngine_Video_VideoPlayer_ErrorEventHandler_o *__this_04;
		UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_o *__this_05;
		UnityEngine_AudioSource_o *pUVar9;
		UnityEngine_AudioSource_o **ppUVar10;
		UnityEngine_Video_VideoPlayer_array **ppUVar11;
		uint uStack_64;

		uStack_64 = 0;
		pUVar3 =  func_0x02600adc(UnityEngine_Video_VideoPlayer___TypeInfo,2);
		ppUVar11 = &this.vp;
		*ppUVar11 = pUVar3;
		func_0x026009b8(ppUVar11,pUVar3);
		pSVar4 = func_0x02600adc(int___TypeInfo,2);
		if (pSVar4 != null) {
			iVar1 = (int)pSVar4.Length;
			if ((iVar1 == 0) || (pSVar4[0] = -1, iVar1 == 1)) {
		LAB_02729be8:
				ThrowIndexOutOfRangeException();
			}
			pSVar4[1] = -1;
			this.vpEntry = pSVar4;
			func_0x026009b8();
			pSVar5 = func_0x02600adc(bool___TypeInfo,2);
			this.played = pSVar5;
			func_0x026009b8();
			pSVar5 = func_0x02600adc(bool___TypeInfo,2);
			this.fresh = pSVar5;
			func_0x026009b8();
			pSVar4 = func_0x02600adc(int___TypeInfo,2);
			this.playId = pSVar4;
			func_0x026009b8();
			this.playSlot = -1;
			this.audioEntry = -1;
			this.entry = -1;
			this.waitSlot = -1;
			this._ShownSeconds_k__BackingField = 2.0;
			this._LastTakeoverFrame_k__BackingField = -1;
			this._LastTakeoverTime_k__BackingField = -1.0;
			pSVar5 = func_0x02600adc(bool___TypeInfo,2);
			this.pausedSlot = pSVar5;
			func_0x026009b8();
			this.statLastFrame = -1;
			this.heldFrame = -1;
			this._LastHeldFrame_k__BackingField = -1;
			this._LastHeldOf_k__BackingField = -1;
			System_Object.ctor(this);
			this.set = set;
			func_0x026009b8(&this.set,set);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(host,null);
			if (bVar2) {
				return;
			}
			uStack_64 = 0;
			do {
				__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletFilm_<>c__DisplayClass80_0_TypeInfo);
				System_Object.ctor(__this_00);
				if (__this_00 == null) goto LAB_02729be4;
				__this_00[1].monitor = this;
				func_0x026009b8(&__this_00[1].monitor,this);
				pSVar6 = System_Int32.ToString((int)&uStack_64);
				pSVar6 = System_String.Concat("FilmPlayer",pSVar6);
				pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar7,pSVar6);
				if ((pUVar7 == null) || (pUVar8 = UnityEngine_GameObject.get_transform(pUVar7), pUVar8 == null)) goto LAB_02729be4;
				UnityEngine_Transform.SetParent(pUVar8,host,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<VideoPlayer>__);
				if (__this_01 == null) goto LAB_02729be4;
				UnityEngine_Video_VideoPlayer.set_playOnAwake(__this_01,false);
				UnityEngine_Video_VideoPlayer.set_isLooping(__this_01,false);
				UnityEngine_Video_VideoPlayer.set_renderMode(__this_01,2);
				__this_02 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(__this_02,0x500,0x2d0,0,0);
				pSVar6 = System_Int32.ToString((int)&uStack_64);
				pSVar6 = System_String.Concat("GoreFilm",pSVar6);
				if (__this_02 == null) goto LAB_02729be4;
				UnityEngine_Object.set_name(__this_02,pSVar6);
				UnityEngine_RenderTexture.set_useMipMap(__this_02,false);
				UnityEngine_RenderTexture.set_autoGenerateMips(__this_02,false);
				UnityEngine_Video_VideoPlayer.set_targetTexture(__this_01,__this_02);
				UnityEngine_Video_VideoPlayer.set_source(__this_01,1);
				UnityEngine_Video_VideoPlayer.set_skipOnDrop(__this_01,true);
				UnityEngine_Video_VideoPlayer.set_waitForFirstFrame(__this_01,true);
				UnityEngine_Video_VideoPlayer.set_audioOutputMode(__this_01,0);
				UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(__this_01,false);
				*(uint *)&__this_00[1].klass = uStack_64;
				__this_03 =  func_0x02600c80(UnityEngine_Video_VideoPlayer_EventHandler_TypeInfo);
				UnityEngine_Video_VideoPlayer_EventHandler.ctor(__this_03,__this_00, (longlong) Method_Wardraft_CargoPlane_Shop_BundleTabletFilm_<>c__DisplayClass80_0_<_ctor>b__0__);
				UnityEngine_Video_VideoPlayer.add_loopPointReached(__this_01,__this_03);
				__this_04 =  func_0x02600c80(UnityEngine_Video_VideoPlayer_ErrorEventHandler_TypeInfo);
				UnityEngine_Video_VideoPlayer_ErrorEventHandler.ctor(__this_04,__this_00, (longlong) Method_Wardraft_CargoPlane_Shop_BundleTabletFilm_<>c__DisplayClass80_0_<_ctor>b__1__);
				UnityEngine_Video_VideoPlayer.add_errorReceived(__this_01,__this_04);
				__this_05 =  func_0x02600c80(UnityEngine_Video_VideoPlayer_FrameReadyEventHandler_TypeInfo);
				UnityEngine_Video_VideoPlayer_FrameReadyEventHandler.ctor(__this_05,__this_00, (longlong) Method_Wardraft_CargoPlane_Shop_BundleTabletFilm_<>c__DisplayClass80_0_<_ctor>b__2__);
				UnityEngine_Video_VideoPlayer.add_frameReady(__this_01,__this_05);
				pUVar3 = *ppUVar11;
				if (pUVar3 == null) goto LAB_02729be4;
				if ((uint)pUVar3.Length <= uStack_64) goto LAB_02729be8;
				pUVar3[(int)uStack_64] = __this_01;
				func_0x026009b8(pUVar3.m_Items + (int)uStack_64,__this_01);
				uStack_64 = uStack_64 + 1;
			} while ((int)uStack_64 < 2);
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"FilmAudio");
			if ((pUVar7 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar7), pUVar8 != null)) {
				UnityEngine_Transform.SetParent(pUVar8,host,false);
				pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
				ppUVar10 = &this.audio;
				*ppUVar10 = pUVar9;
				func_0x026009b8(ppUVar10,pUVar9);
				if (*ppUVar10 != null) {
					UnityEngine_AudioSource.set_playOnAwake(*ppUVar10,false);
					if (*ppUVar10 != null) {
						UnityEngine_AudioSource.set_loop(*ppUVar10,false);
						if (*ppUVar10 != null) {
							UnityEngine_AudioSource.set_dopplerLevel(*ppUVar10,0.0);
							if (*ppUVar10 != null) {
								UnityEngine_AudioSource.set_spatialBlend(*ppUVar10,1.0);
								if (*ppUVar10 != null) {
									UnityEngine_AudioSource.set_rolloffMode(*ppUVar10,0);
									if (*ppUVar10 != null) {
										UnityEngine_AudioSource.set_minDistance(*ppUVar10,1.2);
										if (*ppUVar10 != null) {
											UnityEngine_AudioSource.set_maxDistance(*ppUVar10,12.0);
											if (*ppUVar10 != null) {
												UnityEngine_AudioSource.set_spread(*ppUVar10,60.0);
												pUVar9 = *ppUVar10;
												if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Audio_AudioMix.Route(pUVar9,1);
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
		LAB_02729be4:
		ThrowNullReferenceException();
	}

	private void OnFrame(int k, long idx)
	{
		bool bVar1;
		System_Boolean_array *pSVar2;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Video_VideoPlayer_o *pUVar4;
		double dVar5;

		if (idx < 4) {
		LAB_02729c3c:
			pSVar2 = this.fresh;
			if (pSVar2 == null) goto LAB_02729d94;
			if ((uint)pSVar2.Length <= (uint)k) goto LAB_02729d98;
			pSVar2[k] = true;
		}
		else if (idx < 0xc) {
			pUVar3 = this.vp;
			if (pUVar3 == null) goto LAB_02729d94;
			if ((uint)pUVar3.Length <= (uint)k) goto LAB_02729d98;
			pUVar4 = pUVar3[k];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar3 = this.vp;
				if (pUVar3 == null) goto LAB_02729d94;
				if ((uint)pUVar3.Length <= (uint)k) goto LAB_02729d98;
				if (pUVar3[k] == null) goto LAB_02729d94;
				dVar5 = UnityEngine_Video_VideoPlayer.get_time(pUVar3[k]);
				if (dVar5 < 0.4) goto LAB_02729c3c;
			}
		}
		pSVar2 = this.fresh;
		if (pSVar2 != null) {
			if ((uint)pSVar2.Length <= (uint)k) {
		LAB_02729d98:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar2[k] == false) {
				return;
			}
			pUVar3 = this.vp;
			if (pUVar3 != null) {
				if ((uint)pUVar3.Length <= (uint)k) goto LAB_02729d98;
				pUVar4 = pUVar3[k];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar1) {
					return;
				}
				pUVar3 = this.vp;
				if (pUVar3 != null) {
					if ((uint)pUVar3.Length <= (uint)k) goto LAB_02729d98;
					pUVar4 = pUVar3[k];
					if (pUVar4 != null) {
						if (pcRam0000000005e1e6d0 == (code *)0x0) {
							pcRam0000000005e1e6d0 = (code *)func_0x026009d0(&UNK_0115ec63 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
						}
						(*pcRam0000000005e1e6d0)(pUVar4,0);
						return;
					}
				}
			}
		}
		LAB_02729d94:
		ThrowNullReferenceException();
	}

	private int get_TileCount()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar2;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_o *x;

		x = this.set;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pWVar2 = this.set.tiles;
			if (pWVar2 != null) {
				return (int)pWVar2.Length;
			}
		}
		return 0;
	}

	private BundleTabletMediaSet.Entry[] get_Media()
	{
		int iVar1;
		char cVar2;
		bool bVar3;
		Il2CppClass *pIVar4;
		int iVar5;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar7;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar8;

		iVar1 = this.tile;
		if ((-1 < iVar1) && (iVar5 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_TileCount(this,method), iVar1 < iVar5)) {
			if ((pWVar8[this.tile] != null) && (pWVar6 = pWVar8[this.tile].media, pWVar6 != null)) {
				return pWVar6;
			}
		}
		pIVar4 = Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry___TypeInfo;
		func_0x02617288();
		func_0x0569a350(pIVar4);
		if (((byte)(pIVar4._2).field_0x6d >> 5 & 1) == 0) {
			pWVar6 = func_0x02639854();
			(pWVar6.obj).klass = pIVar4;
			(pWVar6.obj).monitor = (void *)0x0;
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
				if (bVar3) {
					cVar2 = ExclusiveMonitorsStatus();
					_DAT_05e1f438 = _DAT_05e1f438 + 1;
				}
			} while (cVar2 != '\0');
			pWVar6.bounds = (Il2CppArrayBounds *)0x0;
			func_0x05699bf0(&pWVar6.bounds,0,0x10);
		}
		else {
			pIVar7 = (pIVar4._1).element_class;
			if (((int)(pIVar7._1).byval_arg.bits < 0) && (((ulong)(pIVar7._1).gc_desc & 3) == 1)) {
				pWVar6 =  func_0x0263fc3c(0x20,pIVar4);
			}
			else if ((pIVar4._1).gc_desc == (void *)0x0) {
				pWVar6 = func_0x0263962c(0x20);
				(pWVar6.obj).klass = pIVar4;
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar3) {
						cVar2 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar2 != '\0');
			}
			else {
				pWVar6 =  func_0x02634498(0x20,pIVar4);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar3) {
						cVar2 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar2 != '\0');
			}
		}
		pWVar6.Length = 0;
		if (DAT_05e1ea38 < '\0') {
			func_0x025a0c78(pWVar6,pIVar4);
		}
		return pWVar6;
	}

	public Texture Poster(int t)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar3;
		ulong uVar4;
		UnityEngine_Texture2D_o *pUVar5;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_o *pWVar6;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar7;
		ulong uVar8;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar9;

		method_00 = (ulong)(uint)t;
		if ((-1 < t) && (iVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_TileCount(this,method_00), t < iVar2)) {
			if ((uint)pWVar3.Length <= (uint)t) {
		LAB_0272a008:
				ThrowIndexOutOfRangeException();
			}
			pWVar6 = pWVar3[(uint)t];
			if (pWVar6 != null) {
				pUVar5 = pWVar6.poster;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar1) {
					return pWVar6.poster;
				}
				pWVar7 = pWVar6.media;
				if ((pWVar7 != null) && (0 < (int)pWVar7.Length)) {
					uVar8 = 0;
					uVar4 = pWVar7.Length & 0xffffffff;
					while (uVar8 < uVar4) {
						pWVar9 = pWVar7[uVar8];
						if (pWVar9 != null) {
							pUVar5 = pWVar9.image;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (bVar1) {
								return pWVar9.image;
							}
							uVar4 = (ulong)(uint)pWVar7.Length;
						}
						uVar8 = uVar8 + 1;
						if ((long)(int)uVar4 <= (long)uVar8) {
							return 0x0;
						}
					}
					goto LAB_0272a008;
				}
			}
		}
		return 0x0;
	}

	private string Url(BundleTabletMediaSet.Entry e)
	{
		System_String_o *pSVar1;
		bool bVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		ulong uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		long lVar10;
		System_String_o **ppSVar11;
		uint uVar12;
		System_String_o *pSVar13;
		System_IO_Path_StaticFields *pSVar14;
		System_String_o *pSVar15;
		long lVar16;
		uint uVar17;

		if ((e == null) || (bVar2 = System_String.IsNullOrEmpty(e.video), bVar2)) {
			return 0x0;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_Application.get_streamingAssetsPath();
		pSVar13 = this.set.videoFolder;
		pSVar15 = e.video;
		pSVar1 = "Bundles";
		if (pSVar13 != null) {
			pSVar1 = pSVar13;
		}
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pSVar5 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar8 = func_0x02600c80();
			ppSVar11 = &"path1";
		}
		else if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar8 = func_0x02600c80();
			ppSVar11 = &"path2";
		}
		else {
			if (pSVar15 != null) {
				lVar10 = func_0x02600adc(string___TypeInfo,3);
				if (*(int *)(lVar10 + 0x18) != 0) {
					*(undefined8 *)(lVar10 + 0x20) = pSVar5;
					func_0x026009b8((undefined8 *)(lVar10 + 0x20),pSVar5);
					if (1 < *(uint *)(lVar10 + 0x18)) {
						*(long *)(lVar10 + 0x28) = (long)pSVar1;
						func_0x026009b8((long *)(lVar10 + 0x28),pSVar1);
						if (2 < *(uint *)(lVar10 + 0x18)) {
							*(undefined8 *)(lVar10 + 0x30) = pSVar15;
							func_0x026009b8((undefined8 *)(lVar10 + 0x30),pSVar15);
							if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (lVar10 == 0) {
								func_0x02600a20(&System_ArgumentNullException_TypeInfo);
								uVar8 = func_0x02600c80();
								uVar9 = func_0x02600a20(&"paths");
								FUN_04a9ebd0(uVar8,uVar9,0);
		LAB_04ad104c:
								uVar9 = func_0x02600a20(&Method_System_IO_Path_Combine__);
								FUN_02600b5c(uVar8,uVar9);
							}
							__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
							System_Text_StringBuilder.ctor(__this_00);
							uVar12 = *(uint *)(lVar10 + 0x18);
							if (0 < (int)uVar12) {
								lVar16 = 0;
								bVar2 = false;
								uVar17 = uVar12;
								do {
									pSVar5 = *(System_String_o **)(lVar10 + 0x20 + lVar16 * 8);
									if (pSVar5 == null) {
										func_0x02600a20(&System_ArgumentNullException_TypeInfo);
										uVar8 = func_0x02600c80();
										uVar9 = func_0x02600a20(&"One of the paths contains a null value");
										uVar7 = func_0x02600a20(&"paths");
										FUN_04aa6cbc(uVar8,uVar9,uVar7,0);
										goto LAB_04ad104c;
									}
									if (pSVar5._stringLength != 0) {
										if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar4 = System_String.IndexOfAny(pSVar5,System_IO_Path.InvalidPathChars);
										if (iVar4 != -1) {
											func_0x02600a20(&System_ArgumentException_TypeInfo);
											uVar8 = func_0x02600c80();
											uVar9 = func_0x02600a20(&"Illegal characters in path.");
											FUN_04aa56bc(uVar8,uVar9,0);
											goto LAB_04ad104c;
										}
										if (bVar2) {
											if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (__this_00 == null) goto LAB_04ad1018;
											System_Text_StringBuilder.Append(__this_00, System_IO_Path.DirectorySeparatorStr);
										}
										if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uVar6 = FUN_04acf7f0(pSVar5);
										if ((uVar6 & 1) == 0) {
											if (__this_00 == null) goto LAB_04ad1018;
										}
										else {
											if (__this_00 == null) goto LAB_04ad1018;
											System_Text_StringBuilder.set_Length(__this_00,0);
										}
										uVar17 = uVar17 - 1;
										System_Text_StringBuilder.Append(__this_00,pSVar5);
										bVar2 = false;
										if ((0 < (int)uVar17) && (0 < pSVar5._stringLength)) {
											uVar3 = System_String.get_Chars(pSVar5,pSVar5._stringLength + -1);
											if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(System_IO_Path_TypeInfo);
											}
											pSVar14 = System_IO_Path_TypeInfo.static_fields;
											if (pSVar14.DirectorySeparatorChar != uVar3) {
												if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(System_IO_Path_TypeInfo);
													pSVar14 = System_IO_Path_TypeInfo.static_fields;
												}
												if (pSVar14.AltDirectorySeparatorChar != uVar3) {
													if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(System_IO_Path_TypeInfo);
														pSVar14 = System_IO_Path_TypeInfo.static_fields;
													}
													bVar2 = pSVar14.VolumeSeparatorChar != uVar3;
													goto LAB_04ad0f94;
												}
											}
											bVar2 = false;
										}
									}
		LAB_04ad0f94:
									uVar12 = *(uint *)(lVar10 + 0x18);
									lVar16 = lVar16 + 1;
								} while ((int)lVar16 < (int)uVar12);
							}
							if (__this_00 != null) {
								pSVar5 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
								return pSVar5;
							}
		LAB_04ad1018:
							ThrowNullReferenceException();
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar8 = func_0x02600c80();
			ppSVar11 = &"path3";
		}
		uVar9 = func_0x02600a20(ppSVar11);
		FUN_04a9ebd0(uVar8,uVar9,0);
		uVar9 = func_0x02600a20(&Method_System_IO_Path_Combine__);
		FUN_02600b5c(uVar8,uVar9);
	}

	private static Texture get_Black()
	{
		ulonglong uVar1;
		bool bVar2;
		UnityEngine_Texture2D_o **ppUVar3;
		UnityEngine_Color32_array *colors;
		ulong uVar4;
		UnityEngine_Texture2D_o *pUVar5;

		if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar2) {
			pUVar5 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(pUVar5,4,4,4,false);
			if (pUVar5 != null) {
				UnityEngine_Object.set_name(pUVar5,"GoreFilmBlack");
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar3 = &Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
				*ppUVar3 = pUVar5;
				func_0x026009b8(ppUVar3,pUVar5);
				colors = func_0x02600adc(UnityEngine_Color32___TypeInfo,0x10);
				if (colors != null) {
					uVar1 = colors.Length;
					uVar4 = 0;
					do {
						(&colors[0].rgba)[uVar4] = -0x1000000;
						uVar4 = uVar4 + 1;
					} while (uVar4 != 0x10);
					if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
					if (pUVar5 != null) {
						UnityEngine_Texture2D.SetPixels32(pUVar5,colors);
						pUVar5 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
						if (pUVar5 != null) {
							UnityEngine_Texture2D.Apply(pUVar5,false,true);
							goto LAB_0272a2a4;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_0272a2a4:
		if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
	}

	public bool get_ShowingBlack()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Texture_o *x;
		UnityEngine_Texture2D_o *pUVar3;

		x = this._Shown_k__BackingField;
		if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,pUVar3);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pUVar3,0);
			return (bool)(~bVar2 & 1);
		}
		return false;
	}

	[CompilerGenerated]
	public int get_PosterShows()
	{
		return this._PosterShows_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PosterShows(int value)
	{
		this._PosterShows_k__BackingField = value;
		return;
	}

	private static void ClearRt(RenderTexture rt)
	{
		bool bVar1;
		UnityEngine_RenderTexture_o *pUVar2;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(rt,null);
		if (bVar1) {
			return;
		}
		pUVar2 = UnityEngine_RenderTexture.get_active();
		UnityEngine_RenderTexture.set_active(rt);
		UnityEngine_GL.Clear(false,true,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
		if (pcRam0000000005e1a938 == (code *)0x0) {
			pcRam0000000005e1a938 = (code *)func_0x026009d0(&UNK_01167c7a /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
		}
		(*pcRam0000000005e1a938)(pUVar2);
		return;
	}

	private void ShowStartOf(int t)
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_RenderTexture_o *pUVar4;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Texture_o *pUVar6;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar7;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar8;
		ulong uVar9;
		UnityEngine_Video_VideoPlayer_array *pUVar10;
		UnityEngine_Texture2D_o *pUVar11;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar12;
		UnityEngine_Video_VideoPlayer_o *x;
		UnityEngine_Texture_o *x_00;
		float fVar13;
		float fVar14;

		pMVar5 = (ulong)(uint)t;
		if ((t < 0) || (iVar3 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_TileCount(this,pMVar5), pMVar5 = extraout_x1_00, iVar3 <= t)) goto LAB_0272a55c;
		if ((uint)pWVar7.Length <= (uint)t) {
		LAB_0272a5d4:
			ThrowIndexOutOfRangeException();
		}
		if (((pWVar7[(uint)t] == null) || (pWVar8 = pWVar7[(uint)t].media, pWVar8 == null)) || (pWVar8.Length == 0)) goto LAB_0272a55c;
		if ((int)pWVar8.Length == 0) goto LAB_0272a5d4;
		pWVar12 = pWVar8[0];
		if (pWVar12 == null) {
		LAB_0272a55c:
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_02;
			}
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack != false) && (bVar1 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar5), bVar1)) {
				pMVar5 = extraout_x1_03;
				bVar1 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar5);
				if (bVar1) {
					bVar1 = false;
					uVar9 = 0;
		LAB_0272a85c:
					do {
						pUVar10 = this.vp;
						if (pUVar10 == null) goto LAB_0272a9dc;
						if ((uint)pUVar10.Length <= uVar9) {
		LAB_0272a9e0:
							ThrowIndexOutOfRangeException();
						}
						x = pUVar10[uVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						pMVar5 = extraout_x1_05;
						if (bVar2) {
							pUVar10 = this.vp;
							if (pUVar10 == null) {
		LAB_0272a9dc:
								ThrowNullReferenceException();
							}
							if ((uint)pUVar10.Length <= uVar9) goto LAB_0272a9e0;
							if (pUVar10[uVar9] == null) goto LAB_0272a9dc;
							pUVar6 = this._Shown_k__BackingField;
							pUVar4 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar10[uVar9]);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar6,pUVar4);
							pMVar5 = extraout_x1_06;
							if (!bVar2) {
								pUVar10 = this.vp;
								if (pUVar10 == null) goto LAB_0272a9dc;
								if ((uint)pUVar10.Length <= uVar9) goto LAB_0272a9e0;
								if (pUVar10[uVar9] == null) goto LAB_0272a9dc;
								x_00 = this._Shown_k__BackingField;
								pUVar6 = UnityEngine_Video_VideoPlayer.get_texture(pUVar10[uVar9]);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Equality(x_00,pUVar6);
								pMVar5 = extraout_x1_07;
								if (!bVar2) goto LAB_0272a950;
							}
							bVar1 = true;
							bVar2 = uVar9 != 0;
							uVar9 = 1;
							if (bVar2) goto LAB_0272a970;
							goto LAB_0272a85c;
						}
		LAB_0272a950:
						bVar2 = uVar9 == 0;
						uVar9 = 1;
					} while (bVar2);
					if (!bVar1) {
						return;
					}
		LAB_0272a970:
					Wardraft_CargoPlane_Shop_BundleTabletFilm.EnsureHold(this,pMVar5);
					pUVar6 = this._Shown_k__BackingField;
					pUVar4 = this.holdRt;
					if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Graphics.Blit(pUVar6,pUVar4);
					this._Shown_k__BackingField = this.holdRt;
					func_0x026009b8(&this._Shown_k__BackingField);
					this._ShownIsImage_k__BackingField = false;
					this._Version_k__BackingField = this._Version_k__BackingField + 1;
				}
				return;
			}
			method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pUVar6 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
			fVar13 = 2.0;
		}
		else {
			pUVar11 = pWVar12.image;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar11,null);
			pMVar5 = extraout_x1_01;
			if (!bVar1) goto LAB_0272a55c;
			pUVar6 = pWVar12.image;
			fVar13 = pWVar12.seconds;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar11 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar11 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar6,pUVar11);
				if (bVar1) {
					if (this.everPicture != false) {
						this._BlackAfterPicture_k__BackingField = this._BlackAfterPicture_k__BackingField + 1;
					}
					goto LAB_0272a728;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar1) {
			this.everPicture = true;
		}
		LAB_0272a728:
		this._Shown_k__BackingField = pUVar6;
		func_0x026009b8(&this._Shown_k__BackingField,pUVar6);
		this._ShownIsImage_k__BackingField = true;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		this._ShownAt_k__BackingField = fVar14;
		this._ShownSeconds_k__BackingField = fVar13;
		this._Version_k__BackingField = this._Version_k__BackingField + 1;
		return;
	}

	public bool get_HasPicture()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Texture_o *x;

		x = this._Shown_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_ShowingBlack(this,method_00);
			bVar1 = !bVar1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public int get_BlackAfterPicture()
	{
		return this._BlackAfterPicture_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BlackAfterPicture(int value)
	{
		this._BlackAfterPicture_k__BackingField = value;
		return;
	}

	private void EnsureHold()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_RenderTexture_o **ppUVar2;
		UnityEngine_RenderTexture_o *pUVar3;

		ppUVar2 = &this.holdRt;
		pUVar3 = *ppUVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			return;
		}
		pUVar3 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(pUVar3,0x500,0x2d0,0,0);
		if (pUVar3 != null) {
			UnityEngine_Object.set_name(pUVar3,"GoreFilmHold");
			UnityEngine_RenderTexture.set_useMipMap(pUVar3,false);
			UnityEngine_RenderTexture.set_autoGenerateMips(pUVar3,false);
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
			pUVar3 = *ppUVar2;
			if (pUVar3 != null) {
				if (pcRam0000000005e1a948 == (code *)0x0) {
					pcRam0000000005e1a948 = (code *)func_0x026009d0(&UNK_01167cba /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a948)(pUVar3);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void FreezeStage()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_RenderTexture_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		ulong uVar4;
		UnityEngine_Video_VideoPlayer_array *pUVar5;
		UnityEngine_Video_VideoPlayer_o *x;
		UnityEngine_Texture_o *pUVar6;
		UnityEngine_Texture_o *x_00;

		bVar1 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,method);
		if (bVar1) {
			bVar1 = false;
			uVar4 = 0;
		LAB_0272a85c:
			do {
				pUVar5 = this.vp;
				if (pUVar5 == null) goto LAB_0272a9dc;
				if ((uint)pUVar5.Length <= uVar4) {
		LAB_0272a9e0:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar5[uVar4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				method_00 = extraout_x1_00;
				if (bVar2) {
					pUVar5 = this.vp;
					if (pUVar5 == null) {
		LAB_0272a9dc:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar5.Length <= uVar4) goto LAB_0272a9e0;
					if (pUVar5[uVar4] == null) goto LAB_0272a9dc;
					pUVar6 = this._Shown_k__BackingField;
					pUVar3 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar5[uVar4]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar6,pUVar3);
					method_00 = extraout_x1_01;
					if (!bVar2) {
						pUVar5 = this.vp;
						if (pUVar5 == null) goto LAB_0272a9dc;
						if ((uint)pUVar5.Length <= uVar4) goto LAB_0272a9e0;
						if (pUVar5[uVar4] == null) goto LAB_0272a9dc;
						x_00 = this._Shown_k__BackingField;
						pUVar6 = UnityEngine_Video_VideoPlayer.get_texture(pUVar5[uVar4]);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(x_00,pUVar6);
						method_00 = extraout_x1_02;
						if (!bVar2) goto LAB_0272a950;
					}
					bVar1 = true;
					bVar2 = uVar4 != 0;
					uVar4 = 1;
					if (bVar2) goto LAB_0272a970;
					goto LAB_0272a85c;
				}
		LAB_0272a950:
				bVar2 = uVar4 == 0;
				uVar4 = 1;
			} while (bVar2);
			if (bVar1) {
		LAB_0272a970:
				Wardraft_CargoPlane_Shop_BundleTabletFilm.EnsureHold(this,method_00);
				pUVar6 = this._Shown_k__BackingField;
				pUVar3 = this.holdRt;
				if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Graphics.Blit(pUVar6,pUVar3);
				this._Shown_k__BackingField = this.holdRt;
				func_0x026009b8(&this._Shown_k__BackingField);
				this._ShownIsImage_k__BackingField = false;
				this._Version_k__BackingField = this._Version_k__BackingField + 1;
			}
		}
		return;
	}

	public void SetTile(int t)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar8;
		System_String_o *pSVar9;
		System_String_o *pSVar10;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *t_00;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_01;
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
		MethodInfo *method_02;
		MethodInfo *in_x3;
		System_Int32_array *pSVar12;
		UnityEngine_Video_VideoPlayer_array *pUVar13;
		System_Boolean_array *pSVar14;
		UnityEngine_Video_VideoPlayer_o *pUVar15;
		UnityEngine_RenderTexture_o *pUVar16;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar17;
		UnityEngine_Texture2D_o *pUVar18;
		uint uVar19;
		byte bVar20;
		float fVar21;

		pMVar11 = (ulong)(uint)t;
		iVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_TileCount(this,pMVar11);
		uVar19 = iVar7 - 1U & ((int)(iVar7 - 1U) >> 0x1f ^ 0xffffffffU);
		if (t <= (int)uVar19) {
			uVar19 = t;
		}
		uVar1 = 0;
		if (-1 < t) {
			uVar1 = uVar19;
		}
		this.tile = uVar1;
		this.entry = -1;
		pMVar11 = extraout_x1_00;
		if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar11 = extraout_x1_01;
		}
		if (Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack != false) {
			Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,pMVar11);
			pMVar11 = extraout_x1_02;
		}
		Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAll(this,pMVar11);
		Wardraft_CargoPlane_Shop_BundleTabletFilm.ShowStartOf(this,this.tile,method);
		pMVar11 = extraout_x1_03;
		if (this.awake == false) {
			return;
		}
		do {
			pWVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar11);
			if (pWVar8 == null) goto LAB_0272b2a0;
			if (pWVar8.Length == 0) {
				return;
			}
			if ((this.holding == false) || (this.heldFrame < 0)) {
		LAB_0272ae64:
				bVar20 = 0;
			}
			else {
				pUVar16 = this.holdRt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
				if (!bVar4) goto LAB_0272ae64;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar20 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
			}
			this.holding = false;
			iVar3 = (int)pWVar8.Length;
			iVar7 = this.entry + 1;
			iVar2 = 0;
			if (iVar3 != 0) {
				iVar2 = iVar7 / iVar3;
			}
			this.entry = iVar7 - iVar2 * iVar3;
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.entryAt = fVar21;
			if ((uint)pWVar8.Length <= (uint)this.entry) goto LAB_0272b29c;
			pWVar17 = pWVar8[this.entry];
			if (pWVar17 != null) {
				pUVar18 = pWVar17.image;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
				if (bVar4) {
					if (bVar20 == 0) {
						method_02 = 0x1;
						Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pWVar17.image,true,pWVar17.seconds,in_x3);
						pMVar11 = extraout_x1_11;
					}
					else {
						method_02 = 0x1;
						Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,this.holdRt,true,pWVar17.seconds,in_x3);
						this._HeldStills_k__BackingField = this._HeldStills_k__BackingField + 1;
						pMVar11 = extraout_x1_08;
					}
					uVar19 = this.playSlot;
					if (-1 < (int)uVar19) {
						pUVar13 = this.vp;
						if (pUVar13 == null) goto LAB_0272b2a0;
						if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
						pUVar15 = pUVar13[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_02 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar15,null);
						pMVar11 = extraout_x1_12;
						if (bVar4) {
							pUVar13 = this.vp;
							if (pUVar13 == null) goto LAB_0272b2a0;
							if ((uint)pUVar13.Length <= (uint)this.playSlot) goto LAB_0272b29c;
							if (pUVar13[this.playSlot] == null) goto LAB_0272b2a0;
							UnityEngine_Video_VideoPlayer.Stop(pUVar13[this.playSlot]);
							pMVar11 = extraout_x1_13;
						}
					}
					Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,pMVar11);
					this.waitSlot = -1;
					this.playSlot = -1;
					pMVar11 = extraout_x1_14;
					pWVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar11);
					if (pWVar8 != null) {
						uVar19 = (uint)pWVar8.Length;
						if ((int)uVar19 < 2) {
							return;
						}
						iVar7 = this.entry + 1;
						iVar3 = 0;
						if (uVar19 != 0) {
							iVar3 = iVar7 / (int)uVar19;
						}
						uVar1 = iVar7 - iVar3 * uVar19;
						if (uVar1 < uVar19) {
							pWVar17 = pWVar8[(int)uVar1];
							pSVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,method_02);
							if (pWVar17 == null) {
								return;
							}
							pUVar18 = pWVar17.image;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
							if (pSVar9 == null) {
								return;
							}
							if (bVar4) {
								return;
							}
							bVar4 = this.playSlot == 0;
							if (this.waitSlot == (uint)bVar4) {
								return;
							}
							pUVar13 = this.vp;
							if (pUVar13 == null) goto LAB_0272b688;
							bVar5 = this.playSlot == 0;
							if ((uint)bVar4 < (uint)pUVar13.Length) {
								pUVar15 = pUVar13[bVar5];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
								if (bVar6) {
									return;
								}
								pSVar12 = this.vpEntry;
								if (pSVar12 == null) goto LAB_0272b688;
								uVar19 = (uint)bVar4;
								if (uVar19 < (uint)pSVar12.Length) {
									if (pSVar12[bVar5] == uVar1) {
										if (pUVar15 == null) goto LAB_0272b688;
										pSVar10 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
										bVar6 = System_String.op_Equality(pSVar10,pSVar9);
										if (bVar6) {
											pSVar14 = this.played;
											if (pSVar14 == null) goto LAB_0272b688;
											if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b68c;
											if (pSVar14[bVar5] == false) {
												return;
											}
										}
									}
									else if (pUVar15 == null) goto LAB_0272b688;
									UnityEngine_Video_VideoPlayer.Stop(pUVar15);
									pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
									pMVar11 = extraout_x1_16;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
										pMVar11 = extraout_x1_17;
									}
									Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar11);
									UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar9);
									pSVar12 = this.vpEntry;
									if (pSVar12 == null) goto LAB_0272b688;
									if (uVar19 < (uint)pSVar12.Length) {
										pSVar12[bVar5] = uVar1;
										pSVar14 = this.played;
										if (pSVar14 == null) goto LAB_0272b688;
										if (uVar19 < (uint)pSVar14.Length) {
											pSVar14[bVar5] = false;
											pSVar14 = this.fresh;
											if (pSVar14 == null) goto LAB_0272b688;
											if ((uint)bVar4 < (uint)pSVar14.Length) {
												pSVar14[bVar5] = false;
												if (pcRam0000000005e1e4e0 == (code *)0x0) {
													pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
												}
												(*pcRam0000000005e1e4e0)(pUVar15);
												return;
											}
										}
									}
								}
							}
						}
		LAB_0272b68c:
						ThrowIndexOutOfRangeException();
					}
		LAB_0272b688:
					ThrowNullReferenceException();
				}
			}
			pSVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,method);
			if (pSVar9 != null) {
				pSVar12 = this.vpEntry;
				if (pSVar12 == null) goto LAB_0272b2a0;
				uVar19 = (uint)pSVar12.Length;
				if (uVar19 == 0) goto LAB_0272b29c;
				if ((pSVar12[0] == this.entry) && (this.playSlot != 0)) {
					uVar19 = 0;
				}
				else {
					if (uVar19 < 2) goto LAB_0272b29c;
					iVar7 = this.playSlot;
					if (pSVar12[1] == this.entry) {
						uVar19 = 1;
						bVar4 = iVar7 != 1;
						iVar7 = 1;
						if (bVar4) goto LAB_0272af58;
					}
					uVar19 = (uint)(iVar7 == 0);
				}
		LAB_0272af58:
				pUVar13 = this.vp;
				if (pUVar13 == null) goto LAB_0272b2a0;
				if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
				pUVar15 = pUVar13[uVar19];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
				if (bVar4) {
					return;
				}
				pMVar11 = extraout_x1_06;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_07;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar11), !bVar4)) {
					bVar4 = false;
				}
				else {
					Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,method_01);
					bVar4 = true;
				}
				pSVar12 = this.vpEntry;
				if (pSVar12 == null) goto LAB_0272b2a0;
				if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
				if (pSVar12[uVar19] == this.entry) {
					if (pUVar15 == null) goto LAB_0272b2a0;
					pSVar10 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
					bVar5 = System_String.op_Inequality(pSVar10,pSVar9);
					if (bVar5) goto LAB_0272b07c;
					pSVar14 = this.played;
					if (pSVar14 == null) goto LAB_0272b2a0;
					if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
					if (pSVar14[uVar19] != false) goto LAB_0272b07c;
				}
				else {
					if (pUVar15 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
					UnityEngine_Video_VideoPlayer.Stop(pUVar15);
					pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
					pMVar11 = extraout_x1_09;
					if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
						pMVar11 = extraout_x1_10;
					}
					Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar11);
					UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar9);
					pSVar12 = this.vpEntry;
					if (pSVar12 == null) goto LAB_0272b2a0;
					if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
					pSVar12[uVar19] = this.entry;
					UnityEngine_Video_VideoPlayer.Prepare(pUVar15);
					pSVar14 = this.played;
					if (pSVar14 == null) goto LAB_0272b2a0;
					if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
					pSVar14[uVar19] = false;
				}
				UnityEngine_Video_VideoPlayer.set_isLooping(pUVar15,(int)pWVar8.Length == 1);
				pSVar14 = this.fresh;
				if (pSVar14 != null) {
					if (uVar19 < (uint)pSVar14.Length) {
						pSVar14[uVar19] = false;
						if (!bVar4) {
							method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							t_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
							Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,t_00,true,2.0,in_x3);
						}
						UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar15,true);
						UnityEngine_Video_VideoPlayer.Play(pUVar15);
						pSVar14 = this.played;
						if (pSVar14 == null) goto LAB_0272b2a0;
						if (uVar19 < (uint)pSVar14.Length) {
							pSVar14[uVar19] = true;
							pSVar12 = this.playId;
							if (pSVar12 == null) goto LAB_0272b2a0;
							if (uVar19 < (uint)pSVar12.Length) {
								pSVar12[uVar19] = pSVar12[uVar19] + 1;
								this.waitSlot = uVar19;
								return;
							}
						}
					}
		LAB_0272b29c:
					ThrowIndexOutOfRangeException();
				}
		LAB_0272b2a0:
				ThrowNullReferenceException();
			}
			pMVar11 = extraout_x1_05;
			if ((int)pWVar8.Length < 2) {
				return;
			}
		} while( true );
	}

	public void SetAwake(bool on)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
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
		MethodInfo *in_x3;
		int iVar12;
		System_Int32_array *pSVar13;
		UnityEngine_Video_VideoPlayer_array *pUVar14;
		System_Boolean_array *pSVar15;
		UnityEngine_Video_VideoPlayer_o *pUVar16;
		UnityEngine_RenderTexture_o *pUVar17;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar18;
		UnityEngine_Texture2D_o *pUVar19;
		uint uVar20;
		byte bVar21;
		float fVar22;

		pMVar11 = (ulong)on;
		if (this.awake != on) {
			this.awake = on;
			if (on) {
				this.entry = -1;
				Wardraft_CargoPlane_Shop_BundleTabletFilm.ShowStartOf(this,this.tile,method);
				pMVar11 = extraout_x1_11;
				do {
					pWVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar11);
					if (pWVar7 == null) goto LAB_0272b2a0;
					if (pWVar7.Length == 0) {
						return;
					}
					if ((this.holding == false) || (this.heldFrame < 0)) {
		LAB_0272ae64:
						bVar21 = 0;
					}
					else {
						pUVar17 = this.holdRt;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
						if (!bVar4) goto LAB_0272ae64;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
					}
					this.holding = false;
					iVar3 = (int)pWVar7.Length;
					iVar12 = this.entry + 1;
					iVar2 = 0;
					if (iVar3 != 0) {
						iVar2 = iVar12 / iVar3;
					}
					this.entry = iVar12 - iVar2 * iVar3;
					fVar22 = UnityEngine_Time.get_unscaledTime();
					this.entryAt = fVar22;
					if ((uint)pWVar7.Length <= (uint)this.entry) goto LAB_0272b29c;
					pWVar18 = pWVar7[this.entry];
					if (pWVar18 != null) {
						pUVar19 = pWVar18.image;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
						if (bVar4) {
							if (bVar21 == 0) {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pWVar18.image,true,pWVar18.seconds,in_x3);
								pMVar11 = extraout_x1_06;
							}
							else {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,this.holdRt,true,pWVar18.seconds,in_x3);
								this._HeldStills_k__BackingField = this._HeldStills_k__BackingField + 1;
								pMVar11 = extraout_x1_03;
							}
							uVar20 = this.playSlot;
							if (-1 < (int)uVar20) {
								pUVar14 = this.vp;
								if (pUVar14 == null) goto LAB_0272b2a0;
								if ((uint)pUVar14.Length <= uVar20) goto LAB_0272b29c;
								pUVar16 = pUVar14[uVar20];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								method_02 = 0x0;
								bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
								pMVar11 = extraout_x1_07;
								if (bVar4) {
									pUVar14 = this.vp;
									if (pUVar14 == null) goto LAB_0272b2a0;
									if ((uint)pUVar14.Length <= (uint)this.playSlot) goto LAB_0272b29c;
									if (pUVar14[this.playSlot] == null) goto LAB_0272b2a0;
									UnityEngine_Video_VideoPlayer.Stop(pUVar14[this.playSlot]);
									pMVar11 = extraout_x1_08;
								}
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,pMVar11);
							this.waitSlot = -1;
							this.playSlot = -1;
							pMVar11 = extraout_x1_09;
							pWVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar11);
							if (pWVar7 != null) {
								uVar20 = (uint)pWVar7.Length;
								if ((int)uVar20 < 2) {
									return;
								}
								iVar12 = this.entry + 1;
								iVar3 = 0;
								if (uVar20 != 0) {
									iVar3 = iVar12 / (int)uVar20;
								}
								uVar1 = iVar12 - iVar3 * uVar20;
								if (uVar1 < uVar20) {
									pWVar18 = pWVar7[(int)uVar1];
									pSVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar18,method_02);
									if (pWVar18 == null) {
										return;
									}
									pUVar19 = pWVar18.image;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
									if (pSVar8 == null) {
										return;
									}
									if (bVar4) {
										return;
									}
									bVar4 = this.playSlot == 0;
									if (this.waitSlot == (uint)bVar4) {
										return;
									}
									pUVar14 = this.vp;
									if (pUVar14 == null) goto LAB_0272b688;
									bVar5 = this.playSlot == 0;
									if ((uint)bVar4 < (uint)pUVar14.Length) {
										pUVar16 = pUVar14[bVar5];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Equality(pUVar16,null);
										if (bVar6) {
											return;
										}
										pSVar13 = this.vpEntry;
										if (pSVar13 == null) goto LAB_0272b688;
										uVar20 = (uint)bVar4;
										if (uVar20 < (uint)pSVar13.Length) {
											if (pSVar13[bVar5] == uVar1) {
												if (pUVar16 == null) goto LAB_0272b688;
												pSVar9 = UnityEngine_Video_VideoPlayer.get_url(pUVar16);
												bVar6 = System_String.op_Equality(pSVar9,pSVar8);
												if (bVar6) {
													pSVar15 = this.played;
													if (pSVar15 == null) goto LAB_0272b688;
													if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b68c;
													if (pSVar15[bVar5] == false) {
														return;
													}
												}
											}
											else if (pUVar16 == null) goto LAB_0272b688;
											UnityEngine_Video_VideoPlayer.Stop(pUVar16);
											pUVar17 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar16);
											pMVar11 = extraout_x1_13;
											if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
												pMVar11 = extraout_x1_14;
											}
											Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar17,pMVar11);
											UnityEngine_Video_VideoPlayer.set_url(pUVar16,pSVar8);
											pSVar13 = this.vpEntry;
											if (pSVar13 == null) goto LAB_0272b688;
											if (uVar20 < (uint)pSVar13.Length) {
												pSVar13[bVar5] = uVar1;
												pSVar15 = this.played;
												if (pSVar15 == null) goto LAB_0272b688;
												if (uVar20 < (uint)pSVar15.Length) {
													pSVar15[bVar5] = false;
													pSVar15 = this.fresh;
													if (pSVar15 == null) goto LAB_0272b688;
													if ((uint)bVar4 < (uint)pSVar15.Length) {
														pSVar15[bVar5] = false;
														if (pcRam0000000005e1e4e0 == (code *)0x0) {
															pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
														}
														(*pcRam0000000005e1e4e0)(pUVar16);
														return;
													}
												}
											}
										}
									}
								}
		LAB_0272b68c:
								ThrowIndexOutOfRangeException();
							}
		LAB_0272b688:
							ThrowNullReferenceException();
						}
					}
					pSVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar18,method);
					if (pSVar8 != null) {
						pSVar13 = this.vpEntry;
						if (pSVar13 == null) goto LAB_0272b2a0;
						uVar20 = (uint)pSVar13.Length;
						if (uVar20 == 0) goto LAB_0272b29c;
						if ((pSVar13[0] == this.entry) && (this.playSlot != 0)) {
							uVar20 = 0;
						}
						else {
							if (uVar20 < 2) goto LAB_0272b29c;
							iVar12 = this.playSlot;
							if (pSVar13[1] == this.entry) {
								uVar20 = 1;
								bVar4 = iVar12 != 1;
								iVar12 = 1;
								if (bVar4) goto LAB_0272af58;
							}
							uVar20 = (uint)(iVar12 == 0);
						}
		LAB_0272af58:
						pUVar14 = this.vp;
						if (pUVar14 == null) goto LAB_0272b2a0;
						if ((uint)pUVar14.Length <= uVar20) goto LAB_0272b29c;
						pUVar16 = pUVar14[uVar20];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
						if (bVar4) {
							return;
						}
						pMVar11 = extraout_x1_01;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar11 = extraout_x1_02;
						}
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar11), !bVar4)) {
							bVar4 = false;
						}
						else {
							Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,method_01);
							bVar4 = true;
						}
						pSVar13 = this.vpEntry;
						if (pSVar13 == null) goto LAB_0272b2a0;
						if ((uint)pSVar13.Length <= uVar20) goto LAB_0272b29c;
						if (pSVar13[uVar20] == this.entry) {
							if (pUVar16 == null) goto LAB_0272b2a0;
							pSVar9 = UnityEngine_Video_VideoPlayer.get_url(pUVar16);
							bVar5 = System_String.op_Inequality(pSVar9,pSVar8);
							if (bVar5) goto LAB_0272b07c;
							pSVar15 = this.played;
							if (pSVar15 == null) goto LAB_0272b2a0;
							if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b29c;
							if (pSVar15[uVar20] != false) goto LAB_0272b07c;
						}
						else {
							if (pUVar16 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
							UnityEngine_Video_VideoPlayer.Stop(pUVar16);
							pUVar17 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar16);
							pMVar11 = extraout_x1_04;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
								pMVar11 = extraout_x1_05;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar17,pMVar11);
							UnityEngine_Video_VideoPlayer.set_url(pUVar16,pSVar8);
							pSVar13 = this.vpEntry;
							if (pSVar13 == null) goto LAB_0272b2a0;
							if ((uint)pSVar13.Length <= uVar20) goto LAB_0272b29c;
							pSVar13[uVar20] = this.entry;
							UnityEngine_Video_VideoPlayer.Prepare(pUVar16);
							pSVar15 = this.played;
							if (pSVar15 == null) goto LAB_0272b2a0;
							if ((uint)pSVar15.Length <= uVar20) goto LAB_0272b29c;
							pSVar15[uVar20] = false;
						}
						UnityEngine_Video_VideoPlayer.set_isLooping(pUVar16,(int)pWVar7.Length == 1);
						pSVar15 = this.fresh;
						if (pSVar15 != null) {
							if (uVar20 < (uint)pSVar15.Length) {
								pSVar15[uVar20] = false;
								if (!bVar4) {
									method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									pUVar10 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
									Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pUVar10,true,2.0,in_x3);
								}
								UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar16,true);
								UnityEngine_Video_VideoPlayer.Play(pUVar16);
								pSVar15 = this.played;
								if (pSVar15 == null) goto LAB_0272b2a0;
								if (uVar20 < (uint)pSVar15.Length) {
									pSVar15[uVar20] = true;
									pSVar13 = this.playId;
									if (pSVar13 == null) goto LAB_0272b2a0;
									if (uVar20 < (uint)pSVar13.Length) {
										pSVar13[uVar20] = pSVar13[uVar20] + 1;
										this.waitSlot = uVar20;
										return;
									}
								}
							}
		LAB_0272b29c:
							ThrowIndexOutOfRangeException();
						}
		LAB_0272b2a0:
						ThrowNullReferenceException();
					}
					pMVar11 = extraout_x1_00;
					if ((int)pWVar7.Length < 2) {
						return;
					}
				} while( true );
			}
			Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAll(this,pMVar11);
			pUVar10 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Poster(this,this.tile,method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar4) {
				Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pUVar10,true,2.0,in_x3);
				this._PosterShows_k__BackingField = this._PosterShows_k__BackingField + 1;
			}
		}
		return;
	}

	private void StopAll()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_RenderTexture_o *rt;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		UnityEngine_Video_VideoPlayer_array *pUVar4;
		System_Int32_array *pSVar5;
		System_Boolean_array *pSVar6;
		UnityEngine_Video_VideoPlayer_o *x;
		UnityEngine_Object_o *x_00;
		ulong uVar7;

		uVar7 = 0;
		bVar2 = true;
		do {
			bVar1 = bVar2;
			pUVar4 = this.vp;
			if (pUVar4 == null) goto LAB_0272ad9c;
			if ((uint)pUVar4.Length <= uVar7) goto LAB_0272ada0;
			x = pUVar4[uVar7];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			pMVar3 = extraout_x1;
			if (bVar2) {
				pUVar4 = this.vp;
				if (pUVar4 == null) goto LAB_0272ad9c;
				if ((uint)pUVar4.Length <= uVar7) goto LAB_0272ada0;
				if (pUVar4[uVar7] == null) {
		LAB_0272ad9c:
					ThrowNullReferenceException();
				}
				UnityEngine_Video_VideoPlayer.Stop(pUVar4[uVar7]);
				pSVar5 = this.vpEntry;
				if (pSVar5 == null) goto LAB_0272ad9c;
				if ((uint)pSVar5.Length <= uVar7) {
		LAB_0272ada0:
					ThrowIndexOutOfRangeException();
				}
				pSVar5[uVar7] = -1;
				pSVar6 = this.played;
				if (pSVar6 == null) goto LAB_0272ad9c;
				if ((uint)pSVar6.Length <= uVar7) goto LAB_0272ada0;
				pSVar6[uVar7] = false;
				pSVar6 = this.fresh;
				if (pSVar6 == null) goto LAB_0272ad9c;
				if ((uint)pSVar6.Length <= uVar7) goto LAB_0272ada0;
				pSVar6[uVar7] = false;
				pUVar4 = this.vp;
				if (pUVar4 == null) goto LAB_0272ad9c;
				if ((uint)pUVar4.Length <= uVar7) goto LAB_0272ada0;
				if (pUVar4[uVar7] == null) goto LAB_0272ad9c;
				UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar4[uVar7],false);
				pUVar4 = this.vp;
				if (pUVar4 == null) goto LAB_0272ad9c;
				if ((uint)pUVar4.Length <= uVar7) goto LAB_0272ada0;
				if (pUVar4[uVar7] == null) goto LAB_0272ad9c;
				rt = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar4[uVar7]);
				pMVar3 = extraout_x1_00;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
					pMVar3 = extraout_x1_01;
				}
				Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(rt,pMVar3);
				pMVar3 = extraout_x1_02;
			}
			uVar7 = 1;
			bVar2 = false;
		} while (bVar1);
		this.waitSlot = -1;
		this.playSlot = -1;
		this.holding = false;
		Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearPause(this,pMVar3);
		x_00 = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			if (this.audio == null) {
		LAB_0272b428:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_AudioSource.get_isPlaying(this.audio);
			if (bVar2) {
				if (this.audio == null) goto LAB_0272b428;
				UnityEngine_AudioSource.Stop(this.audio);
			}
		}
		this.audioEntry = -1;
		return;
	}

	private void StopAudio()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.audio == null) {
		LAB_0272b428:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.audio);
			if (bVar1) {
				if (this.audio == null) goto LAB_0272b428;
				UnityEngine_AudioSource.Stop(this.audio);
			}
		}
		this.audioEntry = -1;
		return;
	}

	private void Show(Texture t, bool image, float seconds)
	{
		bool bVar1;
		UnityEngine_Texture2D_o *pUVar2;
		float fVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(t,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletFilm.blackTex;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(t,pUVar2);
				if (bVar1) {
					if (this.everPicture != false) {
						this._BlackAfterPicture_k__BackingField = this._BlackAfterPicture_k__BackingField + 1;
					}
					goto LAB_0272a728;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(t,null);
		if (bVar1) {
			this.everPicture = true;
		}
		LAB_0272a728:
		this._Shown_k__BackingField = t;
		func_0x026009b8(&this._Shown_k__BackingField,t);
		this._ShownIsImage_k__BackingField = image;
		fVar3 = UnityEngine_Time.get_unscaledTime();
		this._ShownAt_k__BackingField = fVar3;
		this._ShownSeconds_k__BackingField = seconds;
		this._Version_k__BackingField = this._Version_k__BackingField + 1;
		return;
	}

	private void Next()
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *t;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *pMVar10;
		MethodInfo *in_x2;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		int iVar11;
		System_Int32_array *pSVar12;
		UnityEngine_Video_VideoPlayer_array *pUVar13;
		System_Boolean_array *pSVar14;
		UnityEngine_Video_VideoPlayer_o *pUVar15;
		UnityEngine_RenderTexture_o *pUVar16;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar17;
		UnityEngine_Texture2D_o *pUVar18;
		uint uVar19;
		byte bVar20;
		float fVar21;

		do {
			pWVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,method);
			if (pWVar7 == null) goto LAB_0272b2a0;
			if (pWVar7.Length == 0) {
				return;
			}
			if ((this.holding == false) || (this.heldFrame < 0)) {
		LAB_0272ae64:
				bVar20 = 0;
			}
			else {
				pUVar16 = this.holdRt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
				if (!bVar4) goto LAB_0272ae64;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar20 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
			}
			this.holding = false;
			iVar3 = (int)pWVar7.Length;
			iVar11 = this.entry + 1;
			iVar2 = 0;
			if (iVar3 != 0) {
				iVar2 = iVar11 / iVar3;
			}
			this.entry = iVar11 - iVar2 * iVar3;
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.entryAt = fVar21;
			if ((uint)pWVar7.Length <= (uint)this.entry) goto LAB_0272b29c;
			pWVar17 = pWVar7[this.entry];
			if (pWVar17 != null) {
				pUVar18 = pWVar17.image;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
				if (bVar4) {
					if (bVar20 == 0) {
						method_02 = 0x1;
						Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pWVar17.image,true,pWVar17.seconds,in_x3);
						pMVar10 = extraout_x1_06;
					}
					else {
						method_02 = 0x1;
						Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,this.holdRt,true,pWVar17.seconds,in_x3);
						this._HeldStills_k__BackingField = this._HeldStills_k__BackingField + 1;
						pMVar10 = extraout_x1_03;
					}
					uVar19 = this.playSlot;
					if (-1 < (int)uVar19) {
						pUVar13 = this.vp;
						if (pUVar13 == null) goto LAB_0272b2a0;
						if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
						pUVar15 = pUVar13[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_02 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar15,null);
						pMVar10 = extraout_x1_07;
						if (bVar4) {
							pUVar13 = this.vp;
							if (pUVar13 == null) goto LAB_0272b2a0;
							if ((uint)pUVar13.Length <= (uint)this.playSlot) goto LAB_0272b29c;
							if (pUVar13[this.playSlot] == null) goto LAB_0272b2a0;
							UnityEngine_Video_VideoPlayer.Stop(pUVar13[this.playSlot]);
							pMVar10 = extraout_x1_08;
						}
					}
					Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,pMVar10);
					this.waitSlot = -1;
					this.playSlot = -1;
					pMVar10 = extraout_x1_09;
					pWVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar10);
					if (pWVar7 != null) {
						uVar19 = (uint)pWVar7.Length;
						if ((int)uVar19 < 2) {
							return;
						}
						iVar11 = this.entry + 1;
						iVar3 = 0;
						if (uVar19 != 0) {
							iVar3 = iVar11 / (int)uVar19;
						}
						uVar1 = iVar11 - iVar3 * uVar19;
						if (uVar1 < uVar19) {
							pWVar17 = pWVar7[(int)uVar1];
							pSVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,method_02);
							if (pWVar17 == null) {
								return;
							}
							pUVar18 = pWVar17.image;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
							if (pSVar8 == null) {
								return;
							}
							if (bVar4) {
								return;
							}
							bVar4 = this.playSlot == 0;
							if (this.waitSlot == (uint)bVar4) {
								return;
							}
							pUVar13 = this.vp;
							if (pUVar13 == null) goto LAB_0272b688;
							bVar5 = this.playSlot == 0;
							if ((uint)bVar4 < (uint)pUVar13.Length) {
								pUVar15 = pUVar13[bVar5];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
								if (bVar6) {
									return;
								}
								pSVar12 = this.vpEntry;
								if (pSVar12 == null) goto LAB_0272b688;
								uVar19 = (uint)bVar4;
								if (uVar19 < (uint)pSVar12.Length) {
									if (pSVar12[bVar5] == uVar1) {
										if (pUVar15 == null) goto LAB_0272b688;
										pSVar9 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
										bVar6 = System_String.op_Equality(pSVar9,pSVar8);
										if (bVar6) {
											pSVar14 = this.played;
											if (pSVar14 == null) goto LAB_0272b688;
											if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b68c;
											if (pSVar14[bVar5] == false) {
												return;
											}
										}
									}
									else if (pUVar15 == null) goto LAB_0272b688;
									UnityEngine_Video_VideoPlayer.Stop(pUVar15);
									pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
									pMVar10 = extraout_x1_11;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
										pMVar10 = extraout_x1_12;
									}
									Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
									UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar8);
									pSVar12 = this.vpEntry;
									if (pSVar12 == null) goto LAB_0272b688;
									if (uVar19 < (uint)pSVar12.Length) {
										pSVar12[bVar5] = uVar1;
										pSVar14 = this.played;
										if (pSVar14 == null) goto LAB_0272b688;
										if (uVar19 < (uint)pSVar14.Length) {
											pSVar14[bVar5] = false;
											pSVar14 = this.fresh;
											if (pSVar14 == null) goto LAB_0272b688;
											if ((uint)bVar4 < (uint)pSVar14.Length) {
												pSVar14[bVar5] = false;
												if (pcRam0000000005e1e4e0 == (code *)0x0) {
													pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
												}
												(*pcRam0000000005e1e4e0)(pUVar15);
												return;
											}
										}
									}
								}
							}
						}
		LAB_0272b68c:
						ThrowIndexOutOfRangeException();
					}
		LAB_0272b688:
					ThrowNullReferenceException();
				}
			}
			pSVar8 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,in_x2);
			if (pSVar8 != null) {
				pSVar12 = this.vpEntry;
				if (pSVar12 == null) goto LAB_0272b2a0;
				uVar19 = (uint)pSVar12.Length;
				if (uVar19 == 0) goto LAB_0272b29c;
				if ((pSVar12[0] == this.entry) && (this.playSlot != 0)) {
					uVar19 = 0;
				}
				else {
					if (uVar19 < 2) goto LAB_0272b29c;
					iVar11 = this.playSlot;
					if (pSVar12[1] == this.entry) {
						uVar19 = 1;
						bVar4 = iVar11 != 1;
						iVar11 = 1;
						if (bVar4) goto LAB_0272af58;
					}
					uVar19 = (uint)(iVar11 == 0);
				}
		LAB_0272af58:
				pUVar13 = this.vp;
				if (pUVar13 == null) goto LAB_0272b2a0;
				if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
				pUVar15 = pUVar13[uVar19];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
				if (bVar4) {
					return;
				}
				pMVar10 = extraout_x1_01;
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_02;
				}
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar10), !bVar4)) {
					bVar4 = false;
				}
				else {
					Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,method_01);
					bVar4 = true;
				}
				pSVar12 = this.vpEntry;
				if (pSVar12 == null) goto LAB_0272b2a0;
				if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
				if (pSVar12[uVar19] == this.entry) {
					if (pUVar15 == null) goto LAB_0272b2a0;
					pSVar9 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
					bVar5 = System_String.op_Inequality(pSVar9,pSVar8);
					if (bVar5) goto LAB_0272b07c;
					pSVar14 = this.played;
					if (pSVar14 == null) goto LAB_0272b2a0;
					if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
					if (pSVar14[uVar19] != false) goto LAB_0272b07c;
				}
				else {
					if (pUVar15 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
					UnityEngine_Video_VideoPlayer.Stop(pUVar15);
					pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
					pMVar10 = extraout_x1_04;
					if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
						pMVar10 = extraout_x1_05;
					}
					Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
					UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar8);
					pSVar12 = this.vpEntry;
					if (pSVar12 == null) goto LAB_0272b2a0;
					if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
					pSVar12[uVar19] = this.entry;
					UnityEngine_Video_VideoPlayer.Prepare(pUVar15);
					pSVar14 = this.played;
					if (pSVar14 == null) goto LAB_0272b2a0;
					if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
					pSVar14[uVar19] = false;
				}
				UnityEngine_Video_VideoPlayer.set_isLooping(pUVar15,(int)pWVar7.Length == 1);
				pSVar14 = this.fresh;
				if (pSVar14 != null) {
					if (uVar19 < (uint)pSVar14.Length) {
						pSVar14[uVar19] = false;
						if (!bVar4) {
							method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							t = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
							Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,t,true,2.0,in_x3);
						}
						UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar15,true);
						UnityEngine_Video_VideoPlayer.Play(pUVar15);
						pSVar14 = this.played;
						if (pSVar14 == null) goto LAB_0272b2a0;
						if (uVar19 < (uint)pSVar14.Length) {
							pSVar14[uVar19] = true;
							pSVar12 = this.playId;
							if (pSVar12 == null) goto LAB_0272b2a0;
							if (uVar19 < (uint)pSVar12.Length) {
								pSVar12[uVar19] = pSVar12[uVar19] + 1;
								this.waitSlot = uVar19;
								return;
							}
						}
					}
		LAB_0272b29c:
					ThrowIndexOutOfRangeException();
				}
		LAB_0272b2a0:
				ThrowNullReferenceException();
			}
			method = extraout_x1_00;
			if ((int)pWVar7.Length < 2) {
				return;
			}
		} while( true );
	}

	private void PrepareAhead()
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar7;
		System_String_o *b;
		System_String_o *a;
		UnityEngine_RenderTexture_o *rt;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		UnityEngine_Video_VideoPlayer_array *pUVar8;
		System_Int32_array *pSVar9;
		System_Boolean_array *pSVar10;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *e;
		UnityEngine_Texture2D_o *x;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		uint uVar11;

		pWVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,method);
		if (pWVar7 != null) {
			uVar11 = (uint)pWVar7.Length;
			if ((int)uVar11 < 2) {
				return;
			}
			iVar1 = this.entry + 1;
			iVar3 = 0;
			if (uVar11 != 0) {
				iVar3 = iVar1 / (int)uVar11;
			}
			uVar2 = iVar1 - iVar3 * uVar11;
			if (uVar2 < uVar11) {
				e = pWVar7[(int)uVar2];
				b = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,e,in_x2);
				if (e == null) {
					return;
				}
				x = e.image;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (b == null) {
					return;
				}
				if (bVar5) {
					return;
				}
				bVar5 = this.playSlot == 0;
				if (this.waitSlot == (uint)bVar5) {
					return;
				}
				pUVar8 = this.vp;
				if (pUVar8 == null) goto LAB_0272b688;
				bVar4 = this.playSlot == 0;
				if ((uint)bVar5 < (uint)pUVar8.Length) {
					__this_00 = pUVar8[bVar4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Equality(__this_00,null);
					if (bVar6) {
						return;
					}
					pSVar9 = this.vpEntry;
					if (pSVar9 == null) goto LAB_0272b688;
					uVar11 = (uint)bVar5;
					if (uVar11 < (uint)pSVar9.Length) {
						if (pSVar9[bVar4] == uVar2) {
							if (__this_00 == null) goto LAB_0272b688;
							a = UnityEngine_Video_VideoPlayer.get_url(__this_00);
							bVar6 = System_String.op_Equality(a,b);
							if (bVar6) {
								pSVar10 = this.played;
								if (pSVar10 == null) goto LAB_0272b688;
								if ((uint)pSVar10.Length <= uVar11) goto LAB_0272b68c;
								if (pSVar10[bVar4] == false) {
									return;
								}
							}
						}
						else if (__this_00 == null) goto LAB_0272b688;
						UnityEngine_Video_VideoPlayer.Stop(__this_00);
						rt = UnityEngine_Video_VideoPlayer.get_targetTexture(__this_00);
						method_00 = extraout_x1_00;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
							method_00 = extraout_x1_01;
						}
						Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(rt,method_00);
						UnityEngine_Video_VideoPlayer.set_url(__this_00,b);
						pSVar9 = this.vpEntry;
						if (pSVar9 == null) goto LAB_0272b688;
						if (uVar11 < (uint)pSVar9.Length) {
							pSVar9[bVar4] = uVar2;
							pSVar10 = this.played;
							if (pSVar10 == null) goto LAB_0272b688;
							if (uVar11 < (uint)pSVar10.Length) {
								pSVar10[bVar4] = false;
								pSVar10 = this.fresh;
								if (pSVar10 == null) goto LAB_0272b688;
								if ((uint)bVar5 < (uint)pSVar10.Length) {
									pSVar10[bVar4] = false;
									if (pcRam0000000005e1e4e0 == (code *)0x0) {
										pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
									}
									(*pcRam0000000005e1e4e0)(__this_00);
									return;
								}
							}
						}
					}
				}
			}
		LAB_0272b68c:
			ThrowIndexOutOfRangeException();
		}
		LAB_0272b688:
		ThrowNullReferenceException();
	}

	private void OnEnd(int slot)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		UnityEngine_Texture_o *t;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		int iVar11;
		System_Int32_array *pSVar12;
		UnityEngine_Video_VideoPlayer_array *pUVar13;
		System_Boolean_array *pSVar14;
		UnityEngine_Video_VideoPlayer_o *pUVar15;
		UnityEngine_RenderTexture_o *pUVar16;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar17;
		UnityEngine_Texture2D_o *pUVar18;
		uint uVar19;
		byte bVar20;
		float fVar21;

		if (((this.awake != false) && (this.playSlot == slot)) && (this.paused == false)) {
			pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,(ulong)(uint)slot);
			pMVar10 = extraout_x1_13;
			if (1 < (int)pWVar9.Length) {
				do {
					pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar10);
					if (pWVar9 == null) goto LAB_0272b2a0;
					if (pWVar9.Length == 0) {
						return;
					}
					if ((this.holding == false) || (this.heldFrame < 0)) {
		LAB_0272ae64:
						bVar20 = 0;
					}
					else {
						pUVar16 = this.holdRt;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
						if (!bVar4) goto LAB_0272ae64;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar20 = Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff ^ 1;
					}
					this.holding = false;
					iVar3 = (int)pWVar9.Length;
					iVar11 = this.entry + 1;
					iVar2 = 0;
					if (iVar3 != 0) {
						iVar2 = iVar11 / iVar3;
					}
					this.entry = iVar11 - iVar2 * iVar3;
					fVar21 = UnityEngine_Time.get_unscaledTime();
					this.entryAt = fVar21;
					if ((uint)pWVar9.Length <= (uint)this.entry) goto LAB_0272b29c;
					pWVar17 = pWVar9[this.entry];
					if (pWVar17 != null) {
						pUVar18 = pWVar17.image;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
						if (bVar4) {
							if (bVar20 == 0) {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pWVar17.image,true,pWVar17.seconds,in_x3);
								pMVar10 = extraout_x1_06;
							}
							else {
								method_02 = 0x1;
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,this.holdRt,true,pWVar17.seconds,in_x3);
								this._HeldStills_k__BackingField = this._HeldStills_k__BackingField + 1;
								pMVar10 = extraout_x1_03;
							}
							uVar19 = this.playSlot;
							if (-1 < (int)uVar19) {
								pUVar13 = this.vp;
								if (pUVar13 == null) goto LAB_0272b2a0;
								if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
								pUVar15 = pUVar13[uVar19];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								method_02 = 0x0;
								bVar4 = UnityEngine_Object.op_Inequality(pUVar15,null);
								pMVar10 = extraout_x1_07;
								if (bVar4) {
									pUVar13 = this.vp;
									if (pUVar13 == null) goto LAB_0272b2a0;
									if ((uint)pUVar13.Length <= (uint)this.playSlot) goto LAB_0272b29c;
									if (pUVar13[this.playSlot] == null) goto LAB_0272b2a0;
									UnityEngine_Video_VideoPlayer.Stop(pUVar13[this.playSlot]);
									pMVar10 = extraout_x1_08;
								}
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,pMVar10);
							this.waitSlot = -1;
							this.playSlot = -1;
							pMVar10 = extraout_x1_09;
							pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar10);
							if (pWVar9 != null) {
								uVar19 = (uint)pWVar9.Length;
								if ((int)uVar19 < 2) {
									return;
								}
								iVar11 = this.entry + 1;
								iVar3 = 0;
								if (uVar19 != 0) {
									iVar3 = iVar11 / (int)uVar19;
								}
								uVar1 = iVar11 - iVar3 * uVar19;
								if (uVar1 < uVar19) {
									pWVar17 = pWVar9[(int)uVar1];
									pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,method_02);
									if (pWVar17 == null) {
										return;
									}
									pUVar18 = pWVar17.image;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
									if (pSVar7 == null) {
										return;
									}
									if (bVar4) {
										return;
									}
									bVar4 = this.playSlot == 0;
									if (this.waitSlot == (uint)bVar4) {
										return;
									}
									pUVar13 = this.vp;
									if (pUVar13 == null) goto LAB_0272b688;
									bVar5 = this.playSlot == 0;
									if ((uint)bVar4 < (uint)pUVar13.Length) {
										pUVar15 = pUVar13[bVar5];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
										if (bVar6) {
											return;
										}
										pSVar12 = this.vpEntry;
										if (pSVar12 == null) goto LAB_0272b688;
										uVar19 = (uint)bVar4;
										if (uVar19 < (uint)pSVar12.Length) {
											if (pSVar12[bVar5] == uVar1) {
												if (pUVar15 == null) goto LAB_0272b688;
												pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
												bVar6 = System_String.op_Equality(pSVar8,pSVar7);
												if (bVar6) {
													pSVar14 = this.played;
													if (pSVar14 == null) goto LAB_0272b688;
													if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b68c;
													if (pSVar14[bVar5] == false) {
														return;
													}
												}
											}
											else if (pUVar15 == null) goto LAB_0272b688;
											UnityEngine_Video_VideoPlayer.Stop(pUVar15);
											pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
											pMVar10 = extraout_x1_11;
											if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
												pMVar10 = extraout_x1_12;
											}
											Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
											UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar7);
											pSVar12 = this.vpEntry;
											if (pSVar12 == null) goto LAB_0272b688;
											if (uVar19 < (uint)pSVar12.Length) {
												pSVar12[bVar5] = uVar1;
												pSVar14 = this.played;
												if (pSVar14 == null) goto LAB_0272b688;
												if (uVar19 < (uint)pSVar14.Length) {
													pSVar14[bVar5] = false;
													pSVar14 = this.fresh;
													if (pSVar14 == null) goto LAB_0272b688;
													if ((uint)bVar4 < (uint)pSVar14.Length) {
														pSVar14[bVar5] = false;
														if (pcRam0000000005e1e4e0 == (code *)0x0) {
															pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
														}
														(*pcRam0000000005e1e4e0)(pUVar15);
														return;
													}
												}
											}
										}
									}
								}
		LAB_0272b68c:
								ThrowIndexOutOfRangeException();
							}
		LAB_0272b688:
							ThrowNullReferenceException();
						}
					}
					pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar17,method);
					if (pSVar7 != null) {
						pSVar12 = this.vpEntry;
						if (pSVar12 == null) goto LAB_0272b2a0;
						uVar19 = (uint)pSVar12.Length;
						if (uVar19 == 0) goto LAB_0272b29c;
						if ((pSVar12[0] == this.entry) && (this.playSlot != 0)) {
							uVar19 = 0;
						}
						else {
							if (uVar19 < 2) goto LAB_0272b29c;
							iVar11 = this.playSlot;
							if (pSVar12[1] == this.entry) {
								uVar19 = 1;
								bVar4 = iVar11 != 1;
								iVar11 = 1;
								if (bVar4) goto LAB_0272af58;
							}
							uVar19 = (uint)(iVar11 == 0);
						}
		LAB_0272af58:
						pUVar13 = this.vp;
						if (pUVar13 == null) goto LAB_0272b2a0;
						if ((uint)pUVar13.Length <= uVar19) goto LAB_0272b29c;
						pUVar15 = pUVar13[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
						if (bVar4) {
							return;
						}
						pMVar10 = extraout_x1_01;
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar10 = extraout_x1_02;
						}
						if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar10), !bVar4)) {
							bVar4 = false;
						}
						else {
							Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,method_01);
							bVar4 = true;
						}
						pSVar12 = this.vpEntry;
						if (pSVar12 == null) goto LAB_0272b2a0;
						if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
						if (pSVar12[uVar19] == this.entry) {
							if (pUVar15 == null) goto LAB_0272b2a0;
							pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar15);
							bVar5 = System_String.op_Inequality(pSVar8,pSVar7);
							if (bVar5) goto LAB_0272b07c;
							pSVar14 = this.played;
							if (pSVar14 == null) goto LAB_0272b2a0;
							if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
							if (pSVar14[uVar19] != false) goto LAB_0272b07c;
						}
						else {
							if (pUVar15 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
							UnityEngine_Video_VideoPlayer.Stop(pUVar15);
							pUVar16 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar15);
							pMVar10 = extraout_x1_04;
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
								pMVar10 = extraout_x1_05;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar16,pMVar10);
							UnityEngine_Video_VideoPlayer.set_url(pUVar15,pSVar7);
							pSVar12 = this.vpEntry;
							if (pSVar12 == null) goto LAB_0272b2a0;
							if ((uint)pSVar12.Length <= uVar19) goto LAB_0272b29c;
							pSVar12[uVar19] = this.entry;
							UnityEngine_Video_VideoPlayer.Prepare(pUVar15);
							pSVar14 = this.played;
							if (pSVar14 == null) goto LAB_0272b2a0;
							if ((uint)pSVar14.Length <= uVar19) goto LAB_0272b29c;
							pSVar14[uVar19] = false;
						}
						UnityEngine_Video_VideoPlayer.set_isLooping(pUVar15,(int)pWVar9.Length == 1);
						pSVar14 = this.fresh;
						if (pSVar14 != null) {
							if (uVar19 < (uint)pSVar14.Length) {
								pSVar14[uVar19] = false;
								if (!bVar4) {
									method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									t = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
									Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,t,true,2.0,in_x3);
								}
								UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar15,true);
								UnityEngine_Video_VideoPlayer.Play(pUVar15);
								pSVar14 = this.played;
								if (pSVar14 == null) goto LAB_0272b2a0;
								if (uVar19 < (uint)pSVar14.Length) {
									pSVar14[uVar19] = true;
									pSVar12 = this.playId;
									if (pSVar12 == null) goto LAB_0272b2a0;
									if (uVar19 < (uint)pSVar12.Length) {
										pSVar12[uVar19] = pSVar12[uVar19] + 1;
										this.waitSlot = uVar19;
										return;
									}
								}
							}
		LAB_0272b29c:
							ThrowIndexOutOfRangeException();
						}
		LAB_0272b2a0:
						ThrowNullReferenceException();
					}
					pMVar10 = extraout_x1_00;
					if ((int)pWVar9.Length < 2) {
						return;
					}
				} while( true );
			}
			this.audioEntry = -1;
		}
		return;
	}

	public void Tick()
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_c *method_00;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar9;
		longlong lVar10;
		UnityEngine_Texture_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *pMVar12;
		MethodInfo *pMVar13;
		MethodInfo *in_x3;
		int iVar14;
		long lVar15;
		System_Int32_array *pSVar16;
		UnityEngine_Video_VideoPlayer_array *pUVar17;
		System_Boolean_array *pSVar18;
		UnityEngine_Video_VideoPlayer_o *pUVar19;
		UnityEngine_Texture_o *x;
		UnityEngine_Texture2D_o *pUVar20;
		UnityEngine_RenderTexture_o *pUVar21;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_o *pWVar22;
		uint uVar23;
		byte bVar24;
		double dVar25;
		double dVar26;
		float fVar27;

		if (this.awake == false) {
			return;
		}
		if (this.paused != false) {
			return;
		}
		pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,method);
		if (pWVar9 == null) goto LAB_0272bd9c;
		if (pWVar9.Length == 0) {
			return;
		}
		uVar23 = this.playSlot;
		pMVar13 = extraout_x1_14;
		if ((int)uVar23 < 0) {
		LAB_0272b864:
			this.statLastFrame = -1;
		}
		else {
			pUVar17 = this.vp;
			if (pUVar17 == null) goto LAB_0272bd9c;
			if ((uint)pUVar17.Length <= uVar23) goto LAB_0272bda0;
			pUVar19 = pUVar17[uVar23];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			pMVar13 = extraout_x1_15;
			if (!bVar6) goto LAB_0272b864;
			pUVar17 = this.vp;
			if (pUVar17 == null) goto LAB_0272bd9c;
			if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
			if (pUVar17[this.playSlot] == null) goto LAB_0272bd9c;
			bVar6 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar17[this.playSlot]);
			pMVar13 = extraout_x1_16;
			if (!bVar6) goto LAB_0272b864;
			pUVar17 = this.vp;
			if (pUVar17 == null) goto LAB_0272bd9c;
			if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
			if (pUVar17[this.playSlot] == null) goto LAB_0272bd9c;
			lVar10 = UnityEngine_Video_VideoPlayer.get_frame(pUVar17[this.playSlot]);
			lVar15 = this.statLastFrame;
			pMVar13 = extraout_x1_17;
			if ((-1 < lVar15) && (lVar15 < lVar10)) {
				if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					lVar15 = this.statLastFrame;
					pMVar13 = extraout_x1_18;
				}
				Wardraft_CargoPlane_Shop_BundleTabletFilm.FramesAdvanced = (Wardraft_CargoPlane_Shop_BundleTabletFilm.FramesAdvanced + lVar10) - lVar15;
			}
			this.statLastFrame = lVar10;
		}
		uVar23 = this.waitSlot;
		if ((int)uVar23 < 0) {
			uVar23 = this.playSlot;
			if (-1 < (int)uVar23) {
				pUVar17 = this.vp;
				if (pUVar17 == null) goto LAB_0272bd9c;
				if ((uint)pUVar17.Length <= uVar23) goto LAB_0272bda0;
				pUVar19 = pUVar17[uVar23];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
				pMVar13 = extraout_x1_25;
				if (bVar6) {
					pUVar17 = this.vp;
					if (pUVar17 == null) goto LAB_0272bd9c;
					if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
					bVar6 = Wardraft_CargoPlane_Shop_BundleTabletFilm.HoldEnd(this,pUVar17[this.playSlot],pMVar12);
					pMVar13 = extraout_x1_26;
					if (bVar6) {
						if ((1 < (int)pWVar9.Length) && (fVar27 = UnityEngine_Time.get_unscaledTime(), pMVar13 = extraout_x1_27, this._ShownSeconds_k__BackingField + 0.75 < fVar27 - this._ShownAt_k__BackingField)) {
							if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar13 = extraout_x1_28;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.OverdueEnds = Wardraft_CargoPlane_Shop_BundleTabletFilm.OverdueEnds + 1;
							goto LAB_0272bac0;
						}
						goto LAB_0272bce8;
					}
				}
				uVar23 = this.playSlot;
				if (-1 < (int)uVar23) {
					pUVar17 = this.vp;
					if (pUVar17 == null) goto LAB_0272bd9c;
					if ((uint)pUVar17.Length <= uVar23) goto LAB_0272bda0;
					pUVar19 = pUVar17[uVar23];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
					pMVar13 = extraout_x1_29;
					if ((bVar6) && (this.holding == false)) {
						pUVar17 = this.vp;
						if (pUVar17 == null) {
		LAB_0272bd9c:
							ThrowNullReferenceException();
						}
						if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
						if (pUVar17[this.playSlot] == null) goto LAB_0272bd9c;
						x = this._Shown_k__BackingField;
						pUVar11 = UnityEngine_Video_VideoPlayer.get_texture(pUVar17[this.playSlot]);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Inequality(x,pUVar11);
						pMVar13 = extraout_x1_30;
						if (bVar6) {
							pUVar17 = this.vp;
							if (pUVar17 == null) goto LAB_0272bd9c;
							if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
							if (pUVar17[this.playSlot] == null) goto LAB_0272bd9c;
							pUVar11 = UnityEngine_Video_VideoPlayer.get_texture(pUVar17[this.playSlot]);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
							pMVar13 = extraout_x1_31;
							if (bVar6) {
								pUVar17 = this.vp;
								if (pUVar17 == null) goto LAB_0272bd9c;
								if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272bda0;
								if (pUVar17[this.playSlot] == null) goto LAB_0272bd9c;
								pUVar11 = UnityEngine_Video_VideoPlayer.get_texture(pUVar17[this.playSlot]);
								Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pUVar11,false,this._ShownSeconds_k__BackingField,in_x3);
								pMVar13 = extraout_x1_32;
							}
						}
					}
				}
			}
		}
		else {
			pUVar17 = this.vp;
			if (pUVar17 == null) goto LAB_0272bd9c;
			if ((uint)pUVar17.Length <= uVar23) goto LAB_0272bda0;
			pUVar19 = pUVar17[uVar23];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar6) {
				if (pUVar19 == null) goto LAB_0272bd9c;
				bVar6 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar19);
				if (bVar6) {
					pUVar11 = UnityEngine_Video_VideoPlayer.get_texture(pUVar19);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
					if (bVar6) {
						pSVar18 = this.fresh;
						if (pSVar18 == null) goto LAB_0272bd9c;
						uVar23 = this.waitSlot;
						if ((uint)pSVar18.Length <= uVar23) goto LAB_0272bda0;
						if (pSVar18[(int)uVar23] != false) {
							uVar1 = this.playSlot;
							this.waitSlot = -1;
							this.playSlot = uVar23;
							dVar25 = UnityEngine_Video_VideoPlayer.get_length(pUVar19);
							lVar10 = UnityEngine_Video_VideoPlayer.get_frame(pUVar19);
							this._LastTakeoverFrame_k__BackingField = lVar10;
							dVar26 = UnityEngine_Video_VideoPlayer.get_time(pUVar19);
							this._LastTakeoverTime_k__BackingField = dVar26;
							this._Takeovers_k__BackingField = this._Takeovers_k__BackingField + 1;
							pUVar11 = UnityEngine_Video_VideoPlayer.get_texture(pUVar19);
							fVar27 = (float)dVar25;
							if (dVar25 <= 0.05) {
								fVar27 = 2.0;
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pUVar11,false,fVar27,in_x3);
							pMVar13 = extraout_x1_19;
							if ((-1 < (int)uVar1) && (uVar1 != this.playSlot)) {
								pUVar17 = this.vp;
								if (pUVar17 == null) goto LAB_0272bd9c;
								if ((uint)pUVar17.Length <= uVar1) goto LAB_0272bda0;
								pUVar19 = pUVar17[uVar1];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
								pMVar13 = extraout_x1_20;
								if (bVar6) {
									pUVar17 = this.vp;
									if (pUVar17 == null) goto LAB_0272bd9c;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_0272bda0;
									if (pUVar17[uVar1] == null) goto LAB_0272bd9c;
									UnityEngine_Video_VideoPlayer.Stop(pUVar17[uVar1]);
									pSVar16 = this.vpEntry;
									if (pSVar16 == null) goto LAB_0272bd9c;
									if ((uint)pSVar16.Length <= uVar1) goto LAB_0272bda0;
									pSVar16[uVar1] = -1;
									pSVar18 = this.played;
									if (pSVar18 == null) goto LAB_0272bd9c;
									if ((uint)pSVar18.Length <= uVar1) goto LAB_0272bda0;
									pSVar18[uVar1] = false;
									pSVar18 = this.fresh;
									if (pSVar18 == null) goto LAB_0272bd9c;
									if ((uint)pSVar18.Length <= uVar1) goto LAB_0272bda0;
									pSVar18[uVar1] = false;
									pMVar13 = extraout_x1_21;
								}
							}
							Wardraft_CargoPlane_Shop_BundleTabletFilm.StartAudio(this,pMVar13);
							Wardraft_CargoPlane_Shop_BundleTabletFilm.PrepareAhead(this,method_02);
							pMVar13 = extraout_x1_22;
							goto LAB_0272bce8;
						}
					}
				}
			}
			fVar27 = UnityEngine_Time.get_unscaledTime();
			pMVar13 = extraout_x1_23;
			if ((6.0 < fVar27 - this.entryAt) && (this.waitSlot = -1, 1 < (int)pWVar9.Length)) {
		LAB_0272bac0:
				Wardraft_CargoPlane_Shop_BundleTabletFilm.Next(this,pMVar13);
				pMVar13 = extraout_x1_24;
			}
		}
		LAB_0272bce8:
		Wardraft_CargoPlane_Shop_BundleTabletFilm.SyncAudio(this,pMVar13);
		if ((this._ShownIsImage_k__BackingField != false) && (this.waitSlot < 0)) {
			uVar23 = this.entry;
			if (-1 < (int)uVar23) {
				if ((uint)pWVar9.Length <= uVar23) {
		LAB_0272bda0:
					ThrowIndexOutOfRangeException();
				}
				if (pWVar9[uVar23] != null) {
					pUVar20 = pWVar9[uVar23].image;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar13 = 0x0;
					bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
					if ((bVar6) && (fVar27 = UnityEngine_Time.get_unscaledTime(), this._ShownSeconds_k__BackingField <= fVar27 - this._ShownAt_k__BackingField)) {
						pMVar12 = extraout_x1_33;
						if (1 < (int)pWVar9.Length) {
							do {
								pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar12);
								if (pWVar9 == null) goto LAB_0272b2a0;
								if (pWVar9.Length == 0) {
									return;
								}
								if ((this.holding == false) || (this.heldFrame < 0)) {
		LAB_0272ae64:
									bVar24 = 0;
								}
								else {
									pUVar21 = this.holdRt;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar13 = 0x0;
									bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
									if (!bVar6) goto LAB_0272ae64;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar24 = Wardraft_CargoPlane_Shop_BundleTabletFilm. TestHoldOff ^ 1;
								}
								this.holding = false;
								iVar3 = (int)pWVar9.Length;
								iVar14 = this.entry + 1;
								iVar2 = 0;
								if (iVar3 != 0) {
									iVar2 = iVar14 / iVar3;
								}
								this.entry = iVar14 - iVar2 * iVar3;
								fVar27 = UnityEngine_Time.get_unscaledTime();
								this.entryAt = fVar27;
								if ((uint)pWVar9.Length <= (uint)this.entry) goto LAB_0272b29c;
								pWVar22 = pWVar9[this.entry];
								if (pWVar22 != null) {
									pUVar20 = pWVar22.image;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar13 = 0x0;
									bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
									if (bVar6) {
										if (bVar24 == 0) {
											pMVar12 = 0x1;
											Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pWVar22.image,true,pWVar22.seconds, in_x3);
											pMVar13 = extraout_x1_06;
										}
										else {
											pMVar12 = 0x1;
											Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,this.holdRt,true,pWVar22.seconds, in_x3);
											this._HeldStills_k__BackingField = this._HeldStills_k__BackingField + 1;
											pMVar13 = extraout_x1_03;
										}
										uVar23 = this.playSlot;
										if (-1 < (int)uVar23) {
											pUVar17 = this.vp;
											if (pUVar17 == null) goto LAB_0272b2a0;
											if ((uint)pUVar17.Length <= uVar23) goto LAB_0272b29c;
											pUVar19 = pUVar17[uVar23];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar12 = 0x0;
											bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
											pMVar13 = extraout_x1_07;
											if (bVar6) {
												pUVar17 = this.vp;
												if (pUVar17 == null) goto LAB_0272b2a0;
												if ((uint)pUVar17.Length <= (uint)this.playSlot) goto LAB_0272b29c;
												if (pUVar17[this.playSlot] == null) goto LAB_0272b2a0;
												UnityEngine_Video_VideoPlayer.Stop(pUVar17[this.playSlot]);
												pMVar13 = extraout_x1_08;
											}
										}
										Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,pMVar13);
										this.waitSlot = -1;
										this.playSlot = -1;
										pMVar13 = extraout_x1_09;
										pWVar9 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,pMVar13);
										if (pWVar9 != null) {
											uVar23 = (uint)pWVar9.Length;
											if ((int)uVar23 < 2) {
												return;
											}
											iVar14 = this.entry + 1;
											iVar3 = 0;
											if (uVar23 != 0) {
												iVar3 = iVar14 / (int)uVar23;
											}
											uVar1 = iVar14 - iVar3 * uVar23;
											if (uVar1 < uVar23) {
												pWVar22 = pWVar9[(int)uVar1];
												pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar22,pMVar12);
												if (pWVar22 == null) {
													return;
												}
												pUVar20 = pWVar22.image;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
												if (pSVar7 == null) {
													return;
												}
												if (bVar6) {
													return;
												}
												bVar6 = this.playSlot == 0;
												if (this.waitSlot == (uint)bVar6) {
													return;
												}
												pUVar17 = this.vp;
												if (pUVar17 == null) goto LAB_0272b688;
												bVar4 = this.playSlot == 0;
												if ((uint)bVar6 < (uint)pUVar17.Length) {
													pUVar19 = pUVar17[bVar4];
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar5 = UnityEngine_Object.op_Equality(pUVar19, 0x0);
													if (bVar5) {
														return;
													}
													pSVar16 = this.vpEntry;
													if (pSVar16 == null) goto LAB_0272b688;
													uVar23 = (uint)bVar6;
													if (uVar23 < (uint)pSVar16.Length) {
														if (pSVar16[bVar4] == uVar1) {
															if (pUVar19 == null) goto LAB_0272b688;
															pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar19);
															bVar5 = System_String.op_Equality(pSVar8,pSVar7);
															if (bVar5) {
																pSVar18 = this.played;
																if (pSVar18 == null) goto LAB_0272b688;
																if ((uint)pSVar18.Length <= uVar23) goto LAB_0272b68c;
																if (pSVar18[bVar4] == false) {
																	return;
																}
															}
														}
														else if (pUVar19 == null) goto LAB_0272b688;
														UnityEngine_Video_VideoPlayer.Stop(pUVar19);
														pUVar21 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar19);
														pMVar13 = extraout_x1_11;
														if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2). cctor_finished == 0) {
															func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
															pMVar13 = extraout_x1_12;
														}
														Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar21,pMVar13);
														UnityEngine_Video_VideoPlayer.set_url(pUVar19,pSVar7);
														pSVar16 = this.vpEntry;
														if (pSVar16 == null) goto LAB_0272b688;
														if (uVar23 < (uint)pSVar16.Length) {
															pSVar16[bVar4] = uVar1;
															pSVar18 = this.played;
															if (pSVar18 == null) goto LAB_0272b688;
															if (uVar23 < (uint)pSVar18.Length) {
																pSVar18[bVar4] = false;
																pSVar18 = this.fresh;
																if (pSVar18 == null) goto LAB_0272b688;
																if ((uint)bVar6 < (uint)pSVar18.Length) {
																	pSVar18[bVar4] = false;
																	if (pcRam0000000005e1e4e0 == (code *)0x0) {
																		pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
																	}
																	(*pcRam0000000005e1e4e0)(pUVar19);
																	return;
																}
															}
														}
													}
												}
											}
		LAB_0272b68c:
											ThrowIndexOutOfRangeException();
										}
		LAB_0272b688:
										ThrowNullReferenceException();
									}
								}
								pSVar7 = Wardraft_CargoPlane_Shop_BundleTabletFilm.Url(this,pWVar22,pMVar13);
								if (pSVar7 != null) {
									pSVar16 = this.vpEntry;
									if (pSVar16 == null) goto LAB_0272b2a0;
									uVar23 = (uint)pSVar16.Length;
									if (uVar23 == 0) goto LAB_0272b29c;
									if ((pSVar16[0] == this.entry) && (this.playSlot != 0)) {
										uVar23 = 0;
									}
									else {
										if (uVar23 < 2) goto LAB_0272b29c;
										iVar14 = this.playSlot;
										if (pSVar16[1] == this.entry) {
											uVar23 = 1;
											bVar6 = iVar14 != 1;
											iVar14 = 1;
											if (bVar6) goto LAB_0272af58;
										}
										uVar23 = (uint)(iVar14 == 0);
									}
		LAB_0272af58:
									pUVar17 = this.vp;
									if (pUVar17 == null) goto LAB_0272b2a0;
									if ((uint)pUVar17.Length <= uVar23) goto LAB_0272b29c;
									pUVar19 = pUVar17[uVar23];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
									if (bVar6) {
										return;
									}
									pMVar13 = extraout_x1_01;
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar13 = extraout_x1_02;
									}
									if ((Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack == false) || (bVar6 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_HasPicture(this,pMVar13), !bVar6)) {
										bVar6 = false;
									}
									else {
										Wardraft_CargoPlane_Shop_BundleTabletFilm.FreezeStage(this,method_01);
										bVar6 = true;
									}
									pSVar16 = this.vpEntry;
									if (pSVar16 == null) goto LAB_0272b2a0;
									if ((uint)pSVar16.Length <= uVar23) goto LAB_0272b29c;
									if (pSVar16[uVar23] == this.entry) {
										if (pUVar19 == null) goto LAB_0272b2a0;
										pSVar8 = UnityEngine_Video_VideoPlayer.get_url(pUVar19);
										bVar4 = System_String.op_Inequality(pSVar8,pSVar7);
										if (bVar4) goto LAB_0272b07c;
										pSVar18 = this.played;
										if (pSVar18 == null) goto LAB_0272b2a0;
										if ((uint)pSVar18.Length <= uVar23) goto LAB_0272b29c;
										if (pSVar18[uVar23] != false) goto LAB_0272b07c;
									}
									else {
										if (pUVar19 == null) goto LAB_0272b2a0;
		LAB_0272b07c:
										UnityEngine_Video_VideoPlayer.Stop(pUVar19);
										pUVar21 = UnityEngine_Video_VideoPlayer.get_targetTexture(pUVar19);
										pMVar13 = extraout_x1_04;
										if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0)
										{
											func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo);
											pMVar13 = extraout_x1_05;
										}
										Wardraft_CargoPlane_Shop_BundleTabletFilm.ClearRt(pUVar21,pMVar13);
										UnityEngine_Video_VideoPlayer.set_url(pUVar19,pSVar7);
										pSVar16 = this.vpEntry;
										if (pSVar16 == null) goto LAB_0272b2a0;
										if ((uint)pSVar16.Length <= uVar23) goto LAB_0272b29c;
										pSVar16[uVar23] = this.entry;
										UnityEngine_Video_VideoPlayer.Prepare(pUVar19);
										pSVar18 = this.played;
										if (pSVar18 == null) goto LAB_0272b2a0;
										if ((uint)pSVar18.Length <= uVar23) goto LAB_0272b29c;
										pSVar18[uVar23] = false;
									}
									UnityEngine_Video_VideoPlayer.set_isLooping(pUVar19,(int)pWVar9.Length == 1);
									pSVar18 = this.fresh;
									if (pSVar18 != null) {
										if (uVar23 < (uint)pSVar18.Length) {
											pSVar18[uVar23] = false;
											if (!bVar6) {
												method_00 = Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo;
												if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
													method_00 = func_0x02600b6c();
												}
												pUVar11 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Black(method_00);
												Wardraft_CargoPlane_Shop_BundleTabletFilm.Show(this,pUVar11,true,2.0,in_x3);
											}
											UnityEngine_Video_VideoPlayer.set_sendFrameReadyEvents(pUVar19,true);
											UnityEngine_Video_VideoPlayer.Play(pUVar19);
											pSVar18 = this.played;
											if (pSVar18 == null) goto LAB_0272b2a0;
											if (uVar23 < (uint)pSVar18.Length) {
												pSVar18[uVar23] = true;
												pSVar16 = this.playId;
												if (pSVar16 == null) goto LAB_0272b2a0;
												if (uVar23 < (uint)pSVar16.Length) {
													pSVar16[uVar23] = pSVar16[uVar23] + 1;
													this.waitSlot = uVar23;
													return;
												}
											}
										}
		LAB_0272b29c:
										ThrowIndexOutOfRangeException();
									}
		LAB_0272b2a0:
									ThrowNullReferenceException();
								}
								pMVar12 = extraout_x1_00;
								if ((int)pWVar9.Length < 2) {
									return;
								}
							} while( true );
						}
						fVar27 = UnityEngine_Time.get_unscaledTime();
						this._ShownAt_k__BackingField = fVar27;
					}
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_HeldEnds()
	{
		return this._HeldEnds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeldEnds(int value)
	{
		this._HeldEnds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public long get_LastHeldFrame()
	{
		return this._LastHeldFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastHeldFrame(long value)
	{
		this._LastHeldFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public long get_LastHeldOf()
	{
		return this._LastHeldOf_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastHeldOf(long value)
	{
		this._LastHeldOf_k__BackingField = value;
		return;
	}

	public bool get_Holding()
	{
		return this.holding;
	}

	[CompilerGenerated]
	public int get_HeldStills()
	{
		return this._HeldStills_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeldStills(int value)
	{
		this._HeldStills_k__BackingField = value;
		return;
	}

	public bool get_ShowingHeld()
	{
		byte bVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Texture_o *pUVar3;
		UnityEngine_RenderTexture_o *x;
		UnityEngine_Texture_o *pUVar4;

		x = this.holdRt;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return false;
		}
		pUVar4 = this._Shown_k__BackingField;
		pUVar3 = this.holdRt;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar4 == 0x0 && pUVar3 == null) {
			bVar1 = 1;
		}
		else {
			if (pUVar3 == null) {
				pUVar3 = pUVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
			}
			else {
				if (pUVar4 != null) {
					bVar1 = pUVar4 == pUVar3;
					goto LAB_05467224;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
			}
			bVar1 = FUN_05467298(pUVar3);
			bVar1 = bVar1 ^ 1;
		}
		LAB_05467224:
		return (bool)(bVar1 & 1);
	}

	private bool HoldEnd(VideoPlayer v)
	{
		bool bVar1;
		ulonglong uVar2;
		longlong lVar3;
		UnityEngine_Texture_o *pUVar4;
		MethodInfo *method_00;
		UnityEngine_RenderTexture_o *pUVar5;

		bVar1 = UnityEngine_Video_VideoPlayer.get_isLooping(v);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletFilm_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Shop_BundleTabletFilm.TestHoldOff == false) {
				uVar2 = UnityEngine_Video_VideoPlayer.get_frameCount(v);
				lVar3 = UnityEngine_Video_VideoPlayer.get_frame(v);
				if (this.holding == false) {
					bVar1 = UnityEngine_Video_VideoPlayer.get_isPlaying(v);
					if ((long)uVar2 <= lVar3) {
						return false;
					}
					if ((long)uVar2 < 1) {
						return false;
					}
					if (!bVar1) {
						return false;
					}
					if (lVar3 < (long)(uVar2 - 4)) {
						return false;
					}
					pUVar4 = UnityEngine_Video_VideoPlayer.get_texture(v);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (bVar1) {
						return false;
					}
					Wardraft_CargoPlane_Shop_BundleTabletFilm.EnsureHold(this,method_00);
					this.holding = true;
					this.heldFrame = -1;
					this._HeldEnds_k__BackingField = this._HeldEnds_k__BackingField + 1;
					this._LastHeldOf_k__BackingField = uVar2;
				}
				bVar1 = UnityEngine_Video_VideoPlayer.get_isPlaying(v);
				if (bVar1) {
					pUVar4 = UnityEngine_Video_VideoPlayer.get_texture(v);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if ((((bVar1) && (this.heldFrame < lVar3)) && ((long)(uVar2 - 4) <= lVar3)) && (lVar3 < (long)uVar2)) {
						pUVar4 = UnityEngine_Video_VideoPlayer.get_texture(v);
						pUVar5 = this.holdRt;
						if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Graphics_TypeInfo);
						}
						UnityEngine_Graphics.Blit(pUVar4,pUVar5);
						this.heldFrame = lVar3;
						this._LastHeldFrame_k__BackingField = lVar3;
					}
				}
				pUVar4 = this._Shown_k__BackingField;
				pUVar5 = this.holdRt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,pUVar5);
				if (bVar1) {
					this._Shown_k__BackingField = this.holdRt;
					func_0x026009b8(&this._Shown_k__BackingField);
					this._ShownIsImage_k__BackingField = false;
					this._Version_k__BackingField = this._Version_k__BackingField + 1;
				}
				return true;
			}
		}
		return false;
	}

	private void StartAudio()
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Video_VideoPlayer_array *pUVar5;
		UnityEngine_AudioSource_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar6;
		float fVar7;
		double dVar8;
		float fVar9;

		Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,method);
		pWVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,method_00);
		x = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			uVar1 = this.entry;
			if (-1 < (int)uVar1) {
				if (pWVar4 == null) goto LAB_0272bf60;
				uVar2 = (uint)pWVar4.Length;
				if ((int)uVar1 < (int)uVar2) {
					if (uVar2 <= uVar1) {
		LAB_0272bf64:
						ThrowIndexOutOfRangeException();
					}
					if (pWVar4[uVar1] != null)
					{
						pUVar6 = pWVar4[uVar1].audio;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
						if ((!bVar3) && (-1 < this.playSlot)) {
							if ((uint)this.entry < (uint)pWVar4.Length) {
								if ((pWVar4[this.entry] != null) && (this.audio != null)) {
									UnityEngine_AudioSource.set_clip(this.audio,pWVar4[this.entry].audio);
									pUVar5 = this.vp;
									if (pUVar5 != null) {
										if ((uint)pUVar5.Length <= (uint)this.playSlot) goto LAB_0272bf64;
										if (pUVar5[this.playSlot] != null) {
											__this_00 = this.audio;
											dVar8 = UnityEngine_Video_VideoPlayer.get_time(pUVar5[this.playSlot]);
											if (((this.audio != null) && (pUVar6 = UnityEngine_AudioSource.get_clip(this.audio), pUVar6 != null)) && (fVar7 = UnityEngine_AudioClip.get_length(pUVar6), __this_00 != null)) {
												fVar9 = (float)dVar8;
												fVar7 = fVar7 + -0.05;
												if (fVar7 <= 0.0) {
													fVar7 = 0.0;
												}
												if (fVar9 <= fVar7) {
													fVar7 = fVar9;
												}
												if (fVar9 < 0.0) {
													fVar7 = 0.0;
												}
												UnityEngine_AudioSource.set_time(__this_00,fVar7);
												if (this.audio != null) {
													UnityEngine_AudioSource.Play(this.audio);
													this.audioEntry = this.entry;
													return;
												}
											}
										}
									}
								}
		LAB_0272bf60:
								ThrowNullReferenceException();
							}
							goto LAB_0272bf64;
						}
					}
				}
			}
		}
		return;
	}

	private void SyncAudio()
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar4;
		UnityEngine_AudioClip_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		UnityEngine_AudioSource_o *pUVar6;
		UnityEngine_Video_VideoPlayer_array *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Video_VideoPlayer_o *pUVar9;
		float fVar10;
		double dVar11;
		float fVar12;

		pUVar8 = this.audio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (!bVar3) {
			uVar2 = this.playSlot;
			if (-1 < (int)uVar2) {
				pUVar7 = this.vp;
				if (pUVar7 == null) goto LAB_0272c410;
				if ((uint)pUVar7.Length <= uVar2) {
		LAB_0272c414:
					ThrowIndexOutOfRangeException();
				}
				pUVar9 = pUVar7[uVar2];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
				if (bVar3) {
					return;
				}
				pUVar7 = this.vp;
				if (pUVar7 == null) goto LAB_0272c410;
				if ((uint)pUVar7.Length <= (uint)this.playSlot) goto LAB_0272c414;
				pUVar9 = pUVar7[this.playSlot];
				if (pUVar9 == null) goto LAB_0272c410;
				bVar3 = UnityEngine_Video_VideoPlayer.get_isPlaying(pUVar9);
				if (!bVar3) {
					return;
				}
				method_01 = extraout_x1_01;
				if (this.audioEntry == this.entry) {
					if (this.audio == null) {
		LAB_0272c410:
						ThrowNullReferenceException();
					}
					pUVar5 = UnityEngine_AudioSource.get_clip(this.audio);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (bVar3) {
						return;
					}
					dVar11 = UnityEngine_Video_VideoPlayer.get_time(pUVar9);
					if (this.audio == null) goto LAB_0272c410;
					bVar3 = UnityEngine_AudioSource.get_isPlaying(this.audio);
					pUVar6 = this.audio;
					if (pUVar6 == null) goto LAB_0272c410;
					fVar12 = (float)dVar11;
					if (bVar3) {
						fVar10 = UnityEngine_AudioSource.get_time(pUVar6);
						if (ABS(fVar10 - fVar12) <= 0.08) {
							return;
						}
						if ((this.audio != null) && (pUVar5 = UnityEngine_AudioSource.get_clip(this.audio), pUVar5 != null)) {
							fVar10 = UnityEngine_AudioClip.get_length(pUVar5);
							if (fVar10 + -0.05 <= fVar12) {
								return;
							}
							pUVar6 = this.audio;
							if (pUVar6 != null) {
								if (pcRam0000000005e19770 == (code *)0x0) {
									pcRam0000000005e19770 = (code *)func_0x026009d0(&UNK_011678c7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
								}
								(*pcRam0000000005e19770)(fVar12,pUVar6);
								return;
							}
						}
						goto LAB_0272c410;
					}
					pUVar5 = UnityEngine_AudioSource.get_clip(pUVar6);
					if (pUVar5 == null) goto LAB_0272c410;
					fVar10 = UnityEngine_AudioClip.get_length(pUVar5);
					if (0.3 <= fVar12) {
						return;
					}
					method_01 = extraout_x1_02;
					if (fVar10 + -0.1 <= fVar12) {
						return;
					}
				}
				Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,method_01);
				pWVar4 = Wardraft_CargoPlane_Shop_BundleTabletFilm.get_Media(this,method_00);
				pUVar8 = this.audio;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
				if (!bVar3) {
					uVar2 = this.entry;
					if (-1 < (int)uVar2) {
						if (pWVar4 == null) goto LAB_0272bf60;
						uVar1 = (uint)pWVar4.Length;
						if ((int)uVar2 < (int)uVar1) {
							if (uVar1 <= uVar2) {
		LAB_0272bf64:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar4[uVar2] != null) {
								pUVar5 = pWVar4[uVar2].audio;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
								if ((!bVar3) && (-1 < this.playSlot)) {
									if ((uint)this.entry < (uint)pWVar4.Length) {
										if ((pWVar4[this.entry] != null) && (this.audio != null)) {
											UnityEngine_AudioSource.set_clip(this.audio,pWVar4[this.entry].audio);
											pUVar7 = this.vp;
											if (pUVar7 != null) {
												if ((uint)pUVar7.Length <= (uint)this.playSlot) goto LAB_0272bf64;
												if (pUVar7[this.playSlot] != null) {
													pUVar6 = this.audio;
													dVar11 = UnityEngine_Video_VideoPlayer.get_time(pUVar7[this.playSlot]);
													if (((this.audio != null) && (pUVar5 = UnityEngine_AudioSource.get_clip(this.audio), pUVar5 != null)) && (fVar12 = UnityEngine_AudioClip.get_length(pUVar5), pUVar6 != null)) {
														fVar10 = (float)dVar11;
														fVar12 = fVar12 + -0.05;
														if (fVar12 <= 0.0) {
															fVar12 = 0.0;
														}
														if (fVar10 <= fVar12) {
															fVar12 = fVar10;
														}
														if (fVar10 < 0.0) {
															fVar12 = 0.0;
														}
														UnityEngine_AudioSource.set_time(pUVar6,fVar12);
														if (this.audio != null) {
															UnityEngine_AudioSource.Play(this.audio);
															this.audioEntry = this.entry;
															return;
														}
													}
												}
											}
										}
		LAB_0272bf60:
										ThrowNullReferenceException();
									}
									goto LAB_0272bf64;
								}
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	public void Dispose()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Video_VideoPlayer_o *x;
		ulong uVar4;

		Wardraft_CargoPlane_Shop_BundleTabletFilm.StopAudio(this,method);
		uVar4 = 0;
		bVar1 = true;
		do {
			pUVar3 = this.vp;
			if (pUVar3 == null) goto LAB_0272c650;
			if ((uint)pUVar3.Length <= uVar4) {
		LAB_0272c654:
				ThrowIndexOutOfRangeException();
			}
			x = pUVar3[uVar4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pUVar3 = this.vp;
				if (pUVar3 == null) {
		LAB_0272c650:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar3.Length <= uVar4) goto LAB_0272c654;
				if (pUVar3[uVar4] == null) goto LAB_0272c650;
				UnityEngine_Video_VideoPlayer.Stop(pUVar3[uVar4]);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Application.get_isPlaying();
				if (bVar2) {
					pUVar3 = this.vp;
					if (pUVar3 == null) goto LAB_0272c650;
					if ((uint)pUVar3.Length <= uVar4) goto LAB_0272c654;
					if (pUVar3[uVar4] == null) goto LAB_0272c650;
					obj =  UnityEngine_Component.get_gameObject(pUVar3[uVar4]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(obj);
				}
			}
			uVar4 = 1;
			bVar2 = !bVar1;
			bVar1 = false;
			if (bVar2) {
				return;
			}
		} while( true );
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_Shop_BundleTabletFilm.NeverBlack = true;
		return;
	}
}

