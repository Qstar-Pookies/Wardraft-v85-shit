// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class ItemImpactSelfTest.Recorder // TypeDefIndex: 1155
{
	// Fields
	[TupleElementNames(new[] { "s", "i" })]
	public readonly List<ValueTuple<SurfaceType, float>> hits; // 0x10

	// Methods

	public void On(SurfaceType s, Vector3 p, float i)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_ValueTuple_SurfaceType__float__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_SurfaceType__float___o *__this_00;
		System_ValueTuple_Int32Enum__float__o SStack_38;

		__this_00 = this.hits;
		SStack_38.Item1 = 0;
		SStack_38.Item2 = 0.0;
		System_ValueTuple<Int32Enum,_float>.ctor(&SStack_38,s,i, Method_System_ValueTuple<SurfaceType,_float>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_Add__;
		if (__this_00 != null) {
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					*(pSVar3.m_Items + (int)uVar1) = SStack_38;
				}
				else {
					System_Collections_Generic_List<ValueTuple<Int32Enum,_float>>.AddWithResize(__this_00,SStack_38, *(MethodInfo_3449F6C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_SurfaceType__float___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<Int32Enum,_float>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemImpactSelfTest.<Body>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1156
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemImpactSelfTest <>4__this; // 0x20
	private Vector3 <oA>5__2; // 0x28
	private FakeItemServer.Client <A>5__3; // 0x38
	private ItemNetwork <coreA>5__4; // 0x40
	private FakeItemServer.Client <B>5__5; // 0x48
	private ItemNetwork <coreB>5__6; // 0x50
	private ImpactSurface <floorA>5__7; // 0x58
	private NetworkedGrabbable <g1>5__8; // 0x60
	private ItemImpactSelfTest.Recorder <r1>5__9; // 0x68
	private float <drop>5__10; // 0x70
	private int <restCount>5__11; // 0x74
	private ItemImpactSelfTest.Recorder <r2>5__12; // 0x78
	private ItemImpactSelfTest.Recorder <r3>5__13; // 0x80
	private NetworkedGrabbable <m1>5__14; // 0x88
	private ItemImpactSelfTest.Recorder <rm>5__15; // 0x90
	private NetworkedGrabbable <gA>5__16; // 0x98
	private ItemImpactSelfTest.Recorder <rA>5__17; // 0xA0
	private NetworkedGrabbable <gB>5__18; // 0xA8
	private int <sent>5__19; // 0xB0
	private int <msgA>5__20; // 0xB4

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
		int iVar1;
		uint uVar2;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_object__object__o item_00;
		Il2CppType *pIVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Audio_ItemImpactAudio_o *__this_00;
		Wardraft_Dev_ItemImpactSelfTest_o *extraout_x0;
		Wardraft_Dev_ItemImpactSelfTest_o *extraout_x0_00;
		float extraout_var;
		float extraout_var_00;
		Wardraft_Dev_ItemImpactSelfTest_o *pWVar7;
		Wardraft_Dev_ItemImpactSelfTest_Recorder_o *pWVar8;
		Il2CppObject *pIVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		long lVar12;
		System_Type_o *pSVar13;
		long lVar14;
		long *plVar15;
		undefined8 *puVar16;
		long *plVar17;
		int *piVar18;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_o *pWVar19;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar20;
		Wardraft_Dev_ItemImpactSelfTest_o *extraout_x0_01;
		float extraout_var_01;
		System_Collections_Generic_List_object__o *__this_01;
		System_String_o *str1;
		System_Array_o *array;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar21;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar22;
		UnityEngine_Object_o *x;
		Wardraft_Dev_FakeItemServer_o *__this_02;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar23;
		Wardraft_Effects_ImpactSurface_o *pWVar24;
		Wardraft_Dev_ItemImpactSelfTest_o *extraout_x0_02;
		undefined8 uVar25;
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
		MethodInfo *in_x3;
		MethodInfo *pMVar26;
		MethodInfo *method_00;
		Wardraft_Network_Items_ItemNetwork_o *pWVar27;
		UnityEngine_Vector3_StaticFields *pUVar28;
		System_Collections_Generic_List_ValueTuple_SurfaceType__float___o *pSVar29;
		Wardraft_Interaction_Grabbable_o *pWVar30;
		Wardraft_Interaction_ItemImpactSounds_o *pWVar31;
		ulong uVar32;
		UnityEngine_AudioClip_array *pUVar33;
		Wardraft_Audio_SoundSet_o *pWVar34;
		ulong uVar35;
		System_Object_array *pSVar36;
		System_ValueTuple_FakeItemServer_Client__ItemNetwork__array *pSVar37;
		uint uVar38;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_array *pWVar39;
		uint uVar40;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_array *pWVar41;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar42;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar43;
		Wardraft_Dev_FakeItemServer_o **ppWVar44;
		Wardraft_Dev_FakeItemServer_Client_o **ppWVar45;
		Wardraft_Dev_FakeItemServer_Client_o **ppWVar46;
		Wardraft_Dev_ItemImpactSelfTest_o *__this_03;
		UnityEngine_AudioClip_o *__this_04;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar47;
		UnityEngine_Object_o *pUVar48;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar49;
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *pSVar50;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_o *pWVar51;
		ulong uVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o top;
		UnityEngine_Vector3_o at_03;
		UnityEngine_Vector3_o velocity;
		undefined1 auVar56 [16];
		System_ValueTuple_object__object__o SStack_a0;
		System_ValueTuple_object__object__o SStack_90;
		int iStack_78;
		int iStack_74;

		auVar56._8_8_ = method;
		auVar56._0_8_ = this;
		pWVar7 = auVar56._0_8_;
		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			__this_00 = Wardraft_Audio_ItemImpactAudio.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar4) {
				if (__this_00 == null) break;
				if (__this_00.items == null) goto code_r0x02a08ae0;
				bVar4 = 1 < (int)__this_00.items.Length;
			}
			else {
		code_r0x02a08ae0:
				bVar4 = false;
			}
			if (__this_03 != null) {
				Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"ItemImpactAudio asset with gun + mag sounds",in_x3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
				if (bVar4) {
					return false;
				}
				lVar12 = func_0x02600adc(Wardraft_Audio_ItemSoundType___TypeInfo,2);
				if (lVar12 != 0) {
					iVar6 = (int)*(ulong *)(lVar12 + 0x18);
					if ((iVar6 == 0) || (*(undefined4 *)(lVar12 + 0x20) = 1, iVar6 == 1)) {
		code_r0x02a0a080:
						ThrowIndexOutOfRangeException();
					}
					*(undefined4 *)(lVar12 + 0x24) = 2;
					if (iVar6 < 1) {
						bVar4 = true;
					}
					else {
						uVar52 = 0;
						uVar32 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
						bVar4 = true;
						do {
							pIVar3 = Wardraft_Effects_SurfaceType_var;
							if (uVar32 <= uVar52) goto code_r0x02a0a080;
							iVar6 = *(int *)(lVar12 + uVar52 * 4 + 0x20);
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar13 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
							if ((System_Enum_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(System_Enum_TypeInfo);
							}
							lVar14 = FUN_04b850ec(pSVar13,0);
							if (lVar14 == 0) goto code_r0x02a092f8;
							plVar15 = (long *)FUN_04b763b4(lVar14,0);
							bVar5 = bVar4;
		code_r0x02a08c14:
							bVar4 = bVar5;
							lVar14 = *plVar15;
							uVar32 = (ulong)*(ushort *)(lVar14 + 0x12e);
							if (uVar32 != 0) {
								piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar16 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
										goto code_r0x02a08c64;
									}
									uVar32 = uVar32 - 1;
									piVar18 = piVar18 + 4;
								} while (uVar32 != 0);
							}
							puVar16 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02a08c64:
							uVar32 = (*(code *)*puVar16)(plVar15,puVar16[1]);
							if ((uVar32 & 1) != 0) {
								lVar14 = *plVar15;
								uVar32 = (ulong)*(ushort *)(lVar14 + 0x12e);
								if (uVar32 != 0) {
									piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar16 = (undefined8 *)(lVar14 + (long)(*piVar18 + 1) * 0x10 + 0x138);
											goto code_r0x02a08cc4;
										}
										uVar32 = uVar32 - 1;
										piVar18 = piVar18 + 4;
									} while (uVar32 != 0);
								}
								puVar16 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x02a08cc4:
								plVar17 = (long *)(*(code *)*puVar16)(plVar15,puVar16[1]);
								if (*(long *)(*plVar17 + 0x40) != *(long *)(Wardraft_Effects_SurfaceType_TypeInfo + 0x40)) {
									ThrowInvalidCastException();
								}
								piVar18 = (int *)func_0x02600b78();
								iVar1 = *piVar18;
								pWVar19 = Wardraft_Audio_ItemImpactAudio.Find(__this_00,iVar6);
								if (pWVar19 != null) goto code_r0x02a08d10;
								goto code_r0x02a08d68;
							}
							plVar15 = (long *)func_0x02600b70(plVar15,System_IDisposable_TypeInfo);
							if (plVar15 != (long *)0x0) {
								lVar14 = *plVar15;
								uVar32 = (ulong)*(ushort *)(lVar14 + 0x12e);
								if (uVar32 != 0) {
									piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
									do {
										if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
											puVar16 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
											goto code_r0x02a08de8;
										}
										uVar32 = uVar32 - 1;
										piVar18 = piVar18 + 4;
									} while (uVar32 != 0);
								}
								puVar16 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		code_r0x02a08de8:
								(*(code *)*puVar16)(plVar15,puVar16[1]);
							}
							uVar52 = uVar52 + 1;
							uVar32 = (ulong)*(uint *)(lVar12 + 0x18);
						} while ((long)uVar52 < (long)(int)*(uint *)(lVar12 + 0x18));
					}
					Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"every item type x surface has a sound (one clip per surface, the 2026-11-10 audio rule)",in_x3);
					if (__this_00 != null) {
						pWVar19 = Wardraft_Audio_ItemImpactAudio.Find(__this_00,3);
						pIVar3 = Wardraft_Effects_SurfaceType_var;
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(System_Type_TypeInfo);
						}
						pSVar13 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
						if ((System_Enum_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(System_Enum_TypeInfo);
						}
						lVar12 = FUN_04b850ec(pSVar13,0);
						if (lVar12 != 0) {
							plVar15 = (long *)FUN_04b763b4(lVar12,0);
							bVar4 = true;
		code_r0x02a09458:
							bVar5 = bVar4;
							lVar12 = *plVar15;
							uVar52 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar52 != 0) {
								piVar18 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar16 = (undefined8 *)(lVar12 + (long)*piVar18 * 0x10 + 0x138);
										goto code_r0x02a094a8;
									}
									uVar52 = uVar52 - 1;
									piVar18 = piVar18 + 4;
								} while (uVar52 != 0);
							}
							puVar16 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02a094a8:
							uVar52 = (*(code *)*puVar16)(plVar15,puVar16[1]);
							if ((uVar52 & 1) != 0) {
								lVar12 = *plVar15;
								uVar52 = (ulong)*(ushort *)(lVar12 + 0x12e);
								if (uVar52 != 0) {
									piVar18 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar16 = (undefined8 *)(lVar12 + (long)(*piVar18 + 1) * 0x10 + 0x138);
											goto code_r0x02a09508;
										}
										uVar52 = uVar52 - 1;
										piVar18 = piVar18 + 4;
									} while (uVar52 != 0);
								}
								puVar16 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x02a09508:
								plVar17 = (long *)(*(code *)*puVar16)(plVar15,puVar16[1]);
								if (*(long *)(*plVar17 + 0x40) != *(long *)(Wardraft_Effects_SurfaceType_TypeInfo + 0x40)) {
									ThrowInvalidCastException();
								}
								piVar18 = (int *)func_0x02600b78();
								if (pWVar19 != null) goto code_r0x02a09540;
								goto code_r0x02a095a4;
							}
							plVar15 = (long *)func_0x02600b70(plVar15,System_IDisposable_TypeInfo);
							if (plVar15 == (long *)0x0) goto code_r0x02a0962c;
							lVar12 = *plVar15;
							uVar52 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar52 == 0) goto code_r0x02a09600;
							piVar18 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
							goto code_r0x02a095e8;
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this._r1_5__9 != null) && (pSVar29 = this._r1_5__9.hits, pSVar29 != null)) {
				if (pSVar29._size < 1) {
					fVar53 = -1.0;
				}
				else {
					FUN_03549c7c(pSVar29,0, Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_get_Item__);
					fVar53 = extraout_var_00;
				}
				this._drop_5__10 = fVar53;
				if ((this._r1_5__9 != null) && (pSVar29 = this._r1_5__9.hits, pSVar29 != null)) {
					if (pSVar29._size < 1) {
						bVar4 = false;
						SStack_90.Item1._0_4_ = fVar53;
					}
					else {
						iVar6 = FUN_03549c7c(pSVar29,0, Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_get_Item__);
						bVar4 = iVar6 == 4;
						SStack_90.Item1._0_4_ = this._drop_5__10;
					}
					pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_90);
					pSVar11 = System_String.Format("gun dropped 1 m on snow: Snow impact (loudness {0:0.00})",pIVar9);
					if (__this_03 != null) {
						Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,pSVar11,in_x3);
						if ((this._r1_5__9 != null) && (pSVar29 = this._r1_5__9.hits, pSVar29 != null)) {
							fVar53 = (float)pSVar29._size;
							SStack_a0.Item1._0_4_ = fVar53;
							pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_a0);
							pSVar11 = System_String.Format("a drop makes few sounds, not spam ({0})",pIVar9);
							Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,(int)fVar53 < 5,pSVar11,in_x3);
							pWVar8 = this._r1_5__9;
							if (pWVar8 != null) {
								bVar4 = true;
								iVar6 = 1;
								while (pSVar29 = pWVar8.hits, pSVar29 != null) {
									if (pSVar29._size <= iVar6) {
										Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"bounces after the first hit are quieter",in_x3);
										if (((this._g1_5__8 != null) && (pWVar30 = this._g1_5__8._Grabbable_k__BackingField, pWVar30 != null)) && (pWVar31 = pWVar30._ImpactSounds_k__BackingField, pWVar31 != null)) {
											this._restCount_5__11 = pWVar31._PlayCount_k__BackingField;
											pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar9,1.5);
											this.__2__current = pIVar9;
											func_0x026009b8(&this.__2__current,pIVar9);
											iVar6 = 2;
											goto code_r0x02a09368;
										}
										break;
									}
									FUN_03549c7c(pSVar29,iVar6, Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_get_Item__);
									pWVar8 = this._r1_5__9;
									bVar4 = (bool)(bVar4 & extraout_var_01 <= this._drop_5__10 + 0.001);
									iVar6 = iVar6 + 1;
									if (pWVar8 == null) break;
								}
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((((this._g1_5__8 != null) && (pWVar30 = this._g1_5__8._Grabbable_k__BackingField, pWVar30 != null)) && (pWVar31 = pWVar30._ImpactSounds_k__BackingField, pWVar31 != null)) && (__this_03 != null)) {
				Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,pWVar31._PlayCount_k__BackingField == this._restCount_5__11, "resting item: no more sounds (no jitter)",in_x3);
				fVar53 = (this._oA_5__2).x;
				fVar54 = (this._oA_5__2).y;
				fVar55 = (this._oA_5__2).z;
				pWVar27 = this._coreA_5__4;
				pWVar7 = extraout_x0_00;
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				velocity.x = (pUVar28.downVector).x * 7.0;
				velocity.y = (pUVar28.downVector).y * 7.0;
				velocity.z = (pUVar28.downVector).z * 7.0;
				at_00.y = fVar54 + 1.0;
				at_00.x = fVar53 + 2.0;
				at_00.z = fVar55 + 0.0;
				pWVar43 = Wardraft_Dev_ItemImpactSelfTest.Drop(pWVar7,pWVar27,"Glock",at_00,velocity,in_x3);
				pMVar26 = extraout_x1_01;
				if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo);
					pMVar26 = extraout_x1_02;
				}
				pWVar8 = Wardraft_Dev_ItemImpactSelfTest.Listen(pWVar43,pMVar26);
				this._r2_5__12 = pWVar8;
				func_0x026009b8();
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,1.0);
				this.__2__current = pIVar9;
				func_0x026009b8(&this.__2__current,pIVar9);
				iVar6 = 3;
		code_r0x02a09368:
				this.__1__state = iVar6;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((this._r2_5__12 != null) && (pSVar29 = this._r2_5__12.hits, pSVar29 != null)) {
				if (pSVar29._size < 1) {
					fVar53 = -1.0;
				}
				else {
					FUN_03549c7c(pSVar29,0, Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_get_Item__);
					fVar53 = extraout_var;
				}
				fVar54 = this._drop_5__10;
				SStack_90.Item1._0_4_ = fVar53;
				pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_90);
				SStack_a0.Item1._0_4_ = this._drop_5__10;
				pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_a0);
				pMVar26 = 0x0;
				pSVar11 = System_String.Format("hard throw is louder than a drop ({0:0.00} > {1:0.00})",pIVar9,pIVar10);
				if (__this_03 != null) {
					Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,fVar54 < fVar53 && 0.0 < fVar54,pSVar11,pMVar26);
					fVar53 = (this._oA_5__2).x;
					fVar54 = (this._oA_5__2).y;
					fVar55 = (this._oA_5__2).z;
					pWVar27 = this._coreA_5__4;
					pWVar7 = extraout_x0_01;
					at_02.y = fVar54 + 0.06;
					at_02.x = fVar53 + -2.0;
					at_02.z = fVar55 + 0.0;
					pWVar43 = Wardraft_Dev_ItemImpactSelfTest.Drop(pWVar7,pWVar27,"Glock",at_02, UnityEngine_Vector3.zeroVector,pMVar26);
					pMVar26 = extraout_x1_05;
					if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo);
						pMVar26 = extraout_x1_06;
					}
					pWVar8 = Wardraft_Dev_ItemImpactSelfTest.Listen(pWVar43,pMVar26);
					this._r3_5__13 = pWVar8;
					func_0x026009b8();
					pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar9,1.0);
					this.__2__current = pIVar9;
					func_0x026009b8(&this.__2__current,pIVar9);
					iVar6 = 4;
					goto code_r0x02a09368;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this._r3_5__13 != null) && (pSVar29 = this._r3_5__13.hits, pSVar29 != null)) {
				fVar53 = (float)pSVar29._size;
				SStack_90.Item1._0_4_ = fVar53;
				pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_90);
				pSVar11 = System_String.Format("gentle 1.5 cm drop: silent ({0})",pIVar9);
				if (__this_03 != null) {
					Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,fVar53 == 0.0,pSVar11,in_x3);
					if (this._floorA_5__7 != null) {
						this._floorA_5__7.type = 2;
						fVar53 = (this._oA_5__2).x;
						fVar54 = (this._oA_5__2).y;
						fVar55 = (this._oA_5__2).z;
						pWVar27 = this._coreA_5__4;
						pWVar7 = extraout_x0;
						at.y = fVar54 + 1.0;
						at.x = fVar53 + 0.0;
						at.z = fVar55 + 2.0;
						pWVar43 = Wardraft_Dev_ItemImpactSelfTest.Drop(pWVar7,pWVar27,"GlockMag",at, UnityEngine_Vector3.zeroVector,in_x3);
						ppWVar42 = &this._m1_5__14;
						*ppWVar42 = pWVar43;
						func_0x026009b8(ppWVar42);
						pWVar43 = *ppWVar42;
						pMVar26 = extraout_x1;
						if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar26 = extraout_x1_00;
						}
						pWVar8 = Wardraft_Dev_ItemImpactSelfTest.Listen(pWVar43,pMVar26);
						this._rm_5__15 = pWVar8;
						func_0x026009b8();
						pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar9,1.0);
						this.__2__current = pIVar9;
						func_0x026009b8(&this.__2__current,pIVar9);
						iVar6 = 5;
						goto code_r0x02a09368;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this._rm_5__15 != null) && (pSVar29 = this._rm_5__15.hits, pSVar29 != null)) {
				if (pSVar29._size < 1) {
					bVar4 = false;
				}
				else {
					iVar6 = FUN_03549c7c(pSVar29,0, Method_System_Collections_Generic_List<ValueTuple<SurfaceType,_float>>_get_Item__);
					bVar4 = false;
					if (iVar6 == 2) {
						if ((this._m1_5__14 == null) || (pWVar30 = this._m1_5__14._Grabbable_k__BackingField, pWVar30 == null)) break;
						bVar4 = pWVar30.impactSound == 2;
					}
				}
				if (__this_03 != null) {
					Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"mag dropped on wood: Magazine / Wood impact",in_x3);
					if (this._floorA_5__7 != null) {
						this._floorA_5__7.type = 4;
						if (this._coreA_5__4 != null) {
							Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,this._coreA_5__4._ImpactsSent_k__BackingField == 0, "offline: nothing sent",in_x3);
							if (__this_03.server != null) {
								Wardraft_Dev_FakeItemServer.Join(__this_03.server,this._A_5__3);
								if (__this_03.server != null) {
									Wardraft_Dev_FakeItemServer.Join(__this_03.server,this._B_5__5);
									pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar9,0.4);
									this.__2__current = pIVar9;
									func_0x026009b8(&this.__2__current,pIVar9);
									iVar6 = 6;
									goto code_r0x02a09368;
								}
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pWVar27 = this._coreA_5__4;
			fVar53 = (this._oA_5__2).x;
			fVar54 = (this._oA_5__2).y;
			fVar55 = (this._oA_5__2).z;
			if (__this_03 != null) {
				at_01.x = fVar53 + 0.0;
				at_01.y = fVar54 + 1.2;
				at_01.z = fVar55 + -2.0;
				pWVar43 = Wardraft_Dev_ItemImpactSelfTest.Drop(pWVar7,pWVar27,"Glock",at_01, UnityEngine_Vector3.zeroVector,in_x3);
				ppWVar42 = &this._gA_5__16;
				*ppWVar42 = pWVar43;
				func_0x026009b8(ppWVar42,pWVar43);
				pWVar43 = *ppWVar42;
				pMVar26 = extraout_x1_03;
				if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar26 = extraout_x1_04;
				}
				pWVar8 = Wardraft_Dev_ItemImpactSelfTest.Listen(pWVar43,pMVar26);
				this._rA_5__17 = pWVar8;
				func_0x026009b8();
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,0.2);
				this.__2__current = pIVar9;
				func_0x026009b8(&this.__2__current,pIVar9);
				iVar6 = 7;
				goto code_r0x02a09368;
			}
			break;
		case 7:
			this.__1__state = -1;
			pWVar43 = this._gA_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,auVar56._8_8_);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar43,null);
			pWVar43 = 0x0;
			if (bVar4) {
				if ((this._gA_5__16 == null) || (this._coreB_5__6 == null)) break;
				pWVar43 = Wardraft_Network_Items_ItemNetwork.Find(this._coreB_5__6,this._gA_5__16.itemId);
			}
			ppWVar42 = &this._gB_5__18;
			*ppWVar42 = pWVar43;
			func_0x026009b8(ppWVar42);
			pWVar43 = *ppWVar42;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar43,null);
			if (bVar4) {
				if (*ppWVar42 == null) break;
				bVar4 = (*ppWVar42)._IsMineCached_k__BackingField == false;
			}
			else {
				bVar4 = false;
			}
			if (__this_03 != null) {
				Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"B has a copy of A's dropped gun (A simulates it)",in_x3);
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,2.3);
				this.__2__current = pIVar9;
				func_0x026009b8(&this.__2__current,pIVar9);
				iVar6 = 8;
				goto code_r0x02a09368;
			}
			break;
		case 8:
			this.__1__state = -1;
			if (this._coreA_5__4 != null) {
				fVar53 = (float)this._coreA_5__4._ImpactsSent_k__BackingField;
				this._sent_5__19 = (int)fVar53;
				if ((this._rA_5__17 != null) && (pSVar29 = this._rA_5__17.hits, pSVar29 != null)) {
					fVar54 = (float)pSVar29._size;
					SStack_90.Item1._0_4_ = fVar54;
					pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_90);
					SStack_a0.Item1._0_4_ = (float)this._sent_5__19;
					pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_a0);
					pMVar26 = 0x0;
					pSVar11 = System_String.Format("A played {0} impact(s), sent {1} record(s)",pIVar9,pIVar10);
					if (__this_03 != null) {
						Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,0 < (int)fVar54 && fVar53 == fVar54,pSVar11,pMVar26);
						if (this._coreB_5__6 != null) {
							iVar6 = this._coreB_5__6._ImpactsPlayedFromNetwork_k__BackingField;
							iVar1 = this._sent_5__19;
							iStack_74 = iVar6;
							pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_74);
							iStack_78 = this._sent_5__19;
							pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_78);
							pMVar26 = 0x0;
							pSVar11 = System_String.Format("B played A's impacts ({0}/{1})",pIVar9,pIVar10);
							Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,iVar6 == iVar1,pSVar11,pMVar26);
							pWVar43 = this._gB_5__18;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar43,null);
							if (bVar4) {
								if (((this._gB_5__18 == null) || (pWVar30 = this._gB_5__18._Grabbable_k__BackingField, pWVar30 == null)) || (pWVar31 = pWVar30._ImpactSounds_k__BackingField, pWVar31 == null)) break;
								bVar4 = pWVar31._PlayCount_k__BackingField == 0;
							}
							else {
								bVar4 = false;
							}
							Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"B's kinematic copy detects nothing itself (no double sounds)",pMVar26);
							if (this._coreA_5__4 != null) {
								this._msgA_5__20 = this._coreA_5__4._MessagesSent_k__BackingField;
								pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar9,1.0);
								this.__2__current = pIVar9;
								func_0x026009b8(&this.__2__current,pIVar9);
								iVar6 = 9;
								goto code_r0x02a09368;
							}
						}
					}
				}
			}
			break;
		case 9:
			pWVar27 = this._coreA_5__4;
			this.__1__state = -1;
			if (pWVar27 != null) {
				if (pWVar27._MessagesSent_k__BackingField == this._msgA_5__20) {
					bVar4 = pWVar27._ImpactsSent_k__BackingField == this._sent_5__19;
				}
				else {
					bVar4 = false;
				}
				if (__this_03 != null) {
					Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"resting: 0 messages",in_x3);
					return false;
				}
			}
		}
		code_r0x02a092f8:
		ThrowNullReferenceException();
		code_r0x02a08d10:
		pWVar20 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(pWVar19,iVar1);
		bVar5 = false;
		if ((pWVar20 != null) && (pWVar19.type == iVar6)) {
			bVar5 = Wardraft_Audio_SoundSet.get_IsEmpty(pWVar20.main);
			if (!bVar5) {
				pUVar33 = pWVar20.main.clips;
				bVar5 = bVar4;
				if (0 < (int)pUVar33.Length) goto code_r0x02a08c14;
			}
		code_r0x02a08d68:
			bVar5 = false;
		}
		goto code_r0x02a08c14;
		code_r0x02a09540:
		pWVar20 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(pWVar19,*piVar18);
		bVar4 = false;
		if ((pWVar20 != null) && (pWVar19.type == 3)) {
			bVar4 = Wardraft_Audio_SoundSet.get_IsEmpty(pWVar20.main);
			if (!bVar4) {
				pWVar34 = pWVar20.main;
				if ((0 < (int)pWVar34.clips.Length) && (bVar4 = bVar5, 0.0 < pWVar34.pitchRandom)) goto code_r0x02a09458;
			}
		code_r0x02a095a4:
			bVar4 = false;
		}
		goto code_r0x02a09458;
		while( true ) {
			uVar52 = uVar52 - 1;
			piVar18 = piVar18 + 4;
			if (uVar52 == 0) break;
		code_r0x02a095e8:
			if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
				puVar16 = (undefined8 *)(lVar12 + (long)*piVar18 * 0x10 + 0x138);
				goto code_r0x02a09620;
			}
		}
		code_r0x02a09600:
		puVar16 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		code_r0x02a09620:
		(*(code *)*puVar16)(plVar15,puVar16[1]);
		code_r0x02a0962c:
		Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar5,"knife: a knife sound on every surface (one clip each, random pitch)",in_x3);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,Method_System_Collections_Generic_List<string>__ctor__);
		pWVar39 = __this_00.items;
		if (pWVar39 == null) goto code_r0x02a092f8;
		uVar2 = (uint)pWVar39.Length;
		if (0 < (int)uVar2) {
			uVar40 = 0;
			do {
				if (uVar2 <= uVar40) goto code_r0x02a0a080;
				pWVar51 = pWVar39[(int)uVar40];
				if ((pWVar51 == null) || (pWVar41 = pWVar51.surfaces, pWVar41 == null)) goto code_r0x02a092f8;
				uVar2 = (uint)pWVar41.Length;
				if (0 < (int)uVar2) {
					uVar38 = 0;
					do {
						if (uVar2 <= uVar38) goto code_r0x02a0a080;
						pWVar20 = pWVar41[(int)uVar38];
						plVar15 = (long *)func_0x02600adc(Wardraft_Audio_SoundSet___TypeInfo,2);
						if ((pWVar20 == null) || (plVar15 == (long *)0x0)) goto code_r0x02a092f8;
						pWVar34 = pWVar20.main;
						if ((pWVar34 != null) && (lVar12 = func_0x02600b70(pWVar34,*(undefined8 *)(*plVar15 + 0x40)), lVar12 == 0)) {
		code_r0x02a0a084:
							uVar25 = func_0x02600cac();
							FUN_02600b5c(uVar25,0);
						}
						if ((int)plVar15[3] == 0) goto code_r0x02a0a080;
						plVar15[4] = (long)pWVar34;
						func_0x026009b8(plVar15 + 4,pWVar34);
						pWVar34 = pWVar20.layer;
						if ((pWVar34 != null) && (lVar12 = func_0x02600b70(pWVar34,*(undefined8 *)(*plVar15 + 0x40)), lVar12 == 0)) goto code_r0x02a0a084;
						if (*(uint *)(plVar15 + 3) < 2) goto code_r0x02a0a080;
						plVar15[5] = (long)pWVar34;
						func_0x026009b8(plVar15 + 5,pWVar34);
						if (0 < (int)plVar15[3]) {
							uVar52 = 0;
							uVar32 = plVar15[3] & 0xffffffff;
							do {
								if (uVar32 <= uVar52) goto code_r0x02a0a080;
								if ((plVar15[uVar52 + 4] != 0) && (lVar12 = *(long *)(plVar15[uVar52 + 4] + 0x10), lVar12 != 0)) {
									if (0 < (int)*(ulong *)(lVar12 + 0x18)) {
										uVar32 = 0;
										uVar35 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
										do {
											if (uVar35 <= uVar32) goto code_r0x02a0a080;
											pUVar48 = *(UnityEngine_Object_o **)(lVar12 + 0x20 + uVar32 * 8);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(pUVar48,null);
											if (bVar4) {
												if ((pUVar48 == null) || (pSVar11 = UnityEngine_Object.get_name(pUVar48), pSVar11 == null)) goto code_r0x02a092f8;
												bVar4 = System_String.StartsWith(pSVar11,"Knife_Thunk");
												if (!bVar4) {
													pSVar11 = UnityEngine_Object.get_name(pUVar48);
													if (pSVar11 == null) goto code_r0x02a092f8;
													bVar4 = System_String.StartsWith(pSVar11,"Knife_Clink");
													if (!bVar4) {
														pSVar11 = UnityEngine_Object.get_name(pUVar48);
														if (pSVar11 == null) goto code_r0x02a092f8;
														bVar4 = System_String.Contains(pSVar11,"Placeholder");
														if (!bVar4) goto code_r0x02a09940;
													}
												}
												SStack_90.Item1._0_4_ = (float)pWVar51.type;
												pIVar9 =  func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,&SStack_90);
												SStack_a0.Item1._0_4_ = (float)pWVar20.surface;
												pIVar10 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_a0);
												pSVar11 = UnityEngine_Object.get_name(pUVar48);
												pSVar11 = System_String.Format("{0}/{1}: {2}",pIVar9,pIVar10, pSVar11);
												pMVar26 = Method_System_Collections_Generic_List<string>_Add__;
												if (__this_01 == null) goto code_r0x02a092f8;
												pSVar36 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar36 == null) goto code_r0x02a092f8;
												uVar2 = __this_01._size;
												if (uVar2 < (uint)pSVar36.Length) {
													__this_01._size = uVar2 + 1;
													pSVar36[(int)uVar2] = pSVar11;
													func_0x026009b8();
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar11, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar26 + 0x20) + 0xc0) + 0x70));
												}
											}
		code_r0x02a09940:
											uVar35 = (ulong)*(uint *)(lVar12 + 0x18);
											uVar32 = uVar32 + 1;
										} while ((long)uVar32 < (long)(int)*(uint *)(lVar12 + 0x18));
									}
									uVar32 = (ulong)*(uint *)(plVar15 + 3);
								}
								uVar52 = uVar52 + 1;
							} while ((long)uVar52 < (long)(int)uVar32);
						}
						uVar2 = (uint)pWVar41.Length;
						uVar38 = uVar38 + 1;
					} while ((int)uVar38 < (int)uVar2);
				}
				uVar2 = (uint)pWVar39.Length;
				uVar40 = uVar40 + 1;
			} while ((int)uVar40 < (int)uVar2);
		}
		pSVar11 = "no synthesized / placeholder impact clip in use (";
		if (__this_01 == null) goto code_r0x02a092f8;
		iVar6 = __this_01._size;
		str1 = "none";
		if (iVar6 != 0) {
			str1 = System_String.Join(", ", __this_01);
		}
		pMVar26 = 0x0;
		pSVar11 = System_String.Concat(pSVar11,str1,")");
		Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,iVar6 == 0,pSVar11,pMVar26);
		array = func_0x02600adc(Wardraft_Effects_SurfaceType___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_43851E1B3053A347062BEFFB0ECA6B90F292BBB9D119B58EBC088290E144942A);
		if (array == null) goto code_r0x02a092f8;
		if ((int)*(ulong *)(array + 0x18) < 1) {
			bVar4 = true;
		}
		else {
			uVar52 = 0;
			uVar32 = *(ulong *)(array + 0x18) & 0xffffffff;
			bVar4 = true;
			do {
				if (uVar32 <= uVar52) goto code_r0x02a0a080;
				if ((((pWVar19 == null) || (pWVar20 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(pWVar19,*(int *)(array + uVar52 * 4 + 0x20)), pWVar20 == null)) || (pWVar20.main == null)) || (pUVar33 = pWVar20.main.clips, pUVar33 == null)) goto code_r0x02a092f8;
				if (0 < (int)pUVar33.Length) {
					uVar32 = 0;
					uVar35 = pUVar33.Length & 0xffffffff;
					do {
						if (uVar35 <= uVar32) goto code_r0x02a0a080;
						__this_04 = pUVar33[uVar32];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(__this_04,null);
						if (bVar5) {
		code_r0x02a09af4:
							bVar4 = false;
						}
						else {
							if (__this_04 == null) goto code_r0x02a092f8;
							fVar53 = UnityEngine_AudioClip.get_length(__this_04);
							if (0.45 < fVar53) goto code_r0x02a09af4;
						}
						uVar2 = (uint)pUVar33.Length;
						uVar35 = (ulong)uVar2;
						uVar32 = uVar32 + 1;
					} while ((long)uVar32 < (long)(int)uVar2);
				}
				uVar32 = (ulong)*(uint *)(array + 0x18);
				uVar52 = uVar52 + 1;
			} while ((long)uVar52 < (long)(int)*(uint *)(array + 0x18));
		}
		Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"knife ground / wood / concrete clips are short, light hits (<= 0.45 s)",pMVar26);
		pWVar21 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		pWVar22 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((pWVar22 == null) || (iVar6 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar22,"Glock"), pWVar21 == null)) goto code_r0x02a092f8;
		pUVar48 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar21,iVar6);
		pWVar21 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		pWVar22 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((pWVar22 == null) || (iVar6 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar22,"GlockMag"), pWVar21 == null)) goto code_r0x02a092f8;
		x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar21,iVar6);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar48,null);
		if (bVar4) {
			if ((pUVar48 == null) || (pIVar9 = UnityEngine_GameObject.GetComponent<object>(pUVar48,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__), pIVar9 == null)) goto code_r0x02a092f8;
			if (*(int *)&pIVar9[4].monitor != 1) goto code_r0x02a09c78;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				if ((x == null) || (pIVar9 = UnityEngine_GameObject.GetComponent<object>(x,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__), pIVar9 == null)) goto code_r0x02a092f8;
				bVar4 = *(int *)&pIVar9[4].monitor == 2;
			}
			else {
				bVar4 = false;
			}
		}
		else {
		code_r0x02a09c78:
			bVar4 = false;
		}
		if (__this_03 != null) {
			Wardraft_Dev_ItemImpactSelfTest.Check(__this_03,bVar4,"prefabs: Glock = Gun sound, Glock mag = Magazine sound",pMVar26);
			__this_02 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
			Wardraft_Dev_FakeItemServer.ctor(__this_02);
			ppWVar44 = &__this_03.server;
			*ppWVar44 = __this_02;
			func_0x026009b8(ppWVar44,__this_02);
			(this._oA_5__2).z = 7000.0;
			(this._oA_5__2).x = 7000.0;
			(this._oA_5__2).y = 300.0;
			if (*ppWVar44 != null) {
				pWVar23 = Wardraft_Dev_FakeItemServer.AddClient(*ppWVar44,1);
				ppWVar46 = &this._A_5__3;
				*ppWVar46 = pWVar23;
				func_0x026009b8(ppWVar46,pWVar23);
				pWVar23 = *ppWVar46;
				pWVar27 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
				Wardraft_Network_Items_ItemNetwork.ctor(pWVar27,pWVar23,"ImpactTest-A");
				if (pWVar27 != null) {
					fVar53 = (this._oA_5__2).y;
					fVar54 = (this._oA_5__2).z;
					(pWVar27._WorldOrigin_k__BackingField).x = (this._oA_5__2).x;
					(pWVar27._WorldOrigin_k__BackingField).y = fVar53;
					(pWVar27._WorldOrigin_k__BackingField).z = fVar54;
					ppWVar49 = &this._coreA_5__4;
					*ppWVar49 = pWVar27;
					func_0x026009b8(ppWVar49,pWVar27);
					if (this._A_5__3 != null) {
						this._A_5__3.Core = *ppWVar49;
						func_0x026009b8();
						if (*ppWVar44 != null) {
							pWVar23 = Wardraft_Dev_FakeItemServer.AddClient(*ppWVar44,2);
							ppWVar45 = &this._B_5__5;
							*ppWVar45 = pWVar23;
							func_0x026009b8(ppWVar45,pWVar23);
							pWVar23 = *ppWVar45;
							pWVar27 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
							Wardraft_Network_Items_ItemNetwork.ctor(pWVar27,pWVar23, "ImpactTest-B");
							if (pWVar27 != null) {
								(pWVar27._WorldOrigin_k__BackingField).z = 7000.0;
								(pWVar27._WorldOrigin_k__BackingField).x = 7100.0;
								(pWVar27._WorldOrigin_k__BackingField).y = 300.0;
								ppWVar47 = &this._coreB_5__6;
								*ppWVar47 = pWVar27;
								func_0x026009b8(ppWVar47,pWVar27);
								if (this._B_5__5 != null) {
									this._B_5__5.Core = *ppWVar47;
									func_0x026009b8();
									pSVar50 = __this_03.worlds;
									SStack_90.Item1._0_4_ = 0.0;
									SStack_90.Item1._4_4_ = 0;
									SStack_90.Item2 = 0x0;
									System_ValueTuple<object,_object>.ctor(&SStack_90,*ppWVar46,*ppWVar49,  Method_System_ValueTuple<FakeItemServer_Client,_ItemNetwork>__ctor__);
									pMVar26 = Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Add__;
									if (pSVar50 != null) {
										item_00.Item1._4_4_ = SStack_90.Item1._4_4_;
										item_00.Item1._0_4_ = SStack_90.Item1._0_4_;
										item_00.Item2 = SStack_90.Item2;
										pSVar37 = pSVar50._items;
										pSVar50._version = pSVar50._version + 1;
										if (pSVar37 != null)
										{
											uVar2 = pSVar50._size;
											if (uVar2 < (uint)pSVar37.Length) {
												pSVar50._size = uVar2 + 1;
												pSVar37[(int)uVar2].Item1 =  CONCAT44(SStack_90.Item1._4_4_,SStack_90.Item1._0_4_);
												pSVar37[(int)uVar2].Item2 = SStack_90.Item2;
												func_0x026009b8(pSVar37.m_Items + (int)uVar2,0);
											}
											else {
												System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar50,item_00, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar26 + 0x20) + 0xc0) + 0x70));
											}
											pSVar50 = __this_03.worlds;
											SStack_a0.Item1._0_4_ = 0.0;
											SStack_a0.Item1._4_4_ = 0;
											SStack_a0.Item2 = 0x0;
											method_00 = Method_System_ValueTuple<FakeItemServer_Client,_ItemNetwork>__ctor__;
											System_ValueTuple<object,_object>.ctor(&SStack_a0,*ppWVar45,*ppWVar47,  Method_System_ValueTuple<FakeItemServer_Client,_ItemNetwork>__ctor__);
											pMVar26 = Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Add__;
											if (pSVar50 != null) {
												item.Item1._4_4_ = SStack_a0.Item1._4_4_;
												item.Item1._0_4_ = SStack_a0.Item1._0_4_;
												item.Item2 = SStack_a0.Item2;
												pSVar37 = pSVar50._items;
												pSVar50._version = pSVar50._version + 1;
												if (pSVar37 != null) {
													uVar2 = pSVar50._size;
													pWVar27 = SStack_a0.Item2;
													if (uVar2 < (uint)pSVar37.Length) {
														pSVar50._size = uVar2 + 1;
														pSVar37[(int)uVar2].Item1 =  CONCAT44(SStack_a0.Item1._4_4_,SStack_a0.Item1._0_4_);
														pSVar37[(int)uVar2].Item2 = SStack_a0.Item2;
														func_0x026009b8(pSVar37.m_Items + (int)uVar2,0);
													}
													else {
														method_00 = *(MethodInfo **) (*(long *)(*(long *)(pMVar26 + 0x20) + 0xc0) + 0x70);
														System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar50,item, method_00);
													}
													pWVar24 = Wardraft_Dev_ItemImpactSelfTest.Floor(__this_03,this._oA_5__2,4,pWVar27);
													this._floorA_5__7 = pWVar24;
													func_0x026009b8();
													top.z = 7000.0;
													top.x = 7100.0;
													top.y = 300.0;
													Wardraft_Dev_ItemImpactSelfTest.Floor(__this_03,top,4,pWVar27);
													if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Physics.SyncTransforms();
													fVar53 = (this._oA_5__2).x;
													fVar54 = (this._oA_5__2).y;
													fVar55 = (this._oA_5__2).z;
													pWVar27 = this._coreA_5__4;
													pWVar7 = extraout_x0_02;
													at_03.y = fVar54 + 1.0;
													at_03.x = fVar53 + 0.0;
													at_03.z = fVar55 + 0.0;
													pWVar43 = Wardraft_Dev_ItemImpactSelfTest.Drop(pWVar7,pWVar27,"Glock",at_03, UnityEngine_Vector3.zeroVector,method_00);
													ppWVar42 = &this._g1_5__8;
													*ppWVar42 = pWVar43;
													func_0x026009b8(ppWVar42);
													pWVar43 = *ppWVar42;
													pMVar26 = extraout_x1_07;
													if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar26 = extraout_x1_08;
													}
													pWVar8 = Wardraft_Dev_ItemImpactSelfTest.Listen(pWVar43,pMVar26);
													this._r1_5__9 = pWVar8;
													func_0x026009b8();
													pIVar9 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar9,2.5);
													this.__2__current = pIVar9;
													func_0x026009b8(&this.__2__current,pIVar9);
													this.__1__state = 1;
													return true;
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
		goto code_r0x02a092f8;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemImpactSelfTest_<Body>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemImpactSelfTest.<Test>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1157
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemImpactSelfTest <>4__this; // 0x20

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
		int iVar1;
		bool bVar2;
		System_Text_StringBuilder_o *pSVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_ItemImpactSelfTest_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *pSVar8;
		System_Collections_Generic_List_GameObject__o *pSVar9;
		Wardraft_Dev_ItemImpactSelfTest_o *__this_01;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		undefined8 uStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;
		undefined8 uStack_38;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._list = 0x0;
		uStack_38 = 0;
		SStack_50._current = 0x0;
		SStack_70._current = 0x0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.worlds != null)) {
				System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_90,__this_01.worlds,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
				SStack_50._list =  CONCAT44(SStack_90._list._4_4_,(int)SStack_90._list);
				SStack_50._index = SStack_90._index;
				SStack_50._version = SStack_90._version;
				uStack_38 = uStack_78;
				SStack_50._current = SStack_90._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__), bVar2) {
					if (*(bool *)((long)SStack_50._current + 0x28) != false) {
						__this_00 = __this_01.server;
						Wardraft_Dev_FakeItemServer.Leave(__this_00,SStack_50._current);
					}
				}
				System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
				pSVar8 = __this_01.worlds;
				if (pSVar8 != null) {
					iVar1 = pSVar8._size;
					pSVar8._size = 0;
					pSVar8._version = pSVar8._version + 1;
					if (0 < iVar1) {
						System_Array.Clear(pSVar8._items,0,iVar1);
					}
					__this_01.server = 0x0;
					func_0x026009b8(&__this_01.server,0);
					if (__this_01.trash != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_90,__this_01.trash,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
						SStack_70._list =  CONCAT44(SStack_90._list._4_4_,(int)SStack_90._list);
						SStack_70._index = SStack_90._index;
						SStack_70._version = SStack_90._version;
						SStack_70._current = SStack_90._current;
						while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar5 = SStack_70._current, bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pIVar5,null);
							if (bVar2) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pIVar5);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
						pSVar9 = __this_01.trash;
						if (pSVar9 != null) {
							iVar1 = pSVar9._size;
							pSVar9._size = 0;
							pSVar9._version = pSVar9._version + 1;
							if (0 < iVar1) {
								System_Array.Clear(pSVar9._items,0,iVar1);
							}
							pSVar3 = __this_01.report;
							pSVar6 = "ALL PASSED";
							if (__this_01.failures != 0) {
								SStack_90._list._0_4_ = __this_01.failures;
								pIVar5 = func_0x02600b74(int_TypeInfo,&SStack_90);
								pSVar6 = System_String.Format("{0} FAILED",pIVar5);
							}
							if (pSVar3 != null) {
								System_Text_StringBuilder.AppendLine(pSVar3,pSVar6);
								pSVar3 = __this_01.report;
								if (pSVar3 != null) {
									pSVar6 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
									if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo);
									}
									if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_ItemImpactSelfTest._LastReport_k__BackingField = pSVar6;
									func_0x026009b8(Wardraft_Dev_ItemImpactSelfTest_TypeInfo.static_fields,pSVar6);
									iVar1 = __this_01.failures;
									if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar7 = Wardraft_Dev_ItemImpactSelfTest_TypeInfo;
									Wardraft_Dev_ItemImpactSelfTest._Failures_k__BackingField = iVar1;
									if ((pWVar7._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar7 = Wardraft_Dev_ItemImpactSelfTest_TypeInfo;
									}
									pSVar6 = pWVar7.static_fields._LastReport_k__BackingField;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar6);
									if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_ItemImpactSelfTest._Running_k__BackingField = false;
									return false;
								}
							}
						}
					}
				}
			}
		LAB_02a0a814:
			ThrowNullReferenceException();
		}
		if (this.__1__state == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo,method);
			}
			bVar2 = true;
			Wardraft_Dev_ItemImpactSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) goto LAB_02a0a814;
			__this_01.failures = 0;
			pSVar3 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar3,"=== Item impact sound self-test ===\n");
			__this_01.report = pSVar3;
			func_0x026009b8(&__this_01.report,pSVar3);
			pSVar4 = Wardraft_Dev_ItemImpactSelfTest.Body(__this_01);
			this.__2__current = pSVar4;
			func_0x026009b8(&this.__2__current,pSVar4);
			this.__1__state = 1;
		}
		else {
			bVar2 = false;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemImpactSelfTest_<Test>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ItemImpactSelfTest : MonoBehaviour // TypeDefIndex: 1158
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private FakeItemServer server; // 0x30
	[TupleElementNames(new[] { "client", "core" })]
	private readonly List<ValueTuple<FakeItemServer.Client, ItemNetwork>> worlds; // 0x38
	private readonly List<GameObject> trash; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemImpactSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ItemImpactSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemImpactSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ItemImpactSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemImpactSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemImpactSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemImpactSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemImpactSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ItemImpactSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ItemImpactSelfTest.Test(this,method);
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
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_ItemImpactSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ItemImpactSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ItemImpactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ItemImpactSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_ItemImpactSelfTest_TypeInfo.static_fields;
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

	private void Update()
	{
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Wardraft_Dev_FakeItemServer_o *pWVar1;
		Il2CppObject *pIVar2;
		int index;
		int index_00;
		float fVar3;
		System_ValueTuple_float__int__object__o SVar4;
		System_ValueTuple_float__int__object__o SVar5;

		pWVar1 = this.server;
		if (pWVar1 == null) {
			return;
		}
		fVar3 = UnityEngine_Time.get_time();
		__this_00 = pWVar1.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar2 = SVar4.Item3;
					if ((pWVar1.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar2 == null)) goto LAB_0292ccec;
					(*pIVar2[1].monitor)(pIVar2[4].klass,pIVar2[2].monitor);
					__this_00 = pWVar1.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292ccec;
				}
				SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar4.Item1 <= fVar3) {
					if (-1 < index) {
						if (pWVar1.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (pWVar1.pending == null) break;
						SVar5 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar5.Item2 <= SVar4.Item2) goto LAB_0292cc90;
					}
					index = index_00;
				}
		LAB_0292cc90:
				__this_00 = pWVar1.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292ccec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		bool bVar1;
		MethodInfo *extraout_x1;
		float deltaTime;
		System_Collections_Generic_List_Enumerator_T__o SStack_40;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_28;

		SStack_40._index = 0;
		SStack_40._version = 0;
		SStack_40._list = 0x0;
		pWStack_28 = 0x0;
		SStack_40._current = 0x0;
		if (this.worlds != null) {
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_40,this.worlds,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_40,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__);
				__this_00 = pWStack_28;
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_40,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
					return;
				}
				deltaTime = UnityEngine_Time.get_deltaTime();
				if (__this_00 == null) break;
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	[IteratorStateMachine(typeof(ItemImpactSelfTest.<Test>d__21))]
	private IEnumerator Test()
	{
		Wardraft_Dev_ItemImpactSelfTest__Test_d__21_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemImpactSelfTest_<Test>d__21_TypeInfo,method);
		Wardraft_Dev_ItemImpactSelfTest_<Test>d__21.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private ImpactSurface Floor(Vector3 top, SurfaceType type)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Effects_ImpactSurface_o *pWVar4;
		System_Collections_Generic_List_GameObject__o *__this_01;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_GameObject_array *pUVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"__ImpactTestFloor");
			pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar3 != null) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.z = top.z - (pUVar5.upVector).z * 0.5;
				value.y = top.y - (pUVar5.upVector).y * 0.5;
				value.x = top.x - (pUVar5.upVector).x * 0.5;
				UnityEngine_Transform.set_position(pUVar3,value);
				pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar3 != null) {
					value_00.z = 12.0;
					value_00.x = 12.0;
					value_00.y = 1.0;
					UnityEngine_Transform.set_localScale(pUVar3,value_00);
					pWVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__);
					if (pWVar4 != null) {
						pWVar4.type = type;
						pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
						__this_01 = this.trash;
						if (__this_01 != null) {
							pUVar6 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pUVar6 != null) {
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pUVar6.Length) {
									__this_01._size = uVar1 + 1;
									pUVar6[(int)uVar1] = __this_00;
									func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_00);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								return pWVar4;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static ItemImpactSelfTest.Recorder Listen(NetworkedGrabbable item)
	{
		Wardraft_Dev_ItemImpactSelfTest_Recorder_o *this;
		System_Action_T1__T2__T3__o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_ItemImpactSounds_o *__this_01;
		undefined1 auVar1 [16];

		auVar1 = func_0x02600c80(Wardraft_Dev_ItemImpactSelfTest_Recorder_TypeInfo,method);
		this = auVar1._0_8_;
		Wardraft_Dev_ItemImpactSelfTest_Recorder.ctor(this,auVar1._8_8_);
		if ((item != null) && (item._Grabbable_k__BackingField != null)) {
			__this_01 = item._Grabbable_k__BackingField._ImpactSounds_k__BackingField;
			__this_00 =  func_0x02600c80(System_Action<SurfaceType,_Vector3,_float>_TypeInfo);
			System_Action<Int32Enum,_Vector3,_float>.ctor(__this_00,this, (longlong)Method_Wardraft_Dev_ItemImpactSelfTest_Recorder_On__, 0x0);
			if (__this_01 != null) {
				Wardraft_Interaction_ItemImpactSounds.add_Impact(__this_01,__this_00);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private NetworkedGrabbable Drop(ItemNetwork core, string key, Vector3 at, Vector3 velocity)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		UnityEngine_Rigidbody_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_d0;
		undefined8 uStack_98;
		undefined7 uStack_90;
		undefined1 uStack_89;
		undefined7 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined4 uStack_70;
		long lStack_68;

		lVar1 = tpidr_el0;
		lStack_68 = *(long *)(lVar1 + 0x28);
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT812(0x3fc90fdb3f060a92) << 0x20));
		uStack_80 = 0;
		uStack_78 = 0;
		uStack_70 = 0;
		uStack_98 = 0;
		uStack_90 = 0;
		uStack_89 = 0;
		uStack_88 = 0;
		if (core == null) goto LAB_02a07da4;
		WStack_d0.insertMag = 0x0;
		WStack_d0.holdStill = false;
		WStack_d0._1_3_ = 0;
		WStack_d0.tag = 0;
		WStack_d0.grabWith._1_7_ = 0;
		WStack_d0._25_8_ = 0;
		WStack_d0.exactPose = true;
		WStack_d0.chambered = false;
		WStack_d0._17_3_ = 0;
		WStack_d0.rounds = -1;
		WStack_d0.reserve._0_1_ = 0;
		WStack_d0._41_7_ = 0;
		x = Wardraft_Network_Items_ItemNetwork.Spawn(core,key,at,rotation,&WStack_d0);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = velocity.x - (pUVar4.zeroVector).x;
			fVar6 = velocity.y - (pUVar4.zeroVector).y;
			fVar7 = velocity.z - (pUVar4.zeroVector).z;
			if (9.9999994e-11 <= fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6) {
				if (((x == null) || (x._Grabbable_k__BackingField == null)) || (pUVar3 = x._Grabbable_k__BackingField.body, pUVar3 == null)) {
		LAB_02a07da4:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar3);
				if (!bVar2) {
					if ((x._Grabbable_k__BackingField == null) || (pUVar3 = x._Grabbable_k__BackingField.body, pUVar3 == null)) goto LAB_02a07da4;
					UnityEngine_Rigidbody.set_velocity(pUVar3,velocity);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) == lStack_68) {
			return x;
		}
		FUN_05699c00();
	}

	[IteratorStateMachine(typeof(ItemImpactSelfTest.<Body>d__26))]
	private IEnumerator Body()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemImpactSelfTest_<Body>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *__this_00;
		System_Collections_Generic_List_GameObject__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.trash = __this_01;
		func_0x026009b8(&this.trash,__this_01);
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
		Wardraft_Dev_ItemImpactSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_ItemImpactSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_ItemImpactSelfTest_TypeInfo.static_fields;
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

