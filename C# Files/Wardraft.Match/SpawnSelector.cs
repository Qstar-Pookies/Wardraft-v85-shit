// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct SpawnSelector.Reserved // TypeDefIndex: 544
{
	// Fields
	public Vector3 p; // 0x0
	public float until; // 0xC
}

// Namespace: 
public sealed class SpawnSelector.PickResult // TypeDefIndex: 545
{
	// Fields
	public bool ok; // 0x10
	public bool done; // 0x11
	public Vector3 spawn; // 0x14
	public float yaw; // 0x20
	public int sightEvals; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SpawnSelector.<PickSteps>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 546
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SpawnSelector <>4__this; // 0x20
	public float now; // 0x28
	public SpawnSelector.PickResult result; // 0x30
	public Func<bool> pauseNow; // 0x38
	public IList<Vector3> living; // 0x40
	public IList<Vector3> forwards; // 0x48
	private DeathmatchSettings <s>5__2; // 0x50
	private PlayableArea <a>5__3; // 0x58
	private float <margin>5__4; // 0x78
	private bool <fromPool>5__5; // 0x7C
	private bool <legacy>5__6; // 0x7D
	private float <dangerWeight>5__7; // 0x80
	private int <topForSight>5__8; // 0x84
	private bool <anyLiving>5__9; // 0x88
	private int[] <tiers>5__10; // 0x90
	private int[] <steps>5__11; // 0x98
	private int <sightEvals>5__12; // 0xA0
	private int <recheck>5__13; // 0xA4
	private int <i>5__14; // 0xA8
	private int <tier>5__15; // 0xAC
	private int <best>5__16; // 0xB0
	private float <bestScore>5__17; // 0xB4
	private float <bestDanger>5__18; // 0xB8
	private bool <bestSeen>5__19; // 0xBC
	private int <scored>5__20; // 0xC0
	private int <k>5__21; // 0xC4
	private int <i>5__22; // 0xC8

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
		Wardraft_Maps_PlayableArea_o *__this_00;
		Wardraft_Match_SpawnSelector_StaticFields *pWVar1;
		long lVar2;
		System_Collections_Generic_IList_Vector3__o *pSVar3;
		int iVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		float fVar9;
		MethodInfo *pMVar10;
		bool bVar11;
		sbyte sVar12;
		int iVar13;
		int iVar14;
		Wardraft_Match_DeathmatchSettings_o *pWVar15;
		VirtualInvokeData *pVVar16;
		System_Random_o *pSVar17;
		System_Comparison_int__o *__this_01;
		System_Collections_Generic_List_SpawnSelector_Reserved__o *pSVar18;
		Wardraft_Match_SpawnSelector_PickResult_o *pWVar19;
		Wardraft_Match_IMapProbe_c *pWVar20;
		System_Collections_Generic_IList_Vector3__c *pSVar21;
		System_Collections_Generic_List_sbyte__o *pSVar22;
		System_Collections_Generic_List_float__o *pSVar23;
		System_SByte_array *pSVar24;
		System_Single_array *pSVar25;
		System_Collections_Generic_List_int__o *pSVar26;
		System_Func_bool__o *pSVar27;
		ulong uVar28;
		System_Collections_Generic_List_Vector3__o *pSVar29;
		UnityEngine_Vector3_array *pUVar30;
		System_Int32_array *pSVar31;
		ulong uVar32;
		Wardraft_Match_SpawnSelector_Reserved_array *pWVar33;
		int *piVar34;
		Wardraft_Match_SpawnSelector_o *__this_02;
		Wardraft_Match_DeathmatchSettings_o **ppWVar35;
		System_Collections_Generic_IList_Vector3__o *pSVar36;
		Wardraft_Match_IMapProbe_o *pWVar37;
		System_Collections_Generic_List_Vector3__o *__this_03;
		Wardraft_Match_SpawnSelector__PickSteps_d__47_o *pWVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		double dVar43;
		long in_d1;
		undefined4 uVar44;
		ulong in_d2;
		uint uVar45;
		uint uVar46;
		undefined4 uVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o UVar53;
		Wardraft_Match_SpawnSelector_Reserved_o item;
		Wardraft_Match_SpawnSelector_Reserved_o item_00;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined4 uStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;

