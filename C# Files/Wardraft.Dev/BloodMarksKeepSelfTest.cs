// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class BloodMarksKeepSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 804
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BloodMarksKeepSelfTest <>4__this; // 0x20
	private Nullable<bool> <forceWas>5__2; // 0x28
	private GoreFx <fx>5__3; // 0x30
	private int <aBefore>5__4; // 0x38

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
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		System_Text_StringBuilder_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_o *pWVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		System_Object_array *args;
		long lVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *arg2;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		Wardraft_Combat_Gore_GoreFx_o **ppWVar15;
		Wardraft_Dev_BloodMarksKeepSelfTest_o *__this_01;
		float fVar16;
		float in_s7;
		int iStack_88;
		float fStack_84;
		float fStack_78;
		undefined4 uStack_74;

		iVar3 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar3 == 2) {
			this.__1__state = -1;
			if (this._fx_5__3 != null) {
				iVar3 = Wardraft_Combat_Gore_GoreFx.DecalsOf(this._fx_5__3,0x238d);
				if (this._fx_5__3 != null) {
					iVar4 = this._aBefore_5__4;
					uStack_74 = Wardraft_Combat_Gore_GoreFx.DecalsOf(this._fx_5__3,0x238d);
					pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_74);
					pSVar9 = System_String.Format("1. A's marks still all there 0.5 s later ({0})",pIVar8);
					if (__this_01 != null) {
						Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,iVar3 == iVar4,pSVar9,in_x3);
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = 0x0;
						Wardraft_Combat_Gore_GoreSystem.TestBodyShowing(0x238d,false);
						if (this._fx_5__3 != null) {
							Wardraft_Combat_Gore_GoreFx.ClearAll(this._fx_5__3);
							goto LAB_028ebc14;
						}
					}
				}
			}
		}
		else if (iVar3 == 1) {
			this.__1__state = -1;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
			}
			pWVar7 = Wardraft_Combat_Gore_GoreFx.Get();
			ppWVar15 = &this._fx_5__3;
			*ppWVar15 = pWVar7;
			func_0x026009b8(ppWVar15,pWVar7);
			pWVar7 = *ppWVar15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
			if (bVar2) {
				if (__this_01 != null) {
					pSVar9 = "GoreFx exists";
					Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,false,"GoreFx exists",in_x3);
		LAB_028ebc14:
					Wardraft_Dev_BloodMarksKeepSelfTest.Finish(__this_01,this._forceWas_5__2,pSVar9);
					return false;
				}
			}
			else if (*ppWVar15 != null) {
				Wardraft_Combat_Gore_GoreFx.ClearAll(*ppWVar15);
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.TestBodyShowing(0x238d,true);
				Wardraft_Combat_Gore_GoreSystem.TestBodyShowing(0x238e,true);
				if (*ppWVar15 != null) {
					iVar3 = Wardraft_Combat_Gore_GoreFx.get_MaxDecalsCap(*ppWVar15);
					uStack_74 = iVar3;
					pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_74);
					pSVar9 = System_String.Format("4. decal cap {0} >= 640",pIVar8);
					if (__this_01 != null) {
						Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,0x27f < iVar3,pSVar9,in_x3);
						pWVar7 = *ppWVar15;
						pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
						UVar1 = pUVar14.upVector;
						if (cRam0000000005e09133 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09133 = '\x01';
							pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						if (pWVar7 != null) {
							iVar4 = Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1, pUVar14.forwardVector,in_s7,0x238d,0.2,-1);
							pWVar7 = *ppWVar15;
							pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar1 = pUVar14.upVector;
							if (cRam0000000005e09133 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09133 = '\x01';
								pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							if (pWVar7 != null) {
								pMVar13 = 0x0;
								iVar5 = Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1, pUVar14.forwardVector,in_s7,-1,0.2,-1);
								if (*ppWVar15 != null) {
									fVar16 = Wardraft_Combat_Gore_GoreFx.DecalLife(*ppWVar15,iVar4);
									if (*ppWVar15 != null) {
										fStack_78 = Wardraft_Combat_Gore_GoreFx.DecalLife(*ppWVar15,iVar4);
										pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_78);
										pSVar9 = System_String.Format("1. an owned mark has no timer (life {0:E1})",pIVar8);
										Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,1e+09 <= fVar16,pSVar9,pMVar13);
										if (*ppWVar15 != null) {
											fVar16 = Wardraft_Combat_Gore_GoreFx.DecalLife(*ppWVar15,iVar5);
											if (*ppWVar15 != null) {
												fStack_84 = Wardraft_Combat_Gore_GoreFx.DecalLife(*ppWVar15,iVar5);
												pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_84);
												pSVar9 = System_String.Format("1. an owner-less mark keeps the old lifetime ({0:F0} s)",pIVar8);
												Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,fVar16 < 100.0,pSVar9,pMVar13);
												if (*ppWVar15 != null) {
													Wardraft_Combat_Gore_GoreFx.ClearAll(*ppWVar15);
													iVar4 = 200;
													do {
														pWVar7 = *ppWVar15;
														pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														UVar1 = pUVar14.upVector;
														if (cRam0000000005e09133 == '\0') {
															func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
															cRam0000000005e09133 = '\x01';
															pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														}
														if (pWVar7 == null) goto LAB_028ec234;
														Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1,pUVar14.forwardVector,in_s7,0x238d,0.1,-1);
														iVar4 = iVar4 + -1;
													} while (iVar4 != 0);
													iVar4 = 100;
													do {
														pWVar7 = *ppWVar15;
														pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														UVar1 = pUVar14.upVector;
														if (cRam0000000005e09133 == '\0') {
															func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
															cRam0000000005e09133 = '\x01';
															pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														}
														if (pWVar7 == null) goto LAB_028ec234;
														Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1,pUVar14.forwardVector,in_s7,0x238e,0.1,-1);
														iVar4 = iVar4 + -1;
													} while (iVar4 != 0);
													iVar4 = 100;
													do {
														pWVar7 = *ppWVar15;
														pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														UVar1 = pUVar14.upVector;
														if (cRam0000000005e09133 == '\0') {
															func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
															cRam0000000005e09133 = '\x01';
															pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														}
														if (pWVar7 == null) goto LAB_028ec234;
														pMVar13 = 0x0;
														Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1,pUVar14.forwardVector,in_s7,0x238f,0.1,-1);
														iVar4 = iVar4 + -1;
													} while (iVar4 != 0);
													pWVar7 = *ppWVar15;
													while (pWVar7 != null) {
														iVar4 = Wardraft_Combat_Gore_GoreFx.get_LiveDecals(pWVar7);
														if (iVar3 <= iVar4) {
															iVar4 = iVar3 + -400;
															if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pWVar7 = *ppWVar15;
															iVar5 = Wardraft_Combat_Gore_GoreFx. DecalsRecycledFromShowingBody;
															iVar6 = iVar4;
															if (iVar4 < 1) goto LAB_028ec324;
															goto LAB_028ec290;
														}
														pWVar7 = *ppWVar15;
														pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														UVar1 = pUVar14.upVector;
														if (cRam0000000005e09133 == '\0') {
															func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
															cRam0000000005e09133 = '\x01';
															pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
														}
														if (pWVar7 == null) break;
														pMVar13 = 0x0;
														Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1,pUVar14.forwardVector,in_s7,-1,0.1,-1);
														pWVar7 = *ppWVar15;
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
		else {
			if (iVar3 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_BloodMarksKeepSelfTest._Running_k__BackingField = true;
			if (__this_01 != null) {
				__this_01.failures = 0;
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00,"=== part 4 blood marks keep self-test ===\n");
				__this_01.r = __this_00;
				func_0x026009b8(&__this_01.r,__this_00);
				this._forceWas_5__2 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
				uStack_74 = (uint)uStack_74._2_2_ << 0x10;
				System_Nullable<bool>.ctor(&uStack_74,true, Method_System_Nullable<bool>__ctor__);
				Wardraft_Arsenal_GorePackEntitlement.ForceActive = uStack_74._0_2_;
				Wardraft_Arsenal_GorePackEntitlement.RaiseChanged();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		goto LAB_028ec234;
		while( true ) {
			pMVar13 = 0x0;
			Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1, pUVar14.forwardVector,in_s7,0x238d,0.1,-1);
			pWVar7 = *ppWVar15;
			iVar6 = iVar6 + -1;
			if (iVar6 == 0) break;
		LAB_028ec290:
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar1 = pUVar14.upVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			if (pWVar7 == null) goto LAB_028ec234;
		}
		LAB_028ec324:
		if (pWVar7 == null) goto LAB_028ec234;
		iVar6 = Wardraft_Combat_Gore_GoreFx.DecalsOf(pWVar7,0x238e);
		if (iVar6 == 100) {
			if (*ppWVar15 == null) goto LAB_028ec234;
			iVar6 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238f);
			if (iVar6 != 100) goto LAB_028ec38c;
			if (*ppWVar15 == null) goto LAB_028ec234;
			iVar6 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238d);
			bVar2 = iVar6 == iVar3 + -200;
		}
		else {
		LAB_028ec38c:
			bVar2 = false;
		}
		args = func_0x02600adc(object___TypeInfo,4);
		uStack_74 = iVar4;
		pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_74);
		if (args == null) goto LAB_028ec234;
		if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) {
		LAB_028ec8a8:
			uVar12 = func_0x02600cac();
			FUN_02600b5c(uVar12,0);
		}
		if ((int)args.Length == 0) {
		LAB_028ec8a4:
			ThrowIndexOutOfRangeException();
		}
		args[0] = pIVar8;
		func_0x026009b8(args.m_Items,pIVar8);
		if (*ppWVar15 == null) goto LAB_028ec234;
		fStack_78 = (float)Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238d);
		pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_78);
		if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_028ec8a8;
		if ((uint)args.Length < 2) goto LAB_028ec8a4;
		args[1] = pIVar8;
		func_0x026009b8(args.m_Items + 1,pIVar8);
		if (*ppWVar15 == null) goto LAB_028ec234;
		fStack_84 = (float)Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238e);
		pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_84);
		if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_028ec8a8;
		if ((uint)args.Length < 3) goto LAB_028ec8a4;
		args[2] = pIVar8;
		func_0x026009b8(args.m_Items + 2,pIVar8);
		if (*ppWVar15 == null) goto LAB_028ec234;
		iStack_88 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238f);
		pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_88);
		if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_028ec8a8;
		if ((uint)args.Length < 4) goto LAB_028ec8a4;
		args[3] = pIVar8;
		func_0x026009b8(args.m_Items + 3,pIVar8);
		pSVar9 = System_String.Format("2. full cap, {0} new marks of A replace owner-less marks first (A {1}, B {2}, gone {3})",args);
		Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,bVar2,pSVar9,pMVar13);
		pWVar7 = *ppWVar15;
		iVar3 = 100;
		do {
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar1 = pUVar14.upVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			if (pWVar7 == null) goto LAB_028ec234;
			Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar7,(UnityEngine_Vector3_o)ZEXT812(0xc3fa000000000000),UVar1, pUVar14.forwardVector,in_s7,0x238d,0.1,-1);
			pWVar7 = *ppWVar15;
			iVar3 = iVar3 + -1;
		} while (iVar3 != 0);
		if (pWVar7 == null) goto LAB_028ec234;
		iVar3 = Wardraft_Combat_Gore_GoreFx.DecalsOf(pWVar7,0x238f);
		if (iVar3 == 0) {
			if (*ppWVar15 == null) goto LAB_028ec234;
			iVar3 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238e);
			if (iVar3 != 100) goto LAB_028ec660;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_GoreFx.DecalsRecycledFromShowingBody == iVar5;
		}
		else {
		LAB_028ec660:
			bVar2 = false;
		}
		if (*ppWVar15 == null) goto LAB_028ec234;
		uStack_74 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238f);
		pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_74);
		if (*ppWVar15 == null) goto LAB_028ec234;
		fStack_78 = (float)Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238e);
		pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_78);
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo);
		}
		fStack_84 = (float)(Wardraft_Combat_Gore_GoreFx. DecalsRecycledFromShowingBody - iVar5);
		arg2 = func_0x02600b74(int_TypeInfo,&fStack_84);
		pSVar9 = System_String.Format("2. then the marks of a player with no body lying there (gone {0}, B kept {1}, lying-body recycles {2})",pIVar8,pIVar11,arg2);
		Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,bVar2,pSVar9,arg2);
		if (*ppWVar15 == null) goto LAB_028ec234;
		iVar3 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238d);
		this._aBefore_5__4 = iVar3;
		iVar3 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo);
		}
		Wardraft_Combat_Gore_GoreSystem.TestBodyShowing(0x238e,false);
		if (*ppWVar15 == null) goto LAB_028ec234;
		Wardraft_Combat_Gore_GoreFx.ClearOwner(*ppWVar15,0x238e);
		if (*ppWVar15 == null) goto LAB_028ec234;
		iVar4 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238e);
		if (iVar4 == 0) {
			if (*ppWVar15 == null) goto LAB_028ec234;
			iVar4 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238d);
			if (iVar4 != this._aBefore_5__4) goto LAB_028ec7d8;
			iVar4 = UnityEngine_Time.get_frameCount();
			bVar2 = iVar4 == iVar3;
		}
		else {
		LAB_028ec7d8:
			bVar2 = false;
		}
		if (*ppWVar15 != null) {
			uStack_74 = Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238e);
			pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_74);
			if (*ppWVar15 != null) {
				fStack_78 = (float)Wardraft_Combat_Gore_GoreFx.DecalsOf(*ppWVar15,0x238d);
				pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_78);
				pMVar13 = 0x0;
				pSVar9 = System_String.Format("3. B's body despawns: B {0} marks left (same frame), A still {1}",pIVar8,pIVar11);
				Wardraft_Dev_BloodMarksKeepSelfTest.Check(__this_01,bVar2,pSVar9,pMVar13);
				pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar8,0.5);
				this.__2__current = pIVar8;
				func_0x026009b8(&this.__2__current,pIVar8);
				this.__1__state = 2;
				return true;
			}
		}
		LAB_028ec234:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BloodMarksKeepSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class BloodMarksKeepSelfTest : MonoBehaviour // TypeDefIndex: 805
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BloodMarksKeepSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BloodMarksKeepSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BloodMarksKeepSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo.static_fields;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BloodMarksKeepSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BloodMarksKeepSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BloodMarksKeepSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BloodMarksKeepSelfTest._Running_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_BloodMarksKeepSelfTest_StaticFields *pWVar6;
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
				this.failures = this.failures + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_BloodMarksKeepSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_BloodMarksKeepSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_BloodMarksKeepSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(BloodMarksKeepSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BloodMarksKeepSelfTest_<Test>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish(Nullable<bool> forceWas)
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_Dev_BloodMarksKeepSelfTest_c *pWVar3;
		int *piVar4;
		System_Text_StringBuilder_o *pSVar5;

		Wardraft_Arsenal_GorePackEntitlement.ForceActive = forceWas;
		Wardraft_Arsenal_GorePackEntitlement.RaiseChanged();
		piVar4 = &this.failures;
		pSVar5 = this.r;
		pSVar2 = "ALL PASS";
		if (*piVar4 != 0) {
			pSVar2 = System_Int32.ToString((int)piVar4);
			pSVar2 = System_String.Concat(pSVar2," FAILED");
		}
		if (pSVar5 != null) {
			System_Text_StringBuilder.AppendLine(pSVar5,pSVar2);
			pSVar5 = this.r;
			if (pSVar5 != null) {
				pSVar2 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_BloodMarksKeepSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = *piVar4;
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo;
				Wardraft_Dev_BloodMarksKeepSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_BloodMarksKeepSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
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
		Wardraft_Dev_BloodMarksKeepSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_BloodMarksKeepSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_BloodMarksKeepSelfTest_TypeInfo.static_fields;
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

