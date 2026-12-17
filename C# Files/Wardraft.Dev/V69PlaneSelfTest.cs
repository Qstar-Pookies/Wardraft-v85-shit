// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class V69PlaneSelfTest.<>c // TypeDefIndex: 1526
{
	// Fields
	public static readonly V69PlaneSelfTest.<>c <>9; // 0x0
	public static Func<BundleTablet, bool> <>9__17_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_V69PlaneSelfTest___c_o *this;
		Wardraft_Dev_V69PlaneSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_V69PlaneSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_V69PlaneSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_V69PlaneSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__17_0(BundleTablet t)
	{
		bool bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(t,null);
		if (bVar1) {
			bVar1 = t.kind == 0;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class V69PlaneSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1527
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V69PlaneSelfTest <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private BundleTablet <gore>5__3; // 0x30
	private BundleTabletFilm <film>5__4; // 0x38
	private AudioSource <au>5__5; // 0x40
	private Player <loco>5__6; // 0x48
	private Transform <head>5__7; // 0x50
	private Vector3 <off>5__8; // 0x58
	private double <t0>5__9; // 0x68
	private float <wake>5__10; // 0x70
	private float <g0>5__11; // 0x74
	private float <g1>5__12; // 0x78
	private float <sleep>5__13; // 0x7C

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
		ushort uVar2;
		bool bVar3;
		bool bVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		VirtualInvokeData *pVVar8;
		System_Func_BundleTablet__bool__o **ppSVar9;
		Il2CppObject *pIVar10;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar11;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Renderer_o *pUVar13;
		System_String_o *str1;
		long *plVar14;
		undefined8 *puVar15;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_AudioSource_o *pUVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		char cVar19;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o *pWVar20;
		System_Collections_Generic_List_BundleTablet__c *pSVar21;
		long lVar22;
		ulong uVar23;
		int *piVar24;
		System_Text_StringBuilder_o *pSVar25;
		Wardraft_Dev_V69PlaneSelfTest_o *__this_01;
		GorillaLocomotion_Player_o *pGVar26;
		Wardraft_CargoPlane_Shop_BundleTabletFilm_o **ppWVar27;
		GorillaLocomotion_Player_o **ppGVar28;
		UnityEngine_Transform_o **ppUVar29;
		Wardraft_CargoPlane_Shop_BundleTablet_o **ppWVar30;
		System_Collections_Generic_List_BundleTablet__o *pSVar31;
		System_Func_BundleTablet__bool__o *__this_02;
		Wardraft_Dev_V69PlaneSelfTest___c_o *object;
		Wardraft_CargoPlane_Shop_BundleTablet_o *pWVar32;
		UnityEngine_Object_o *x;
		int iVar33;
		float fVar34;
		ulong uVar35;
		double in_d1;
		undefined4 uVar37;
		ulong uVar36;
		ulong in_d2;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		ulong uVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Bounds_o UStack_a8;
		double dStack_90;
		float fStack_88;
		undefined1 auStack_58 [4];
		float fStack_54;

		uVar37 = (undefined4)((ulong)in_d1 >> 0x20);
		uVar38 = (undefined4)(in_d2 >> 0x20);
		fStack_88 = 0.0;
		dStack_90 = 0.0;
		if (0xb < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_V69PlaneSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) break;
			__this_01.fails = 0;
			pSVar25 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(pSVar25,"=== v69 plane self-test (quick_1206) ===\n");
			__this_01.r = pSVar25;
			func_0x026009b8(&__this_01.r,pSVar25);
			fVar34 = UnityEngine_Time.get_realtimeSinceStartup();
			uVar37 = 0;
			this._until_5__2 = fVar34 + 30.0;
			goto code_r0x02b59c5c;
		case 1:
			this.__1__state = -1;
		code_r0x02b59c5c:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar4) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (bVar4) goto code_r0x02b59d28;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Loading_LoadingScreen.get_Active();
				if (bVar4) goto code_r0x02b59d28;
				pGVar26 = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pGVar26,null);
				if (bVar4) goto code_r0x02b59d28;
			}
			else {
		code_r0x02b59d28:
				fVar34 = UnityEngine_Time.get_realtimeSinceStartup();
				uVar37 = 0;
				if (fVar34 < this._until_5__2) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar16 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<SkyDive>__);
			bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
			if (__this_01 == null) break;
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4,"A1 SkyDive in the loaded plane",in_x3);
			bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
			if (bVar4) {
				if (pUVar16 == null) break;
				fVar34 = *(float *)((long)&pUVar16[4].monitor + 4);
				UStack_a8.m_Center.x = fVar34;
				uVar37 = 0;
				pIVar5 = func_0x02600b74(float_TypeInfo,&UStack_a8);
				pSVar7 = System_String.Format("A2 freefall = {0:F2} s in the scene (want 4.30)",pIVar5);
				Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,ABS(fVar34 + -4.3) < 0.001,pSVar7,in_x3);
				fVar34 = *(float *)((long)&pUVar16[4].m_CachedPtr + 4);
				fStack_54 = fVar34;
				pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_54);
				pSVar7 = System_String.Format("A3 cloud deck seconds {0:F1} (the deck is placed below max(that, freefall + fade + 1.5 s))",pIVar5);
				Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,0.0 <= fVar34,pSVar7,in_x3);
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo);
			}
			pSVar31 = Wardraft_CargoPlane_Shop_BundleTablet.all;
			if ((Wardraft_Dev_V69PlaneSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Dev_V69PlaneSelfTest_<>c.__9__17_0;
			if (__this_02 == null) {
				if ((Wardraft_Dev_V69PlaneSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_V69PlaneSelfTest_<>c.__9;
				__this_02 =  func_0x02600c80(System_Func<BundleTablet,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(__this_02,object, (longlong)Method_Wardraft_Dev_V69PlaneSelfTest_<>c_<Test>b__17_0__, 0x0);
				ppSVar9 = &Wardraft_Dev_V69PlaneSelfTest_<>c.__9__17_0;
				*ppSVar9 = __this_02;
				func_0x026009b8(ppSVar9,__this_02);
			}
			pWVar32 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar31, __this_02,  Method_System_Linq_Enumerable_FirstOrDefault<BundleTablet>__);
			ppWVar30 = &this._gore_5__3;
			*ppWVar30 = pWVar32;
			func_0x026009b8(ppWVar30,pWVar32);
			pWVar32 = *ppWVar30;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar32,null);
			if (bVar4) {
				if (*ppWVar30 == null) break;
				pWVar20 = (*ppWVar30).film;
				if (pWVar20 == null) goto code_r0x02b5a208;
				pUVar16 = pWVar20.audio;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
			}
			else {
		code_r0x02b5a208:
				bVar4 = false;
			}
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4,"B1 the gore tablet + its film + soundtrack exist",in_x3);
			pWVar32 = *ppWVar30;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar32,null);
			if (bVar4) {
				if (*ppWVar30 == null) break;
				pWVar20 = (*ppWVar30).film;
				if (pWVar20 != null) {
					pUVar16 = pWVar20.audio;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
					if (bVar4) {
						if (*ppWVar30 != null) {
							ppWVar27 = &this._film_5__4;
							*ppWVar27 = (*ppWVar30).film;
							func_0x026009b8(ppWVar27);
							if (*ppWVar27 != null) {
								this._au_5__5 = (*ppWVar27).audio;
								func_0x026009b8();
								if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppWVar11 = &Wardraft_CargoPlane_Shop_BundleTablet.ForceNear;
								*ppWVar11 = 0x0;
								func_0x026009b8(ppWVar11,0);
								ppGVar28 = &this._loco_5__6;
								*ppGVar28 = GorillaLocomotion_Player._instance;
								func_0x026009b8(ppGVar28);
								if ((*ppGVar28 != null) && (__this_00 = (*ppGVar28).headCollider, __this_00 != null)) {
									pUVar12 = UnityEngine_Component.get_transform(__this_00);
									ppUVar29 = &this._head_5__7;
									*ppUVar29 = pUVar12;
									func_0x026009b8(ppUVar29,pUVar12);
									if (this._gore_5__3 != null) {
										pUVar16 = this._gore_5__3.rug;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
										if (bVar4) {
											if ((*ppWVar30 == null) || (pUVar13 = (*ppWVar30).rug, pUVar13 == null)) break;
											UnityEngine_Renderer.get_bounds(&UStack_a8,pUVar13);
											if (*ppWVar30 == null) break;
											fVar34 = UStack_a8.m_Center.x;
											fVar39 = UStack_a8.m_Center.y;
											pUVar12 = UnityEngine_Component.get_transform(*ppWVar30);
											if (pUVar12 == null) break;
											UVar42 = UnityEngine_Transform.get_forward(pUVar12);
											fVar34 = fVar34 - UVar42.x * 3.0;
											fVar39 = fVar39 - UVar42.y * 3.0;
											uVar37 = 0;
											UStack_a8.m_Center.z = UStack_a8.m_Center.z - UVar42.z * 3.0;
											uVar38 = 0;
										}
										else {
											if (*ppUVar29 == null) break;
											UVar42 = UnityEngine_Transform.get_position(*ppUVar29);
											UStack_a8.m_Center.z = UVar42.z;
											fVar39 = UVar42.y;
											fVar34 = UVar42.x;
										}
										pUVar12 = this._head_5__7;
										(this._off_5__8).x = fVar34;
										(this._off_5__8).y = fVar39;
										(this._off_5__8).z = UStack_a8.m_Center.z;
										if (pUVar12 != null) {
											UVar42 = UnityEngine_Transform.get_position(pUVar12);
											(this._off_5__8).y = UVar42.y;
											pIVar5 =  func_0x02600c80(UVar42.x,CONCAT44(uVar37,UVar42.y), CONCAT44(uVar38,UVar42.z), UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar5,0.5);
											this.__2__current = pIVar5;
											func_0x026009b8(&this.__2__current,pIVar5);
											iVar33 = 2;
		code_r0x02b5aa90:
											this.__1__state = iVar33;
											return true;
										}
									}
								}
							}
						}
						break;
					}
				}
			}
		code_r0x02b5ab80:
			pSVar25 = __this_01.r;
			pSVar7 = "RESULT: PASS";
			if (__this_01.fails != 0) {
				UStack_a8.m_Center.x = (float)__this_01.fails;
				pIVar5 = func_0x02600b74(int_TypeInfo,&UStack_a8);
				pSVar7 = System_String.Format("RESULT: FAIL ({0})",pIVar5);
			}
			if (pSVar25 != null) {
				System_Text_StringBuilder.AppendLine(pSVar25,pSVar7);
				pSVar25 = __this_01.r;
				if (pSVar25 != null) {
					pSVar7 =  (*(pSVar25.klass.vtable)._3_ToString.methodPtr) (pSVar25,(pSVar25.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField = pSVar7;
					func_0x026009b8(Wardraft_Dev_V69PlaneSelfTest_TypeInfo.static_fields,pSVar7);
					iVar33 = __this_01.fails;
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar1 = (Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished;
						Wardraft_Dev_V69PlaneSelfTest._Failures_k__BackingField = iVar33;
						if (uVar1 == 0) {
							func_0x02600b6c();
						}
					}
					else {
						Wardraft_Dev_V69PlaneSelfTest._Failures_k__BackingField = iVar33;
					}
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_IO_File.WriteAllText("Logs/v69_plane_selftest.txt", Wardraft_Dev_V69PlaneSelfTest. _LastReport_k__BackingField);
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar7);
					if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_V69PlaneSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._film_5__4 != null) {
				if (this._film_5__4.rugGain <= 0.001) {
					if (this._au_5__5 == null) break;
					bVar4 = UnityEngine_AudioSource.get_mute(this._au_5__5);
					if (bVar4) {
						bVar4 = true;
					}
					else {
						if (this._au_5__5 == null) break;
						fVar34 = UnityEngine_AudioSource.get_volume(this._au_5__5);
						bVar4 = fVar34 <= 0.001;
					}
				}
				else {
					bVar4 = false;
				}
				if (this._film_5__4 != null) {
					UStack_a8.m_Center.x = this._film_5__4.rugGain;
					pIVar5 = func_0x02600b74(float_TypeInfo,&UStack_a8);
					if (this._au_5__5 != null) {
						fStack_54 = UnityEngine_AudioSource.get_volume(this._au_5__5);
						pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_54);
						if (this._au_5__5 != null) {
							auStack_58[0] = UnityEngine_AudioSource.get_mute(this._au_5__5);
							pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_58);
							pSVar7 = System_String.Format("B2 off the rug: gain {0:F2}, volume {1:F2}, mute {2} (silent)",pIVar5,pIVar6,pIVar10);
							if (__this_01 != null) {
								Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4,pSVar7,pIVar10);
								if (this._au_5__5 != null) {
									fVar34 = UnityEngine_AudioSource.get_time(this._au_5__5);
									this._t0_5__9 = (double)fVar34;
									pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar5,0.4);
									this.__2__current = pIVar5;
									func_0x026009b8(&this.__2__current,pIVar5);
									iVar33 = 3;
									goto code_r0x02b5aa90;
								}
							}
						}
					}
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if (this._au_5__5 == null) break;
			auStack_58[0] = UnityEngine_AudioSource.get_isPlaying(this._au_5__5);
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_58);
			UStack_a8.m_Center._0_8_ = this._t0_5__9;
			pIVar6 = func_0x02600b74(double_TypeInfo,&UStack_a8);
			if (this._au_5__5 == null) break;
			fStack_54 = UnityEngine_AudioSource.get_time(this._au_5__5);
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar7 = System_String.Format("audio playing off the rug: {0}, time {1:F2} -> {2:F2}",pIVar5,pIVar6,pIVar10);
			if (__this_01 == null) break;
			Wardraft_Dev_V69PlaneSelfTest.Note(__this_01,pSVar7,pIVar6);
			if (this._au_5__5 == null) break;
			bVar4 = UnityEngine_AudioSource.get_isPlaying(this._au_5__5);
			if (bVar4) {
				if (this._au_5__5 == null) break;
				fVar34 = UnityEngine_AudioSource.get_time(this._au_5__5);
				in_d1 = this._t0_5__9;
				if (in_d1 != (double)fVar34) goto code_r0x02b5a3d8;
				if (this._film_5__4 == null) break;
				cVar19 = this._film_5__4.paused;
			}
			else {
		code_r0x02b5a3d8:
				cVar19 = '\x01';
			}
			uVar37 = (undefined4)((ulong)in_d1 >> 0x20);
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,cVar19 != '\0',"B3 the soundtrack keeps its place in the clip while silent (playing on, or paused with the film)",pIVar10);
			if (this._gore_5__3 == null) break;
			pUVar16 = this._gore_5__3.rug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
			uVar38 = (undefined4)(in_d2 >> 0x20);
			pWVar32 = this._gore_5__3;
			if (pWVar32 == null) break;
			if (bVar4) {
				if (pWVar32.rug == null) break;
				UnityEngine_Renderer.get_bounds(&UStack_a8,pWVar32.rug);
				uVar35 = UStack_a8.m_Center._0_8_ & 0xffffffff;
				uVar23 = (ulong)(uint)UStack_a8.m_Center.z;
			}
			else {
				pUVar12 = UnityEngine_Component.get_transform(pWVar32);
				if (pUVar12 == null) break;
				UVar42 = UnityEngine_Transform.get_position(pUVar12);
				in_d2 = CONCAT44(uVar38,UVar42.z);
				uVar35 = (ulong)(uint)UVar42.x;
				uVar23 = in_d2;
			}
			uVar38 = (undefined4)(in_d2 >> 0x20);
			if (this._gore_5__3 == null) break;
			pUVar16 = this._gore_5__3.rug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
			if (bVar4) {
				if ((this._gore_5__3 == null) || (pUVar13 = this._gore_5__3.rug, pUVar13 == null)) break;
				UnityEngine_Renderer.get_bounds(&UStack_a8,pUVar13);
				uVar36 = 0;
				uVar38 = 0;
				uVar41 = (ulong)(uint)(UStack_a8.m_Center.y + UStack_a8.m_Extents.y + 0.6);
			}
			else {
				if (this._head_5__7 == null) break;
				UVar42 = UnityEngine_Transform.get_position(this._head_5__7);
				uVar36 = CONCAT44(uVar37,UVar42.y);
				uVar41 = uVar36;
			}
			uVar37 = (undefined4)(uVar36 >> 0x20);
			if (this._gore_5__3 == null) break;
			pGVar26 = this._loco_5__6;
			pUVar12 = UnityEngine_Component.get_transform(this._gore_5__3);
			if (pUVar12 == null) break;
			UVar42 = UnityEngine_Transform.get_eulerAngles(pUVar12);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar42.x,CONCAT44(uVar37,UVar42.y),CONCAT44(uVar38,UVar42.z));
			}
			headPosition.x = (undefined4)uVar35;
			headPosition.y = (undefined4)uVar41;
			headPosition.z = (float)uVar23;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar26,headPosition,UVar42.y + 180.0);
			fVar34 = UnityEngine_Time.get_realtimeSinceStartup();
			this._wake_5__10 = fVar34 + 4.0;
			goto code_r0x02b5a584;
		case 4:
			this.__1__state = -1;
		code_r0x02b5a584:
			pWVar32 = this._gore_5__3;
			if (pWVar32 == null) break;
			if (pWVar32._Near_k__BackingField == false) {
				fVar34 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar34 < this._wake_5__10) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar33 = 4;
					goto code_r0x02b5aa90;
				}
				pWVar32 = this._gore_5__3;
				if (pWVar32 == null) break;
			}
			bVar4 = pWVar32._Near_k__BackingField;
			pUVar16 = pWVar32.rug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
			pSVar7 = "B4 head on the gore rug wakes the tablet (Near) [rug ";
			str1 = "-";
			if (bVar3) {
				if ((this._gore_5__3 == null) || (pUVar13 = this._gore_5__3.rug, pUVar13 == null)) break;
				UnityEngine_Renderer.get_bounds(&UStack_a8,pUVar13);
				dStack_90 = (double)UStack_a8.m_Center._0_8_;
				fStack_88 = UStack_a8.m_Center.z;
				str1 = func_0x029028d4(&dStack_90,"F2",0,0);
			}
			pMVar18 = 0x0;
			in_x2 = System_String.Concat(pSVar7,str1,"]");
			if (__this_01 == null) break;
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4 != false,in_x2,pMVar18);
			pWVar32 = this._gore_5__3;
			if (pWVar32 == null) break;
			if (pWVar32._Near_k__BackingField == false) {
				if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppWVar30 = &Wardraft_CargoPlane_Shop_BundleTablet.ForceNear;
				*ppWVar30 = pWVar32;
				func_0x026009b8(ppWVar30,pWVar32);
		code_r0x02b5a6d0:
				if (this._gore_5__3 == null) break;
				if ((this._gore_5__3._Near_k__BackingField == false) && (fVar34 = UnityEngine_Time.get_realtimeSinceStartup(), fVar34 < this._wake_5__10 + 2.0)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar33 = 5;
					goto code_r0x02b5aa90;
				}
				if (__this_01 == null) break;
				Wardraft_Dev_V69PlaneSelfTest.Note(__this_01,"forced Near to test the fade",in_x2);
			}
			if (this._film_5__4 == null) break;
			fVar34 = this._film_5__4.rugGain;
			this.__2__current = 0x0;
			this._g0_5__11 = fVar34;
			func_0x026009b8(&this.__2__current,0);
			iVar33 = 6;
			goto code_r0x02b5aa90;
		case 5:
			this.__1__state = -1;
			goto code_r0x02b5a6d0;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar33 = 7;
			goto code_r0x02b5aa90;
		case 7:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar33 = 8;
			goto code_r0x02b5aa90;
		case 8:
			this.__1__state = -1;
			if (this._film_5__4 != null) {
				this._g1_5__12 = this._film_5__4.rugGain;
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.25);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar33 = 9;
				goto code_r0x02b5aa90;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this._film_5__4 == null) break;
			fVar34 = this._film_5__4.rugGain;
			fVar40 = this._g0_5__11;
			fVar39 = this._g1_5__12;
			UStack_a8.m_Center.x = fVar40;
			pIVar5 = func_0x02600b74(float_TypeInfo,&UStack_a8);
			fStack_54 = this._g1_5__12;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pMVar18 = 0x0;
			pSVar7 = System_String.Format("B5 fade in, not a jump: {0:F2} -> {1:F2} after 3 frames",pIVar5,pIVar6);
			if (__this_01 == null) break;
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,fVar39 < 1.0 && fVar40 < fVar39,pSVar7,pMVar18);
			if (fVar34 < 0.999) {
		code_r0x02b5a068:
				bVar4 = false;
			}
			else {
				if (this._au_5__5 == null) break;
				fVar39 = UnityEngine_AudioSource.get_volume(this._au_5__5);
				if (0.001 <= ABS(fVar39 + -1.0)) goto code_r0x02b5a068;
				if (this._au_5__5 == null) break;
				bVar4 = UnityEngine_AudioSource.get_mute(this._au_5__5);
				bVar4 = !bVar4;
			}
			UStack_a8.m_Center.x = fVar34;
			pIVar5 = func_0x02600b74(float_TypeInfo,&UStack_a8);
			if (this._au_5__5 == null) break;
			fStack_54 = UnityEngine_AudioSource.get_volume(this._au_5__5);
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_54);
			if (this._au_5__5 == null) break;
			auStack_58[0] = UnityEngine_AudioSource.get_mute(this._au_5__5);
			pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_58);
			pSVar7 = System_String.Format("B6 on the rug: full ({0:F2}, volume {1:F2}, mute {2}) within 0.3 s",pIVar5,pIVar6,pIVar10);
			Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4,pSVar7,pIVar10);
			if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar30 = &Wardraft_CargoPlane_Shop_BundleTablet.ForceNear;
			*ppWVar30 = 0x0;
			func_0x026009b8(ppWVar30,0);
			pGVar26 = this._loco_5__6;
			UVar42 = this._off_5__8;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar26,UVar42,0.0);
			fVar34 = UnityEngine_Time.get_realtimeSinceStartup();
			this._sleep_5__13 = fVar34 + 4.0;
			goto code_r0x02b5a190;
		case 10:
			this.__1__state = -1;
		code_r0x02b5a190:
			if (this._gore_5__3 == null) break;
			if ((this._gore_5__3._Near_k__BackingField == false) || (fVar34 = UnityEngine_Time.get_realtimeSinceStartup(), this._sleep_5__13 <= fVar34)) {
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.3);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar33 = 0xb;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar33 = 10;
			}
			goto code_r0x02b5aa90;
		case 0xb:
			this.__1__state = -1;
			if (this._gore_5__3 == null) break;
			if (this._gore_5__3._Near_k__BackingField == false) {
				if (this._film_5__4 == null) break;
				if (0.001 < this._film_5__4.rugGain) goto code_r0x02b598ec;
				if (this._au_5__5 == null) break;
				bVar4 = UnityEngine_AudioSource.get_mute(this._au_5__5);
				if (bVar4) {
					bVar4 = true;
				}
				else {
					if (this._au_5__5 == null) break;
					fVar34 = UnityEngine_AudioSource.get_volume(this._au_5__5);
					bVar4 = fVar34 <= 0.001;
				}
			}
			else {
		code_r0x02b598ec:
				bVar4 = false;
			}
			if (this._gore_5__3 != null) {
				fStack_54 = (float)CONCAT31(fStack_54._1_3_,this._gore_5__3._Near_k__BackingField);
				pIVar5 = func_0x02600b74(bool_TypeInfo,&fStack_54);
				pWVar20 = this._film_5__4;
				if (pWVar20 != null) {
					UStack_a8.m_Center.x = pWVar20.rugGain;
					pIVar6 = func_0x02600b74(float_TypeInfo,&UStack_a8);
					pMVar18 = 0x0;
					pSVar7 = System_String.Format("B7 off the rug again: Near {0}, gain {1:F2} = silent",pIVar5,pIVar6);
					if (__this_01 != null) {
						Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,bVar4,pSVar7,pMVar18);
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Shop_BundleTablet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar31 = Wardraft_CargoPlane_Shop_BundleTablet.all;
						if (pSVar31 != null) {
							pSVar21 = pSVar31.klass;
							uVar2._0_1_ = (pSVar21._2).rank;
							uVar2._1_1_ = (pSVar21._2).minimumAlignment;
							uVar23 = (ulong)uVar2;
							if (uVar23 != 0) {
								piVar24 = &((pSVar21._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleTablet>_TypeInfo) {
										pVVar8 = &(pSVar21.vtable)._0_Equals + *piVar24;
										goto code_r0x02b5a760;
									}
									uVar23 = uVar23 - 1;
									piVar24 = piVar24 + 4;
								} while (uVar23 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar31, System_Collections_Generic_IEnumerable<BundleTablet>_TypeInfo,0);
		code_r0x02b5a760:
							plVar14 = (long *)(*pVVar8.methodPtr)(pSVar31,pVVar8.method);
							iVar33 = 0;
							do {
								lVar22 = *plVar14;
								uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
								if (uVar23 != 0) {
									piVar24 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar24 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar15 = (undefined8 *)(lVar22 + (long)*piVar24 * 0x10 + 0x138);
											goto code_r0x02b5a7e0;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								puVar15 = (undefined8 *) func_0x025e35b8(plVar14,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b5a7e0:
								uVar23 = (*(code *)*puVar15)(plVar14,puVar15[1]);
								if ((uVar23 & 1) == 0) {
									if (plVar14 == (long *)0x0) goto code_r0x02b5aadc;
									lVar22 = *plVar14;
									uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
									if (uVar23 == 0) goto code_r0x02b5a95c;
									piVar24 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									goto code_r0x02b5a944;
								}
								lVar22 = *plVar14;
								uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
								if (uVar23 != 0) {
									piVar24 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_BundleTablet__c **)(piVar24 + -2) == System_Collections_Generic_IEnumerator<BundleTablet>_TypeInfo) {
											puVar15 = (undefined8 *)(lVar22 + (long)*piVar24 * 0x10 + 0x138);
											goto code_r0x02b5a83c;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								puVar15 = (undefined8 *) func_0x025e35b8(plVar14, System_Collections_Generic_IEnumerator<BundleTablet>_TypeInfo,0);
		code_r0x02b5a83c:
								pUVar16 = (*(code *)*puVar15)(plVar14,puVar15[1]);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
								if (bVar4) {
									pWVar32 = this._gore_5__3;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar16,pWVar32);
									if (bVar4) {
										if (pUVar16[0xe].m_CachedPtr != 0) {
											x = *(UnityEngine_Object_o **)(pUVar16[0xe].m_CachedPtr + 0x58);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(x,null);
											if ((bVar4) && (*(char *)&pUVar16[0x1c].klass == '\0')) {
												pUVar17 = *(UnityEngine_AudioSource_o **)(pUVar16[0xe].m_CachedPtr + 0x58);
												bVar4 = UnityEngine_AudioSource.get_mute(pUVar17);
												if (!bVar4) {
													pUVar17 = *(UnityEngine_AudioSource_o **)(pUVar16[0xe].m_CachedPtr + 0x58);
													fVar34 = UnityEngine_AudioSource.get_volume(pUVar17);
													if (0.001 < fVar34) {
														iVar33 = iVar33 + 1;
													}
												}
											}
										}
									}
								}
							} while( true );
						}
					}
				}
			}
		}
		code_r0x02b5ae60:
		ThrowNullReferenceException();
		while( true ) {
			uVar23 = uVar23 - 1;
			piVar24 = piVar24 + 4;
			if (uVar23 == 0) break;
		code_r0x02b5a944:
			if (*(System_IDisposable_c **)(piVar24 + -2) == System_IDisposable_TypeInfo) {
				puVar15 = (undefined8 *)(lVar22 + (long)*piVar24 * 0x10 + 0x138);
				goto code_r0x02b5aad0;
			}
		}
		code_r0x02b5a95c:
		puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_IDisposable_TypeInfo,0);
		code_r0x02b5aad0:
		(*(code *)*puVar15)(plVar14,puVar15[1]);
		code_r0x02b5aadc:
		UStack_a8.m_Center.x = (float)iVar33;
		pIVar5 = func_0x02600b74(int_TypeInfo,&UStack_a8);
		pSVar7 = System_String.Format("B8 no other tablet's film sound is on while the player is off its rug ({0})",pIVar5);
		if (__this_01 == null) goto code_r0x02b5ae60;
		Wardraft_Dev_V69PlaneSelfTest.Check(__this_01,iVar33 == 0,pSVar7,pMVar18);
		this._film_5__4 = 0x0;
		func_0x026009b8(&this._film_5__4,0);
		this._au_5__5 = 0x0;
		func_0x026009b8(&this._au_5__5,0);
		this._loco_5__6 = 0x0;
		func_0x026009b8(&this._loco_5__6,0);
		this._head_5__7 = 0x0;
		func_0x026009b8(&this._head_5__7,0);
		(this._off_5__8).z = 0.0;
		(this._off_5__8).x = 0.0;
		(this._off_5__8).y = 0.0;
		goto code_r0x02b5ab80;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V69PlaneSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class V69PlaneSelfTest : MonoBehaviour // TypeDefIndex: 1528
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_V69PlaneSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_V69PlaneSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V69PlaneSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V69PlaneSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V69PlaneSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V69PlaneSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_V69PlaneSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_V69PlaneSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Note(string what)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_V69PlaneSelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.r;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.r;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V69PlaneSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_V69PlaneSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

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

		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_V69PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_V69PlaneSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_V69PlaneSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(V69PlaneSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V69PlaneSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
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
		Wardraft_Dev_V69PlaneSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_V69PlaneSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_V69PlaneSelfTest_TypeInfo.static_fields;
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