		fStack_a8 = 0.0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		iVar14 = this.__1__state;
		__this_02 = this.__4__this;
		if (iVar14 == 2) {
			this.__1__state = -1;
			goto LAB_0280c708;
		}
		if (iVar14 == 1) {
			this.__1__state = -1;
			goto LAB_0280bbd8;
		}
		if (iVar14 != 0) {
			return false;
		}
		this.__1__state = -1;
		pWVar15 = Wardraft_Match_DeathmatchSettings.Get();
		ppWVar35 = &this._s_5__2;
		*ppWVar35 = pWVar15;
		func_0x026009b8(ppWVar35,pWVar15);
		if (__this_02 != null) {
			Wardraft_Match_SpawnSelector.Prune(__this_02,this.now);
			pWVar19 = this.result;
			if (pWVar19 != null) {
				pWVar19.ok = false;
				pWVar19.done = false;
				pWVar37 = __this_02.probe;
				if (pWVar37 != null) {
					pWVar20 = pWVar37.klass;
					uVar5._0_1_ = (pWVar20._2).rank;
					uVar5._1_1_ = (pWVar20._2).minimumAlignment;
					uVar28 = (ulong)uVar5;
					if (uVar28 != 0) {
						piVar34 = &((pWVar20._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
								pVVar16 = pWVar20.vtable + *piVar34;
								goto LAB_0280b8d4;
							}
							uVar28 = uVar28 - 1;
							piVar34 = piVar34 + 4;
						} while (uVar28 != 0);
					}
					pVVar16 = (VirtualInvokeData *)func_0x025e35b8(pWVar37,Wardraft_Match_IMapProbe_TypeInfo,0);
		LAB_0280b8d4:
					(*pVVar16.methodPtr)(&uStack_100,pWVar37,pVVar16.method);
					uStack_d8 = uStack_f8;
					uStack_e0 = uStack_100;
					uStack_c8 = uStack_e8;
					uStack_d0 = uStack_f0;
					pWVar15 = this._s_5__2;
					(this._a_5__3).ceiling = (float)(undefined4)uStack_e8;
					(this._a_5__3).tolerance = (float)uStack_e8._4_4_;
					*(undefined8 *)&(this._a_5__3).size.y = uStack_f0;
					*(undefined8 *)&(this._a_5__3).center.z = uStack_f8;
					(this._a_5__3).center.x = (float)(undefined4)uStack_100;
					(this._a_5__3).center.y = (float)uStack_100._4_4_;
					if (pWVar15 != null) {
						this._margin_5__4 = pWVar15.spawnWallMargin;
						pSVar29 = __this_02.candidates;
						if (pSVar29 != null) {
							pSVar29._size = 0;
							pSVar29._version = pSVar29._version + 1;
							if (__this_02.pool != null) {
								iVar13 = pWVar15.spawnSamples;
								iVar4 = __this_02.pool._size;
								iVar14 = iVar13;
								if (iVar13 < 0) {
									iVar14 = iVar13 + 1;
								}
								this._fromPool_5__5 = iVar14 >> 1 <= iVar4;
								if (iVar4 < iVar14 >> 1) {
									iVar14 = 0;
									this._i_5__14 = 0;
									while (pWVar15 != null) {
										if (pWVar15.spawnSamples * 3 <= iVar14) goto LAB_0280bc14;
										if ((__this_02 == null) || (__this_02.candidates == null)) break;
										if (pWVar15.spawnSamples <= __this_02.candidates._size) goto LAB_0280bc14;
										__this_00 = &this._a_5__3;
										fVar40 = Wardraft_Maps_PlayableArea.get_MinX(__this_00);
										fVar49 = this._margin_5__4;
										fVar41 = Wardraft_Maps_PlayableArea.get_MaxX(__this_00);
										pSVar17 = __this_02.rng;
										if (pSVar17 == null) break;
										fVar42 = this._margin_5__4;
										dVar43 = (double)(*(pSVar17.klass.vtable)._8_NextDouble.methodPtr) (pSVar17,(pSVar17.klass.vtable)._8_NextDouble.method);
										item_00.p.z = (float)dVar43;
										if ((float)dVar43 < 0.0) {
											item_00.p.z = 0.0;
										}
										fVar51 = Wardraft_Maps_PlayableArea.get_MinZ(__this_00);
										fVar48 = this._margin_5__4;
										fVar39 = Wardraft_Maps_PlayableArea.get_MaxZ(__this_00);
										pSVar17 = __this_02.rng;
										if (pSVar17 == null) break;
										fVar50 = this._margin_5__4;
										dVar43 = (double)(*(pSVar17.klass.vtable)._8_NextDouble.methodPtr) (pSVar17,(pSVar17.klass.vtable)._8_NextDouble.method);
										pWVar37 = __this_02.probe;
										fVar9 = (float)dVar43;
										if ((float)dVar43 < 0.0) {
											fVar9 = 0.0;
										}
										if (pWVar37 == null) break;
										pWVar20 = pWVar37.klass;
										fVar40 = fVar40 + fVar49;
										uVar6._0_1_ = (pWVar20._2).rank;
										uVar6._1_1_ = (pWVar20._2).minimumAlignment;
										uVar28 = (ulong)uVar6;
										in_d2 = 0;
										fVar51 = fVar51 + fVar48;
										if (uVar28 != 0) {
											piVar34 = &((pWVar20._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
													pVVar16 = pWVar20.vtable + (*piVar34 + 1);
													goto LAB_0280bb3c;
												}
												uVar28 = uVar28 - 1;
												piVar34 = piVar34 + 4;
											} while (uVar28 != 0);
										}
										pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar37,Wardraft_Match_IMapProbe_TypeInfo,1);
		LAB_0280bb3c:
										uVar28 = (*pVVar16.methodPtr) (fVar40 + ((fVar41 - fVar42) - fVar40) * item_00.p.z, fVar51 + ((fVar39 - fVar50) - fVar51) * fVar9,pWVar37, &fStack_b0,pVVar16.method);
										pMVar10 = Method_System_Collections_Generic_List<Vector3>_Add__;
										if ((uVar28 & 1) != 0) {
											pSVar29 = __this_02.candidates;
											if (pSVar29 == null) break;
											UVar52.y = fStack_ac;
											UVar52.x = fStack_b0;
											UVar52.z = fStack_a8;
											in_d2 = 0;
											pUVar30 = pSVar29._items;
											pSVar29._version = pSVar29._version + 1;
											if (pUVar30 == null) break;
											uVar45 = pSVar29._size;
											if (uVar45 < (uint)pUVar30.Length) {
												pSVar29._size = uVar45 + 1;
												pUVar30[(int)uVar45].x = fStack_b0;
												pUVar30[(int)uVar45].y = fStack_ac;
												pUVar30[(int)uVar45].z = fStack_a8;
											}
											else {
												in_d2 = 0;
												System_Collections_Generic_List<Vector3>.AddWithResize(pSVar29,UVar52, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
											}
										}
										pSVar27 = this.pauseNow;
										if ((pSVar27 != null) && (uVar28 = (*(code *)pSVar27.invoke_impl)(pSVar27.method_code,pSVar27.method), (uVar28 & 1) != 0)) {
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											this.__1__state = 1;
											return true;
										}
		LAB_0280bbd8:
										pWVar15 = this._s_5__2;
										iVar14 = this._i_5__14 + 1;
										this._i_5__14 = iVar14;
									}
								}
								else {
									if (0 < iVar13) {
										iVar14 = 0;
										do {
											uVar45 = (uint)(in_d2 >> 0x20);
											pSVar29 = __this_02.pool;
											if ((pSVar29 == null) || (pSVar17 = __this_02.rng, pSVar17 == null)) goto LAB_0280c124;
											__this_03 = __this_02.candidates;
											iVar13 = (*(pSVar17.klass.vtable)._7_Next.methodPtr) (pSVar17,pSVar29._size, (pSVar17.klass.vtable)._7_Next.method);
											UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar13,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
											pMVar10 = Method_System_Collections_Generic_List<Vector3>_Add__;
											in_d2 = CONCAT44(uVar45,UVar52.z);
											if (__this_03 == null) goto LAB_0280c124;
											pUVar30 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar30 == null) goto LAB_0280c124;
											uVar46 = __this_03._size;
											if (uVar46 < (uint)pUVar30.Length) {
												__this_03._size = uVar46 + 1;
												pUVar30[(int)uVar46].x = UVar52.x;
												pUVar30[(int)uVar46].y = UVar52.y;
												pUVar30[(int)uVar46].z = UVar52.z;
											}
											else {
												in_d2 = (ulong)uVar45 << 0x20;
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,UVar52, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
											}
											if (*ppWVar35 == null) goto LAB_0280c124;
											iVar14 = iVar14 + 1;
										} while (iVar14 < (*ppWVar35).spawnSamples);
									}
		LAB_0280bc14:
									if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = Wardraft_Match_SpawnSelector.LegacyScoring;
									this._legacy_5__6 = bVar11;
									if (bVar11 == false) {
										if ((__this_02 != null) && (pSVar29 = __this_02.candidates, pSVar29 != null)) {
											iVar14 = 0;
											fVar40 = -1.0;
											iVar13 = -1;
											do {
												uVar45 = (uint)(in_d2 >> 0x20);
												if (pSVar29._size <= iVar14) {
													if (iVar13 < 0) {
														uStack_b8 = 0;
														uStack_c0 = 0;
														fVar40 = 0.0;
														fVar41 = 0.0;
														uVar28 = 0;
													}
													else {
														UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar13,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
														in_d2 = CONCAT44(uVar45,UVar52.z);
														fVar41 = UVar52.y;
														fVar40 = UVar52.x;
														pSVar29 = __this_02.candidates;
														uVar28 = in_d2;
														if (pSVar29 == null) break;
													}
													iVar14 = pSVar29._size;
													goto LAB_0280bdec;
												}
												UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
												fVar41 = Wardraft_Match_SpawnSelector.ClosestReserved(__this_02,UVar52);
												if (__this_02.candidates == null) break;
												UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
												pSVar36 = this.living;
												if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												in_d2 = (ulong)uVar45 << 0x20;
												fVar49 = Wardraft_Match_SpawnSelector.Closest(UVar52,pSVar36);
												pSVar29 = __this_02.candidates;
												if (fVar49 <= fVar41) {
													fVar41 = fVar49;
												}
												iVar4 = iVar14;
												if (fVar41 <= fVar40) {
													iVar4 = iVar13;
													fVar41 = fVar40;
												}
												fVar40 = fVar41;
												iVar14 = iVar14 + 1;
												iVar13 = iVar4;
											} while (pSVar29 != null);
										}
									}
									else if (__this_02 != null) {
		LAB_0280bc3c:
										if (__this_02.candidates != null) {
											if (__this_02.candidates._size == 0) {
		LAB_0280c128:
												if (this.result != null) {
													this.result.done = true;
													return false;
												}
											}
											else {
												pSVar36 = this.living;
												bVar11 = this._legacy_5__6 != false;
												fVar40 = 30.0;
												if (bVar11) {
													fVar40 = 0.0;
												}
												iVar14 = 0x20;
												if (bVar11) {
													iVar14 = 0x7fffffff;
												}
												pWVar38 = 0x0;
												if (pSVar36 != null) {
													pWVar38 = this;
												}
												this._dangerWeight_5__7 = fVar40;
												this._topForSight_5__8 = iVar14;
												if (pSVar36 == null) {
													bVar11 = false;
													pWVar38 = this;
												}
												else {
													pSVar21 = pSVar36.klass;
													uVar7._0_1_ = (pSVar21._2).rank;
													uVar7._1_1_ = (pSVar21._2).minimumAlignment;
													uVar28 = (ulong)uVar7;
													if (uVar28 != 0) {
														piVar34 = &((pSVar21._1).interfaceOffsets).offset;
														do {
															if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType ==  System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
																pVVar16 = pSVar21.vtable + *piVar34;
																goto LAB_0280bedc;
															}
															uVar28 = uVar28 - 1;
															piVar34 = piVar34 + 4;
														} while (uVar28 != 0);
													}
													pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pSVar36, System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280bedc:
													iVar14 = (*pVVar16.methodPtr)(pSVar36,pVVar16.method);
													bVar11 = 0 < iVar14;
													if (pWVar38 == null) goto LAB_0280c124;
												}
												pWVar38._anyLiving_5__9 = bVar11;
												bVar11 = this._legacy_5__6;
												if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar1 = Wardraft_Match_SpawnSelector_TypeInfo.static_fields;
												if (bVar11 != false) {
													pWVar1 = (Wardraft_Match_SpawnSelector_StaticFields *) &Wardraft_Match_SpawnSelector.LegacyTier;
												}
												this._tiers_5__10 = pWVar1.PassTier;
												func_0x026009b8(&this._tiers_5__10);
												bVar11 = this._legacy_5__6;
												if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												lVar2 = 8;
												if (bVar11 != false) {
													lVar2 = 0x18;
												}
												this._steps_5__11 = *(System_Int32_array **) ((long)&Wardraft_Match_SpawnSelector.PassTier + lVar2);
												func_0x026009b8();
												if (__this_02.byPreScore == null) {
													__this_01 =  func_0x02600c80(System_Comparison<int>_TypeInfo);
													System_Comparison<int>.ctor(__this_01,__this_02, (longlong) Method_Wardraft_Match_SpawnSelector_<PickSteps>b__47_0__, 0x0);
													__this_02.byPreScore = __this_01;
													func_0x026009b8(&__this_02.byPreScore,__this_01);
												}
												pSVar22 = __this_02.sightState;
												if (pSVar22 != null) {
													pSVar22._size = 0;
													pSVar22._version = pSVar22._version + 1;
													pSVar23 = __this_02.sightDanger;
													if (pSVar23 != null) {
														pSVar23._size = 0;
														pSVar23._version = pSVar23._version + 1;
														pSVar29 = __this_02.candidates;
														if (pSVar29 != null) {
															iVar14 = -1;
															do {
																pMVar10 = Method_System_Collections_Generic_List<sbyte>_Add__;
																iVar14 = iVar14 + 1;
																if (pSVar29._size <= iVar14) {
																	uVar45 = 0;
																	this._sightEvals_5__12 = 0;
																	this._recheck_5__13 = 0;
																	this._i_5__14 = 0;
																	goto LAB_0280c140;
																}
																pSVar22 = __this_02.sightState;
																if (pSVar22 == null) break;
																pSVar24 = pSVar22._items;
																pSVar22._version = pSVar22._version + 1;
																if (pSVar24 == null) break;
																uVar45 = pSVar22._size;
																if (uVar45 < (uint)pSVar24.Length) {
																	pSVar22._size = uVar45 + 1;
																	pSVar24[(int)uVar45] = -1;
																}
																else {
																	System_Collections_Generic_List<sbyte>.AddWithResize(pSVar22,-1, *(MethodInfo_357E864 **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
																}
																pMVar10 = Method_System_Collections_Generic_List<float>_Add__;
																pSVar23 = __this_02.sightDanger;
																if (pSVar23 == null) break;
																pSVar25 = pSVar23._items;
																pSVar23._version = pSVar23._version + 1;
																if (pSVar25 == null) break;
																uVar45 = pSVar23._size;
																if (uVar45 < (uint)pSVar25.Length) {
																	pSVar23._size = uVar45 + 1;
																	pSVar25[(int)uVar45] = 0.0;
																}
																else {
																	System_Collections_Generic_List<float>.AddWithResize(pSVar23,0.0, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
																}
																pSVar29 = __this_02.candidates;
															} while (pSVar29 != null);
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
		goto LAB_0280c124;
		LAB_0280bdec:
		do {
			pMVar10 = Method_System_Collections_Generic_List<Vector3>_Add__;
			iVar14 = iVar14 + -1;
			uVar45 = (uint)(in_d2 >> 0x20);
			if (iVar14 < 0) {
				if ((iVar13 < 0) || (pSVar29._size != 0)) goto LAB_0280bc3c;
				pUVar30 = pSVar29._items;
				pSVar29._version = pSVar29._version + 1;
				if (pUVar30 != null) {
					if ((int)pUVar30.Length == 0) {
						UVar53.y = fVar41;
						UVar53.x = fVar40;
						UVar53.z = (float)uVar28;
						in_d2 = uVar28 & 0xffffffff00000000;
						System_Collections_Generic_List<Vector3>.AddWithResize(pSVar29,UVar53, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
					}
					else {
						pSVar29._size = 1;
						pUVar30[0].x = fVar40;
						pUVar30[0].y = fVar41;
						pUVar30[0].z = (float)uVar28;
					}
					goto LAB_0280bc3c;
				}
				break;
			}
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			in_d2 = (ulong)uVar45 << 0x20;
			fVar49 = Wardraft_Match_SpawnSelector.ClosestReserved(__this_02,UVar52);
			uVar45 = (uint)(in_d2 >> 0x20);
			if (fVar49 < 8.0) {
		LAB_0280be64:
				if (__this_02.candidates == null) break;
				System_Collections_Generic_List<Vector3>.RemoveAt(__this_02.candidates,iVar14, Method_System_Collections_Generic_List<Vector3>_RemoveAt__);
			}
			else {
				if (__this_02.candidates == null) break;
				UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				pSVar36 = this.living;
				if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_d2 = (ulong)uVar45 << 0x20;
				fVar49 = Wardraft_Match_SpawnSelector.Closest(UVar52,pSVar36);
				if (fVar49 < 8.0) goto LAB_0280be64;
			}
			pSVar29 = __this_02.candidates;
		} while (pSVar29 != null);
		goto LAB_0280c124;
		LAB_0280c140:
		pSVar31 = this._tiers_5__10;
		if (pSVar31 == null) goto LAB_0280c124;
		uVar46 = (uint)pSVar31.Length;
		if ((int)uVar46 <= (int)uVar45) {
			if ((__this_02 != null) && (pSVar29 = __this_02.candidates, pSVar29 != null)) {
				iVar14 = 0;
				fVar40 = -3.4028235e+38;
				iVar13 = 0;
				goto LAB_0280c46c;
			}
			goto LAB_0280c124;
		}
		if (this._anyLiving_5__9 == false) {
			iVar14 = 2;
		}
		else {
			if (uVar46 <= uVar45) goto LAB_0280cb54;
			iVar14 = pSVar31[(int)uVar45];
		}
		pWVar15 = this._s_5__2;
		this._tier_5__15 = iVar14;
		if ((pWVar15 == null) || (pSVar31 = this._steps_5__11, pSVar31 == null)) goto LAB_0280c124;
		if ((uint)pSVar31.Length <= uVar45) goto LAB_0280cb54;
		iVar14 = pSVar31[(int)uVar45];
		item_00.p.z = pWVar15.spawnMinFromPlayers;
		fVar40 = (float)func_0x05699ba0(0x3f333333,(float)iVar14);
		fVar49 = pWVar15.spawnMinFromReserved;
		fVar41 = (float)func_0x05699ba0(0x3f4ccccd,(float)iVar14);
		if ((__this_02 == null) || (pSVar23 = __this_02.preScore, pSVar23 == null)) goto LAB_0280c124;
		pSVar23._size = 0;
		pSVar23._version = pSVar23._version + 1;
		pSVar26 = __this_02.order;
		if (pSVar26 == null) goto LAB_0280c124;
		pSVar26._size = 0;
		pSVar26._version = pSVar26._version + 1;
		pSVar29 = __this_02.candidates;
		if (pSVar29 == null) goto LAB_0280c124;
		fVar49 = fVar49 * fVar41;
		in_d1 = 0;
		iVar14 = 0;
		if (fVar49 <= 6.0) {
			fVar49 = 6.0;
		}
		while( true ) {
			uVar46 = (uint)(in_d2 >> 0x20);
			uVar45 = (uint)((ulong)in_d1 >> 0x20);
			if (pSVar29._size <= iVar14) break;
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			pSVar36 = this.living;
			if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar41 = Wardraft_Match_SpawnSelector.Closest(UVar52,pSVar36);
			in_d2 = (ulong)uVar46 << 0x20;
			in_d1 = (ulong)uVar45 << 0x20;
			fVar42 = Wardraft_Match_SpawnSelector.ClosestReserved(__this_02,UVar52);
			pMVar10 = Method_System_Collections_Generic_List<float>_Add__;
			if ((fVar41 < item_00.p.z * fVar40) || (fVar42 < fVar49)) {
				pSVar23 = __this_02.preScore;
				if (pSVar23 == null) goto LAB_0280c124;
				pSVar25 = pSVar23._items;
				pSVar23._version = pSVar23._version + 1;
				if (pSVar25 == null) goto LAB_0280c124;
				uVar45 = pSVar23._size;
				if (uVar45 < (uint)pSVar25.Length) {
					pSVar23._size = uVar45 + 1;
					pSVar25[(int)uVar45] = -3.4028235e+38;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(pSVar23,-3.4028235e+38, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
				}
			}
			else {
				fVar51 = this._dangerWeight_5__7;
				pSVar36 = this.living;
				pSVar3 = this.forwards;
				if (fVar42 * 1.5 <= fVar41) {
					fVar41 = fVar42 * 1.5;
				}
				if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_d2 = (ulong)uVar46 << 0x20;
				in_d1 = (ulong)uVar45 << 0x20;
				fVar42 = Wardraft_Match_SpawnSelector.Danger(UVar52,pSVar36,pSVar3,null);
				pMVar10 = Method_System_Collections_Generic_List<float>_Add__;
				pSVar23 = __this_02.preScore;
				if (pSVar23 == null) goto LAB_0280c124;
				pSVar25 = pSVar23._items;
				pSVar23._version = pSVar23._version + 1;
				if (pSVar25 == null) goto LAB_0280c124;
				uVar45 = pSVar23._size;
				fVar41 = fVar41 - fVar51 * fVar42;
				if (uVar45 < (uint)pSVar25.Length) {
					pSVar23._size = uVar45 + 1;
					pSVar25[(int)uVar45] = fVar41;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(pSVar23,fVar41, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
				}
				pMVar10 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar26 = __this_02.order;
				if (pSVar26 == null) goto LAB_0280c124;
				pSVar31 = pSVar26._items;
				pSVar26._version = pSVar26._version + 1;
				if (pSVar31 == null) goto LAB_0280c124;
				uVar45 = pSVar26._size;
				if (uVar45 < (uint)pSVar31.Length) {
					pSVar26._size = uVar45 + 1;
					pSVar31[(int)uVar45] = iVar14;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(pSVar26,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
				}
			}
			pSVar29 = __this_02.candidates;
			iVar14 = iVar14 + 1;
			if (pSVar29 == null) goto LAB_0280c124;
		}
		if (__this_02.order == null) goto LAB_0280c124;
		System_Collections_Generic_List<int>.Sort(__this_02.order,__this_02.byPreScore, Method_System_Collections_Generic_List<int>_Sort__);
		iVar14 = 0;
		this._bestSeen_5__19 = false;
		this._best_5__16 = -1;
		this._bestScore_5__17 = -3.4028235e+38;
		this._bestDanger_5__18 = 0.0;
		this._scored_5__20 = 0;
		this._k_5__21 = 0;
		while( true ) {
			if (__this_02 == null) goto LAB_0280c124;
			uVar47 = (undefined4)(in_d2 >> 0x20);
			uVar44 = (undefined4)((ulong)in_d1 >> 0x20);
			pSVar26 = __this_02.order;
			if (pSVar26 == null) goto LAB_0280c124;
			if ((pSVar26._size <= iVar14) || (this._topForSight_5__8 <= this._scored_5__20)) break;
			iVar14 = System_Collections_Generic_List<int>.get_Item(pSVar26,iVar14, Method_System_Collections_Generic_List<int>_get_Item__);
			this._i_5__22 = iVar14;
			if (__this_02.sightState == null) goto LAB_0280c124;
			sVar12 = System_Collections_Generic_List<sbyte>.get_Item(__this_02.sightState,iVar14,  Method_System_Collections_Generic_List<sbyte>_get_Item__);
			if (sVar12 < 0) {
				if ((this._legacy_5__6 != false) || (this._sightEvals_5__12 < 0x60)) {
					this._sightEvals_5__12 = this._sightEvals_5__12 + 1;
					Wardraft_Match_SpawnSelector.EvalSight(__this_02,this._i_5__22,this.living,this.forwards);
					if (this.result != null) {
						this.result.sightEvals = this._sightEvals_5__12;
						pSVar27 = this.pauseNow;
						if ((pSVar27 != null) && (uVar28 = (*(code *)pSVar27.invoke_impl)(pSVar27.method_code,pSVar27.method), (uVar28 & 1) != 0)) {
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 2;
							return true;
						}
		LAB_0280c708:
						if (__this_02 != null) goto LAB_0280c70c;
					}
					goto LAB_0280c124;
				}
			}
			else {
		LAB_0280c70c:
				if (__this_02.sightState == null) goto LAB_0280c124;
				sVar12 = System_Collections_Generic_List<sbyte>.get_Item(__this_02.sightState,this._i_5__22,  Method_System_Collections_Generic_List<sbyte>_get_Item__);
				if (((sVar12 == 0) || (this._tier_5__15 != 0)) && ((sVar12 != 2 || (this._tier_5__15 != 1)))) {
					this._scored_5__20 = this._scored_5__20 + 1;
					if (__this_02.sightDanger == null) goto LAB_0280c124;
					fVar40 = System_Collections_Generic_List<float>.get_Item(__this_02.sightDanger,this._i_5__22,  Method_System_Collections_Generic_List<float>_get_Item__);
					if (__this_02.candidates == null) goto LAB_0280c124;
					UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,this._i_5__22,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					pSVar36 = this.living;
					if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar41 = Wardraft_Match_SpawnSelector.Closest(UVar52,pSVar36);
					fVar49 = Wardraft_Match_SpawnSelector.ClosestReserved(__this_02,UVar52);
					in_d2 = 0;
					if (fVar49 * 1.5 <= fVar41) {
						fVar41 = fVar49 * 1.5;
					}
					fVar41 = fVar41 - fVar40 * this._dangerWeight_5__7;
					if (sVar12 == 0) {
						if (this._s_5__2 == null) goto LAB_0280c124;
						fVar41 = fVar41 + this._s_5__2.spawnHiddenBonus;
					}
					pSVar17 = __this_02.rng;
					if (pSVar17 == null) goto LAB_0280c124;
					dVar43 = (double)(*(pSVar17.klass.vtable)._8_NextDouble.methodPtr) (pSVar17,(pSVar17.klass.vtable)._8_NextDouble.method);
					in_d1 = 0;
					fVar41 = fVar41 + (float)dVar43 + (float)dVar43;
					if (this._bestScore_5__17 < fVar41) {
						this._bestScore_5__17 = fVar41;
						this._bestDanger_5__18 = fVar40;
						this._bestSeen_5__19 = sVar12 != 0;
						this._best_5__16 = this._i_5__22;
					}
				}
			}
			iVar14 = this._k_5__21 + 1;
			this._k_5__21 = iVar14;
		}
		uVar45 = this._best_5__16;
		if ((((uint)this._fromPool_5__5 & ~uVar45 >> 0x1f) == 0) || (iVar14 = this._recheck_5__13, this._recheck_5__13 = iVar14 + 1, 7 < iVar14)) {
		LAB_0280c964:
			if (-1 < (int)uVar45) {
				if (__this_02.candidates != null) {
					UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,uVar45,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					item_00.p.z = UVar52.z;
					fVar49 = UVar52.y;
					fVar40 = UVar52.x;
					fVar41 = Wardraft_Match_SpawnSelector.FaceAway(__this_02,UVar52,this.living);
					pMVar10 = Method_System_Collections_Generic_List<SpawnSelector_Reserved>_Add__;
					if ((this._s_5__2 != null) && (pSVar18 = __this_02.reserved, pSVar18 != null)) {
						fVar51 = this._s_5__2.spawnReserveSeconds;
						fVar42 = this.now;
						pWVar33 = pSVar18._items;
						pSVar18._version = pSVar18._version + 1;
						if (pWVar33 != null) {
							uVar45 = pSVar18._size;
							item_00.until = fVar42 + fVar51;
							if (uVar45 < (uint)pWVar33.Length) {
								pSVar18._size = uVar45 + 1;
								pWVar33[(int)uVar45].p.x = fVar40;
								pWVar33[(int)uVar45].p.y = fVar49;
								pWVar33[(int)uVar45].p.z = item_00.p.z;
								pWVar33[(int)uVar45].until = item_00.until;
							}
							else {
								item_00.p.x = (float)(int)UVar52._0_8_;
								item_00.p.y = (float)(int)((ulong)UVar52._0_8_ >> 0x20);
								System_Collections_Generic_List<SpawnSelector_Reserved>.AddWithResize(pSVar18,item_00, *(MethodInfo_367B5D8 **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
							}
							__this_02._LastDanger_k__BackingField = this._bestDanger_5__18;
							__this_02._LastSeen_k__BackingField = this._bestSeen_5__19;
							__this_02._LastTier_k__BackingField = this._tier_5__15;
							pSVar31 = this._steps_5__11;
							if (pSVar31 != null) {
								if ((uint)pSVar31.Length <= (uint)this._i_5__14) {
		LAB_0280cb54:
									ThrowIndexOutOfRangeException();
								}
								__this_02._LastStep_k__BackingField = pSVar31[this._i_5__14];
								goto LAB_0280cb08;
							}
						}
					}
				}
				goto LAB_0280c124;
			}
			iVar14 = this._i_5__14;
		}
		else {
			if (__this_02.candidates == null) goto LAB_0280c124;
			pWVar37 = __this_02.probe;
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,uVar45,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			if (__this_02.candidates == null) goto LAB_0280c124;
			UVar53 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,this._best_5__16,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			uVar28 = CONCAT44(uVar47,UVar53.z);
			if (pWVar37 == null) goto LAB_0280c124;
			pWVar20 = pWVar37.klass;
			uVar8._0_1_ = (pWVar20._2).rank;
			uVar8._1_1_ = (pWVar20._2).minimumAlignment;
			uVar32 = (ulong)uVar8;
			in_d2 = uVar28;
			if (uVar32 != 0) {
				piVar34 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
						pVVar16 = pWVar20.vtable + (*piVar34 + 1);
						goto LAB_0280c944;
					}
					uVar32 = uVar32 - 1;
					piVar34 = piVar34 + 4;
				} while (uVar32 != 0);
			}
			pVVar16 = (VirtualInvokeData *) func_0x025e35b8(UVar53.x,CONCAT44(uVar44,UVar53.y),pWVar37, Wardraft_Match_IMapProbe_TypeInfo,1);
		LAB_0280c944:
			uVar28 = (*pVVar16.methodPtr)(UVar52.x,uVar28,pWVar37,&uStack_c0,pVVar16.method);
			uVar45 = (uint)(in_d2 >> 0x20);
			if ((uVar28 & 1) != 0) {
				uVar45 = this._best_5__16;
				goto LAB_0280c964;
			}
			if (__this_02.candidates == null) goto LAB_0280c124;
			pSVar29 = __this_02.pool;
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,this._best_5__16,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			if (pSVar29 == null) goto LAB_0280c124;
			in_d2 = (ulong)uVar45 << 0x20;
			System_Collections_Generic_List<Vector3>.Remove(pSVar29,UVar52, Method_System_Collections_Generic_List<Vector3>_Remove__);
			if (__this_02.candidates == null) goto LAB_0280c124;
			System_Collections_Generic_List<Vector3>.RemoveAt(__this_02.candidates,this._best_5__16, Method_System_Collections_Generic_List<Vector3>_RemoveAt__);
			if (__this_02.sightState == null) goto LAB_0280c124;
			System_Collections_Generic_List<sbyte>.RemoveAt(__this_02.sightState,this._best_5__16, Method_System_Collections_Generic_List<sbyte>_RemoveAt__);
			if (__this_02.sightDanger == null) goto LAB_0280c124;
			System_Collections_Generic_List<float>.RemoveAt(__this_02.sightDanger,this._best_5__16, Method_System_Collections_Generic_List<float>_RemoveAt__);
			iVar14 = this._i_5__14 + -1;
			this._i_5__14 = iVar14;
			if (__this_02.candidates == null) goto LAB_0280c124;
			if (__this_02.candidates._size == 0) goto LAB_0280c128;
		}
		uVar45 = iVar14 + 1;
		this._i_5__14 = uVar45;
		goto LAB_0280c140;
		while( true ) {
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			pSVar36 = this.living;
			if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar41 = Wardraft_Match_SpawnSelector.Closest(UVar52,pSVar36);
			if (__this_02.candidates == null) break;
			UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			fVar49 = Wardraft_Match_SpawnSelector.ClosestReserved(__this_02,UVar52);
			if (fVar49 <= fVar41) {
				fVar41 = fVar49;
			}
			if (this._legacy_5__6 == false) {
				if (__this_02.candidates == null) break;
				UVar52 = System_Collections_Generic_List<Vector3>.get_Item(__this_02.candidates,iVar14,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				pSVar36 = this.living;
				pSVar3 = this.forwards;
				if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar41 = (float)NEON_fminnm(fVar41,0x42700000);
				fVar49 = Wardraft_Match_SpawnSelector.Danger(UVar52,pSVar36,pSVar3,null);
				fVar41 = fVar41 + fVar49 * -30.0;
			}
			pSVar29 = __this_02.candidates;
			iVar4 = iVar14;
			if (fVar41 <= fVar40) {
				iVar4 = iVar13;
				fVar41 = fVar40;
			}
			fVar40 = fVar41;
			iVar14 = iVar14 + 1;
			iVar13 = iVar4;
			if (pSVar29 == null) break;
		LAB_0280c46c:
			if (pSVar29._size <= iVar14) {
				UVar52 = System_Collections_Generic_List<Vector3>.get_Item(pSVar29,iVar13,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				item.p.z = UVar52.z;
				fVar49 = UVar52.y;
				fVar40 = UVar52.x;
				fVar41 = Wardraft_Match_SpawnSelector.FaceAway(__this_02,UVar52,this.living);
				pMVar10 = Method_System_Collections_Generic_List<SpawnSelector_Reserved>_Add__;
				if ((this._s_5__2 != null) && (pSVar18 = __this_02.reserved, pSVar18 != null)) {
					fVar42 = this._s_5__2.spawnReserveSeconds;
					item_00.p.z = this.now;
					pWVar33 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					if (pWVar33 != null) {
						uVar45 = pSVar18._size;
						item.until = item_00.p.z + fVar42;
						if (uVar45 < (uint)pWVar33.Length) {
							pSVar18._size = uVar45 + 1;
							pWVar33[(int)uVar45].p.x = fVar40;
							pWVar33[(int)uVar45].p.y = fVar49;
							pWVar33[(int)uVar45].p.z = item.p.z;
							pWVar33[(int)uVar45].until = item.until;
						}
						else {
							item.p.x = (float)(int)UVar52._0_8_;
							item.p.y = (float)(int)((ulong)UVar52._0_8_ >> 0x20);
							System_Collections_Generic_List<SpawnSelector_Reserved>.AddWithResize(pSVar18,item, *(MethodInfo_367B5D8 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
						}
						pSVar36 = this.living;
						pSVar3 = this.forwards;
						if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						item_00.p.z = Wardraft_Match_SpawnSelector.Danger(UVar52,pSVar36,pSVar3, 0x0);
						__this_02._LastDanger_k__BackingField = item_00.p.z;
						bVar11 = Wardraft_Match_SpawnSelector.SeenByAny(__this_02,UVar52,this.living);
						__this_02._LastSeen_k__BackingField = bVar11;
						item_00.p.z = item.p.z;
		LAB_0280cb08:
						pWVar19 = this.result;
						if (pWVar19 != null) {
							(pWVar19.spawn).x = fVar40;
							(pWVar19.spawn).y = fVar49;
							(pWVar19.spawn).z = item_00.p.z;
							pWVar19 = this.result;
							if (pWVar19 != null) {
								pWVar19.yaw = fVar41;
								pWVar19.ok = true;
								pWVar19.done = true;
								return false;
							}
						}
					}
				}
				break;
			}
		}
		LAB_0280c124:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_SpawnSelector_<PickSteps>d__47_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Match
public sealed class SpawnSelector // TypeDefIndex: 547
{
	// Fields
	private readonly List<SpawnSelector.Reserved> reserved; // 0x10
	private readonly List<Vector3> candidates; // 0x18
	private readonly IMapProbe probe; // 0x20
	private readonly Random rng; // 0x28
	private const int PoolSize = 480;
	private readonly List<Vector3> pool; // 0x30
	public const float ThreatRange = 70;
	public const float ViewHalfAngle = 60;
	public const float HiddenFactor = 0.2;
	public const float OffViewFactor = 0.35;
	public const float DangerWeight = 30;
	public const int ViewRelaxSteps = 3;
	public const int TopForSight = 32;
	public const float ThreatFloor = 0.4;
	public const int MaxSightEvals = 96;
	private static readonly int[] PassTier; // 0x0
	private static readonly int[] PassStep; // 0x8
	private static readonly int[] LegacyTier; // 0x10
	private static readonly int[] LegacyStep; // 0x18
	private readonly List<sbyte> sightState; // 0x38
	private readonly List<float> sightDanger; // 0x40
	private Comparison<int> byPreScore; // 0x48
	public const float HardMinSeparation = 8;
	public static bool LegacyScoring; // 0x20
	private readonly List<float> preScore; // 0x50
	private readonly List<int> order; // 0x58
	private readonly List<bool> seenScratch; // 0x60
	[CompilerGenerated]
	private float <LastDanger>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <LastSeen>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <LastTier>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <LastStep>k__BackingField; // 0x74

	// Properties
	public int PoolCount { get; }
	public float LastDanger { get; set; }
	public bool LastSeen { get; set; }
	public int LastTier { get; set; }
	public int LastStep { get; set; }

	// Methods

	public void .ctor(IMapProbe probe, int seed)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_SpawnSelector_Reserved__o *__this_00;
		System_Collections_Generic_List_SpawnSelector_Reserved__o **ppSVar4;
		Wardraft_Match_IMapProbe_o *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<SpawnSelector_Reserved>_TypeInfo,probe);
		System_Collections_Generic_List<SpawnSelector_Reserved>.ctor(__this_00,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>__ctor__);
		ppSVar4 = &this.reserved;
		*ppSVar4 = __this_00;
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

	public int ReservedCount(float now)
	{
		MethodInfo *extraout_x1;

		Wardraft_Match_SpawnSelector.Prune(this,now,method);
		if (this.reserved != null) {
			return this.reserved._size;
		}
		ThrowNullReferenceException();
	}

	private void Prune(float now)
	{
		System_Collections_Generic_List_SpawnSelector_Reserved__o *__this_00;
		int index;
		Wardraft_Match_SpawnSelector_Reserved_o WVar1;

		__this_00 = this.reserved;
		if (__this_00 != null) {
			index = __this_00._size + -1;
			if (index < 0) {
				return;
			}
			do {
				WVar1 = System_Collections_Generic_List<SpawnSelector_Reserved>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>_get_Item__);
				if (WVar1.until <= now) {
					if (this.reserved == null) break;
					System_Collections_Generic_List<SpawnSelector_Reserved>.RemoveAt(this.reserved,index,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>_RemoveAt__);
				}
				index = index + -1;
				if (index < 0) {
					return;
				}
				__this_00 = this.reserved;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public int get_PoolCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.pool != null) {
			return this.pool._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public void Warm(int probes)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		float fVar4;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o item;
		MethodInfo *pMVar5;
		int index;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		VirtualInvokeData *pVVar7;
		System_Random_o *pSVar8;
		Wardraft_Match_IMapProbe_c *pWVar9;
		ulong uVar10;
		UnityEngine_Vector3_array *pUVar11;
		int *piVar12;
		System_Collections_Generic_List_Vector3__o *__this_00;
		int iVar13;
		Wardraft_Match_IMapProbe_o *pWVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		double dVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o aUStack_e0 [2];
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		Wardraft_Maps_PlayableArea_o WStack_b0;

		fStack_b8 = 0.0;
		WStack_b0.center.z = 0.0;
		WStack_b0.size.x = 0.0;
		WStack_b0.center.x = 0.0;
		WStack_b0.center.y = 0.0;
		WStack_b0.ceiling = 0.0;
		WStack_b0.tolerance = 0.0;
		WStack_b0.size.y = 0.0;
		WStack_b0.groundY = 0.0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
		pWVar14 = this.probe;
		if (pWVar14 != null) {
			pWVar9 = pWVar14.klass;
			uVar1._0_1_ = (pWVar9._2).rank;
			uVar1._1_1_ = (pWVar9._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar12 = &((pWVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
						pVVar7 = pWVar9.vtable + *piVar12;
						goto LAB_028098d4;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pWVar14,Wardraft_Match_IMapProbe_TypeInfo,0);
		LAB_028098d4:
			(*pVVar7.methodPtr)(aUStack_e0,pWVar14,pVVar7.method);
			WStack_b0.center.z = aUStack_e0[0].z;
			WStack_b0.size.x = aUStack_e0[1].x;
			WStack_b0.center.x = aUStack_e0[0].x;
			WStack_b0.center.y = aUStack_e0[0].y;
			WStack_b0.ceiling = fStack_c8;
			WStack_b0.tolerance = fStack_c4;
			WStack_b0.size.y = aUStack_e0[1].y;
			WStack_b0.groundY = aUStack_e0[1].z;
			if (pWVar6 != null) {
				if (0 < probes) {
					fVar22 = pWVar6.spawnWallMargin;
					iVar13 = 0;
					do {
						fVar15 = Wardraft_Maps_PlayableArea.get_MinX(&WStack_b0);
						fVar16 = Wardraft_Maps_PlayableArea.get_MaxX(&WStack_b0);
						pSVar8 = this.rng;
						if (pSVar8 == null) goto LAB_02809b14;
						dVar20 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
						fVar17 = (float)dVar20;
						fVar21 = fVar17;
						if (1.0 < fVar17) {
							fVar21 = 1.0;
						}
						if (fVar17 < 0.0) {
							fVar21 = 0.0;
						}
						fVar17 = Wardraft_Maps_PlayableArea.get_MinZ(&WStack_b0);
						fVar18 = Wardraft_Maps_PlayableArea.get_MaxZ(&WStack_b0);
						pSVar8 = this.rng;
						if (pSVar8 == null) goto LAB_02809b14;
						dVar20 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
						pWVar14 = this.probe;
						fVar19 = (float)dVar20;
						fVar4 = fVar19;
						if (1.0 < fVar19) {
							fVar4 = 1.0;
						}
						if (fVar19 < 0.0) {
							fVar4 = 0.0;
						}
						if (pWVar14 == null) goto LAB_02809b14;
						pWVar9 = pWVar14.klass;
						uVar2._0_1_ = (pWVar9._2).rank;
						uVar2._1_1_ = (pWVar9._2).minimumAlignment;
						uVar10 = (ulong)uVar2;
						if (uVar10 != 0) {
							piVar12 = &((pWVar9._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
									pVVar7 = pWVar9.vtable + (*piVar12 + 1);
									goto LAB_028099fc;
								}
								uVar10 = uVar10 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar10 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pWVar14,Wardraft_Match_IMapProbe_TypeInfo,1);
		LAB_028099fc:
						uVar10 = (*pVVar7.methodPtr) (fVar22 + fVar15 + ((fVar16 - fVar22) - (fVar22 + fVar15)) * fVar21, fVar22 + fVar17 + ((fVar18 - fVar22) - (fVar22 + fVar17)) * fVar4, pWVar14,&fStack_c0,pVVar7.method);
						pMVar5 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if ((uVar10 & 1) != 0) {
							__this_00 = this.pool;
							if (__this_00 == null) goto LAB_02809b14;
							uVar3 = __this_00._size;
							if ((int)uVar3 < 0x1e0) {
								item.y = fStack_bc;
								item.x = fStack_c0;
								item.z = fStack_b8;
								pUVar11 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar11 == null) goto LAB_02809b14;
								if (uVar3 < (uint)pUVar11.Length) {
									__this_00._size = uVar3 + 1;
									pUVar11[(int)uVar3].x = fStack_c0;
									pUVar11[(int)uVar3].y = fStack_bc;
									pUVar11[(int)uVar3].z = fStack_b8;
								}
								else {
									System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
								}
							}
							else {
								pSVar8 = this.rng;
								if (pSVar8 == null) goto LAB_02809b14;
								index = (*(pSVar8.klass.vtable)._7_Next.methodPtr) (pSVar8,0x1e0,(pSVar8.klass.vtable)._7_Next.method);
								value.y = fStack_bc;
								value.x = fStack_c0;
								value.z = fStack_b8;
								System_Collections_Generic_List<Vector3>.set_Item(__this_00,index,value,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							}
						}
						iVar13 = iVar13 + 1;
					} while (iVar13 != probes);
				}
				return;
			}
		}
		LAB_02809b14:
		ThrowNullReferenceException();
	}

	public bool Pick(IList<Vector3> living, float now, out Vector3 spawn, out float yaw)
	{
		ushort uVar1;
		float fVar2;
		float fVar3;
		Wardraft_Match_SpawnSelector_PickResult_o *__this_00;
		System_Collections_IEnumerator_o *pSVar4;
		VirtualInvokeData *pVVar5;
		MethodInfo *in_x5;
		System_Collections_IEnumerator_c *pSVar6;
		ulong uVar7;
		int *piVar8;

		__this_00 =  func_0x02600c80(Wardraft_Match_SpawnSelector_PickResult_TypeInfo);
		Wardraft_Match_SpawnSelector_PickResult.ctor(__this_00);
		pSVar4 = Wardraft_Match_SpawnSelector.PickSteps(this,living,0x0,now, 0x0,__this_00,in_x5);
		if (pSVar4 != null) {
			do {
				pSVar6 = pSVar4.klass;
				uVar1._0_1_ = (pSVar6._2).rank;
				uVar1._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar1;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
							pVVar5 = pSVar6.vtable + *piVar8;
							goto LAB_02809c14;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02809c14:
				uVar7 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			} while ((uVar7 & 1) != 0);
			if (__this_00 != null) {
				fVar2 = (__this_00.spawn).x;
				fVar3 = (__this_00.spawn).y;
				spawn.z = (__this_00.spawn).z;
				spawn.x = fVar2;
				spawn.y = fVar3;
				*yaw = __this_00.yaw;
				return __this_00.ok;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public float get_LastDanger()
	{
		return this._LastDanger_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastDanger(float value)
	{
		this._LastDanger_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_LastSeen()
	{
		return this._LastSeen_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastSeen(bool value)
	{
		this._LastSeen_k__BackingField = value;
		return;
	}

	public static float Threat(Vector3 eye, Vector3 forward, Vector3 spot, bool seen)
	{
		bool bVar1;
		Wardraft_Match_SpawnSelector_c *method_00;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar4 = spot.x - eye.x;
		fVar3 = spot.z - eye.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = 0.0;
		fVar3 = SQRT(fVar3 * fVar3 + fVar4 * fVar4 + 0.0);
		if (fVar3 < 70.0) {
			fVar4 = 1.0;
			if (!seen) {
				fVar4 = 0.2;
			}
			method_00 = Wardraft_Match_SpawnSelector_TypeInfo;
			if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_SpawnSelector.InView(eye,forward,spot,method_00);
			fVar2 = 1.0;
			if (!bVar1) {
				fVar2 = 0.35;
			}
			fVar2 = fVar4 * ((fVar3 / -70.0 + 1.0) * 0.6 + 0.4) * fVar2;
		}
		return fVar2;
	}

	public static bool InView(Vector3 eye, Vector3 forward, Vector3 spot)
	{
		double dVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar3 = forward.z;
		fVar2 = forward.x;
		fVar4 = fVar3 * fVar3 + fVar2 * fVar2 + 0.0;
		if (0.0001 < fVar4) {
			fVar6 = spot.x - eye.x;
			fVar5 = spot.z - eye.z;
			fVar7 = fVar5 * fVar5 + fVar6 * fVar6 + 0.0;
			if (1e-06 < fVar7) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar4 = SQRT(fVar4 * fVar7);
				if (1e-15 <= fVar4) {
					fVar4 = (fVar3 * fVar5 + fVar2 * fVar6 + 0.0) / fVar4;
					if (fVar4 < -1.0) {
						fVar4 = -1.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar1 = (double)FUN_05699c10((double)fVar4);
					return (float)dVar1 * 57.29578 <= 60.0;
				}
			}
		}
		return true;
	}

	public bool Pick(IList<Vector3> living, IList<Vector3> forwards, float now, out Vector3 spawn, out float yaw)
	{
		ushort uVar1;
		float fVar2;
		float fVar3;
		Wardraft_Match_SpawnSelector_PickResult_o *__this_00;
		System_Collections_IEnumerator_o *pSVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_IEnumerator_c *pSVar6;
		ulong uVar7;
		int *piVar8;

		__this_00 =  func_0x02600c80(Wardraft_Match_SpawnSelector_PickResult_TypeInfo);
		Wardraft_Match_SpawnSelector_PickResult.ctor(__this_00);
		pSVar4 = Wardraft_Match_SpawnSelector.PickSteps(this,living,forwards,now,0x0,__this_00,method);
		if (pSVar4 != null) {
			do {
				pSVar6 = pSVar4.klass;
				uVar1._0_1_ = (pSVar6._2).rank;
				uVar1._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar1;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
							pVVar5 = pSVar6.vtable + *piVar8;
							goto LAB_02809c14;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02809c14:
				uVar7 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			} while ((uVar7 & 1) != 0);
			if (__this_00 != null) {
				fVar2 = (__this_00.spawn).x;
				fVar3 = (__this_00.spawn).y;
				spawn.z = (__this_00.spawn).z;
				spawn.x = fVar2;
				spawn.y = fVar3;
				*yaw = __this_00.yaw;
				return __this_00.ok;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SpawnSelector.<PickSteps>d__47))]
	public IEnumerator PickSteps(IList<Vector3> living, IList<Vector3> forwards, float now, Func<bool> pauseNow, SpawnSelector.PickResult result)
	{
		Wardraft_Match_SpawnSelector__PickSteps_d__47_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Match_SpawnSelector_<PickSteps>d__47_TypeInfo);
		Wardraft_Match_SpawnSelector_<PickSteps>d__47.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.living = living;
			func_0x026009b8(&__this_00.living,living);
			__this_00.forwards = forwards;
			func_0x026009b8(&__this_00.forwards,forwards);
			__this_00.now = now;
			__this_00.pauseNow = pauseNow;
			func_0x026009b8(&__this_00.pauseNow,pauseNow);
			__this_00.result = result;
			func_0x026009b8(&__this_00.result,result);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_LastTier()
	{
		return this._LastTier_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastTier(int value)
	{
		this._LastTier_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LastStep()
	{
		return this._LastStep_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastStep(int value)
	{
		this._LastStep_k__BackingField = value;
		return;
	}

	private void EvalSight(int i, IList<Vector3> living, IList<Vector3> forwards)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		UnityEngine_Vector3_o spot;
		bool bVar6;
		int iVar7;
		VirtualInvokeData *pVVar8;
		System_Collections_Generic_List_bool__o *pSVar9;
		Wardraft_Match_SpawnSelector_c *method_00;
		sbyte value;
		MethodInfo *pMVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		System_Collections_Generic_IList_Vector3__c *pSVar12;
		System_Single_array *pSVar13;
		ulong uVar14;
		ulong uVar15;
		ulong uVar16;
		int *piVar17;
		System_Collections_Generic_List_float__o *pSVar18;
		int index;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar23;
		float fVar24;
		ulong uVar25;
		UnityEngine_Vector3_o spawn;
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o forward;
		ulong uVar22;

		if (this.candidates == null) goto LAB_0280a584;
		pMVar10 = Method_System_Collections_Generic_List<Vector3>_get_Item__;
		spawn = System_Collections_Generic_List<Vector3>.get_Item(this.candidates,i,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
		bVar6 = Wardraft_Match_SpawnSelector.Sight(this,spawn,living,pMVar10);
		if (bVar6) {
			if (living != null) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar11.upVector).y;
				index = 0;
				fVar24 = spawn.x + (pUVar11.upVector).x * 1.5;
				fVar21 = (pUVar11.upVector).z * 1.5;
				uVar22 = (ulong)(uint)fVar21;
				fVar21 = spawn.z + fVar21;
				do {
					pSVar12 = living.klass;
					uVar1._0_1_ = (pSVar12._2).rank;
					uVar1._1_1_ = (pSVar12._2).minimumAlignment;
					uVar14 = (ulong)uVar1;
					if (uVar14 != 0) {
						piVar17 = &((pSVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
								pVVar8 = pSVar12.vtable + *piVar17;
								goto LAB_0280a210;
							}
							uVar14 = uVar14 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar14 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280a210:
					iVar7 = (*pVVar8.methodPtr)(living,pVVar8.method);
					if (iVar7 <= index) {
		LAB_0280a4c8:
						value = 1;
						goto LAB_0280a4d4;
					}
					pSVar9 = this.seenScratch;
					if (pSVar9 == null) break;
					if (pSVar9._size <= index) goto LAB_0280a4c8;
					bVar6 = System_Collections_Generic_List<bool>.get_Item(pSVar9,index,  Method_System_Collections_Generic_List<bool>_get_Item__);
					if (bVar6) {
						pSVar12 = living.klass;
						uVar2._0_1_ = (pSVar12._2).rank;
						uVar2._1_1_ = (pSVar12._2).minimumAlignment;
						uVar14 = (ulong)uVar2;
						if (uVar14 != 0) {
							piVar17 = &((pSVar12._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
									pVVar8 = pSVar12.vtable + *piVar17;
									uVar14 = uVar22;
									goto LAB_0280a294;
								}
								uVar14 = uVar14 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar14 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
						uVar14 = uVar22;
		LAB_0280a294:
						fVar19 = (float)(*pVVar8.methodPtr)(living,index,pVVar8.method);
						uVar22 = uVar14;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar19 = fVar24 - fVar19;
						fVar20 = fVar21 - (float)uVar14;
						uVar14 = 0x428c0000;
						if (SQRT(fVar20 * fVar20 + fVar19 * fVar19 + 0.0) < 70.0) {
							if (forwards == null) {
		LAB_0280a3a0:
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar19 = (pUVar11.zeroVector).x;
								uVar15 = (ulong)(uint)(pUVar11.zeroVector).y;
								uVar25 = (ulong)(uint)(pUVar11.zeroVector).z;
							}
							else {
								pSVar12 = forwards.klass;
								uVar3._0_1_ = (pSVar12._2).rank;
								uVar3._1_1_ = (pSVar12._2).minimumAlignment;
								uVar15 = (ulong)uVar3;
								if (uVar15 != 0) {
									piVar17 = &((pSVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
											pVVar8 = pSVar12.vtable + *piVar17;
											goto LAB_0280a34c;
										}
										uVar15 = uVar15 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar15 != 0);
								}
								pVVar8 = (VirtualInvokeData *) func_0x025e35b8(forwards, System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280a34c:
								iVar7 = (*pVVar8.methodPtr)(forwards,pVVar8.method);
								if (iVar7 <= index) goto LAB_0280a3a0;
								pSVar12 = forwards.klass;
								uVar4._0_1_ = (pSVar12._2).rank;
								uVar4._1_1_ = (pSVar12._2).minimumAlignment;
								uVar15 = (ulong)uVar4;
								if (uVar15 != 0) {
									piVar17 = &((pSVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
											pVVar8 = pSVar12.vtable + *piVar17;
											goto LAB_0280a3ec;
										}
										uVar15 = uVar15 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar15 != 0);
								}
								pVVar8 = (VirtualInvokeData *) func_0x025e35b8(forwards,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280a3ec:
								fVar19 = (float)(*pVVar8.methodPtr)(forwards,index,pVVar8.method);
								uVar15 = uVar14;
								uVar25 = uVar22;
							}
							pSVar12 = living.klass;
							uVar5._0_1_ = (pSVar12._2).rank;
							uVar5._1_1_ = (pSVar12._2).minimumAlignment;
							uVar16 = (ulong)uVar5;
							if (uVar16 != 0) {
								piVar17 = &((pSVar12._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
										pVVar8 = pSVar12.vtable + *piVar17;
										goto LAB_0280a454;
									}
									uVar16 = uVar16 - 1;
									piVar17 = piVar17 + 4;
								} while (uVar16 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280a454:
							eye.x = (*pVVar8.methodPtr)(living,index,pVVar8.method);
							method_00 = Wardraft_Match_SpawnSelector_TypeInfo;
							if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							spot.y = spawn.y + fVar23 * 1.5;
							spot.x = fVar24;
							spot.z = fVar21;
							eye.y = (undefined4)uVar14;
							eye.z = (float)uVar22;
							uVar22 = uVar22 & 0xffffffff;
							forward.y = (undefined4)uVar15;
							forward.x = fVar19;
							forward.z = (float)uVar25;
							bVar6 = Wardraft_Match_SpawnSelector.InView(eye,forward,spot,method_00);
							if (bVar6) goto LAB_0280a574;
						}
					}
					index = index + 1;
				} while( true );
			}
			goto LAB_0280a584;
		}
		value = 0;
		LAB_0280a4d4:
		if (this.sightState != null) {
			pMVar10 = Method_System_Collections_Generic_List<sbyte>_set_Item__;
			System_Collections_Generic_List<sbyte>.set_Item(this.sightState,i,value, Method_System_Collections_Generic_List<sbyte>_set_Item__);
			pSVar18 = this.sightDanger;
			pSVar9 = this.seenScratch;
			if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar21 = Wardraft_Match_SpawnSelector.Danger(spawn,living,forwards,pSVar9,pMVar10);
			if (pSVar18 != null) {
				if ((uint)pSVar18._size <= (uint)i) {
					FUN_04b71db8(0,i,Method_System_Collections_Generic_List<float>_set_Item__);
				}
				pSVar13 = pSVar18._items;
				if (pSVar13 != null) {
					if ((uint)i < (uint)pSVar13.Length) {
						pSVar13[i] = fVar21;
						pSVar18._version = pSVar18._version + 1;
						return;
					}
					ThrowIndexOutOfRangeException();
				}
				ThrowNullReferenceException();
			}
		}
		LAB_0280a584:
		ThrowNullReferenceException();
		LAB_0280a574:
		value = 2;
		goto LAB_0280a4d4;
	}

	public void Unreserve(Vector3 p)
	{
		int iVar1;
		uint index;
		System_Collections_Generic_List_SpawnSelector_Reserved__o *pSVar2;
		uint uVar3;
		uint sourceIndex;
		float fVar4;
		float fVar5;
		float fVar6;
		Wardraft_Match_SpawnSelector_Reserved_o WVar7;

		if (this.reserved != null) {
			index = this.reserved._size;
			do {
				sourceIndex = index;
				index = sourceIndex - 1;
				if ((int)index < 0) {
					return;
				}
				if (this.reserved == null) goto LAB_0280add8;
				WVar7 = System_Collections_Generic_List<SpawnSelector_Reserved>.get_Item(this.reserved,index,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>_get_Item__);
				fVar4 = WVar7.p.x - p.x;
				fVar5 = WVar7.p.y - p.y;
				fVar6 = WVar7.p.z - p.z;
			} while (0.01 <= fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
			pSVar2 = this.reserved;
			if (pSVar2 != null) {
				uVar3 = pSVar2._size;
				if (uVar3 <= index) {
					FUN_04b71db8(0,index, Method_System_Collections_Generic_List<SpawnSelector_Reserved>_RemoveAt__);
					uVar3 = pSVar2._size;
				}
				iVar1 = uVar3 - 1;
				pSVar2._size = iVar1;
				if (iVar1 - index != 0 && (int)index <= iVar1) {
					System_Array.Copy(pSVar2._items,sourceIndex, pSVar2._items,index,iVar1 - index);
				}
				pSVar2._version = pSVar2._version + 1;
				return;
			}
		}
		LAB_0280add8:
		ThrowNullReferenceException();
	}

	private bool Sight(Vector3 spawn, IList<Vector3> living)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		MethodInfo *pMVar5;
		byte bVar6;
		int iVar7;
		VirtualInvokeData *pVVar8;
		System_Collections_Generic_List_bool__o *pSVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		System_Collections_Generic_IList_Vector3__c *pSVar11;
		Wardraft_Match_IMapProbe_c *pWVar12;
		ulong uVar13;
		System_Boolean_array *pSVar14;
		int *piVar15;
		int iVar16;
		Wardraft_Match_IMapProbe_o *pWVar17;
		byte bVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		float fVar23;
		ulong uVar22;
		ulong uVar24;

		pSVar9 = this.seenScratch;
		if (pSVar9 != null) {
			pSVar9._size = 0;
			pSVar9._version = pSVar9._version + 1;
			if (living == null) {
				bVar18 = 0;
		LAB_0280a858:
				return (bool)(bVar18 & 1);
			}
			iVar16 = 0;
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar19 = (pUVar10.upVector).x;
			bVar18 = 0;
			fVar21 = (pUVar10.upVector).y * 1.5;
			uVar22 = (ulong)(uint)fVar21;
			fVar23 = (pUVar10.upVector).z * 1.5;
			uVar24 = (ulong)(uint)fVar23;
			do {
				pSVar11 = living.klass;
				uVar1._0_1_ = (pSVar11._2).rank;
				uVar1._1_1_ = (pSVar11._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar15 = &((pSVar11._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
							pVVar8 = pSVar11.vtable + *piVar15;
							goto LAB_0280a6ec;
						}
						uVar13 = uVar13 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar13 != 0);
				}
				pVVar8 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280a6ec:
				iVar7 = (*pVVar8.methodPtr)(living,pVVar8.method);
				if (iVar7 <= iVar16) goto LAB_0280a858;
				pSVar11 = living.klass;
				pWVar17 = this.probe;
				uVar2._0_1_ = (pSVar11._2).rank;
				uVar2._1_1_ = (pSVar11._2).minimumAlignment;
				uVar13 = (ulong)uVar2;
				if (uVar13 != 0) {
					piVar15 = &((pSVar11._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar8 = pSVar11.vtable + *piVar15;
							goto LAB_0280a750;
						}
						uVar13 = uVar13 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar13 != 0);
				}
				pVVar8 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280a750:
				uVar20 = (*pVVar8.methodPtr)(living,iVar16,pVVar8.method);
				if (pWVar17 == null) break;
				pWVar12 = pWVar17.klass;
				uVar3._0_1_ = (pWVar12._2).rank;
				uVar3._1_1_ = (pWVar12._2).minimumAlignment;
				uVar13 = (ulong)uVar3;
				if (uVar13 != 0) {
					piVar15 = &((pWVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
							pVVar8 = pWVar12.vtable + (*piVar15 + 2);
							goto LAB_0280a7c0;
						}
						uVar13 = uVar13 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar13 != 0);
				}
				pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pWVar17,Wardraft_Match_IMapProbe_TypeInfo,2);
		LAB_0280a7c0:
				bVar6 = (*pVVar8.methodPtr) (uVar20,uVar22,uVar24,spawn.x + fVar19 * 1.5,spawn.y + fVar21, spawn.z + fVar23,pWVar17,pVVar8.method);
				pMVar5 = Method_System_Collections_Generic_List<bool>_Add__;
				pSVar9 = this.seenScratch;
				if (pSVar9 == null) break;
				pSVar14 = pSVar9._items;
				pSVar9._version = pSVar9._version + 1;
				if (pSVar14 == null) break;
				uVar4 = pSVar9._size;
				if (uVar4 < (uint)pSVar14.Length) {
					pSVar9._size = uVar4 + 1;
					pSVar14[(int)uVar4] = (bool)(bVar6 & 1);
				}
				else {
					System_Collections_Generic_List<bool>.AddWithResize(pSVar9,(bool)(bVar6 & 1), *(MethodInfo_34B802C **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
				bVar18 = bVar18 | bVar6;
				iVar16 = iVar16 + 1;
			} while( true );
		}
		ThrowNullReferenceException();
	}

	private static float Danger(Vector3 spawn, IList<Vector3> living, IList<Vector3> forwards, List<bool> seen)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		UnityEngine_Vector3_o spot;
		bool seen_00;
		int iVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Collections_Generic_IList_Vector3__c *pSVar9;
		ulong uVar10;
		ulong uVar11;
		ulong uVar12;
		int *piVar13;
		int index;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar20;
		float fVar21;
		ulong uVar22;
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o forward;
		ulong uVar19;

		if (living == null) {
			return 0.0;
		}
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		index = 0;
		fVar16 = (pUVar8.upVector).y * 1.5;
		uVar11 = (ulong)(uint)fVar16;
		fVar18 = (pUVar8.upVector).z * 1.5;
		uVar19 = (ulong)(uint)fVar18;
		fVar20 = spawn.x + (pUVar8.upVector).x * 1.5;
		fVar18 = spawn.z + fVar18;
		fVar21 = 0.0;
		do {
			pSVar9 = living.klass;
			uVar1._0_1_ = (pSVar9._2).rank;
			uVar1._1_1_ = (pSVar9._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar13 = &((pSVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
						pVVar7 = pSVar9.vtable + *piVar13;
						goto LAB_0280a9ec;
					}
					uVar10 = uVar10 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar10 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280a9ec:
			iVar6 = (*pVVar7.methodPtr)(living,pVVar7.method);
			if (iVar6 <= index) {
				return fVar21;
			}
			if (forwards == null) {
		LAB_0280aaa4:
				fVar17 = (float)uVar19;
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar8.zeroVector).x;
				uVar10 = (ulong)(uint)(pUVar8.zeroVector).y;
				uVar22 = (ulong)(uint)(pUVar8.zeroVector).z;
				if (seen == null) goto LAB_0280ab34;
		LAB_0280ab08:
				fVar17 = (float)uVar19;
				if (seen._size <= index) goto LAB_0280ab34;
				seen_00 = System_Collections_Generic_List<bool>.get_Item(seen,index,  Method_System_Collections_Generic_List<bool>_get_Item__);
			}
			else {
				pSVar9 = forwards.klass;
				uVar2._0_1_ = (pSVar9._2).rank;
				uVar2._1_1_ = (pSVar9._2).minimumAlignment;
				uVar10 = (ulong)uVar2;
				if (uVar10 != 0) {
					piVar13 = &((pSVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
							pVVar7 = pSVar9.vtable + *piVar13;
							goto LAB_0280aa50;
						}
						uVar10 = uVar10 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar10 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(forwards,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280aa50:
				iVar6 = (*pVVar7.methodPtr)(forwards,pVVar7.method);
				if (iVar6 <= index) goto LAB_0280aaa4;
				pSVar9 = forwards.klass;
				uVar3._0_1_ = (pSVar9._2).rank;
				uVar3._1_1_ = (pSVar9._2).minimumAlignment;
				uVar10 = (ulong)uVar3;
				if (uVar10 != 0) {
					piVar13 = &((pSVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar7 = pSVar9.vtable + *piVar13;
							goto LAB_0280aae8;
						}
						uVar10 = uVar10 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar10 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(forwards,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280aae8:
				fVar14 = (float)(*pVVar7.methodPtr)(forwards,index,pVVar7.method);
				fVar17 = (float)uVar19;
				uVar10 = uVar11;
				uVar22 = uVar19;
				if (seen != null) goto LAB_0280ab08;
		LAB_0280ab34:
				pSVar9 = living.klass;
				uVar4._0_1_ = (pSVar9._2).rank;
				uVar4._1_1_ = (pSVar9._2).minimumAlignment;
				uVar11 = (ulong)uVar4;
				if (uVar11 != 0) {
					piVar13 = &((pSVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar7 = pSVar9.vtable + *piVar13;
							goto LAB_0280ab80;
						}
						uVar11 = uVar11 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar11 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280ab80:
				fVar15 = (float)(*pVVar7.methodPtr)(living,index,pVVar7.method);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = fVar18 - fVar17;
				uVar19 = 0;
				fVar15 = fVar20 - fVar15;
				uVar11 = 0x420c0000;
				seen_00 = SQRT(fVar17 * fVar17 + fVar15 * fVar15 + 0.0) < 35.0;
			}
			pSVar9 = living.klass;
			uVar5._0_1_ = (pSVar9._2).rank;
			uVar5._1_1_ = (pSVar9._2).minimumAlignment;
			uVar12 = (ulong)uVar5;
			if (uVar12 != 0) {
				piVar13 = &((pSVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						pVVar7 = pSVar9.vtable + *piVar13;
						goto LAB_0280ac40;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280ac40:
			eye.x = (*pVVar7.methodPtr)(living,index,pVVar7.method);
			method_00 = extraout_x1;
			if ((Wardraft_Match_SpawnSelector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			spot.y = spawn.y + fVar16;
			spot.x = fVar20;
			spot.z = fVar18;
			eye.y = (undefined4)uVar11;
			eye.z = (float)uVar19;
			uVar19 = uVar19 & 0xffffffff;
			uVar11 = uVar11 & 0xffffffff;
			forward.y = (undefined4)uVar10;
			forward.x = fVar14;
			forward.z = (float)uVar22;
			fVar14 = Wardraft_Match_SpawnSelector.Threat(eye,forward,spot,seen_00,method_00);
			fVar21 = fVar21 + fVar14;
			index = index + 1;
		} while( true );
	}

	private static float Closest(Vector3 p, IList<Vector3> list)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		float fVar6;
		System_Collections_Generic_IList_Vector3__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		fVar12 = p.z;
		fVar13 = fVar12;
		if (list == null) {
			return 3.4028235e+38;
		}
		iVar10 = 0;
		fVar6 = 3.4028235e+38;
		do {
			pSVar7 = list.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_0280ae94;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(list,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280ae94:
			iVar4 = (*pVVar5.methodPtr)(list,pVVar5.method);
			if (iVar4 <= iVar10) {
				return fVar6;
			}
			pSVar7 = list.klass;
			uVar2._0_1_ = (pSVar7._2).rank;
			uVar2._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar2;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_0280aef4;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(list,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280aef4:
			fVar11 = (float)(*pVVar5.methodPtr)(list,iVar10,pVVar5.method);
			pSVar7 = list.klass;
			uVar3._0_1_ = (pSVar7._2).rank;
			uVar3._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar3;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_0280af54;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(list,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280af54:
			fVar11 = p.x - fVar11;
			(*pVVar5.methodPtr)(list,iVar10,pVVar5.method);
			fVar11 = SQRT(fVar11 * fVar11 + (fVar12 - fVar13) * (fVar12 - fVar13));
			if (fVar11 <= fVar6) {
				fVar6 = fVar11;
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}

	private float ClosestReserved(Vector3 p)
	{
		System_Collections_Generic_List_SpawnSelector_Reserved__o *__this_00;
		float fVar1;
		int index;
		float fVar2;
		float fVar3;
		Wardraft_Match_SpawnSelector_Reserved_o WVar4;

		__this_00 = this.reserved;
		if (__this_00 != null) {
			index = 0;
			fVar1 = 3.4028235e+38;
			do {
				if (__this_00._size <= index) {
					return fVar1;
				}
				WVar4 = System_Collections_Generic_List<SpawnSelector_Reserved>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>_get_Item__);
				if (this.reserved == null) break;
				fVar3 = p.x - WVar4.p.x;
				WVar4 = System_Collections_Generic_List<SpawnSelector_Reserved>.get_Item(this.reserved,index,  Method_System_Collections_Generic_List<SpawnSelector_Reserved>_get_Item__);
				fVar2 = p.z - WVar4.p.z;
				__this_00 = this.reserved;
				fVar2 = SQRT(fVar3 * fVar3 + fVar2 * fVar2);
				if (fVar2 <= fVar1) {
					fVar1 = fVar2;
				}
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private bool SeenByAny(Vector3 spawn, IList<Vector3> living)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		System_Collections_Generic_IList_Vector3__c *pSVar7;
		Wardraft_Match_IMapProbe_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		int iVar11;
		bool bVar12;
		Wardraft_Match_IMapProbe_o *pWVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar18;
		ulong uVar17;
		ulong uVar19;

		if (living == null) {
		LAB_0280b2bc:
			bVar12 = false;
		}
		else {
			iVar11 = 0;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = (pUVar6.upVector).x;
			fVar16 = (pUVar6.upVector).y * 1.5;
			uVar17 = (ulong)(uint)fVar16;
			fVar18 = (pUVar6.upVector).z * 1.5;
			uVar19 = (ulong)(uint)fVar18;
			do {
				pSVar7 = living.klass;
				uVar1._0_1_ = (pSVar7._2).rank;
				uVar1._1_1_ = (pSVar7._2).minimumAlignment;
				uVar9 = (ulong)uVar1;
				if (uVar9 != 0) {
					piVar10 = &((pSVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
							pVVar5 = pSVar7.vtable + *piVar10;
							goto LAB_0280b1b4;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_0280b1b4:
				iVar4 = (*pVVar5.methodPtr)(living,pVVar5.method);
				bVar12 = iVar11 < iVar4;
				if (iVar4 <= iVar11) goto LAB_0280b2bc;
				pSVar7 = living.klass;
				pWVar13 = this.probe;
				uVar2._0_1_ = (pSVar7._2).rank;
				uVar2._1_1_ = (pSVar7._2).minimumAlignment;
				uVar9 = (ulong)uVar2;
				if (uVar9 != 0) {
					piVar10 = &((pSVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar5 = pSVar7.vtable + *piVar10;
							goto LAB_0280b21c;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(living,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_0280b21c:
				uVar15 = (*pVVar5.methodPtr)(living,iVar11,pVVar5.method);
				pWVar8 = pWVar13.klass;
				uVar3._0_1_ = (pWVar8._2).rank;
				uVar3._1_1_ = (pWVar8._2).minimumAlignment;
				uVar9 = (ulong)uVar3;
				if (uVar9 != 0) {
					piVar10 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
							pVVar5 = pWVar8.vtable + (*piVar10 + 2);
							goto LAB_0280b28c;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pWVar13,Wardraft_Match_IMapProbe_TypeInfo,2);
		LAB_0280b28c:
				uVar9 = (*pVVar5.methodPtr) (uVar15,uVar17,uVar19,spawn.x + fVar14 * 1.5,spawn.y + fVar16, spawn.z + fVar18,pWVar13,pVVar5.method);
				iVar11 = iVar11 + 1;
			} while ((uVar9 & 1) == 0);
		}
		return bVar12;
	}

	private float FaceAway(Vector3 spawn, IList<Vector3> living)
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		Wardraft_Match_IMapProbe_c *pWVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Match_IMapProbe_o *pWVar6;
		float fVar7;
		undefined1 auVar8 [16];
		float afStack_50 [2];
		float fStack_48;

		auVar8._8_8_ = living;
		auVar8._0_8_ = this;
		pWVar6 = this.probe;
		if (pWVar6 == null) {
			ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
		}
		pWVar3 = pWVar6.klass;
		uVar1._0_1_ = (pWVar3._2).rank;
		uVar1._1_1_ = (pWVar3._2).minimumAlignment;
		uVar4 = (ulong)uVar1;
		if (uVar4 != 0) {
			piVar5 = &((pWVar3._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == Wardraft_Match_IMapProbe_TypeInfo) {
					pVVar2 = pWVar3.vtable + *piVar5;
					goto LAB_0280b384;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		pVVar2 = (VirtualInvokeData *)func_0x025e35b8(pWVar6,Wardraft_Match_IMapProbe_TypeInfo,0);
		LAB_0280b384:
		(*pVVar2.methodPtr)(afStack_50,pWVar6,pVVar2.method);
		afStack_50[0] = afStack_50[0] - spawn.x;
		fStack_48 = fStack_48 - spawn.z;
		if (afStack_50[0] * afStack_50[0] + 0.0 + fStack_48 * fStack_48 < 0.01) {
			afStack_50[0] = (UnityEngine_Vector3.forwardVector).x;
			fStack_48 = (UnityEngine_Vector3.forwardVector).z;
		}
		fVar7 = (float)func_0x05699b90(afStack_50[0],fStack_48);
		return fVar7 * 57.29578;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *array;
		Wardraft_Match_SpawnSelector_StaticFields *pWVar4;

		array = func_0x02600adc(int___TypeInfo,0xc);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_83303743E2A887EA2453570679D505AE48F27AEF93A896D67F52FEB31D362B57);
		Wardraft_Match_SpawnSelector.PassTier = array;
		pWVar4 = Wardraft_Match_SpawnSelector_TypeInfo.static_fields;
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
	private int <PickSteps>b__47_0(int x, int y)
	{
		int iVar1;
		float __this_00;
		float in_s1;
		float fStack_24;

		if (this.preScore != null) {
			fStack_24 = System_Collections_Generic_List<float>.get_Item(this.preScore,y,  Method_System_Collections_Generic_List<float>_get_Item__);
			if (this.preScore != null) {
				__this_00 = System_Collections_Generic_List<float>.get_Item(this.preScore,x,  Method_System_Collections_Generic_List<float>_get_Item__);
				iVar1 = System_Single.CompareTo(__this_00,in_s1,&fStack_24);
				return iVar1;
			}
		}
		ThrowNullReferenceException();
	}
}

