// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct ShotgunFalloffSelfTest.Stats // TypeDefIndex: 1462
{
	// Fields
	public int min; // 0x0
	public int max; // 0x4
	public float mean; // 0x8
	public float killShare; // 0xC
	public float pellets; // 0x10

	// Methods

	public override string ToString()
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		float fStack_44;
		float fStack_40;
		int iStack_3c;
		int iStack_38;
		float fStack_34;

		args = func_0x02600adc(object___TypeInfo,5);
		fStack_34 = this.mean;
		pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02b1444c:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			iStack_38 = this.min;
			pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_38);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b1444c;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				iStack_3c = this.max;
				pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_3c);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b1444c;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					fStack_40 = this.killShare * 100.0;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_40);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b1444c;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						fStack_44 = this.pellets;
						pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
						if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b1444c;
						if (4 < (uint)args.Length) {
							args[4] = pIVar1;
							func_0x026009b8(args.m_Items + 4,pIVar1);
							pSVar3 = System_String.Format("mean {0:F0} (min {1}, max {2}), kills {3:F0}%, {4:F1} pellets hit",args);
							return pSVar3;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ShotgunFalloffSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1463
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ShotgunFalloffSelfTest <>4__this; // 0x20
	private GunData <data>5__2; // 0x28
	private GunData <old>5__3; // 0x30
	private GameObject <holder>5__4; // 0x38
	private GameObject <player>5__5; // 0x40
	private Vector3 <headPos>5__6; // 0x48
	private Transform <head>5__7; // 0x58
	private Transform <lh>5__8; // 0x60
	private Transform <rh>5__9; // 0x68
	private int <i>5__10; // 0x70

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
		uint uVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_Text_StringBuilder_o *pSVar6;
		System_Text_StringBuilder_o **ppSVar7;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Il2CppObject *pIVar8;
		Wardraft_Combat_PlayerHitboxes_o *__this_00;
		System_Object_array *pSVar9;
		System_String_o *pSVar10;
		System_String_o *pSVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		System_Type_o *pSVar14;
		Il2CppObject *pIVar15;
		Il2CppObject *arg2;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar17;
		Il2CppObject *in_x3;
		ulong uVar18;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar19;
		UnityEngine_GameObject_o **ppUVar20;
		Wardraft_Weapons_GunData_o **ppWVar21;
		UnityEngine_GameObject_o **ppUVar22;
		Wardraft_Dev_ShotgunFalloffSelfTest_o *__this_01;
		Wardraft_Weapons_GunData_o **ppWVar23;
		UnityEngine_Behaviour_o *__this_02;
		UnityEngine_Object_o *pUVar24;
		Wardraft_Weapons_GunData_o *pWVar25;
		UnityEngine_Transform_o *bone;
		long lVar26;
		uint uVar27;
		System_Single_array *pSVar28;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar29;
		ulong uVar30;
		float fVar31;
		float fVar32;
		float distance;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_170;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_150;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_130;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_110;
		int iStack_fc;
		int iStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_e8;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_d0;
		Wardraft_Dev_ShotgunFalloffSelfTest_Stats_o WStack_b8;

		WStack_b8.min = 0;
		WStack_b8.max = 0;
		WStack_b8.mean = 0.0;
		WStack_b8.killShare = 0.0;
		WStack_b8.pellets = 0.0;
		WStack_d0.min = 0;
		WStack_d0.max = 0;
		WStack_d0.mean = 0.0;
		WStack_d0.killShare = 0.0;
		WStack_d0.pellets = 0.0;
		WStack_e8.min = 0;
		WStack_e8.max = 0;
		WStack_e8.mean = 0.0;
		WStack_e8.killShare = 0.0;
		WStack_e8.pellets = 0.0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar4 = this._i_5__10 + 1;
			this._i_5__10 = iVar4;
			if (0xe < iVar4) {
				if (this._player_5__5 == null) goto LAB_02b15c30;
				__this_00 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._player_5__5,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerHitboxes>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar3) {
					if (__this_00 == null) goto LAB_02b15c30;
					Wardraft_Combat_PlayerHitboxes.SetEnabled(__this_00,true);
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				pUVar13 = 0x0;
				if (bVar3) {
					if (__this_00 == null) goto LAB_02b15c30;
					pUVar13 = Wardraft_Combat_PlayerHitboxes.Bone(__this_00,1);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				bone = 0x0;
				if (bVar3) {
					if (__this_00 == null) goto LAB_02b15c30;
					bone = Wardraft_Combat_PlayerHitboxes.Bone(__this_00,0);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar13,null);
				if (!bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(bone,null);
					if (!bVar3) {
						pMVar17 = extraout_x1_03;
						if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar17 = extraout_x1_05;
						}
						UVar33 = Wardraft_Dev_ShotgunFalloffSelfTest.HitboxCentre(pUVar13,pMVar17);
						UVar34 = Wardraft_Dev_ShotgunFalloffSelfTest.HitboxCentre(bone,method_00);
						pSVar28 = Wardraft_Dev_ShotgunFalloffSelfTest.Distances;
						if (pSVar28 != null) {
							if (0 < (int)pSVar28.Length) {
								uVar30 = 0;
								uVar18 = pSVar28.Length & 0xffffffff;
								fVar32 = 0.0;
								do {
									if (uVar18 <= uVar30) goto LAB_02b15c34;
									if (__this_01 == null) goto LAB_02b15c30;
									distance = pSVar28[uVar30];
									Wardraft_Dev_ShotgunFalloffSelfTest.Shots(&WStack_110,__this_01,this._data_5__2,UVar33,distance,0x2000, in_x3);
									uVar16 = WStack_110._12_8_;
									fVar2 = WStack_110.mean;
									iVar5 = WStack_110.max;
									iVar4 = WStack_110.min;
									Wardraft_Dev_ShotgunFalloffSelfTest.Shots(&WStack_b8,__this_01,this._old_5__3,UVar33,distance,0x2000, in_x3);
									Wardraft_Dev_ShotgunFalloffSelfTest.Shots(&WStack_d0,__this_01,this._data_5__2,UVar34,distance,0x2000, in_x3);
									Wardraft_Dev_ShotgunFalloffSelfTest.Shots(&WStack_e8,__this_01,this._old_5__3,UVar34,distance,0x2000, in_x3);
									pSVar6 = __this_01.report;
									fStack_ec = distance;
									pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_ec);
									WStack_110.min = iVar4;
									pIVar15 =  func_0x02600b74(Wardraft_Dev_ShotgunFalloffSelfTest_Stats_TypeInfo, &WStack_110);
									WStack_130.mean = WStack_b8.mean;
									WStack_130.killShare = WStack_b8.killShare;
									WStack_130.min = WStack_b8.min;
									WStack_130.max = WStack_b8.max;
									WStack_130.pellets = WStack_b8.pellets;
									arg2 =  func_0x02600b74(Wardraft_Dev_ShotgunFalloffSelfTest_Stats_TypeInfo, &WStack_130);
									pSVar10 = System_String.Format("  {0,2:F0} m torso aim: NEW {1} | OLD {2}",pIVar8,pIVar15,arg2);
									if (pSVar6 == null) goto LAB_02b15c30;
									System_Text_StringBuilder.AppendLine(pSVar6,pSVar10);
									pSVar6 = __this_01.report;
									fStack_f0 = distance;
									pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_f0);
									WStack_150.mean = WStack_d0.mean;
									WStack_150.killShare = WStack_d0.killShare;
									WStack_150.min = WStack_d0.min;
									WStack_150.max = WStack_d0.max;
									WStack_150.pellets = WStack_d0.pellets;
									pIVar15 =  func_0x02600b74(Wardraft_Dev_ShotgunFalloffSelfTest_Stats_TypeInfo, &WStack_150);
									WStack_170.mean = WStack_e8.mean;
									WStack_170.killShare = WStack_e8.killShare;
									WStack_170.min = WStack_e8.min;
									WStack_170.max = WStack_e8.max;
									WStack_170.pellets = WStack_e8.pellets;
									in_x3 =  func_0x02600b74(Wardraft_Dev_ShotgunFalloffSelfTest_Stats_TypeInfo, &WStack_170);
									pSVar10 = System_String.Format("  {0,2:F0} m head aim:  NEW {1} | OLD {2}",pIVar8,pIVar15,in_x3);
									if (pSVar6 == null) goto LAB_02b15c30;
									System_Text_StringBuilder.AppendLine(pSVar6,pSVar10);
									if (distance == 3.0) {
										WStack_110.min = iVar4;
										pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_110);
										pSVar10 = System_String.Format("3 m: every torso shot kills (lowest {0})",pIVar8);
										Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,99 < iVar4,pSVar10,in_x3);
									}
									fVar31 = (float)uVar16;
									if (distance == 8.0) {
										WStack_110.min = (int)(fVar31 * 100.0);
										pIVar8 = func_0x02600b74(float_TypeInfo,&WStack_110);
										WStack_130.min = iVar4;
										pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_130);
										in_x3 = 0x0;
										pSVar10 = System_String.Format("8 m: a centred torso shot kills ({0:F0}% of shots, lowest {1})",pIVar8,pIVar15);
										Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,0.9 <= fVar31,pSVar10,in_x3);
										fVar32 = fVar2;
									}
									if (distance == 15.0) {
										WStack_110.min = (int)fVar2;
										pIVar8 = func_0x02600b74(float_TypeInfo,&WStack_110);
										WStack_130.min = (int)fVar32;
										pIVar15 = func_0x02600b74(float_TypeInfo,&WStack_130);
										WStack_150.min = (int)(fVar31 * 100.0);
										in_x3 = func_0x02600b74(float_TypeInfo,&WStack_150);
										pSVar10 = System_String.Format("15 m: damage falls off (torso mean {0:F0} < 8 m mean {1:F0}; {2:F0}% of shots kill)",pIVar8,pIVar15,in_x3);
										Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,fVar2 < fVar32,pSVar10,in_x3);
									}
									if (distance == 30.0) {
										if (fVar32 <= fVar2) {
											bVar3 = false;
										}
										else {
											if (this._data_5__2 == null) goto LAB_02b15c30;
											bVar3 = iVar5 <= this._data_5__2.pelletsPerShot * 0x15;
										}
										WStack_110.min = (int)fVar2;
										pIVar8 = func_0x02600b74(float_TypeInfo,&WStack_110);
										WStack_130.min = iVar5;
										pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_130);
										if (this._data_5__2 == null) goto LAB_02b15c30;
										WStack_150.min = this._data_5__2.pelletsPerShot * 0x15;
										in_x3 = func_0x02600b74(int_TypeInfo,&WStack_150);
										pSVar10 = System_String.Format("30 m: 21 per pellet at most (torso mean {0:F0}, max {1} <= {2})",pIVar8,pIVar15,in_x3);
										Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,bVar3,pSVar10,in_x3);
									}
									uVar1 = (uint)pSVar28.Length;
									uVar18 = (ulong)uVar1;
									uVar30 = uVar30 + 1;
								} while ((long)uVar30 < (long)(int)uVar1);
							}
							pWVar25 = this._old_5__3;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pWVar25);
							UnityEngine_Object.Destroy(this._holder_5__4);
							pMVar17 = extraout_x1_06;
							if (__this_01 != null) goto LAB_02b15bf4;
						}
						goto LAB_02b15c30;
					}
				}
				if (__this_01 != null) {
					Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,false,"target hitboxes missing",in_x3);
					pUVar24 = this._holder_5__4;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar24);
					pMVar17 = extraout_x1_04;
					goto LAB_02b15bf4;
				}
				goto LAB_02b15c30;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_ShotgunFalloffSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) goto LAB_02b15c30;
			__this_01.failures = 0;
			pSVar6 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar6,"=== Shotgun falloff self-test (Harrow 12, real pellet pattern vs a real player's hitboxes) ===\n");
			ppSVar7 = &__this_01.report;
			*ppSVar7 = pSVar6;
			func_0x026009b8(ppSVar7,pSVar6);
			ppWVar21 = &this._data_5__2;
			*ppWVar21 = 0x0;
			func_0x026009b8(ppWVar21,0);
			x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if (x == null) goto LAB_02b15c30;
				pWVar19 = x.items;
				if ((pWVar19 != null) && (uVar1 = (uint)pWVar19.Length, 0 < (int)uVar1)) {
					lVar26 = 0;
					do {
						if (uVar1 <= (uint)lVar26) goto LAB_02b15c34;
						pWVar29 = pWVar19[lVar26];
						if (pWVar29 == null) goto LAB_02b15c30;
						bVar3 = System_String.op_Equality(pWVar29.key,"Harrow12");
						if (bVar3) {
							pUVar24 = pWVar29.prefab;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar24,null);
							if (bVar3) {
								if ((pWVar29.prefab == null) || (pIVar8 = UnityEngine_GameObject.GetComponent<object>(pWVar29.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar8 == null)) goto LAB_02b15c30;
								*ppWVar21 = pIVar8[2].klass;
								func_0x026009b8(ppWVar21);
							}
						}
						uVar1 = (uint)pWVar19.Length;
						lVar26 = lVar26 + 1;
					} while ((int)lVar26 < (int)uVar1);
				}
			}
			pWVar25 = *ppWVar21;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar25,null);
			if (bVar3) {
				Wardraft_Dev_ShotgunFalloffSelfTest.Check(__this_01,false,"Harrow12 data not found",in_x3);
				pMVar17 = extraout_x1_02;
		LAB_02b15bf4:
				Wardraft_Dev_ShotgunFalloffSelfTest.Finish(__this_01,pMVar17);
				return false;
			}
			pWVar25 = *ppWVar21;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar25 =  UnityEngine_Object.Instantiate<object>(pWVar25, Method_UnityEngine_Object_Instantiate<GunData>__);
			ppWVar23 = &this._old_5__3;
			*ppWVar23 = pWVar25;
			func_0x026009b8(ppWVar23,pWVar25);
			pWVar25 = *ppWVar23;
			if (pWVar25 == null) goto LAB_02b15c30;
			pWVar25.headFalloff = false;
			pWVar25.falloffMinMultiplier = 0.15;
			pWVar25.falloffStart = 9.0;
			pWVar25.falloffEnd = 30.0;
			pWVar25.bodyDamage = 0xf;
			pWVar25.headDamage = 100;
			pSVar6 = *ppSVar7;
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			WStack_110.min = (*ppWVar21).pelletsPerShot;
			pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_110);
			if (pSVar9 == null) goto LAB_02b15c30;
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) {
		LAB_02b15c38:
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			if ((int)pSVar9.Length == 0) {
		LAB_02b15c34:
				ThrowIndexOutOfRangeException();
			}
			pSVar9[0] = pIVar8;
			func_0x026009b8(pSVar9.m_Items,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			WStack_130.min = (int)(*ppWVar21).pelletSpread;
			pIVar8 = func_0x02600b74(float_TypeInfo,&WStack_130);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 2) goto LAB_02b15c34;
			pSVar9[1] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 1,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			WStack_150.min = (*ppWVar21).bodyDamage;
			pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_150);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 3) goto LAB_02b15c34;
			pSVar9[2] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 2,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			WStack_170.min = (*ppWVar21).headDamage;
			pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_170);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 4) goto LAB_02b15c34;
			pSVar9[3] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 3,pIVar8);
			pSVar10 = System_String.Format("  data: {0} pellets, spread {1:F1} deg, body {2} / head {3} per pellet, ",pSVar9);
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			fStack_ec = (*ppWVar21).falloffStart;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_ec);
			if (pSVar9 == null) goto LAB_02b15c30;
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((int)pSVar9.Length == 0) goto LAB_02b15c34;
			pSVar9[0] = pIVar8;
			func_0x026009b8(pSVar9.m_Items,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			fStack_f0 = (*ppWVar21).falloffEnd;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_f0);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 2) goto LAB_02b15c34;
			pSVar9[1] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 1,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			fStack_f4 = (*ppWVar21).falloffMinMultiplier;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_f4);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 3) goto LAB_02b15c34;
			pSVar9[2] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 2,pIVar8);
			if (*ppWVar21 == null) goto LAB_02b15c30;
			iStack_f8 = CONCAT31(iStack_f8._1_3_,(*ppWVar21).headFalloff);
			pIVar8 = func_0x02600b74(bool_TypeInfo,&iStack_f8);
			if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
			if ((uint)pSVar9.Length < 4) goto LAB_02b15c34;
			pSVar9[3] = pIVar8;
			func_0x026009b8(pSVar9.m_Items + 3,pIVar8);
			pSVar11 = System_String.Format("falloff {0:F0} -> {1:F0} m to x{2:F2}, head falloff {3}",pSVar9);
			pSVar10 = System_String.Concat(pSVar10,pSVar11);
			if (pSVar6 == null) goto LAB_02b15c30;
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar10);
			if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar28 = Wardraft_Dev_ShotgunFalloffSelfTest.Distances;
			if (pSVar28 == null) goto LAB_02b15c30;
			if (0 < (int)pSVar28.Length) {
				uVar30 = 0;
				uVar18 = pSVar28.Length & 0xffffffff;
				do {
					if (uVar18 <= uVar30) goto LAB_02b15c34;
					fVar32 = pSVar28[uVar30];
					pSVar6 = *ppSVar7;
					pSVar9 = func_0x02600adc(object___TypeInfo,5);
					WStack_110.min = (int)fVar32;
					pIVar8 = func_0x02600b74(float_TypeInfo,&WStack_110);
					if (pSVar9 == null) goto LAB_02b15c30;
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((int)pSVar9.Length == 0) goto LAB_02b15c34;
					pSVar9[0] = pIVar8;
					func_0x026009b8(pSVar9.m_Items,pIVar8);
					iVar4 = Wardraft_Combat_WeaponDamage.Compute(*ppWVar21,0,1,fVar32);
					WStack_130.min = iVar4;
					pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_130);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 2) goto LAB_02b15c34;
					pSVar9[1] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 1,pIVar8);
					iVar4 = Wardraft_Combat_WeaponDamage.Compute(*ppWVar21,1,0,fVar32);
					WStack_150.min = iVar4;
					pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_150);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 3) goto LAB_02b15c34;
					pSVar9[2] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 2,pIVar8);
					if (*ppWVar21 == null) goto LAB_02b15c30;
					WStack_170.min = (*ppWVar21).pelletsPerShot;
					pIVar8 = func_0x02600b74(int_TypeInfo,&WStack_170);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 4) goto LAB_02b15c34;
					pSVar9[3] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 3,pIVar8);
					pWVar25 = *ppWVar21;
					if (pWVar25 == null) goto LAB_02b15c30;
					iVar4 = pWVar25.pelletsPerShot;
					iVar5 = Wardraft_Combat_WeaponDamage.Compute(pWVar25,0,1,fVar32);
					fStack_ec = (float)(iVar5 * iVar4);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_ec);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 5) goto LAB_02b15c34;
					pSVar9[4] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 4,pIVar8);
					pSVar10 = System_String.Format("  per pellet at {0,2:F0} m: SIEGE body {1} head {2} (all {3} on the body {4}) | ",pSVar9);
					pSVar9 = func_0x02600adc(object___TypeInfo,4);
					if (*ppWVar23 == null) goto LAB_02b15c30;
					fStack_f0 = (float)Wardraft_Weapons_GunData.DamageAt(*ppWVar23,false,fVar32);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_f0);
					if (pSVar9 == null) goto LAB_02b15c30;
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((int)pSVar9.Length == 0) goto LAB_02b15c34;
					pSVar9[0] = pIVar8;
					func_0x026009b8(pSVar9.m_Items,pIVar8);
					if (*ppWVar23 == null) goto LAB_02b15c30;
					fStack_f4 = (float)Wardraft_Weapons_GunData.DamageAt(*ppWVar23,true,fVar32);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_f4);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 2) goto LAB_02b15c34;
					pSVar9[1] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 1,pIVar8);
					if (*ppWVar23 == null) goto LAB_02b15c30;
					iStack_f8 = (*ppWVar23).pelletsPerShot;
					pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_f8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 3) goto LAB_02b15c34;
					pSVar9[2] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 2,pIVar8);
					pWVar25 = *ppWVar23;
					if (pWVar25 == null) goto LAB_02b15c30;
					iVar4 = pWVar25.pelletsPerShot;
					iStack_fc = Wardraft_Weapons_GunData.DamageAt(pWVar25,false,fVar32);
					iStack_fc = iStack_fc * iVar4;
					pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_fc);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b15c38;
					if ((uint)pSVar9.Length < 4) goto LAB_02b15c34;
					pSVar9[3] = pIVar8;
					func_0x026009b8(pSVar9.m_Items + 3,pIVar8);
					pSVar11 = System_String.Format("OLD body {0} head {1} (all {2} {3})",pSVar9);
					pSVar10 = System_String.Concat(pSVar10,pSVar11);
					if (pSVar6 == null) goto LAB_02b15c30;
					System_Text_StringBuilder.AppendLine(pSVar6,pSVar10);
					uVar1 = (uint)pSVar28.Length;
					uVar18 = (ulong)uVar1;
					uVar30 = uVar30 + 1;
				} while ((long)uVar30 < (long)(int)uVar1);
			}
			pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar12,"__ShotgunFalloffTarget");
			ppUVar20 = &this._holder_5__4;
			*ppUVar20 = pUVar12;
			func_0x026009b8(ppUVar20,pUVar12);
			if (*ppUVar20 == null) goto LAB_02b15c30;
			UnityEngine_GameObject.SetActive(*ppUVar20,false);
			pIVar8 = UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
			if (*ppUVar20 == null) goto LAB_02b15c30;
			pUVar13 = UnityEngine_GameObject.get_transform(*ppUVar20);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pUVar12 =  UnityEngine_Object.Instantiate<object>(pIVar8,pUVar13, Method_UnityEngine_Object_Instantiate<GameObject>__);
			ppUVar22 = &this._player_5__5;
			*ppUVar22 = pUVar12;
			func_0x026009b8(ppUVar22,pUVar12);
			if ((*ppUVar22 == null) || (pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar22,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar9 == null)) goto LAB_02b15c30;
			uVar1 = (uint)pSVar9.Length;
			if (0 < (int)uVar1) {
				uVar27 = 0;
				do {
					if (uVar1 <= uVar27) goto LAB_02b15c34;
					pUVar24 = pSVar9[(int)uVar27];
					if ((pUVar24 == null) || (pSVar14 = System_Object.GetType(pUVar24), pSVar14 == null)) goto LAB_02b15c30;
					pSVar10 =  (*(pSVar14.klass.vtable)._7_unknown.methodPtr) (pSVar14,(pSVar14.klass.vtable)._7_unknown.method);
					bVar3 = System_String.op_Equality(pSVar10,"NetworkedPlayer");
					if ((bVar3) || ((((bVar3 = System_String.op_Equality(pSVar10,"VoiceNetworkObject"), bVar3 || (bVar3 = System_String.op_Equality(pSVar10,"PhotonVRPlayerName"), bVar3)) || (bVar3 = System_String.op_Equality(pSVar10,"Speaker"), bVar3)) || ((bVar3 = System_String.op_Equality(pSVar10,"VoiceSpeakerSetup"), bVar3 || (bVar3 = System_String.op_Equality(pSVar10,"PhotonVRPlayerBody"), bVar3)))))) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.DestroyImmediate(pUVar24);
					}
					uVar1 = (uint)pSVar9.Length;
					uVar27 = uVar27 + 1;
				} while ((int)uVar27 < (int)uVar1);
			}
			if ((*ppUVar22 == null) || (pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar22,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Behaviour>__), pSVar9 == null)) goto LAB_02b15c30;
			uVar1 = (uint)pSVar9.Length;
			if (0 < (int)uVar1) {
				uVar27 = 0;
				do {
					if (uVar1 <= uVar27) goto LAB_02b15c34;
					__this_02 = pSVar9[(int)uVar27];
					if (((__this_02 == null) || (pSVar14 = System_Object.GetType(__this_02), pSVar14 == null)) || (pSVar10 =  (*(pSVar14.klass.vtable)._26_unknown.methodPtr) (pSVar14,(pSVar14.klass.vtable)._26_unknown.method), pSVar10 == null)) goto LAB_02b15c30;
					bVar3 = System_String.StartsWith(pSVar10,"Fusion.");
					if (bVar3) {
						UnityEngine_Behaviour.set_enabled(__this_02,false);
					}
					uVar1 = (uint)pSVar9.Length;
					uVar27 = uVar27 + 1;
				} while ((int)uVar27 < (int)uVar1);
			}
			if (*ppUVar20 == null) goto LAB_02b15c30;
			UnityEngine_GameObject.SetActive(*ppUVar20,true);
			pUVar12 = this._player_5__5;
			(this._headPos_5__6).z = 0.0;
			(this._headPos_5__6).x = -400.0;
			(this._headPos_5__6).y = 700.0;
			if ((pUVar12 == null) || (pUVar13 = UnityEngine_GameObject.get_transform(pUVar12), pUVar13 == null)) goto LAB_02b15c30;
			pUVar13 = UnityEngine_Transform.Find(pUVar13,"Head");
			this._head_5__7 = pUVar13;
			func_0x026009b8(&this._head_5__7,pUVar13);
			if ((this._player_5__5 == null) || (pUVar13 = UnityEngine_GameObject.get_transform(this._player_5__5), pUVar13 == null)) goto LAB_02b15c30;
			pUVar13 = UnityEngine_Transform.Find(pUVar13,"LeftHand");
			this._lh_5__8 = pUVar13;
			func_0x026009b8(&this._lh_5__8,pUVar13);
			if ((this._player_5__5 == null) || (pUVar13 = UnityEngine_GameObject.get_transform(this._player_5__5), pUVar13 == null)) goto LAB_02b15c30;
			pUVar13 = UnityEngine_Transform.Find(pUVar13,"RightHand");
			this._rh_5__9 = pUVar13;
			func_0x026009b8(&this._rh_5__9,pUVar13);
			this._i_5__10 = 0;
		}
		pUVar13 = this._head_5__7;
		UVar33 = this._headPos_5__6;
		if (pUVar13 != null) {
			UnityEngine_Transform.SetPositionAndRotation(pUVar13,UVar33,UnityEngine_Quaternion.identityQuaternion);
			if (this._lh_5__8 != null) {
				UVar33.z = (this._headPos_5__6).z + 0.02;
				UVar33.y = (this._headPos_5__6).y + -0.62;
				UVar33.x = (this._headPos_5__6).x + -0.25;
				UnityEngine_Transform.set_position(this._lh_5__8,UVar33);
				if (this._rh_5__9 != null) {
					UVar34.z = (this._headPos_5__6).z + 0.02;
					UVar34.y = (this._headPos_5__6).y + -0.62;
					UVar34.x = (this._headPos_5__6).x + 0.25;
					UnityEngine_Transform.set_position(this._rh_5__9,UVar34);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
		}
		LAB_02b15c30:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ShotgunFalloffSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ShotgunFalloffSelfTest : MonoBehaviour // TypeDefIndex: 1464
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private static readonly float[] Distances; // 0x18
	private const int Seeds = 80;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly RaycastHit[] hits; // 0x30

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ShotgunFalloffSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ShotgunFalloffSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ShotgunFalloffSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_ShotgunFalloffSelfTest. _LastReport_k__BackingField;
		*ppSVar4 = value;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ShotgunFalloffSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ShotgunFalloffSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ShotgunFalloffSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ShotgunFalloffSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"  PASS  ";
		}
		else {
			this.failures = this.failures + 1;
			ppSVar6 = &"  FAIL  ";
		}
		__this_00 = this.report;
		pSVar5 = System_String.Concat(*ppSVar6,what);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(ShotgunFalloffSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ShotgunFalloffSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		Wardraft_Dev_ShotgunFalloffSelfTest_c *pWVar4;
		System_Text_StringBuilder_o *pSVar5;
		int iStack_24;

		pSVar5 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar5 != null) {
			System_Text_StringBuilder.AppendLine(pSVar5,pSVar2);
			pSVar5 = this.report;
			if (pSVar5 != null) {
				pSVar2 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar3 = &Wardraft_Dev_ShotgunFalloffSelfTest. _LastReport_k__BackingField;
				*ppSVar3 = pSVar2;
				func_0x026009b8(ppSVar3,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo;
				Wardraft_Dev_ShotgunFalloffSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo;
				}
				pSVar2 = pWVar4.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_ShotgunFalloffSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ShotgunFalloffSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static Vector3 HitboxCentre(Transform bone)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Bounds_o UStack_38;

		if (bone != null) {
			x =  UnityEngine_Component.GetComponentInChildren<object>(bone,  Method_UnityEngine_Component_GetComponentInChildren<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto LAB_02b13a74;
				UnityEngine_Collider.get_bounds(&UStack_38,x);
			}
			else {
				UVar2 = UnityEngine_Transform.get_position(bone);
				UStack_38.m_Center.z = UVar2.z;
				UStack_38.m_Center.y = UVar2.y;
				UStack_38.m_Center.x = UVar2.x;
			}
			UVar2.y = UStack_38.m_Center.y;
			UVar2.x = UStack_38.m_Center.x;
			UVar2.z = UStack_38.m_Center.z;
			return UVar2;
		}
		LAB_02b13a74:
		ThrowNullReferenceException();
	}

	private ShotgunFalloffSelfTest.Stats Shots(GunData data, Vector3 aim, float distance, int mask)
	{
		byte zone;
		bool bVar1;
		int iVar2;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_StaticFields *pUVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o from;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o velocity;
		float fStack_e4;
		float fStack_d8;
		UnityEngine_RaycastHit_o UStack_d0;
		uint uStack_a4;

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
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = aim.x - (pUVar3.forwardVector).x * distance;
		fVar13 = aim.y - (pUVar3.forwardVector).y * distance;
		fVar14 = aim.z - (pUVar3.forwardVector).z * distance;
		UVar16.x = aim.x - fVar12;
		UVar16.y = aim.y - fVar13;
		UVar16.z = aim.z - fVar14;
		rotation = UnityEngine_Quaternion.LookRotation(UVar16);
		iVar5 = 0;
		iVar4 = 0;
		iVar6 = 0x7fffffff;
		iVar8 = 1;
		fStack_e4 = 0.0;
		fStack_d8 = 0.0;
		while (uStack_a4 = iVar8 * 0x1eef & 0xffffU ^ 0x9e3779b9, data != null) {
			if (data.pelletsPerShot < 1) {
				iVar9 = 0;
			}
			else {
				iVar7 = 0;
				iVar9 = 0;
				do {
					fVar15 = data.pelletSpread;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar16 = Wardraft_Weapons_Gun.PelletDirection(&uStack_a4,fVar15);
					UVar16 = UnityEngine_Quaternion.op_Multiply(rotation,UVar16);
					fVar15 = data.bulletSpeed;
					velocity.x = UVar16.x * fVar15;
					velocity.y = UVar16.y * fVar15;
					velocity.z = UVar16.z * fVar15;
					from.y = fVar13;
					from.x = fVar12;
					from.z = fVar14;
					bVar1 = Wardraft_Dev_ShotgunFalloffSelfTest.Fly(this,from,velocity,distance + 3.0,mask,&UStack_d0,method);
					if (bVar1) {
						__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
						if (__this_00 == null) goto LAB_02b13e38;
						x =  UnityEngine_Component.GetComponent<object>(__this_00, Method_UnityEngine_Component_GetComponent<Hitbox>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar1) {
							if (x == null) goto LAB_02b13e38;
							zone = *(byte *)&x[1].monitor;
							iVar2 = *(int *)((long)&x[1].monitor + 4);
							UVar16 = UnityEngine_RaycastHit.get_point(&UStack_d0);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar15 = fVar12 - UVar16.x;
							fVar10 = fVar13 - UVar16.y;
							fVar11 = fVar14 - UVar16.z;
							method = 0x0;
							iVar2 = Wardraft_Combat_WeaponDamage.Compute(data,zone,iVar2, SQRT(fVar11 * fVar11 + fVar15 * fVar15 + fVar10 * fVar10));
							iVar9 = iVar2 + iVar9;
							fStack_d8 = fStack_d8 + 1.0;
						}
					}
					iVar7 = iVar7 + 1;
				} while (iVar7 < data.pelletsPerShot);
			}
			if (iVar9 <= iVar6) {
				iVar6 = iVar9;
			}
			iVar8 = iVar8 + 1;
			if (iVar5 <= iVar9) {
				iVar5 = iVar9;
			}
			if (99 < iVar9) {
				iVar4 = iVar4 + 1;
			}
			fStack_e4 = fStack_e4 + (float)iVar9;
			if (iVar8 == 0x51) {
				__return_storage_ptr__.min = iVar6;
				__return_storage_ptr__.max = iVar5;
				__return_storage_ptr__.mean = fStack_e4 / 80.0;
				__return_storage_ptr__.killShare = (float)iVar4 / 80.0;
				__return_storage_ptr__.pellets = fStack_d8 / 80.0;
				return;
			}
		}
		LAB_02b13e38:
		ThrowNullReferenceException();
	}

	private bool Fly(Vector3 from, Vector3 velocity, float range, int mask, out RaycastHit hit)
	{
		undefined8 *puVar1;
		uint uVar2;
		UnityEngine_RaycastHit_array *pUVar3;
		UnityEngine_Vector2_o UVar4;
		uint uVar5;
		long lVar6;
		ulong uVar7;
		float fVar8;
		float fVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float maxDistance;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o direction;
		float fStack_a8;
		float fStack_a4;

		fStack_a8 = velocity.z;
		fVar16 = velocity.y;
		fVar18 = velocity.x;
		fStack_a4 = from.z;
		fVar20 = from.y;
		fVar21 = from.x;
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		if (0.0 < range) {
			uVar5 = 0;
			fVar15 = 0.0;
			do {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar22 = UnityEngine_Physics.get_gravity();
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = fVar18 + UVar22.x * 0.013888889;
				fVar16 = fVar16 + UVar22.y * 0.013888889;
				fStack_a8 = fStack_a8 + UVar22.z * 0.013888889;
				fVar19 = fVar18 * 0.013888889;
				fVar17 = fVar16 * 0.013888889;
				fVar14 = fStack_a8 * 0.013888889;
				maxDistance = SQRT(fVar14 * fVar14 + fVar19 * fVar19 + fVar17 * fVar17);
				direction.x = fVar19 / maxDistance;
				direction.y = fVar17 / maxDistance;
				direction.z = fVar14 / maxDistance;
				UVar22.y = fVar20;
				UVar22.x = fVar21;
				UVar22.z = fStack_a4;
				uVar2 = UnityEngine_Physics.RaycastNonAlloc(UVar22,direction,this.hits,maxDistance,mask,2);
				if (0 < (int)uVar2) {
					uVar7 = 0;
					fVar9 = 3.4028235e+38;
					lVar6 = 0x20;
					do {
						pUVar3 = this.hits;
						if (pUVar3 == null) goto LAB_02b140e8;
						if ((uint)pUVar3.Length <= uVar7) goto LAB_02b140ec;
						fVar8 = UnityEngine_RaycastHit.get_distance(((long)pUVar3.m_Items + lVar6 + -0x20));
						if (fVar8 < fVar9) {
							pUVar3 = this.hits;
							if (pUVar3 == null) {
		LAB_02b140e8:
								ThrowNullReferenceException();
							}
							if ((uint)pUVar3.Length <= uVar7) {
		LAB_02b140ec:
								ThrowIndexOutOfRangeException();
							}
							fVar9 = UnityEngine_RaycastHit.get_distance(((long)pUVar3.m_Items + lVar6 + -0x20));
							pUVar3 = this.hits;
							if (pUVar3 == null) goto LAB_02b140e8;
							if ((uint)pUVar3.Length <= uVar7) goto LAB_02b140ec;
							puVar1 = (undefined8 *)((long)pUVar3.m_Items + lVar6 + -0x20);
							UVar4 = *(puVar1 + 4);
							uVar13 = puVar1[1];
							uVar12 = *puVar1;
							uVar11 = puVar1[3];
							uVar10 = puVar1[2];
							hit.m_Collider = *(int *)(puVar1 + 5);
							hit.m_UV = UVar4;
							*(undefined8 *)&(hit.m_Point).z = uVar13;
							(hit.m_Point).x = (float)(int)uVar12;
							(hit.m_Point).y = (float)(int)((ulong)uVar12 >> 0x20);
							hit.m_FaceID = (int)uVar11;
							hit.m_Distance = (float)(int)((ulong)uVar11 >> 0x20);
							(hit.m_Normal).y = (float)(int)uVar10;
							(hit.m_Normal).z = (float)(int)((ulong)uVar10 >> 0x20);
						}
						uVar7 = uVar7 + 1;
						lVar6 = lVar6 + 0x2c;
					} while (uVar2 != uVar7);
					if (0 < (int)uVar2) {
						return true;
					}
				}
				if (0x3e < uVar5) {
					return false;
				}
				fVar21 = fVar21 + fVar19;
				fVar20 = fVar20 + fVar17;
				fStack_a4 = fStack_a4 + fVar14;
				fVar15 = fVar15 + maxDistance;
				uVar5 = uVar5 + 1;
			} while (fVar15 < range);
		}
		return false;
	}

	public void .ctor()
	{
		UnityEngine_RaycastHit_array *pUVar1;

		pUVar1 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,8);
		this.hits = pUVar1;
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_ShotgunFalloffSelfTest. _LastReport_k__BackingField;
		*ppSVar4 = "";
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
}

