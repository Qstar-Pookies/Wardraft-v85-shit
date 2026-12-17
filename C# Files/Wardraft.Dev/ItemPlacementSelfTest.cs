// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class ItemPlacementSelfTest.<CheckSceneSpawns>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1168
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemPlacementSelfTest <>4__this; // 0x20
	private ItemNetwork <net>5__2; // 0x28
	private LocalPlayerLife <life>5__3; // 0x30
	private Transform <realHead>5__4; // 0x38
	private NetworkedGrabbable <gun>5__5; // 0x40
	private float <gap>5__6; // 0x48
	private bool <inside>5__7; // 0x4C
	private Vector3 <toGun>5__8; // 0x50
	private float <ahead>5__9; // 0x5C
	private MagazineWell <well>5__10; // 0x60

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
		bool ok;
		bool bVar1;
		int iVar2;
		Wardraft_Combat_LootDirector_o *__this_00;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		Il2CppObject *arg1;
		Wardraft_Combat_LocalPlayerLife_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *pSVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *in_x3;
		System_String_o **ppSVar10;
		Wardraft_Interaction_Grabbable_o *pWVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Weapons_Gun_o *pWVar13;
		Wardraft_Dev_ItemPlacementSelfTest_o *__this_01;
		UnityEngine_Transform_o *pUVar14;
		Wardraft_Network_Items_NetworkedGun_o *pWVar15;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar16;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar17;
		Wardraft_Combat_LocalPlayerLife_o **ppWVar18;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		UnityEngine_Transform_o **ppUVar19;
		Wardraft_Weapons_MagazineWell_o **ppWVar20;
		Wardraft_Weapons_MagazineWell_o *pWVar21;
		Wardraft_Weapons_Magazine_o *pWVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		float fStack_f0;
		char acStack_ec [4];
		float fStack_e8;
		float fStack_e4;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		bool abStack_c8 [4];
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		fStack_c4 = 0.0;
		abStack_c8[0] = false;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			ppWVar16 = &this._net_5__2;
			*ppWVar16 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar16);
			if (*ppWVar16 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LootDirector>__);
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) break;
					Wardraft_Combat_LootDirector.Tick(__this_00,*ppWVar16,true);
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if (__this_01 != null) {
				ppSVar10 = &"H: no ItemNetwork in the scene";
		code_r0x02a131b0:
				Wardraft_Dev_ItemPlacementSelfTest.Check(__this_01,false,*ppSVar10,in_x3);
				return false;
			}
			break;
		case 1:
			this.__1__state = -1;
			result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo,method);
			System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			if ((this._net_5__2 != null) && (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(this._net_5__2,result), pSVar8 = "", result != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				fStack_f0 = 0.0;
				SStack_c0._list =  CONCAT44(SStack_e0._list._4_4_,SStack_e0._list._0_4_);
				fVar28 = 0.0;
				fVar27 = 0.0;
				SStack_c0._index = SStack_e0._index;
				SStack_c0._version = SStack_e0._version;
				SStack_c0._current = SStack_e0._current;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar6 = SStack_c0._current, bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pIVar6,null);
					if (!bVar1) {
						pWVar11 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar6 + 0x28);
						if ((pWVar11.holdStill != false) && (pWVar11._IsAttached_k__BackingField == false)) {
							iVar2 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(this._net_5__2, pIVar6);
							if (999 < iVar2) {
								pWVar11 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar6 + 0x28);
								fVar27 = (float)((int)fVar27 + 1);
								if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_Dev_ItemPlacementSelfTest.Gap(pWVar11,&fStack_c4,abStack_c8,in_x3);
								fVar29 = fStack_c4;
								if (bVar1) {
									if (0.02 < fStack_c4) {
										fStack_f0 = (float)((int)fStack_f0 + 1);
										pSVar8 = UnityEngine_Object.get_name(pIVar6);
										SStack_e0._list._0_4_ = fVar29 * 100.0;
										arg1 = func_0x02600b74(float_TypeInfo,&SStack_e0);
										in_x3 = 0x0;
										pSVar8 = System_String.Format("{0} hovers {1:F1} cm",pSVar8,arg1);
									}
									if (abStack_c8[0] != false) {
										fVar28 = (float)((int)fVar28 + 1);
										pSVar8 = UnityEngine_Object.get_name(pIVar6);
										pSVar8 = System_String.Concat(pSVar8," is inside geometry");
									}
								}
							}
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				pSVar5 = func_0x02600adc(object___TypeInfo,4);
				SStack_e0._list._0_4_ = fVar27;
				pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_e0);
				if (pSVar5 != null) {
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0))
					{
		code_r0x02a136ac:
						uVar9 = func_0x02600cac();
						FUN_02600b5c(uVar9,0);
					}
					if ((int)pSVar5.Length != 0) {
						pSVar5[0] = pIVar6;
						func_0x026009b8(pSVar5.m_Items,pIVar6);
						fStack_e4 = fStack_f0;
						pIVar6 = func_0x02600b74(int_TypeInfo,&fStack_e4);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
						if (1 < (uint)pSVar5.Length) {
							pSVar5[1] = pIVar6;
							func_0x026009b8(pSVar5.m_Items + 1,pIVar6);
							fStack_e8 = fVar28;
							pIVar6 = func_0x02600b74(int_TypeInfo,&fStack_e8);
							if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
							if (2 < (uint)pSVar5.Length) {
								pSVar5[2] = pIVar6;
								func_0x026009b8(pSVar5.m_Items + 2,pIVar6);
								if ((pSVar8 != null) && (lVar7 = func_0x02600b70(pSVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
								if ((uint)pSVar5.Length < 4) goto code_r0x02a136a8;
								pSVar5[3] = pSVar8;
								func_0x026009b8(pSVar5.m_Items + 3,pSVar8);
								pSVar8 = System_String.Format("H: {0} loot items rest on the surface below them (hovering {1}, inside geometry {2}) {3}",pSVar5);
								if (__this_01 != null) {
									Wardraft_Dev_ItemPlacementSelfTest.Check(__this_01,0 < (int)fVar27 && (fVar28 == 0.0 && fStack_f0 == 0.0),pSVar8, in_x3);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar3 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LocalPlayerLife>__);
									ppWVar18 = &this._life_5__3;
									*ppWVar18 = pWVar3;
									func_0x026009b8(ppWVar18,pWVar3);
									pUVar14 = Wardraft_Weapons_LocalPlayerHead.Override;
									Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
									func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
									pUVar4 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pSVar8);
									ppUVar19 = &this._realHead_5__4;
									*ppUVar19 = pUVar4;
									func_0x026009b8(ppUVar19,pUVar4);
									Wardraft_Weapons_LocalPlayerHead.Override = pUVar14;
									func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,pUVar14);
									bVar1 = UnityEngine_Object.op_Inequality(*ppWVar18,null);
									if (!bVar1) {
										return false;
									}
									pUVar4 = *ppUVar19;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
									if (!bVar1) {
										return false;
									}
									Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar19;
									func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
									if (*ppWVar18 != null) {
										Wardraft_Combat_LocalPlayerLife.SpawnGun(*ppWVar18);
										Wardraft_Weapons_LocalPlayerHead.Override = pUVar14;
										func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,pUVar14);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar2 = 2;
										goto code_r0x02a133a0;
									}
								}
								break;
							}
						}
					}
		code_r0x02a136a8:
					ThrowIndexOutOfRangeException();
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._life_5__3 != null) {
				ppWVar17 = &this._gun_5__5;
				*ppWVar17 = this._life_5__3._LastSpawnGun_k__BackingField;
				func_0x026009b8(ppWVar17);
				x = *ppWVar17;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					if (__this_01 != null) {
						ppSVar10 = &"H: spawn gun missing";
						goto code_r0x02a131b0;
					}
				}
				else if (*ppWVar17 != null) {
					pWVar11 = (*ppWVar17)._Grabbable_k__BackingField;
					if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_ItemPlacementSelfTest.Gap(pWVar11,&this._gap_5__6,&this._inside_5__7,in_x3);
					if ((*ppWVar17 != null) && (pUVar4 = UnityEngine_Component.get_transform(*ppWVar17), pUVar4 != null)) {
						UVar34 = UnityEngine_Transform.get_position(pUVar4);
						if (this._realHead_5__4 != null) {
							UVar35 = UnityEngine_Transform.get_position(this._realHead_5__4);
							pUVar4 = this._realHead_5__4;
							(this._toGun_5__8).x = UVar34.x - UVar35.x;
							(this._toGun_5__8).y = UVar34.y - UVar35.y;
							(this._toGun_5__8).z = UVar34.z - UVar35.z;
							if (pUVar4 != null) {
								UVar34 = UnityEngine_Transform.get_forward(pUVar4);
								fVar29 = UVar34.z;
								fVar28 = UVar34.y;
								fVar27 = UVar34.x;
								pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar32 = (pUVar12.upVector).x;
								fVar31 = (pUVar12.upVector).y;
								fVar30 = (pUVar12.upVector).z;
								fVar23 = fVar30 * fVar30 + fVar32 * fVar32 + fVar31 * fVar31;
								if (UnityEngine_Mathf.Epsilon <= fVar23) {
									fVar25 = fVar29 * fVar30 + fVar27 * fVar32 + fVar28 * fVar31;
									fVar27 = fVar27 - (fVar32 * fVar25) / fVar23;
									fVar28 = fVar28 - (fVar31 * fVar25) / fVar23;
									fVar29 = fVar29 - (fVar30 * fVar25) / fVar23;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar30 = SQRT(fVar29 * fVar29 + fVar27 * fVar27 + fVar28 * fVar28);
								if (fVar30 <= 1e-05) {
									pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar27 = (pUVar12.zeroVector).x;
									fVar28 = (pUVar12.zeroVector).y;
									fVar29 = (pUVar12.zeroVector).z;
								}
								else {
									fVar27 = fVar27 / fVar30;
									fVar28 = fVar28 / fVar30;
									fVar29 = fVar29 / fVar30;
								}
								fVar31 = (this._toGun_5__8).x;
								fVar32 = (this._toGun_5__8).y;
								fVar30 = (this._toGun_5__8).z;
								pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar23 = (pUVar12.upVector).x;
								fVar33 = (pUVar12.upVector).y;
								fVar25 = (pUVar12.upVector).z;
								fVar24 = fVar25 * fVar25 + fVar23 * fVar23 + fVar33 * fVar33;
								if (UnityEngine_Mathf.Epsilon <= fVar24) {
									fVar26 = fVar30 * fVar25 + fVar31 * fVar23 + fVar32 * fVar33;
									fVar31 = fVar31 - (fVar23 * fVar26) / fVar24;
									fVar32 = fVar32 - (fVar33 * fVar26) / fVar24;
									fVar30 = fVar30 - (fVar25 * fVar26) / fVar24;
								}
								this._ahead_5__9 = fVar29 * fVar30 + fVar27 * fVar31 + fVar28 * fVar32;
								if (this._gun_5__5 != null) {
									pWVar15 = this._gun_5__5._Gun_k__BackingField;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pWVar15,null);
									pWVar21 = 0x0;
									if (bVar1) {
										if (((*ppWVar17 == null) || (pWVar15 = (*ppWVar17)._Gun_k__BackingField, pWVar15 == null)) || (pWVar13 = pWVar15.gun, pWVar13 == null)) break;
										pWVar21 = pWVar13.magazineWell;
									}
									this._well_5__10 = pWVar21;
									func_0x026009b8();
									pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
									this.__2__current = pIVar6;
									func_0x026009b8(&this.__2__current,pIVar6);
									iVar2 = 3;
		code_r0x02a133a0:
									this.__1__state = iVar2;
									return true;
								}
							}
						}
					}
				}
			}
			break;
		case 3:
			ppWVar17 = &this._gun_5__5;
			this.__1__state = -1;
			if ((*ppWVar17 == null) || (pWVar11 = (*ppWVar17)._Grabbable_k__BackingField, pWVar11 == null)) break;
			bVar1 = pWVar11._IsStowed_k__BackingField;
			if (bVar1 == false) {
				if (0.02 <= this._gap_5__6) {
					ok = false;
				}
				else if (this._inside_5__7 == false) {
					if (this._ahead_5__9 <= 0.2) {
						ok = false;
					}
					else if (1.0 <= this._ahead_5__9) {
						ok = false;
					}
					else {
						ok = (this._toGun_5__8).y < -0.3;
					}
				}
				else {
					ok = false;
				}
			}
			else {
				ok = true;
			}
			pSVar5 = func_0x02600adc(object___TypeInfo,4);
			acStack_ec[0] = bVar1;
			pIVar6 = func_0x02600b74(bool_TypeInfo,acStack_ec);
			if (pSVar5 == null) break;
			if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
			if ((int)pSVar5.Length == 0) goto code_r0x02a136a8;
			pSVar5[0] = pIVar6;
			func_0x026009b8(pSVar5.m_Items,pIVar6);
			SStack_e0._list._0_4_ = this._ahead_5__9;
			pIVar6 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
			if ((uint)pSVar5.Length < 2) goto code_r0x02a136a8;
			pSVar5[1] = pIVar6;
			func_0x026009b8(pSVar5.m_Items + 1,pIVar6);
			fStack_e4 = -(this._toGun_5__8).y;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_e4);
			if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
			if ((uint)pSVar5.Length < 3) goto code_r0x02a136a8;
			pSVar5[2] = pIVar6;
			func_0x026009b8(pSVar5.m_Items + 2,pIVar6);
			fStack_e8 = this._gap_5__6 * 100.0;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_e8);
			if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02a136ac;
			if ((uint)pSVar5.Length < 4) goto code_r0x02a136a8;
			pSVar5[3] = pIVar6;
			func_0x026009b8(pSVar5.m_Items + 3,pIVar6);
			pSVar8 = System_String.Format("H: spawn Glock on the back slot ({0}) or on the ground in front of the player ({1:F2} m ahead, {2:F2} m below the eyes, gap {3:F1} cm)",pSVar5);
			if (__this_01 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_01,ok,pSVar8,in_x3);
			ppWVar20 = &this._well_5__10;
			pWVar21 = *ppWVar20;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar21,null);
			if (bVar1) {
				if (*ppWVar20 == null) break;
				pWVar22 = (*ppWVar20)._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar22,null);
				if (!bVar1) goto code_r0x02a135cc;
				if ((*ppWVar20 == null) || (pWVar22 = (*ppWVar20)._Current_k__BackingField, pWVar22 == null)) break;
				bVar1 = pWVar22._Rounds_k__BackingField == pWVar22.capacity;
			}
			else {
		code_r0x02a135cc:
				bVar1 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_ItemPlacementSelfTest.Check(__this_01,bVar1,"H: spawn Glock has its full mag seated",in_x3);
				*ppWVar17 = 0x0;
				func_0x026009b8(ppWVar17,0);
				(this._toGun_5__8).z = 0.0;
				(this._toGun_5__8).x = 0.0;
				(this._toGun_5__8).y = 0.0;
				*ppWVar20 = 0x0;
				func_0x026009b8(ppWVar20,0);
				return false;
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemPlacementSelfTest_<CheckSceneSpawns>d__36_System_Collections_IEnumerator_Reset__);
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
private sealed class ItemPlacementSelfTest.<Test>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1169
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemPlacementSelfTest <>4__this; // 0x20
	private Transform <oldHead>5__2; // 0x28
	private Vector3 <realHeadPos>5__3; // 0x30
	private int <fixes0>5__4; // 0x3C
	private Vector3 <a>5__5; // 0x40
	private float[] <depths>5__6; // 0x50
	private float[] <speeds>5__7; // 0x58
	private int <idx>5__8; // 0x60
	[TupleElementNames(new[] { "g", "what" })]
	private List<ValueTuple<Grabbable, string>> <aItems>5__9; // 0x68
	private Vector3 <bo>5__10; // 0x70
	private List<Grabbable> <bItems>5__11; // 0x80
	private float[] <thinSpeeds>5__12; // 0x88
	private Grabbable <half>5__13; // 0x90
	private Vector3 <co>5__14; // 0x98
	private List<ValueTuple<Grabbable, string>> <cItems>5__15; // 0xA8
	[TupleElementNames(new[] { "y", "vy", "what" })]
	private ValueTuple<float, float, string>[] <cases>5__16; // 0xB0
	private Vector3 <groundSpot>5__17; // 0xB8
	private bool <hasGround>5__18; // 0xC4
	private Vector3 <eo>5__19; // 0xC8
	private List<Magazine> <ejected>5__20; // 0xD8
	private int <rescues0>5__21; // 0xE0
	private int <impacts0>5__22; // 0xE4
	private Grabbable <lostMag>5__23; // 0xE8
	private Vector3 <valid>5__24; // 0xF0
	private Vector3 <go>5__25; // 0xFC
	private string[] <>7__wrap25; // 0x108
	private int <>7__wrap26; // 0x110
	private string <key>5__28; // 0x118
	private float[] <>7__wrap28; // 0x120
	private int <>7__wrap29; // 0x128
	private float <d>5__31; // 0x12C
	private float[] <>7__wrap31; // 0x130
	private int <>7__wrap32; // 0x138
	private float <s>5__34; // 0x13C
	private float <x>5__35; // 0x140
	private Grabbable <g>5__36; // 0x148
	private List<Grabbable> <dItems>5__37; // 0x150
	private Vector3 <p>5__38; // 0x158
	private string <magKey>5__39; // 0x168
	private Grabbable <mag>5__40; // 0x170
	private MagazineWell <well>5__41; // 0x178
	[TupleElementNames(new[] { "key", "spot", "surface", "what" })]
	private ValueTuple<string, Vector3, float, string>[] <>7__wrap41; // 0x180
	[TupleElementNames(new[] { "key", "spot", "surface", "what" })]
	private ValueTuple<string, Vector3, float, string> <s>5__43; // 0x188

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
		Wardraft_Interaction_Grabbable_o **ppWVar1;
		int iVar2;
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		UnityEngine_Vector3_o p;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_object__object__o item_00;
		bool bVar5;
		bool bVar6;
		int iVar7;
		uint uVar8;
		UnityEngine_Rigidbody_o *pUVar9;
		Wardraft_Weapons_Magazine_o *pWVar10;
		System_Collections_Generic_List_Grabbable__o *pSVar11;
		System_Collections_Generic_List_Vector3__o *__this_00;
		UnityEngine_Object_o *pUVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		UnityEngine_Transform_o *pUVar15;
		Il2CppObject *pIVar16;
		System_String_o **ppSVar17;
		System_String_o **ppSVar18;
		System_Collections_Generic_List_SpawnPoint__o *__this_01;
		UnityEngine_Collider_o *pUVar19;
		System_String_array *pSVar20;
		UnityEngine_GameObject_o *pUVar21;
		System_String_o **ppSVar22;
		System_Object_array *args;
		Wardraft_Dev_ItemPlacementSelfTest_c *pWVar23;
		System_Object_array *pSVar24;
		long lVar25;
		System_Collections_IEnumerator_o *pSVar26;
		undefined8 uVar27;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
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
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar28;
		MethodInfo *pMVar29;
		int iVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		Wardraft_Weapons_Magazine_array *pWVar32;
		Wardraft_Interaction_ItemWorldGuard_StaticFields *pWVar33;
		System_ValueTuple_float__float__string__array *pSVar34;
		System_ValueTuple_Grabbable__string__array *pSVar35;
		Wardraft_Interaction_Grabbable_array *pWVar36;
		UnityEngine_Vector3_array *pUVar37;
		Wardraft_Dev_ItemPlacementSelfTest_StaticFields *pWVar38;
		uint uVar39;
		System_Single_array *pSVar40;
		System_ValueTuple_string__Vector3__float__string__array *pSVar41;
		System_Text_StringBuilder_o *pSVar42;
		Wardraft_Dev_ItemPlacementSelfTest_o *__this_02;
		UnityEngine_Transform_o **ppUVar43;
		Wardraft_Weapons_MagazineWell_o *pWVar44;
		UnityEngine_Collider_array *pUVar45;
		System_String_o *pSVar46;
		UnityEngine_Transform_o **ppUVar47;
		System_Collections_Generic_List_Magazine__o *pSVar48;
		System_Collections_Generic_List_ValueTuple_Grabbable__string___o *pSVar49;
		Wardraft_Interaction_Grabbable_o *pWVar50;
		UnityEngine_Vector3_o *pUVar51;
		Wardraft_Dev_ItemPlacementSelfTest_o *__this_03;
		Wardraft_Interaction_HandGrabber_o *pWVar52;
		System_String_o **ppSVar53;
		System_String_o *pSVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		undefined4 uVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		undefined8 in_d2;
		undefined4 uVar71;
		undefined4 uVar72;
		undefined4 uVar73;
		float fVar74;
		undefined4 uVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		undefined4 uVar81;
		undefined4 uVar82;
		undefined4 uVar83;
		undefined4 uVar84;
		float fVar85;
		undefined4 uVar86;
		undefined4 uVar87;
		float fVar88;
		float fVar89;
		undefined4 uVar90;
		float fVar91;
		undefined4 uVar92;
		float fVar93;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o inheritedVelocity;
		UnityEngine_Vector3_o itemPos;
		UnityEngine_Vector3_o itemPos_00;
		UnityEngine_Vector3_o itemPos_01;
		UnityEngine_Vector3_o itemPos_02;
		UnityEngine_Vector3_o itemPos_03;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o itemPos_04;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		UnityEngine_Vector3_o center_01;
		UnityEngine_Vector3_o headPos;
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o UVar94;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o pos_00;
		UnityEngine_Vector3_o headPos_00;
		UnityEngine_Vector3_o pos_01;
		UnityEngine_Vector3_o headPos_01;
		UnityEngine_Vector3_o pos_02;
		UnityEngine_Vector3_o UVar95;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o center_02;
		UnityEngine_Vector3_o center_03;
		UnityEngine_Vector3_o center_04;
		UnityEngine_Vector3_o center_05;
		UnityEngine_Vector3_o headPos_02;
		UnityEngine_Vector3_o pos_03;
		UnityEngine_Vector3_o pos_04;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o headPos_03;
		UnityEngine_Vector3_o pos_05;
		UnityEngine_Vector3_o center_06;
		UnityEngine_Vector3_o center_07;
		UnityEngine_Vector3_o UVar96;
		UnityEngine_Vector3_o headPos_04;
		UnityEngine_Vector3_o pos_06;
		UnityEngine_Vector3_o headPos_05;
		UnityEngine_Vector3_o pos_07;
		UnityEngine_Quaternion_o UVar97;
		UnityEngine_Vector3_o velocity;
		UnityEngine_Vector3_o velocity_00;
		UnityEngine_Vector3_o velocity_01;
		UnityEngine_Vector3_o velocity_02;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o handPos;
		UnityEngine_Vector3_o handPos_00;
		UnityEngine_Vector3_o handPos_01;
		UnityEngine_Vector3_o halfExtents;
		UnityEngine_Vector3_o halfExtents_00;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		UnityEngine_Vector3_o handPos_02;
		UnityEngine_Vector3_o handPos_03;
		UnityEngine_Vector3_o size_04;
		UnityEngine_Vector3_o size_05;
		UnityEngine_Vector3_o size_06;
		UnityEngine_Vector3_o size_07;
		UnityEngine_Vector3_o handPos_04;
		UnityEngine_Vector3_o handPos_05;
		System_String_o *pSStack_300;
		undefined8 uStack_2f8;
		undefined8 uStack_2f0;
		System_String_o *pSStack_2e8;
		System_String_o *pSStack_2e0;
		System_String_o *pSStack_2d8;
		undefined8 uStack_2d0;
		System_String_o *pSStack_2c8;
		System_String_o *pSStack_2c0;
		System_String_o *pSStack_2b8;
		undefined8 uStack_2b0;
		System_String_o *pSStack_2a8;
		System_String_o *pSStack_2a0;
		System_String_o *pSStack_298;
		undefined8 uStack_290;
		System_String_o *pSStack_288;
		System_String_o *pSStack_280;
		System_String_o *pSStack_278;
		undefined8 uStack_270;
		System_String_o *pSStack_268;
		System_String_o *pSStack_260;
		System_String_o *pSStack_258;
		undefined8 uStack_250;
		System_String_o *pSStack_248;
		System_String_o *pSStack_240;
		System_String_o *pSStack_238;
		undefined8 uStack_230;
		System_String_o *pSStack_228;
		System_String_o *pSStack_220;
		System_String_o *pSStack_218;
		undefined8 uStack_210;
		System_String_o *pSStack_208;
		System_String_o *pSStack_200;
		System_String_o *pSStack_1f8;
		undefined8 uStack_1f0;
		System_String_o *pSStack_1e8;
		System_String_o *pSStack_1e0;
		undefined8 uStack_1d8;
		Wardraft_Interaction_Grabbable_o *pWStack_1d0;
		System_String_o *pSStack_1c8;
		undefined1 auStack_1c0 [4];
		float fStack_1bc;
		float fStack_1b8;
		float fStack_1b4;
		undefined8 uStack_1b0;
		System_String_o *pSStack_1a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_1a0;
		float fStack_184;
		System_Collections_Generic_List_Enumerator_T__o SStack_180;
		float afStack_168 [2];
		UnityEngine_RaycastHit_o UStack_160;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		undefined8 uStack_110;
		float fStack_108;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		System_String_o *pSStack_e8;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		System_String_o *pSStack_a8;

		uVar72 = (undefined4)((ulong)in_d2 >> 0x20);
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._list = 0x0;
		SStack_e0._current = 0x0;
		fStack_108 = 0.0;
		uStack_110 = 0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._list = 0x0;
		SStack_130._current = 0x0;
		afStack_168[0] = 0.0;
		afStack_168[1] = 0.0;
		SStack_180._index = 0;
		SStack_180._version = 0;
		SStack_180._list = 0x0;
		SStack_180._current = 0x0;
		fStack_184 = 0.0;
		SStack_1a0._list = 0x0;
		SStack_1a0._index = 0;
		SStack_1a0._version = 0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._list = 0x0;
		pSStack_a8 = 0x0;
		SStack_c0._current = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._list = 0x0;
		pSStack_e8 = 0x0;
		SStack_100._current = 0x0;
		UStack_160.m_UV.y = 0.0;
		UStack_160.m_Collider = 0;
		UStack_160.m_UV.x = 0.0;
		UStack_160.m_Point.z = 0.0;
		UStack_160.m_Normal.x = 0.0;
		UStack_160.m_Point.x = 0.0;
		UStack_160.m_Point.y = 0.0;
		UStack_160.m_FaceID = 0;
		UStack_160.m_Distance = 0.0;
		UStack_160.m_Normal.y = 0.0;
		UStack_160.m_Normal.z = 0.0;
		SStack_1a0._current = 0x0;
		if (0x13 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ItemPlacementSelfTest._Running_k__BackingField = true;
			if (__this_02 != null) {
				__this_02.failures = 0;
				pSVar42 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar42,"=== Item placement self-test ===\n");
				__this_02.report = pSVar42;
				func_0x026009b8(&__this_02.report,pSVar42);
				pUVar21 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar21,"__ItemPlacementTest");
				if (pUVar21 != null) {
					pUVar15 = UnityEngine_GameObject.get_transform(pUVar21);
					ppUVar47 = &__this_02.root;
					*ppUVar47 = pUVar15;
					func_0x026009b8(ppUVar47,pUVar15);
					pUVar21 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar21,"TestHead");
					if (pUVar21 != null) {
						pUVar15 = UnityEngine_GameObject.get_transform(pUVar21);
						ppUVar43 = &__this_02.head;
						*ppUVar43 = pUVar15;
						func_0x026009b8(ppUVar43,pUVar15);
						if (*ppUVar43 != null) {
							UnityEngine_Transform.SetParent(*ppUVar43,*ppUVar47,false);
							pUVar21 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar21,"TestHand");
							if ((pUVar21 != null) && (pUVar15 = UnityEngine_GameObject.get_transform(pUVar21), pUVar15 != null)) {
								pMVar29 = 0x0;
								UnityEngine_Transform.SetParent(pUVar15,__this_02.root,false);
								pWVar52 =  UnityEngine_GameObject.AddComponent<object>(pUVar21, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
								__this_02.hand = pWVar52;
								func_0x026009b8();
								this._oldHead_5__2 = Wardraft_Weapons_LocalPlayerHead.Override;
								func_0x026009b8();
								pUVar15 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pMVar29);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pMVar29 = 0x0;
								bVar5 = UnityEngine_Object.op_Inequality(pUVar15,null);
								if (bVar5) {
									if (pUVar15 == null) break;
									UVar94 = UnityEngine_Transform.get_position(pUVar15);
									fVar88 = UVar94.z;
									fVar85 = UVar94.y;
									fVar91 = UVar94.x;
								}
								else {
									pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar91 = (pUVar31.zeroVector).x;
									fVar85 = (pUVar31.zeroVector).y;
									fVar88 = (pUVar31.zeroVector).z;
								}
								(this._realHeadPos_5__3).x = fVar91;
								(this._realHeadPos_5__3).y = fVar85;
								(this._realHeadPos_5__3).z = fVar88;
								Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar43;
								func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this._fixes0_5__4 = Wardraft_Interaction_ItemPlacement.PathFixes;
								if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar38 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
								fVar85 = (pWVar38.Origin).y;
								fVar91 = (pWVar38.Origin).z;
								(this._a_5__5).x = (pWVar38.Origin).x;
								(this._a_5__5).y = fVar85;
								(this._a_5__5).z = fVar91;
								center_06.y = (this._a_5__5).y + -0.25;
								center_06.x = (this._a_5__5).x + 0.0;
								center_06.z = (this._a_5__5).z + 2.0;
								size_04.z = 8.0;
								size_04.x = 8.0;
								size_04.y = 0.5;
								Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"A_Floor",center_06,size_04,pMVar29);
								center_07.x = (this._a_5__5).x + 0.0;
								center_07.y = (this._a_5__5).y + 1.5;
								center_07.z = (this._a_5__5).z + 0.75;
								size_05.z = 0.3;
								size_05.x = 6.0;
								size_05.y = 3.0;
								Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"A_Wall",center_07,size_05,pMVar29);
								pSVar40 = func_0x02600adc(float___TypeInfo,3);
								pSVar14 = 0x0;
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar40, _Field_<PrivateImplementationDetails>_41F66D46ABE17600AE8EAB0FB2E56C3F2B962BF28CB5375CE77B17ABF0467FB1);
								this._depths_5__6 = pSVar40;
								func_0x026009b8(&this._depths_5__6,pSVar40);
								pSVar40 = func_0x02600adc(float___TypeInfo,3);
								if (pSVar40 != null) {
									uVar39 = (uint)pSVar40.Length;
									if ((1 < uVar39) && (pSVar40[1] = 3.0, uVar39 != 2)) {
										pSVar40[2] = 8.0;
										this._speeds_5__7 = pSVar40;
										func_0x026009b8();
										this._idx_5__8 = 0;
										pSVar49 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_TypeInfo);
										System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(pSVar49,  Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>__ctor__);
										this._aItems_5__9 = pSVar49;
										func_0x026009b8(&this._aItems_5__9,pSVar49);
										pSVar20 = func_0x02600adc(string___TypeInfo,2);
										if (pSVar20 == null) break;
										if ((int)pSVar20.Length != 0) {
											pSVar20[0] = "GlockMag";
											func_0x026009b8(pSVar20.m_Items);
											if (1 < (uint)pSVar20.Length) {
												pSVar20[1] = "Glock";
												func_0x026009b8();
												this.__7__wrap25 = pSVar20;
												func_0x026009b8(&this.__7__wrap25,pSVar20);
												uVar39 = 0;
												this.__7__wrap26 = 0;
												while (pSVar20 = this.__7__wrap25, pSVar20 != null) {
													uVar8 = (uint)pSVar20.Length;
													if ((int)uVar8 <= (int)uVar39) {
														this.__7__wrap25 = 0x0;
														func_0x026009b8(&this.__7__wrap25,0);
														pIVar13 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
														UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
														this.__2__current = pIVar13;
														func_0x026009b8(&this.__2__current,pIVar13);
														iVar7 = 2;
														goto code_r0x02a18ffc;
													}
													if (uVar8 <= uVar39) goto code_r0x02a19038;
													this._key_5__28 = pSVar20[(int)uVar39];
													func_0x026009b8(&this._key_5__28);
													this.__7__wrap28 = this._depths_5__6;
													func_0x026009b8(&this.__7__wrap28);
													uVar39 = 0;
													this.__7__wrap29 = 0;
													while( true ) {
														pSVar40 = this.__7__wrap28;
														if (pSVar40 == null) goto code_r0x02a19034;
														uVar8 = (uint)pSVar40.Length;
														if ((int)uVar8 <= (int)uVar39) break;
														if (uVar8 <= uVar39) goto code_r0x02a19038;
														this._d_5__31 = pSVar40[(int)uVar39];
														this.__7__wrap31 = this._speeds_5__7;
														func_0x026009b8(&this.__7__wrap31);
														uVar39 = 0;
														this.__7__wrap32 = 0;
														pMVar29 = extraout_x1_25;
		code_r0x02a18b70:
														pSVar40 = this.__7__wrap31;
														if (pSVar40 == null) goto code_r0x02a19034;
														uVar8 = (uint)pSVar40.Length;
														if ((int)uVar39 < (int)uVar8) {
															if (uVar8 <= uVar39) goto code_r0x02a19038;
															iVar7 = this._idx_5__8;
															fVar91 = pSVar40[(int)uVar39];
															this._idx_5__8 = iVar7 + 1;
															this._s_5__34 = fVar91;
															fVar91 = (float)(iVar7 % 9) * 0.6 + -2.5;
															this._x_5__35 = fVar91;
															if (__this_02 != null) {
																fVar88 = (this._a_5__5).z;
																fVar93 = (this._a_5__5).x;
																fVar85 = (this._a_5__5).y;
																headPos_04.z = fVar88 + 0.0;
																handPos_04.z = fVar88 + 0.45;
																handPos_04.y = fVar85 + 1.2;
																headPos_04.y = fVar85 + 1.6;
																handPos_04.x = fVar93 + fVar91 + 0.15;
																headPos_04.x = fVar93 + fVar91;
																Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_04,handPos_04,pMVar29);
																fVar93 = this._x_5__35;
																fVar91 = (this._a_5__5).x;
																fVar85 = (this._a_5__5).y;
																fVar88 = (this._a_5__5).z;
																fVar89 = this._d_5__31;
																pSVar46 = this._key_5__28;
																pos_06.y = fVar85 + 1.2;
																pos_06.x = fVar91 + fVar93 + 0.15;
																pos_06.z = fVar88 + fVar89;
																pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar46,pos_06, UnityEngine_Quaternion. identityQuaternion,pSVar14);
																this._g_5__36 = pWVar50;
																func_0x026009b8(&this._g_5__36);
																this.__2__current = 0x0;
																func_0x026009b8(&this.__2__current,0);
																this.__1__state = 1;
																return true;
															}
															goto code_r0x02a19034;
														}
														this.__7__wrap31 = 0x0;
														func_0x026009b8(&this.__7__wrap31,0);
														uVar39 = this.__7__wrap29 + 1;
														this.__7__wrap29 = uVar39;
													}
													this.__7__wrap28 = 0x0;
													func_0x026009b8(&this.__7__wrap28,0);
													this._key_5__28 = 0x0;
													func_0x026009b8(&this._key_5__28,0);
													uVar39 = this.__7__wrap26 + 1;
													this.__7__wrap26 = uVar39;
												}
												break;
											}
										}
									}
									goto code_r0x02a19038;
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			pWVar50 = this._g_5__36;
			fVar91 = (this._a_5__5).x;
			fVar85 = (this._a_5__5).y;
			fVar93 = (this._a_5__5).z;
			fVar88 = this._x_5__35;
			fVar89 = this._d_5__31;
			if (__this_02 != null) {
				fVar74 = this._s_5__34;
				itemPos_01.z = fVar93 + fVar89;
				itemPos_01.y = fVar85 + 1.2;
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				itemPos_01.x = fVar91 + fVar88 + 0.15;
				velocity_00.z = fVar74 * (pUVar31.forwardVector).z;
				velocity_00.y = fVar74 * (pUVar31.forwardVector).y;
				velocity_00.x = fVar74 * (pUVar31.forwardVector).x;
				Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos_01,velocity_00,in_x2);
				pWVar50 = this._g_5__36;
				pMVar29 = extraout_x1_08;
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar29 = extraout_x1_09;
				}
				Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,pMVar29);
				fVar91 = fStack_1b8;
				fVar85 = uStack_1b0._4_4_;
				pSVar49 = this._aItems_5__9;
				pWVar50 = this._g_5__36;
				pSVar14 = this._key_5__28;
				pSStack_200 = CONCAT44(pSStack_200._4_4_,this._d_5__31 + -0.6);
				pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_200);
				pSStack_240 = CONCAT44(pSStack_240._4_4_,this._s_5__34);
				pIVar16 = func_0x02600b74(float_TypeInfo,&pSStack_240);
				pSVar14 = System_String.Format("{0} pushed {1:F2} m into/through the wall, thrown {2} m/s",pSVar14,pIVar13,pIVar16);
				auStack_1c0 = (undefined1  [4])0x0;
				fStack_1bc = 0.0;
				fStack_1b8 = 0.0;
				fStack_1b4 = 0.0;
				pMVar28 = Method_System_ValueTuple<Grabbable,_string>__ctor__;
				System_ValueTuple<object,_object>.ctor(auStack_1c0,pWVar50, pSVar14, Method_System_ValueTuple<Grabbable,_string>__ctor__);
				pMVar29 = Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_Add__;
				if (pSVar49 != null) {
					pSVar14 = CONCAT44(fStack_1b4,fStack_1b8);
					item.Item1._4_4_ = fStack_1bc;
					item.Item1._0_4_ = auStack_1c0;
					item.Item2._0_4_ = fStack_1b8;
					item.Item2._4_4_ = fStack_1b4;
					pSVar35 = pSVar49._items;
					pSVar49._version = pSVar49._version + 1;
					if (pSVar35 != null) {
						uVar39 = pSVar49._size;
						if (uVar39 < (uint)pSVar35.Length) {
							pSVar49._size = uVar39 + 1;
							pSVar35[(int)uVar39].Item1 = CONCAT44(fStack_1bc,auStack_1c0);
							pSVar35[(int)uVar39].Item2 = pSVar14;
							func_0x026009b8(pSVar35.m_Items + (int)uVar39,0);
						}
						else {
							pMVar28 = *(MethodInfo **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar49,item, pMVar28);
						}
						if (fVar91 + fVar85 <= (this._a_5__5).z + 0.6) {
		code_r0x02a16244:
							if (this._idx_5__8 * 0x38e38e39 + 0xe38e38eU < 0x1c71c71d) {
								this._idx_5__8 = 0;
							}
							this._g_5__36 = 0x0;
							func_0x026009b8(&this._g_5__36,0);
							uVar39 = this.__7__wrap32 + 1;
							this.__7__wrap32 = uVar39;
							pMVar29 = extraout_x1_20;
							goto code_r0x02a18b70;
						}
						pSVar24 = func_0x02600adc(object___TypeInfo,4);
						if (pSVar24 != null) {
							pSVar14 = this._key_5__28;
							if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
							if ((int)pSVar24.Length != 0) {
								pSVar24[0] = pSVar14;
								func_0x026009b8(pSVar24.m_Items,pSVar14);
								auStack_1c0 = (undefined1  [4])this._d_5__31;
								pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
								if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
								if (1 < (uint)pSVar24.Length) {
									pSVar24[1] = pIVar13;
									func_0x026009b8(pSVar24.m_Items + 1,pIVar13);
									pSStack_200 = CONCAT44(pSStack_200._4_4_,this._s_5__34);
									pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_200);
									if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
									if (2 < (uint)pSVar24.Length) {
										pSVar24[2] = pIVar13;
										func_0x026009b8(pSVar24.m_Items + 2,pIVar13);
										pSStack_240 =  CONCAT44(pSStack_240._4_4_,(fVar91 + fVar85) - (this._a_5__5).z);
										pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_240);
										if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
										if (3 < (uint)pSVar24.Length) {
											pSVar24[3] = pIVar13;
											func_0x026009b8(pSVar24.m_Items + 3,pIVar13);
											pSVar14 = System_String.Format("A: {0} depth {1} speed {2}: released inside/behind the wall (max z {3:F3})",pSVar24);
											Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,false,pSVar14,pMVar28);
											goto code_r0x02a16244;
										}
									}
								}
							}
							goto code_r0x02a19038;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._aItems_5__9 == null) break;
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_1c0, this._aItems_5__9,  Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_GetEnumerator__);
			SStack_c0._version = (int)fStack_1b4;
			SStack_c0._index = (int)fStack_1b8;
			SStack_c0._list = CONCAT44(fStack_1bc,auStack_1c0);
			pSStack_a8 = pSStack_1a8;
			SStack_c0._current = uStack_1b0;
			iVar7 = 0;
			while (bVar5 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Grabbable,_string>>_MoveNext__), pSVar14 = pSStack_a8, pIVar13 = SStack_c0._current, bVar5) {
				pMVar29 = extraout_x1_03;
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar29 = extraout_x1_04;
				}
				Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pIVar13, pMVar29);
				fVar91 = (this._a_5__5).z;
				fVar85 = fStack_1bc - (float)uStack_1b0;
				if ((fVar91 + 0.605 < fStack_1b8 + uStack_1b0._4_4_) || (fVar85 < (this._a_5__5).y + -0.01)) {
					iVar7 = iVar7 + 1;
					auStack_1c0 = (undefined1  [4])((fStack_1b8 + uStack_1b0._4_4_) - fVar91);
					pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
					pSStack_200 = CONCAT44(pSStack_200._4_4_,fVar85 - (this._a_5__5).y);
					pIVar16 = func_0x02600b74(float_TypeInfo,&pSStack_200);
					pSVar46 = System_String.Format(" → ended at z {0:F2}, y {1:F2}",pIVar13,pIVar16);
					in_x3 = 0x0;
					pSVar14 = System_String.Concat("A: ",pSVar14,pSVar46);
					Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,false,pSVar14,in_x3);
				}
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Grabbable,_string>>_Dispose__);
			if (this._aItems_5__9 == null) break;
			auStack_1c0 = (undefined1  [4])this._aItems_5__9._size;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_1c0);
			pSVar14 = System_String.Format("A: {0} releases/throws through a 30 cm wall (mag + gun, 3 depths, 0/3/8 m/s): all stay on the player's side, on the floor",pIVar13);
			if (__this_02 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar7 == 0,pSVar14,in_x3);
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = this._fixes0_5__4;
			iVar30 = Wardraft_Interaction_ItemPlacement.PathFixes;
			iVar2 = iVar30 - iVar7;
			pSStack_200 = CONCAT44(pSStack_200._4_4_,iVar2);
			pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_200);
			pSVar14 = System_String.Format("A: the head → shoulder → hand → item check fixed {0} releases",pIVar13);
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar2 != 0 && iVar7 <= iVar30,pSVar14,in_x3);
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar38 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
			uVar59 = (pWVar38.Origin).x;
			uVar65 = (pWVar38.Origin).y;
			fVar91 = (pWVar38.Origin).z + 0.0;
			(this._bo_5__10).x = (float)uVar59 + 20.0;
			(this._bo_5__10).y = (float)uVar65 + 0.0;
			(this._bo_5__10).z = fVar91;
			center_00.x = (float)uVar59 + 20.0 + 0.0;
			center_00.z = fVar91 + 2.0;
			center_00.y = (float)uVar65 + 0.0 + -0.25;
			size_00.z = 8.0;
			size_00.x = 8.0;
			size_00.y = 0.5;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"B_Floor",center_00,size_00,pSVar14);
			center_01.x = (this._bo_5__10).x + 0.0;
			center_01.y = (this._bo_5__10).y + 1.5;
			center_01.z = (this._bo_5__10).z + 0.61;
			size_01.z = 0.02;
			size_01.x = 6.0;
			size_01.y = 3.0;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"B_Wall",center_01,size_01,pSVar14);
			pSVar11 =  func_0x02600c80(System_Collections_Generic_List<Grabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar11, Method_System_Collections_Generic_List<Grabbable>__ctor__);
			this._bItems_5__11 = pSVar11;
			func_0x026009b8(&this._bItems_5__11,pSVar11);
			pSVar40 = func_0x02600adc(float___TypeInfo,3);
			in_x2 = 0x0;
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar40, _Field_<PrivateImplementationDetails>_86DB2FAC0D61CD4AA52DDBB7550F93BB0D7728E09BCA00BF1CE2B81662C7EAC2);
			this._thinSpeeds_5__12 = pSVar40;
			func_0x026009b8(&this._thinSpeeds_5__12,pSVar40);
			uVar39 = 0;
			this.__7__wrap26 = 0;
			pMVar29 = extraout_x1_17;
			goto code_r0x02a168c4;
		case 3:
			this.__1__state = -1;
			pWVar50 = this._g_5__36;
			fVar91 = (this._bo_5__10).x;
			fVar85 = (this._bo_5__10).y;
			fVar88 = (this._bo_5__10).z;
			fVar93 = this._d_5__31;
			pSVar40 = this._thinSpeeds_5__12;
			if (pSVar40 == null) break;
			uVar39 = this.__7__wrap26 % 3;
			if ((uint)pSVar40.Length <= uVar39) goto code_r0x02a19038;
			fVar89 = pSVar40[(int)uVar39];
			pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar90 = (pUVar31.forwardVector).x;
			uVar92 = (pUVar31.forwardVector).y;
			fVar74 = (pUVar31.forwardVector).z;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			if (__this_02 == null) break;
			uVar75 = (pUVar31.downVector).x;
			uVar76 = (pUVar31.downVector).y;
			itemPos_00.x = fVar91 + fVar93;
			velocity.z = fVar74 * fVar89 + (pUVar31.downVector).z;
			velocity.x = (float)uVar90 * fVar89 + (float)uVar75;
			itemPos_00.y = fVar85 + 1.2;
			itemPos_00.z = fVar88 + 0.4;
			velocity.y = (float)uVar92 * fVar89 + (float)uVar76;
			Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos_00,velocity,in_x2);
			pMVar29 = Method_System_Collections_Generic_List<Grabbable>_Add__;
			pSVar11 = this._bItems_5__11;
			if (pSVar11 == null) break;
			pWVar50 = this._g_5__36;
			pWVar36 = pSVar11._items;
			pSVar11._version = pSVar11._version + 1;
			if (pWVar36 == null) break;
			uVar39 = pSVar11._size;
			if (uVar39 < (uint)pWVar36.Length) {
				pSVar11._size = uVar39 + 1;
				pWVar36[(int)uVar39] = pWVar50;
				func_0x026009b8(pWVar36.m_Items + (int)uVar39);
			}
			else {
				in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<object>.AddWithResize(pSVar11,pWVar50, in_x2);
			}
			this._g_5__36 = 0x0;
			func_0x026009b8(&this._g_5__36,0);
			uVar39 = this.__7__wrap26 + 1;
			this.__7__wrap26 = uVar39;
			pMVar29 = method_00;
			if (5 < (int)uVar39) {
				fVar85 = (this._bo_5__10).y;
				fVar91 = (this._bo_5__10).z;
				handPos_01.z = fVar91 + 0.5;
				headPos_01.z = fVar91 + 0.0;
				headPos_01.x = (this._bo_5__10).x + 2.4;
				handPos_01.y = fVar85 + 1.2;
				headPos_01.y = fVar85 + 1.6;
				handPos_01.x = headPos_01.x;
				Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_01,handPos_01,method_00);
				fVar91 = (this._bo_5__10).x;
				fVar85 = (this._bo_5__10).y;
				fVar88 = (this._bo_5__10).z;
				pos_02.y = fVar85 + 1.2;
				pos_02.x = fVar91 + 2.4;
				pos_02.z = fVar88 + 0.61;
				pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,"GlockMag",pos_02, UnityEngine_Quaternion.identityQuaternion,in_x2);
				this._half_5__13 = pWVar50;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 4;
				goto code_r0x02a18ffc;
			}
		code_r0x02a168c4:
			fVar91 = (this._bo_5__10).z;
			headPos_00.z = fVar91 + 0.0;
			handPos_00.z = fVar91 + 0.35;
			fVar88 = (this._bo_5__10).x;
			fVar85 = (this._bo_5__10).y;
			fVar91 = (float)(int)uVar39 * 0.6 + -1.5;
			ppSVar17 = &"GlockMag";
			if ((uVar39 & 1) != 0) {
				ppSVar17 = &"TEC9Mag";
			}
			this._d_5__31 = fVar91;
			pSVar14 = *ppSVar17;
			headPos_00.x = fVar91 + fVar88;
			headPos_00.y = fVar85 + 1.6;
			handPos_00.y = fVar85 + 1.2;
			handPos_00.x = headPos_00.x;
			Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_00,handPos_00,pMVar29);
			fVar91 = (this._bo_5__10).x;
			fVar85 = (this._bo_5__10).y;
			fVar88 = (this._bo_5__10).z;
			fVar93 = this._d_5__31;
			pos_01.y = fVar85 + 1.2;
			pos_01.x = fVar91 + fVar93;
			pos_01.z = fVar88 + 0.4;
			pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar14,pos_01, UnityEngine_Quaternion.identityQuaternion,in_x2);
			this._g_5__36 = pWVar50;
			func_0x026009b8(&this._g_5__36);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 3;
		code_r0x02a18ffc:
			this.__1__state = iVar7;
			return true;
		case 4:
			this.__1__state = -1;
			pWVar50 = this._half_5__13;
			fVar91 = (this._bo_5__10).x;
			fVar85 = (this._bo_5__10).y;
			fVar88 = (this._bo_5__10).z;
			if (__this_02 != null) {
				itemPos.x = fVar91 + 2.4;
				itemPos.y = fVar85 + 1.2;
				itemPos.z = fVar88 + 0.61;
				Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos,UnityEngine_Vector3.zeroVector, in_x2);
				pMVar29 = Method_System_Collections_Generic_List<Grabbable>_Add__;
				pSVar11 = this._bItems_5__11;
				if (pSVar11 != null) {
					pWVar50 = this._half_5__13;
					pWVar36 = pSVar11._items;
					pSVar11._version = pSVar11._version + 1;
					if (pWVar36 != null) {
						uVar39 = pSVar11._size;
						if (uVar39 < (uint)pWVar36.Length) {
							pSVar11._size = uVar39 + 1;
							pWVar36[(int)uVar39] = pWVar50;
							func_0x026009b8(pWVar36.m_Items + (int)uVar39);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar11,pWVar50, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
						}
						pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
						this.__2__current = pIVar13;
						func_0x026009b8(&this.__2__current,pIVar13);
						iVar7 = 5;
						goto code_r0x02a18ffc;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this._bItems_5__11 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_1c0, this._bItems_5__11,  Method_System_Collections_Generic_List<Grabbable>_GetEnumerator__);
				SStack_e0._version = (int)fStack_1b4;
				SStack_e0._index = (int)fStack_1b8;
				SStack_e0._list = CONCAT44(fStack_1bc,auStack_1c0);
				SStack_e0._current = uStack_1b0;
				iVar7 = 0;
				while( true ) {
					bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_MoveNext__);
					pIVar13 = SStack_e0._current;
					if (!bVar5) break;
					pMVar29 = extraout_x1_10;
					if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar29 = extraout_x1_11;
					}
					Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pIVar13, pMVar29);
					if ((this._bo_5__10).z + 0.605 < fStack_1b8 + uStack_1b0._4_4_) {
						iVar7 = iVar7 + 1;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_Dispose__);
				pSStack_300 = CONCAT44(pSStack_300._4_4_,iVar7);
				pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_300);
				pSVar14 = System_String.Format("B: 7 mags thrown at / released half through a 2 cm wall (up to 10 m/s): {0} got through",pIVar13);
				if (__this_02 != null) {
					Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar7 == 0,pSVar14,in_x3);
					if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar38 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
					uVar58 = (pWVar38.Origin).x;
					uVar64 = (pWVar38.Origin).y;
					center.z = (pWVar38.Origin).z + 0.0;
					(this._co_5__14).x = (float)uVar58 + 40.0;
					(this._co_5__14).y = (float)uVar64 + 0.0;
					(this._co_5__14).z = center.z;
					center.x = (float)uVar58 + 40.0 + 0.0;
					center.y = (float)uVar64 + 0.0 + -0.25;
					size.z = 8.0;
					size.x = 8.0;
					size.y = 0.5;
					Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"C_Floor",center,size,pSVar14);
					pSVar49 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_TypeInfo);
					System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(pSVar49,  Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>__ctor__);
					this._cItems_5__15 = pSVar49;
					func_0x026009b8(&this._cItems_5__15,pSVar49);
					pSVar34 =  func_0x02600adc(System_ValueTuple<float,_float,_string>___TypeInfo,5);
					auStack_1c0 = (undefined1  [4])0x0;
					fStack_1bc = 0.0;
					fStack_1b8 = 0.0;
					fStack_1b4 = 0.0;
					FUN_03ce9a1c(0xbe19999a,0,auStack_1c0,"fully under the floor", Method_System_ValueTuple<float,_float,_string>__ctor__);
					if (pSVar34 != null) {
						if ((int)pSVar34.Length != 0) {
							pSVar34[0].Item3 = CONCAT44(fStack_1b4,fStack_1b8);
							pSVar34[0].Item1 = (float)auStack_1c0;
							pSVar34[0].Item2 = fStack_1bc;
							func_0x026009b8(&pSVar34[0].Item3,0);
							pSStack_200 = 0x0;
							pSStack_1f8 = 0x0;
							FUN_03ce9a1c(0,0,&pSStack_200,"half in the floor", Method_System_ValueTuple<float,_float,_string>__ctor__);
							if (1 < (uint)pSVar34.Length) {
								pSVar34[1].Item3 = pSStack_1f8;
								*(System_String_o **)(pSVar34.m_Items + 1) = pSStack_200;
								func_0x026009b8(&pSVar34[1].Item3,0);
								pSStack_240 = 0x0;
								pSStack_238 = 0x0;
								FUN_03ce9a1c(0xbcf5c28f,0,&pSStack_240,"mostly in the floor", Method_System_ValueTuple<float,_float,_string>__ctor__);
								if (2 < (uint)pSVar34.Length) {
									pSVar34[2].Item3 = pSStack_238;
									*(System_String_o **)(pSVar34.m_Items + 2) = pSStack_240;
									func_0x026009b8(&pSVar34[2].Item3,0);
									pSStack_280 = 0x0;
									pSStack_278 = 0x0;
									FUN_03ce9a1c(0x3e4ccccd,0xc1100000,&pSStack_280,"thrown down at 9 m/s", Method_System_ValueTuple<float,_float,_string>__ctor__);
									if (3 < (uint)pSVar34.Length) {
										pSVar34[3].Item3 = pSStack_278;
										*(System_String_o **)(pSVar34.m_Items + 3) = pSStack_280;
										func_0x026009b8(&pSVar34[3].Item3,0);
										pSStack_2c0 = 0x0;
										pSStack_2b8 = 0x0;
										FUN_03ce9a1c(0xbecccccd,0xc0c00000,&pSStack_2c0,"deep under the floor + thrown down", Method_System_ValueTuple<float,_float,_string>__ctor__);
										if (4 < (uint)pSVar34.Length) {
											pSVar34[4].Item3 = pSStack_2b8;
											*(System_String_o **)(pSVar34.m_Items + 4) = pSStack_2c0;
											func_0x026009b8(&pSVar34[4].Item3,0);
											this._cases_5__16 = pSVar34;
											func_0x026009b8(&this._cases_5__16,pSVar34);
											iVar7 = 0;
											this.__7__wrap26 = 0;
											while (this._cases_5__16 != null) {
												if ((int)this._cases_5__16.Length <= iVar7) {
													pIVar13 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
													this.__2__current = pIVar13;
													func_0x026009b8(&this.__2__current,pIVar13);
													iVar7 = 7;
													goto code_r0x02a18ffc;
												}
												pSVar20 = func_0x02600adc(string___TypeInfo,3);
												if (pSVar20 == null) break;
												if ((int)pSVar20.Length == 0) goto code_r0x02a19038;
												pSVar20[0] = "GlockMag";
												func_0x026009b8(pSVar20.m_Items);
												if ((uint)pSVar20.Length < 2) goto code_r0x02a19038;
												pSVar20[1] = "Glock";
												func_0x026009b8(pSVar20.m_Items + 1);
												if ((uint)pSVar20.Length < 3) goto code_r0x02a19038;
												pSVar20[2] = "TEC9";
												func_0x026009b8();
												this.__7__wrap25 = pSVar20;
												func_0x026009b8(&this.__7__wrap25,pSVar20);
												uVar39 = 0;
												this.__7__wrap29 = 0;
		code_r0x02a18e0c:
												pSVar20 = this.__7__wrap25;
												if (pSVar20 == null) break;
												uVar8 = (uint)pSVar20.Length;
												if ((int)uVar39 < (int)uVar8) {
													if (uVar8 <= uVar39) goto code_r0x02a19038;
													this._key_5__28 = pSVar20[(int)uVar39];
													func_0x026009b8(&this._key_5__28);
													iVar7 = this.__7__wrap26;
													pMVar29 = 0x0;
													bVar5 = System_String.op_Equality(this._key_5__28,"GlockMag");
													if (bVar5) {
														iVar30 = 0;
														pMVar28 = extraout_x1_26;
													}
													else {
														pMVar29 = 0x0;
														bVar5 = System_String.op_Equality(this._key_5__28,"Glock");
														iVar30 = 1;
														pMVar28 = extraout_x1_27;
														if (!bVar5) {
															iVar30 = 2;
														}
													}
													fVar91 = (float)(iVar30 + iVar7 * 3) * 0.4 + -3.0;
													this._d_5__31 = fVar91;
													if (__this_02 != null) {
														fVar88 = (this._co_5__14).y;
														fVar85 = (this._co_5__14).z;
														headPos_05.x = (this._co_5__14).x + fVar91;
														handPos_05.z = fVar85 + 0.0;
														headPos_05.y = fVar88 + 1.5;
														handPos_05.y = fVar88 + 0.15;
														headPos_05.z = fVar85 + -0.4;
														handPos_05.x = headPos_05.x;
														Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_05,handPos_05,pMVar28);
														pSVar34 = this._cases_5__16;
														if (pSVar34 != null) {
															if ((uint)pSVar34.Length <= (uint)this.__7__wrap26) goto code_r0x02a19038;
															fVar91 = (this._co_5__14).x;
															fVar85 = (this._co_5__14).y;
															fVar88 = this._d_5__31;
															fVar93 = pSVar34[this.__7__wrap26].Item1;
															fVar89 = (this._co_5__14).z;
															pSVar14 = this._key_5__28;
															UVar97 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
															pos_07.y = fVar85 + fVar93;
															pos_07.x = fVar91 + fVar88;
															pos_07.z = fVar89 + 0.0;
															pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar14,pos_07,UVar97,pMVar29);
															this._g_5__36 = pWVar50;
															func_0x026009b8(&this._g_5__36);
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
															iVar7 = 6;
															goto code_r0x02a18ffc;
														}
													}
													break;
												}
												this.__7__wrap25 = 0x0;
												func_0x026009b8(&this.__7__wrap25,0);
												iVar7 = this.__7__wrap26 + 1;
												this.__7__wrap26 = iVar7;
											}
											break;
										}
									}
								}
							}
						}
						goto code_r0x02a19038;
					}
				}
			}
			break;
		case 6:
			pSVar34 = this._cases_5__16;
			this.__1__state = -1;
			if (pSVar34 != null) {
				uVar39 = this.__7__wrap26;
				if ((uint)pSVar34.Length <= uVar39) goto code_r0x02a19038;
				pWVar50 = this._g_5__36;
				fVar85 = (this._co_5__14).x;
				fVar88 = (this._co_5__14).y;
				fVar91 = (this._co_5__14).z;
				fVar93 = this._d_5__31;
				fVar89 = pSVar34[(int)uVar39].Item1;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pSVar34 = this._cases_5__16;
					uVar39 = this.__7__wrap26;
				}
				if (pSVar34 != null) {
					if ((uint)pSVar34.Length <= uVar39) goto code_r0x02a19038;
					if (__this_02 != null) {
						fVar74 = pSVar34[(int)uVar39].Item2;
						itemPos_03.x = fVar85 + fVar93;
						itemPos_03.y = fVar88 + fVar89;
						itemPos_03.z = fVar91 + 0.0;
						pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
						velocity_01.z = (pUVar31.upVector).z * fVar74;
						velocity_01.y = (pUVar31.upVector).y * fVar74;
						velocity_01.x = (pUVar31.upVector).x * fVar74;
						Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos_03,velocity_01,in_x2);
						pWVar50 = this._g_5__36;
						pMVar29 = extraout_x1_12;
						if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar29 = extraout_x1_13;
						}
						Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,pMVar29);
						fVar91 = (this._co_5__14).y;
						if (fStack_1bc - (float)uStack_1b0 < fVar91 + -0.006) {
							pSVar34 = this._cases_5__16;
							if (pSVar34 == null) break;
							if ((uint)pSVar34.Length <= (uint)this.__7__wrap26) goto code_r0x02a19038;
							pSVar14 = this._key_5__28;
							pSVar46 = pSVar34[this.__7__wrap26].Item3;
							auStack_1c0 = (undefined1  [4])(((fStack_1bc - (float)uStack_1b0) - fVar91) * -100.0);
							pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
							pSVar14 = System_String.Format("C: {0} {1}: still {2:F1} cm in the floor right after release",pSVar14, pSVar46,pIVar13);
							Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,false,pSVar14,pIVar13);
						}
						pSVar34 = this._cases_5__16;
						if (pSVar34 != null) {
							if ((uint)pSVar34.Length <= (uint)this.__7__wrap26) goto code_r0x02a19038;
							pSVar49 = this._cItems_5__15;
							pWVar50 = this._g_5__36;
							pSVar14 = System_String.Concat(this._key_5__28," ", pSVar34[this.__7__wrap26].Item3);
							auStack_1c0 = (undefined1  [4])0x0;
							fStack_1bc = 0.0;
							fStack_1b8 = 0.0;
							fStack_1b4 = 0.0;
							System_ValueTuple<object,_object>.ctor(auStack_1c0,pWVar50, pSVar14, Method_System_ValueTuple<Grabbable,_string>__ctor__);
							pMVar29 = Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_Add__;
							if (pSVar49 != null)
							{
								item_00.Item1._4_4_ = fStack_1bc;
								item_00.Item1._0_4_ = auStack_1c0;
								item_00.Item2._0_4_ = fStack_1b8;
								item_00.Item2._4_4_ = fStack_1b4;
								pSVar35 = pSVar49._items;
								pSVar49._version = pSVar49._version + 1;
								if (pSVar35 != null) {
									uVar39 = pSVar49._size;
									if (uVar39 < (uint)pSVar35.Length) {
										pSVar49._size = uVar39 + 1;
										pSVar35[(int)uVar39].Item1 = CONCAT44(fStack_1bc,auStack_1c0);
										pSVar35[(int)uVar39].Item2 = CONCAT44(fStack_1b4,fStack_1b8);
										func_0x026009b8(pSVar35.m_Items + (int)uVar39,0);
									}
									else {
										System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar49,item_00, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
									}
									this._g_5__36 = 0x0;
									func_0x026009b8(&this._g_5__36,0);
									this._key_5__28 = 0x0;
									func_0x026009b8(&this._key_5__28,0);
									uVar39 = this.__7__wrap29 + 1;
									this.__7__wrap29 = uVar39;
									goto code_r0x02a18e0c;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (this._cItems_5__15 == null) break;
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_1c0, this._cItems_5__15,  Method_System_Collections_Generic_List<ValueTuple<Grabbable,_string>>_GetEnumerator__);
			SStack_100._version = (int)fStack_1b4;
			SStack_100._index = (int)fStack_1b8;
			SStack_100._list = CONCAT44(fStack_1bc,auStack_1c0);
			pSStack_e8 = pSStack_1a8;
			SStack_100._current = uStack_1b0;
			iVar7 = 0;
			while (bVar5 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Grabbable,_string>>_MoveNext__), pSVar14 = pSStack_e8, pIVar13 = SStack_100._current, bVar5) {
				pMVar29 = extraout_x1_06;
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar29 = extraout_x1_07;
				}
				Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pIVar13, pMVar29);
				fVar91 = (this._co_5__14).y;
				fVar85 = fStack_1bc - (float)uStack_1b0;
				if ((fVar85 < fVar91 + -0.006) || (fVar91 + 0.05 < fVar85)) {
					iVar7 = iVar7 + 1;
					auStack_1c0 = (undefined1  [4])((fVar85 - fVar91) * 100.0);
					pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
					in_x3 = 0x0;
					pSVar14 = System_String.Format("C: {0} → bottom at {1:F1} cm",pSVar14,pIVar13);
					Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,false,pSVar14,in_x3);
				}
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Grabbable,_string>>_Dispose__);
			if (this._cItems_5__15 == null) break;
			auStack_1c0 = (undefined1  [4])this._cItems_5__15._size;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_1c0);
			pSVar14 = System_String.Format("C: {0} releases under / half in the floor / thrown down: all fully out, resting on the floor",pIVar13);
			if (__this_02 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar7 == 0,pSVar14,in_x3);
			pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar91 = (pUVar31.zeroVector).x;
			fVar85 = (pUVar31.zeroVector).y;
			fVar88 = (pUVar31.zeroVector).z;
			this._hasGround_5__18 = false;
			(this._groundSpot_5__17).x = fVar91;
			(this._groundSpot_5__17).y = fVar85;
			(this._groundSpot_5__17).z = fVar88;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
			pMVar29 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (__this_00 == null) break;
			fVar91 = (this._realHeadPos_5__3).x;
			fVar85 = (this._realHeadPos_5__3).y;
			fVar88 = (this._realHeadPos_5__3).z;
			UVar94 = this._realHeadPos_5__3;
			pUVar37 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar37 == null) break;
			uVar39 = __this_00._size;
			if (uVar39 < (uint)pUVar37.Length) {
				__this_00._size = uVar39 + 1;
				pUVar37[(int)uVar39].x = fVar91;
				pUVar37[(int)uVar39].y = fVar85;
				pUVar37[(int)uVar39].z = fVar88;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar94, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
			}
			__this_02.dBox = 0;
			__this_02.dMiss = 0;
			pSVar46 = "";
			__this_02.dSurf = 0;
			ppSVar17 = &__this_02.dBoxName;
			*ppSVar17 = "";
			func_0x026009b8(ppSVar17,pSVar46);
			ppSVar18 = &__this_02.dSurfName;
			*ppSVar18 = pSVar46;
			func_0x026009b8(ppSVar18,pSVar46);
			ppSVar53 = &__this_02.dCentres;
			*ppSVar53 = "";
			func_0x026009b8(ppSVar53);
			if (0 < __this_00._size) {
				uVar39 = 0;
				do {
					pSVar54 = *ppSVar53;
					UVar94 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,uVar39,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					fStack_108 = UVar94.z;
					uStack_110 = UVar94._0_8_;
					pSVar46 = func_0x029028d4(&uStack_110,"F0",0,0);
					in_x3 = 0x0;
					pSVar14 = " ";
					pSVar46 = System_String.Concat(pSVar54,pSVar46," ");
					*ppSVar53 = pSVar46;
					func_0x026009b8(ppSVar53,pSVar46);
					if (2 < uVar39) break;
					uVar39 = uVar39 + 1;
				} while ((int)uVar39 < __this_00._size);
			}
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_SpawnPoint.All;
			if (__this_01 == null) break;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_1c0, __this_01,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
			SStack_130._version = (int)fStack_1b4;
			SStack_130._index = (int)fStack_1b8;
			SStack_130._list = CONCAT44(fStack_1bc,auStack_1c0);
			SStack_130._current = uStack_1b0;
			while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__), pIVar13 = SStack_130._current, bVar5) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pIVar13,null);
				if (bVar5) {
					if (pIVar13 == null)
					{
						ThrowNullReferenceException();
					}
					pUVar15 = UnityEngine_Component.get_transform(pIVar13);
					UVar94 = UnityEngine_Transform.get_position(pUVar15);
					pMVar29 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar37 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar39 = __this_00._size;
					if (uVar39 < (uint)pUVar37.Length) {
						__this_00._size = uVar39 + 1;
						pUVar37[(int)uVar39].x = UVar94.x;
						pUVar37[(int)uVar39].y = UVar94.y;
						pUVar37[(int)uVar39].z = UVar94.z;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar94, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
			bVar5 = this._hasGround_5__18 == false;
			if (0 < __this_00._size * 0x90) {
				uVar39 = 0;
				do {
					if (!bVar5) goto code_r0x02a1784c;
					UVar94 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,uVar39 / 0x90,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					auVar3._4_8_ = 0;
					auVar3._0_4_ = (float)(int)uVar39 * 10.0 * 0.017453292;
					UVar97 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar3 << 0x20));
					UVar95 = UnityEngine_Quaternion.op_Multiply(UVar97,UnityEngine_Vector3.forwardVector);
					pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar88 = (pUVar31.upVector).x;
					fVar85 = (pUVar31.upVector).y;
					fVar91 = (pUVar31.upVector).z;
					if (cRam0000000005e09130 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09130 = '\x01';
						pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					UVar96 = pUVar31.downVector;
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar7 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					fVar93 = (float)((ulong)(uVar39 % 0x90) / 0x24) * 8.0 + 4.0;
					origin.x = UVar94.x + fVar93 * UVar95.x + fVar88 * 3.0;
					origin.y = UVar94.y + fVar93 * UVar95.y + fVar85 * 3.0;
					origin.z = UVar94.z + fVar93 * UVar95.z + fVar91 * 3.0;
					pSVar14 = 0x1;
					in_x3 = 0x0;
					bVar5 = UnityEngine_Physics.Raycast(origin,UVar96,&UStack_160,8.0,iVar7,1);
					if (bVar5) {
						pUVar19 = UnityEngine_RaycastHit.get_collider(&UStack_160);
						uVar8 = Wardraft_Effects_ImpactSurface.Of(pUVar19,1);
						pUVar19 = UnityEngine_RaycastHit.get_collider(&UStack_160);
						if (pUVar19 == null) {
		code_r0x02a16f88:
							if ((uVar8 | 4) == 4) goto code_r0x02a16f94;
							pSVar14 = 0x0;
							__this_02.dSurf = __this_02.dSurf + 1;
							bVar5 = System_String.op_Equality(__this_02.dSurfName,"");
							if (!bVar5) goto code_r0x02a17368;
							pUVar12 =  UnityEngine_RaycastHit.get_collider(&UStack_160);
							if (pUVar12 == null) goto code_r0x02a19034;
							pSVar46 = UnityEngine_Object.get_name(pUVar12);
							uStack_1b0 = CONCAT44(uStack_1b0._4_4_,uVar8);
							auStack_1c0 = SUB84(Wardraft_Effects_SurfaceType_TypeInfo,0);
							fStack_1bc = (float)((ulong)Wardraft_Effects_SurfaceType_TypeInfo >> 0x20);
							fStack_1b8 = -NAN;
							fStack_1b4 = -NAN;
							pSVar14 = System_Enum.ToString(auStack_1c0);
							in_x3 = 0x0;
							pSVar46 = System_String.Concat(pSVar46,"=",pSVar14);
							ppSVar22 = ppSVar18;
		code_r0x02a17360:
							*ppSVar22 = pSVar46;
							func_0x026009b8();
						}
						else {
							if (((pUVar19.klass._2).naturalAligment < (byte)UnityEngine_TerrainCollider_TypeInfo[0x130]) || ((pUVar19.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] != UnityEngine_TerrainCollider_TypeInfo)) goto code_r0x02a16f88;
		code_r0x02a16f94:
							UVar94 = UnityEngine_RaycastHit.get_point(&UStack_160);
							UVar97 = UnityEngine_Quaternion.identityQuaternion;
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar7 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							center_02.z = UVar94.z + 1.0;
							center_02.x = UVar94.x + 1.8;
							center_02.y = UVar94.y + 0.8;
							pSVar14 = 0x0;
							halfExtents.z = 1.3;
							halfExtents.x = 2.2;
							halfExtents.y = 0.5;
							bVar5 = UnityEngine_Physics.CheckBox(center_02,halfExtents,UVar97,iVar7,1);
							if (bVar5) {
								__this_02.dBox = __this_02.dBox + 1;
								if (__this_02.dBoxName == null) goto code_r0x02a19034;
								if (__this_02.dBoxName._stringLength < 0xa0) {
									UVar94 = UnityEngine_RaycastHit.get_point(&UStack_160);
									UVar97 = UnityEngine_Quaternion.identityQuaternion;
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar7 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									center_03.z = UVar94.z + 1.0;
									center_03.x = UVar94.x + 1.8;
									center_03.y = UVar94.y + 0.8;
									pSVar14 = 0x0;
									halfExtents_00.z = 1.3;
									halfExtents_00.x = 2.2;
									halfExtents_00.y = 0.5;
									pUVar45 = UnityEngine_Physics.OverlapBox(center_03,halfExtents_00,UVar97,iVar7,1);
									if (pUVar45 == null) goto code_r0x02a19034;
									if (pUVar45.Length != 0) {
										pSVar20 = func_0x02600adc(string___TypeInfo,5);
										if (pSVar20 != null) {
											if ((int)pSVar20.Length != 0) {
												pSVar20[0] = *ppSVar17;
												func_0x026009b8();
												if ((int)pUVar45.Length != 0) {
													if (pUVar45[0] != null) {
														pSVar46 = UnityEngine_Object.get_name(pUVar45[0]);
														if (1 < (uint)pSVar20.Length) {
															pSVar20[1] = pSVar46;
															func_0x026009b8(pSVar20.m_Items + 1,pSVar46);
															if (2 < (uint)pSVar20.Length) {
																pSVar20[2] = "(";
																func_0x026009b8();
																if ((int)pUVar45.Length != 0) {
																	if ((pUVar45[0] != null) && (pUVar21 = UnityEngine_Component.get_gameObject( pUVar45[0]), pUVar21 != null)) {
																		iVar7 = UnityEngine_GameObject.get_layer(pUVar21);
																		pSVar46 = UnityEngine_LayerMask.LayerToName(iVar7);
																		if (3 < (uint)pSVar20.Length) {
																			pSVar20[3] = pSVar46;
																			func_0x026009b8(pSVar20.m_Items + 3,pSVar46);
																			if (4 < (uint)pSVar20.Length) {
																				pSVar20[4] = ") ";
																				func_0x026009b8();
																				pSVar46 = System_String.Concat(pSVar20);
																				ppSVar22 = ppSVar17;
																				goto code_r0x02a17360;
																			}
																		}
																		goto code_r0x02a19038;
																	}
																	goto code_r0x02a19034;
																}
															}
														}
														goto code_r0x02a19038;
													}
													goto code_r0x02a19034;
												}
											}
											goto code_r0x02a19038;
										}
										goto code_r0x02a19034;
									}
								}
							}
							else {
								UVar94 = UnityEngine_RaycastHit.get_point(&UStack_160);
								(this._groundSpot_5__17).x = UVar94.x;
								(this._groundSpot_5__17).y = UVar94.y;
								(this._groundSpot_5__17).z = UVar94.z;
								pUVar19 = UnityEngine_RaycastHit.get_collider(&UStack_160);
								__this_02.dGround = pUVar19;
								func_0x026009b8(&__this_02.dGround,pUVar19);
								bVar5 = Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,this._groundSpot_5__17,&(this._groundSpot_5__17).y, pSVar14);
								this._hasGround_5__18 = bVar5;
							}
						}
					}
					else {
						__this_02.dMiss = __this_02.dMiss + 1;
					}
		code_r0x02a17368:
					uVar39 = uVar39 + 1;
					bVar5 = this._hasGround_5__18 == false;
				} while ((int)uVar39 < __this_00._size * 0x90);
			}
			if (bVar5) {
				args = func_0x02600adc(object___TypeInfo,7);
				pSVar24 = args;
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					pSVar24 =  func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo);
				}
				auStack_1c0 = (undefined1  [4]) Wardraft_Dev_ItemPlacementSelfTest.SpawnPointCount(pSVar24);
				pIVar13 = func_0x02600b74(int_TypeInfo,auStack_1c0);
				if (args == null) break;
				if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((int)args.Length == 0) goto code_r0x02a19038;
				args[0] = pIVar13;
				func_0x026009b8(args.m_Items,pIVar13);
				pSVar14 = *ppSVar53;
				if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 2) goto code_r0x02a19038;
				args[1] = pSVar14;
				func_0x026009b8(args.m_Items + 1,pSVar14);
				pSStack_200 = CONCAT44(pSStack_200._4_4_,__this_02.dMiss);
				pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_200);
				if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 3) goto code_r0x02a19038;
				args[2] = pIVar13;
				func_0x026009b8(args.m_Items + 2,pIVar13);
				pSStack_240 = CONCAT44(pSStack_240._4_4_,__this_02.dSurf);
				pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_240);
				if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 4) goto code_r0x02a19038;
				args[3] = pIVar13;
				func_0x026009b8(args.m_Items + 3,pIVar13);
				pSVar14 = *ppSVar18;
				if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 5) goto code_r0x02a19038;
				args[4] = pSVar14;
				func_0x026009b8(args.m_Items + 4,pSVar14);
				pSStack_280 = CONCAT44(pSStack_280._4_4_,__this_02.dBox);
				pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_280);
				if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 6) goto code_r0x02a19038;
				args[5] = pIVar13;
				func_0x026009b8(args.m_Items + 5,pIVar13);
				pSVar14 = *ppSVar17;
				if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
				if ((uint)args.Length < 7) goto code_r0x02a19038;
				args[6] = pSVar14;
				func_0x026009b8(args.m_Items + 6,pSVar14);
				pSVar14 = System_String.Format("D: no free open ground (terrain / snow / dirt) found round the spawned player or a spawn point ({0} spawn points, centres {1}; rejects: no hit {2}, not ground {3} e.g. {4}, not clear {5}: {6})",args);
				Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,false,pSVar14,in_x3);
				goto code_r0x02a175e0;
			}
		code_r0x02a1784c:
			pSVar11 =  func_0x02600c80(System_Collections_Generic_List<Grabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar11, Method_System_Collections_Generic_List<Grabbable>__ctor__);
			this._dItems_5__37 = pSVar11;
			func_0x026009b8(&this._dItems_5__37,pSVar11);
			iVar7 = 0;
			this.__7__wrap26 = 0;
			goto code_r0x02a17888;
		case 8:
			this.__1__state = -1;
			pWVar50 = this._g_5__36;
			uVar78 = (this._p_5__38).x;
			uVar82 = (this._p_5__38).y;
			fVar91 = (this._p_5__38).z;
			if (__this_02 == null) break;
			fVar85 = this._d_5__31;
			fVar93 = this._s_5__34;
			pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar88 = (pUVar31.upVector).z;
			uVar69 = (pUVar31.upVector).x;
			uVar71 = (pUVar31.upVector).y;
			itemPos_04.z = fVar91 - fVar88 * fVar85;
			itemPos_04.x = (float)uVar78 - (float)uVar69 * fVar85;
			velocity_02.z = fVar93 * fVar88;
			velocity_02.y = fVar93 * (pUVar31.upVector).y;
			velocity_02.x = fVar93 * (pUVar31.upVector).x;
			itemPos_04.y = (float)uVar82 - (float)uVar71 * fVar85;
			Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos_04,velocity_02,in_x2);
			pMVar29 = Method_System_Collections_Generic_List<Grabbable>_Add__;
			pSVar11 = this._dItems_5__37;
			if (pSVar11 == null) break;
			pWVar50 = this._g_5__36;
			pWVar36 = pSVar11._items;
			pSVar11._version = pSVar11._version + 1;
			if (pWVar36 == null) break;
			uVar39 = pSVar11._size;
			ppWVar1 = &this._g_5__36;
			if (uVar39 < (uint)pWVar36.Length) {
				pSVar11._size = uVar39 + 1;
				pWVar36[(int)uVar39] = pWVar50;
				func_0x026009b8(pWVar36.m_Items + (int)uVar39);
				pMVar29 = extraout_x1_16;
			}
			else {
				in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<object>.AddWithResize(pSVar11,pWVar50, in_x2);
				pMVar29 = extraout_x1_21;
			}
			pWVar50 = *ppWVar1;
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar29 = extraout_x1_22;
			}
			Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,pMVar29);
			fVar91 = fStack_1bc;
			p.y = fStack_1bc;
			p.x = (float)auStack_1c0;
			p.z = fStack_1b8;
			fVar85 = (float)uStack_1b0;
			Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,p,afStack_168 + 1,in_x2);
			fVar88 = afStack_168[1];
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			if ((*ppWVar1 == null) || (pSVar14 = UnityEngine_Object.get_name(*ppWVar1), pSVar14 == null)) break;
			pMVar29 = 0x0;
			pSVar14 = System_String.Replace(pSVar14,"(Clone)","");
			if (pSVar24 == null) break;
			if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((int)pSVar24.Length == 0) goto code_r0x02a19038;
			pSVar24[0] = pSVar14;
			func_0x026009b8(pSVar24.m_Items,pSVar14);
			auStack_1c0 = (undefined1  [4])(this._d_5__31 * 100.0);
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 2) goto code_r0x02a19038;
			pSVar24[1] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 1,pIVar13);
			pSVar14 = "D: {0} released {1:F0} cm into the ground{2} → bottom {3:F1} cm from the ground";
			ppSVar17 = &" + thrown down 8 m/s";
			if (0.0 <= this._s_5__34) {
				ppSVar17 = &"";
			}
			pSVar46 = *ppSVar17;
			if ((pSVar46 != null) && (lVar25 = func_0x02600b70(pSVar46,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 3) goto code_r0x02a19038;
			pSVar24[2] = pSVar46;
			func_0x026009b8(pSVar24.m_Items + 2,pSVar46);
			auStack_1c0 = (undefined1  [4])(((fVar91 - fVar85) - afStack_168[1]) * 100.0);
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 4) goto code_r0x02a19038;
			pSVar24[3] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 3,pIVar13);
			pSVar14 = System_String.Format(pSVar14,pSVar24);
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,fVar88 + -0.02 <= fVar91 - fVar85,pSVar14,pMVar29);
			(this._p_5__38).z = 0.0;
			(this._p_5__38).x = 0.0;
			(this._p_5__38).y = 0.0;
			this._g_5__36 = 0x0;
			func_0x026009b8(ppWVar1,0);
			iVar7 = this.__7__wrap26 + 1;
			this.__7__wrap26 = iVar7;
			if (5 < iVar7) {
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar7 = 9;
				goto code_r0x02a18ffc;
			}
		code_r0x02a17888:
			uVar61 = (this._groundSpot_5__17).y;
			uVar67 = (this._groundSpot_5__17).z;
			p_01.y = (float)uVar61 + 0.0;
			p_01.x = (float)iVar7 * 0.6 + (this._groundSpot_5__17).x;
			(this._p_5__38).x = p_01.x;
			(this._p_5__38).y = p_01.y;
			(this._p_5__38).z = (float)uVar67 + 0.0;
			if (__this_02 == null) break;
			p_01.z = (float)uVar67 + 0.0;
			Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,p_01,&(this._p_5__38).y,pSVar14);
			fVar91 = (this._p_5__38).y;
			fVar85 = (this._p_5__38).z;
			headPos_03.x = (this._p_5__38).x + 0.0;
			headPos_03.y = fVar91 + 1.5;
			headPos_03.z = fVar85 + -0.4;
			handPos_03.y = fVar91 + 0.2;
			handPos_03.z = fVar85 + 0.0;
			handPos_03.x = headPos_03.x;
			Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_03,handPos_03,method_02);
			uVar39 = this.__7__wrap26;
			fVar91 = 0.01;
			if (1 < (int)uVar39) {
				fVar91 = *(float *)(&UNK_01157968 /* constant table: float[] {0.05, 0.35, 0, 3.603516} or int[] {1028443341, 1051931443, 0, 1080467456} */ + (ulong)((int)uVar39 < 4) * 4);
			}
			fVar85 = -8.0;
			if ((int)uVar39 < 4) {
				fVar85 = 0.0;
			}
			this._d_5__31 = fVar91;
			this._s_5__34 = fVar85;
			uVar80 = (this._p_5__38).x;
			uVar84 = (this._p_5__38).y;
			fVar85 = (this._p_5__38).z;
			ppSVar17 = &"GlockMag";
			if ((uVar39 & 1) != 0) {
				ppSVar17 = &"Glock";
			}
			pSVar46 = *ppSVar17;
			if (cRam0000000005e09137 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				fVar91 = this._d_5__31;
				uVar39 = this.__7__wrap26;
			}
			pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar86 = (pUVar31.upVector).x;
			uVar87 = (pUVar31.upVector).y;
			fVar88 = (pUVar31.upVector).z;
			auVar4._4_4_ = 0x3fc90fdb;
			auVar4._0_4_ = (float)(int)uVar39 * 30.0 * 0.017453292;
			auVar4._8_4_ = 0;
			UVar97 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar4 << 0x20));
			pos_05.z = fVar85 - fVar88 * fVar91;
			pos_05.x = (float)uVar80 - (float)uVar86 * fVar91;
			pos_05.y = (float)uVar84 - (float)uVar87 * fVar91;
			pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar46,pos_05,UVar97,pSVar14);
			this._g_5__36 = pWVar50;
			func_0x026009b8(&this._g_5__36);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 8;
			goto code_r0x02a18ffc;
		case 9:
			this.__1__state = -1;
			if (this._dItems_5__37 == null) break;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_1c0, this._dItems_5__37,  Method_System_Collections_Generic_List<Grabbable>_GetEnumerator__);
			SStack_e0._version = (int)fStack_1b4;
			SStack_e0._index = (int)fStack_1b8;
			SStack_e0._list = CONCAT44(fStack_1bc,auStack_1c0);
			SStack_e0._current = uStack_1b0;
			iVar7 = 0;
			while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_MoveNext__), pIVar13 = SStack_e0._current, bVar5) {
				pUVar15 = UnityEngine_Component.get_transform(SStack_e0._current);
				UVar94 = UnityEngine_Transform.get_position(pUVar15);
				bVar5 = Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,UVar94,afStack_168,in_x2);
				if (bVar5) {
					pUVar15 = UnityEngine_Component.get_transform(pIVar13);
					UVar94 = UnityEngine_Transform.get_position(pUVar15);
					if (UVar94.y < afStack_168[0] + -0.01) {
						iVar7 = iVar7 + 1;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_Dispose__);
			if (__this_02 == null) break;
			pSVar14 = "D: none ends up under the ground after falling";
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar7 == 0,"D: none ends up under the ground after falling",in_x3);
			this._dItems_5__37 = 0x0;
			func_0x026009b8(&this._dItems_5__37,0);
		code_r0x02a175e0:
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar38 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
			uVar60 = (pWVar38.Origin).x;
			uVar66 = (pWVar38.Origin).y;
			fVar91 = (pWVar38.Origin).z + 0.0;
			(this._eo_5__19).x = (float)uVar60 + 60.0;
			(this._eo_5__19).y = (float)uVar66 + 0.0;
			(this._eo_5__19).z = fVar91;
			center_04.x = (float)uVar60 + 60.0 + 0.0;
			center_04.z = fVar91 + 2.0;
			center_04.y = (float)uVar66 + 0.0 + -0.25;
			size_02.z = 8.0;
			size_02.x = 8.0;
			size_02.y = 0.5;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"E_Floor",center_04,size_02,pSVar14);
			center_05.x = (this._eo_5__19).x + 0.0;
			center_05.y = (this._eo_5__19).y + 1.5;
			center_05.z = (this._eo_5__19).z + 0.75;
			size_03.z = 0.3;
			size_03.x = 6.0;
			size_03.y = 3.0;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"E_Wall",center_05,size_03,pSVar14);
			pSVar48 =  func_0x02600c80(System_Collections_Generic_List<Magazine>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar48, Method_System_Collections_Generic_List<Magazine>__ctor__);
			this._ejected_5__20 = pSVar48;
			func_0x026009b8(&this._ejected_5__20,pSVar48);
			this.__7__wrap26 = 0;
			fVar91 = -1.0;
			pSVar46 = "Glock";
			goto code_r0x02a176e0;
		case 10:
			this.__1__state = -1;
			if (this._g_5__36 != null) {
				pWVar44 =  UnityEngine_Component.GetComponentInChildren<object>(this._g_5__36,  Method_UnityEngine_Component_GetComponentInChildren<MagazineWell>__);
				this._well_5__41 = pWVar44;
				func_0x026009b8(&this._well_5__41,pWVar44);
				if (this._mag_5__40 != null) {
					pWVar44 = this._well_5__41;
					pWVar10 =  UnityEngine_Component.GetComponent<object>(this._mag_5__40,  Method_UnityEngine_Component_GetComponent<Magazine>__);
					if (pWVar44 != null) {
						Wardraft_Weapons_MagazineWell.InsertFromNetwork(pWVar44,pWVar10);
						pWVar44 = this._well_5__41;
						if (((pWVar44 != null) && (Wardraft_Weapons_MagazineWell.FinishSeating(pWVar44), __this_02 != null)) && (this._g_5__36 != null)) {
							Wardraft_Interaction_Grabbable.BeginInteract(this._g_5__36,__this_02.hand);
							if ((this._g_5__36 != null) && (pUVar15 = UnityEngine_Component.get_transform(this._g_5__36), pUVar15 != null)) {
								UVar94 = UnityEngine_Transform.get_position(pUVar15);
								fVar91 = (float)this.__7__wrap26 * 0.25 + 0.5;
								pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
								value_01.x = UVar94.x + (pUVar31.forwardVector).x * fVar91;
								value_01.y = UVar94.y + (pUVar31.forwardVector).y * fVar91;
								value_01.z = UVar94.z + (pUVar31.forwardVector).z * fVar91;
								UnityEngine_Transform.set_position(pUVar15,value_01);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar7 = 0xb;
								goto code_r0x02a18ffc;
							}
						}
					}
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			pWVar44 = this._well_5__41;
			if (pWVar44 == null) break;
			pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar85 = (pUVar31.forwardVector).y;
			fVar91 = (pUVar31.forwardVector).z;
			fVar88 = (pUVar31.forwardVector).x;
			inheritedVelocity.z = fVar91 + fVar91;
			inheritedVelocity.y = fVar85 + fVar85;
			inheritedVelocity.x = fVar88 + fVar88;
			Wardraft_Weapons_MagazineWell.Eject(pWVar44,inheritedVelocity);
			if (this._mag_5__40 == null) break;
			pSVar48 = this._ejected_5__20;
			pWVar10 =  UnityEngine_Component.GetComponent<object>(this._mag_5__40, Method_UnityEngine_Component_GetComponent<Magazine>__);
			pMVar29 = Method_System_Collections_Generic_List<Magazine>_Add__;
			if (pSVar48 == null) break;
			pWVar32 = pSVar48._items;
			pSVar48._version = pSVar48._version + 1;
			if (pWVar32 == null) break;
			uVar39 = pSVar48._size;
			if (uVar39 < (uint)pWVar32.Length) {
				pSVar48._size = uVar39 + 1;
				pWVar32[(int)uVar39] = pWVar10;
				func_0x026009b8();
				pMVar29 = extraout_x1_00;
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar48,pWVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
				pMVar29 = extraout_x1_23;
			}
			pWVar50 = this._mag_5__40;
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar29 = extraout_x1_24;
			}
			Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,pMVar29);
			fVar91 = fStack_1b8;
			fVar85 = uStack_1b0._4_4_;
			fVar88 = (this._eo_5__19).z;
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar24 == null) break;
			pSVar14 = this._magKey_5__39;
			if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((int)pSVar24.Length == 0) goto code_r0x02a19038;
			pSVar24[0] = pSVar14;
			func_0x026009b8(pSVar24.m_Items,pSVar14);
			pSVar14 = this._key_5__28;
			if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 2) goto code_r0x02a19038;
			pSVar24[1] = pSVar14;
			func_0x026009b8(pSVar24.m_Items + 1,pSVar14);
			auStack_1c0 = (undefined1  [4])((float)this.__7__wrap26 * 0.25 + 0.5);
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 3) goto code_r0x02a19038;
			pSVar24[2] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 2,pIVar13);
			pSStack_200 =  CONCAT44(pSStack_200._4_4_,(fVar91 + fVar85) - (this._eo_5__19).z);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_200);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 4) goto code_r0x02a19038;
			pSVar24[3] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 3,pIVar13);
			pSVar14 = System_String.Format("E: {0} ejected from a {1} held {2:F2} m through the wall → on the player's side (max z {3:F2})",pSVar24);
			if (__this_02 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,fVar91 + fVar85 <= fVar88 + 0.605,pSVar14,in_x3);
			pWVar50 = this._g_5__36;
			pWVar52 = __this_02.hand;
			if (pWVar50 == null) break;
			pSVar14 = 0x0;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar50,pWVar52,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			this._key_5__28 = 0x0;
			func_0x026009b8(&this._key_5__28,0);
			this._magKey_5__39 = 0x0;
			func_0x026009b8(&this._magKey_5__39,0);
			this._g_5__36 = 0x0;
			func_0x026009b8(&this._g_5__36,0);
			this._mag_5__40 = 0x0;
			func_0x026009b8(&this._mag_5__40,0);
			this._well_5__41 = 0x0;
			func_0x026009b8(&this._well_5__41,0);
			iVar30 = this.__7__wrap26;
			iVar7 = iVar30 + 1;
			this.__7__wrap26 = iVar7;
			if (2 < iVar7) {
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,1.2);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar7 = 0xc;
				goto code_r0x02a18ffc;
			}
			fVar91 = (float)iVar7 + -1.0;
			ppSVar17 = &"TEC9";
			if (iVar30 != 0) {
				ppSVar17 = &"Glock";
			}
			pSVar46 = *ppSVar17;
		code_r0x02a176e0:
			this._key_5__28 = pSVar46;
			func_0x026009b8(&this._key_5__28);
			ppSVar17 = &"TEC9Mag";
			if (this.__7__wrap26 != 1) {
				ppSVar17 = &"GlockMag";
			}
			this._magKey_5__39 = *ppSVar17;
			func_0x026009b8(&this._magKey_5__39);
			fVar88 = (this._eo_5__19).y;
			fVar85 = (this._eo_5__19).z;
			handPos_02.z = fVar85 + 0.5;
			headPos_02.z = fVar85 + 0.0;
			headPos_02.x = fVar91 + (this._eo_5__19).x;
			handPos_02.y = fVar88 + 1.2;
			headPos_02.y = fVar88 + 1.6;
			handPos_02.x = headPos_02.x;
			Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos_02,handPos_02,method_01);
			fVar85 = (this._eo_5__19).x;
			fVar88 = (this._eo_5__19).y;
			fVar93 = (this._eo_5__19).z;
			pSVar46 = this._key_5__28;
			pos_03.y = fVar88 + 1.2;
			pos_03.x = fVar91 + fVar85;
			pos_03.z = fVar93 + 0.5;
			pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar46,pos_03, UnityEngine_Quaternion.identityQuaternion, pSVar14);
			this._g_5__36 = pWVar50;
			func_0x026009b8(&this._g_5__36);
			fVar85 = (this._eo_5__19).x;
			fVar88 = (this._eo_5__19).y;
			fVar93 = (this._eo_5__19).z;
			pSVar46 = this._magKey_5__39;
			pos_04.y = fVar88 + 1.2;
			pos_04.x = fVar91 + fVar85;
			pos_04.z = fVar93 + 0.5;
			pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar46,pos_04, UnityEngine_Quaternion.identityQuaternion, pSVar14);
			this._mag_5__40 = pWVar50;
			func_0x026009b8(&this._mag_5__40);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 10;
			goto code_r0x02a18ffc;
		case 0xc:
			this.__1__state = -1;
			if (this._ejected_5__20 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_1c0, this._ejected_5__20,  Method_System_Collections_Generic_List<Magazine>_GetEnumerator__);
				SStack_180._version = (int)fStack_1b4;
				SStack_180._index = (int)fStack_1b8;
				SStack_180._list = CONCAT44(fStack_1bc,auStack_1c0);
				SStack_180._current = uStack_1b0;
				iVar7 = 0;
				while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<Magazine>_MoveNext__), bVar5) {
					pUVar45 = *(UnityEngine_Collider_array **)((long)SStack_180._current + 0x38);
					pMVar29 = extraout_x1_01;
					if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar29 = extraout_x1_02;
					}
					Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pUVar45, pMVar29);
					if (((this._eo_5__19).z + 0.605 < fStack_1b8 + uStack_1b0._4_4_) || (fStack_1bc - (float)uStack_1b0 < (this._eo_5__19).y + -0.01)) {
						iVar7 = iVar7 + 1;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<Magazine>_Dispose__);
				if (__this_02 != null) {
					pSVar14 = "E: ejected mags fall on the player's side and rest on the floor";
					Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,iVar7 == 0,"E: ejected mags fall on the player's side and rest on the floor",in_x3);
					pMVar29 = extraout_x1_18;
					if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar29 = extraout_x1_19;
					}
					pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
					fVar91 = (this._a_5__5).x;
					fVar85 = (this._a_5__5).y;
					fVar88 = (this._a_5__5).z;
					this._rescues0_5__21 = pWVar33.Rescues;
					headPos.x = fVar91 + 0.0;
					headPos.z = fVar88 + -2.0;
					headPos.y = fVar85 + 1.6;
					handPos.y = fVar85 + 1.2;
					handPos.z = fVar88 + -1.6;
					this._impacts0_5__22 = pWVar33.ImpactsResolved;
					handPos.x = headPos.x;
					Wardraft_Dev_ItemPlacementSelfTest.Pose(__this_02,headPos,handPos,pMVar29);
					fVar91 = (this._a_5__5).x;
					fVar85 = (this._a_5__5).y;
					fVar88 = (this._a_5__5).z;
					pos.y = fVar85 + 1.2;
					pos.x = fVar91 + 0.0;
					pos.z = fVar88 + -1.5;
					pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,"GlockMag",pos, UnityEngine_Quaternion.identityQuaternion, pSVar14);
					this._lostMag_5__23 = pWVar50;
					func_0x026009b8();
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 0xd;
					goto code_r0x02a18ffc;
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			pWVar50 = this._lostMag_5__23;
			fVar91 = (this._a_5__5).x;
			fVar85 = (this._a_5__5).y;
			fVar88 = (this._a_5__5).z;
			if (__this_02 == null) break;
			itemPos_02.x = fVar91 + 0.0;
			itemPos_02.y = fVar85 + 1.2;
			itemPos_02.z = fVar88 + -1.5;
			Wardraft_Dev_ItemPlacementSelfTest.HoldAndRelease(__this_02,pWVar50,itemPos_02,UnityEngine_Vector3.zeroVector, in_x2);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.6);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0xe;
			goto code_r0x02a18ffc;
		case 0xe:
			this.__1__state = -1;
			if ((this._lostMag_5__23 != null) && (pUVar15 = UnityEngine_Component.get_transform(this._lostMag_5__23), pUVar15 != null)) {
				UVar94 = UnityEngine_Transform.get_position(pUVar15);
				pWVar50 = this._lostMag_5__23;
				(this._valid_5__24).x = UVar94.x;
				(this._valid_5__24).y = UVar94.y;
				(this._valid_5__24).z = UVar94.z;
				if ((pWVar50 != null) && (pUVar9 = pWVar50.body, pUVar9 != null)) {
					UnityEngine_Rigidbody.WakeUp(pUVar9);
					if ((this._lostMag_5__23 != null) && (pUVar9 = this._lostMag_5__23.body, pUVar9 != null)) {
						value.z = (this._a_5__5).z + 0.75;
						value.y = (this._a_5__5).y + 1.2;
						value.x = (this._a_5__5).x + 0.0;
						UnityEngine_Rigidbody.set_position(pUVar9,value);
						if (this._lostMag_5__23 != null) {
							pUVar15 = UnityEngine_Component.get_transform(this._lostMag_5__23);
							if (((this._lostMag_5__23 != null) && (pUVar9 = this._lostMag_5__23.body, pUVar9 != null)) && (UVar94 = UnityEngine_Rigidbody.get_position(pUVar9), pUVar15 != null)) {
								UnityEngine_Transform.set_position(pUVar15,UVar94);
								if (this._lostMag_5__23 != null) {
									pUVar9 = this._lostMag_5__23.body;
									if (pUVar9 != null) {
										pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
										value_00.z = (pUVar31.forwardVector).z * 0.5;
										value_00.y = (pUVar31.forwardVector).y * 0.5;
										value_00.x = (pUVar31.forwardVector).x * 0.5;
										UnityEngine_Rigidbody.set_velocity(pUVar9,value_00);
										pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar13,0.4);
										this.__2__current = pIVar13;
										func_0x026009b8(&this.__2__current,pIVar13);
										iVar7 = 0xf;
										goto code_r0x02a18ffc;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			pWVar50 = this._lostMag_5__23;
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_05;
			}
			Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,method);
			fVar91 = fStack_1b8;
			fVar85 = uStack_1b0._4_4_;
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._rescues0_5__21 < Wardraft_Interaction_ItemWorldGuard.Rescues) {
				if ((this._lostMag_5__23 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._lostMag_5__23), pUVar15 == null)) break;
				UVar94 = UnityEngine_Transform.get_position(pUVar15);
				fVar89 = (this._valid_5__24).x;
				fVar93 = (this._valid_5__24).y;
				fVar88 = (this._valid_5__24).z;
				fVar89 = UVar94.x - fVar89;
				fVar93 = UVar94.y - fVar93;
				fVar88 = UVar94.z - fVar88;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = SQRT(fVar88 * fVar88 + fVar89 * fVar89 + fVar93 * fVar93) < 1.5;
			}
			else {
				bVar5 = false;
			}
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = "F: a mag that ends up inside a wall comes out on the player's side ({0}, max z {1:F2} < 0.60, {2:F2} m from the valid spot)";
			iVar7 = Wardraft_Interaction_ItemWorldGuard.ImpactsResolved;
			if (bVar5 || this._impacts0_5__22 < iVar7) {
				fVar88 = (this._a_5__5).z;
				bVar6 = fVar91 + fVar85 < fVar88 + 0.605;
			}
			else {
				fVar88 = (this._a_5__5).z;
				bVar6 = false;
			}
			ppSVar17 = &"resolved as an impact at the wall face";
			if (iVar7 <= this._impacts0_5__22) {
				ppSVar17 = &"NOT handled";
			}
			ppSVar18 = &"rescued to its last valid spot";
			if (!bVar5) {
				ppSVar18 = ppSVar17;
			}
			pSVar46 = *ppSVar18;
			auStack_1c0 = (undefined1  [4])((fVar91 + fVar85) - fVar88);
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
			if ((this._lostMag_5__23 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._lostMag_5__23), pUVar15 == null)) break;
			UVar94 = UnityEngine_Transform.get_position(pUVar15);
			fVar88 = (this._valid_5__24).x;
			fVar85 = (this._valid_5__24).y;
			fVar91 = (this._valid_5__24).z;
			fVar88 = UVar94.x - fVar88;
			fVar85 = UVar94.y - fVar85;
			fVar91 = UVar94.z - fVar91;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSStack_200 =  CONCAT44(pSStack_200._4_4_, SQRT(fVar91 * fVar91 + fVar88 * fVar88 + fVar85 * fVar85));
			pIVar16 = func_0x02600b74(float_TypeInfo,&pSStack_200);
			pSVar14 = System_String.Format(pSVar14,pSVar46,pIVar13,pIVar16);
			if (__this_02 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,bVar6,pSVar14,pIVar16);
			if (this._hasGround_5__18 != false) {
				uVar55 = (this._groundSpot_5__17).x;
				uVar56 = (this._groundSpot_5__17).y;
				p_00.x = (float)uVar55 + 0.0;
				p_00.z = (this._groundSpot_5__17).z + 2.0;
				(this._p_5__38).x = p_00.x;
				(this._p_5__38).y = (float)uVar56 + 0.0;
				(this._p_5__38).z = p_00.z;
				p_00.y = (float)uVar56 + 0.0;
				Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,p_00,&(this._p_5__38).y,pSVar14);
				uVar79 = (this._p_5__38).x;
				uVar83 = (this._p_5__38).y;
				fVar91 = (this._p_5__38).z;
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar70 = (pUVar31.upVector).x;
				uVar73 = (pUVar31.upVector).y;
				fVar85 = (pUVar31.upVector).z;
				pos_00.x = (float)uVar79 + (float)uVar70 * 0.5;
				pos_00.y = (float)uVar83 + (float)uVar73 * 0.5;
				pos_00.z = fVar91 + fVar85 * 0.5;
				pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,"GlockMag",pos_00, UnityEngine_Quaternion.identityQuaternion, pSVar14);
				this._mag_5__40 = pWVar50;
				func_0x026009b8(&this._mag_5__40);
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,0.8);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar7 = 0x10;
				goto code_r0x02a18ffc;
			}
			goto code_r0x02a18120;
		case 0x10:
			this.__1__state = -1;
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
			this.__7__wrap26 = pWVar33.Rescues;
			this.__7__wrap29 = pWVar33.ImpactsResolved;
			if ((this._mag_5__40 != null) && (pUVar9 = this._mag_5__40.body, pUVar9 != null)) {
				UnityEngine_Rigidbody.WakeUp(pUVar9);
				if (this._mag_5__40 != null) {
					pUVar9 = this._mag_5__40.body;
					uVar77 = (this._p_5__38).x;
					uVar81 = (this._p_5__38).y;
					fVar91 = (this._p_5__38).z;
					if (pUVar9 != null) {
						pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar85 = (pUVar31.upVector).z;
						uVar57 = (pUVar31.upVector).x;
						uVar63 = (pUVar31.upVector).y;
						UVar94.z = fVar91 - (fVar85 + fVar85);
						UVar94.x = (float)uVar77 - ((float)uVar57 + (float)uVar57);
						UVar94.y = (float)uVar81 - ((float)uVar63 + (float)uVar63);
						UnityEngine_Rigidbody.set_position(pUVar9,UVar94);
						if (this._mag_5__40 != null) {
							pUVar15 = UnityEngine_Component.get_transform(this._mag_5__40);
							if (((this._mag_5__40 != null) && (pUVar9 = this._mag_5__40.body, pUVar9 != null)) && (UVar94 = UnityEngine_Rigidbody.get_position(pUVar9), pUVar15 != null)) {
								UnityEngine_Transform.set_position(pUVar15,UVar94);
								if (this._mag_5__40 != null) {
									pUVar9 = this._mag_5__40.body;
									if (pUVar9 != null) {
										UnityEngine_Rigidbody.set_velocity(pUVar9,UnityEngine_Vector3.downVector);
										pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar13,0.4);
										this.__2__current = pIVar13;
										func_0x026009b8(&this.__2__current,pIVar13);
										iVar7 = 0x11;
										goto code_r0x02a18ffc;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
			if (this.__7__wrap26 < pWVar33.Rescues) {
				bVar5 = true;
			}
			else {
				if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
				}
				bVar5 = this.__7__wrap29 < pWVar33.ImpactsResolved;
			}
			if (((this._mag_5__40 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._mag_5__40), pUVar15 == null)) || (UVar94 = UnityEngine_Transform.get_position(pUVar15), __this_02 == null)) break;
			ppWVar1 = &this._mag_5__40;
			bVar6 = Wardraft_Dev_ItemPlacementSelfTest.GroundY(__this_02,UVar94,&fStack_184,in_x2);
			if (bVar6) {
				if ((*ppWVar1 == null) || (pUVar15 = UnityEngine_Component.get_transform(*ppWVar1), pUVar15 == null)) break;
				UVar94 = UnityEngine_Transform.get_position(pUVar15);
				uVar72 = 0;
				bVar6 = fStack_184 + -0.01 <= UVar94.y;
			}
			else {
				bVar6 = false;
			}
			if ((bool)(bVar6 & bVar5)) {
				if ((*ppWVar1 == null) || (pUVar15 = UnityEngine_Component.get_transform(*ppWVar1), pUVar15 == null)) break;
				UVar94 = UnityEngine_Transform.get_position(pUVar15);
				fVar88 = (this._p_5__38).x;
				fVar85 = (this._p_5__38).y;
				fVar91 = (this._p_5__38).z;
				fVar88 = UVar94.x - fVar88;
				fVar85 = UVar94.y - fVar85;
				fVar91 = UVar94.z - fVar91;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar72 = 0;
				bVar5 = SQRT(fVar91 * fVar91 + fVar88 * fVar88 + fVar85 * fVar85) < 1.5;
			}
			else {
				bVar5 = false;
			}
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_ItemWorldGuard_TypeInfo);
			}
			auStack_1c0 = (undefined1  [4]) (Wardraft_Interaction_ItemWorldGuard.Rescues - this.__7__wrap26);
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_1c0);
			if (pSVar24 == null) break;
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0))
			{
		code_r0x02a1877c:
				uVar27 = func_0x02600cac();
				FUN_02600b5c(uVar27,0);
			}
			if ((int)pSVar24.Length == 0) goto code_r0x02a19038;
			pSVar24[0] = pIVar13;
			func_0x026009b8(pSVar24.m_Items,pIVar13);
			pSStack_200 =  CONCAT44(pSStack_200._4_4_, Wardraft_Interaction_ItemWorldGuard. ImpactsResolved - this.__7__wrap29);
			pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_200);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 2) goto code_r0x02a19038;
			pSVar24[1] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 1,pIVar13);
			if ((*ppWVar1 == null) || (pUVar15 = UnityEngine_Component.get_transform(*ppWVar1), pUVar15 == null)) break;
			UVar94 = UnityEngine_Transform.get_position(pUVar15);
			fVar91 = (UVar94.y - fStack_184) * 100.0;
			pSStack_240 = CONCAT44(pSStack_240._4_4_,fVar91);
			pIVar13 =  func_0x02600b74(fVar91,0x42c80000,CONCAT44(uVar72,UVar94.z),float_TypeInfo, &pSStack_240);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 3) goto code_r0x02a19038;
			pSVar24[2] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 2,pIVar13);
			if ((*ppWVar1 == null) || (pUVar15 = UnityEngine_Component.get_transform(*ppWVar1), pUVar15 == null)) break;
			UVar94 = UnityEngine_Transform.get_position(pUVar15);
			fVar88 = (this._p_5__38).x;
			fVar85 = (this._p_5__38).y;
			fVar91 = (this._p_5__38).z;
			fVar88 = UVar94.x - fVar88;
			fVar85 = UVar94.y - fVar85;
			fVar91 = UVar94.z - fVar91;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSStack_280 =  CONCAT44(pSStack_280._4_4_, SQRT(fVar91 * fVar91 + fVar88 * fVar88 + fVar85 * fVar85));
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_280);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 4) goto code_r0x02a19038;
			pSVar24[3] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 3,pIVar13);
			pSVar14 = System_String.Format("F: a mag under the map comes back above the ground near its spot (rescues +{0}, impacts +{1}, {2:F1} cm over the ground, {3:F2} m away)",pSVar24);
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_02,bVar5,pSVar14,in_x3);
			(this._p_5__38).z = 0.0;
			(this._p_5__38).x = 0.0;
			(this._p_5__38).y = 0.0;
			this._mag_5__40 = 0x0;
			func_0x026009b8(ppWVar1,0);
		code_r0x02a18120:
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar38 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
			uVar62 = (pWVar38.Origin).x;
			uVar68 = (pWVar38.Origin).y;
			UVar95.z = (pWVar38.Origin).z + 0.0;
			pUVar51 = &this._go_5__25;
			pUVar51.x = (float)uVar62 + 80.0;
			pUVar51.y = (float)uVar68 + 0.0;
			(this._go_5__25).z = UVar95.z;
			UVar95.x = (float)uVar62 + 80.0 + 0.0;
			UVar95.y = (float)uVar68 + 0.0 + -0.25;
			size_06.z = 8.0;
			size_06.x = 8.0;
			size_06.y = 0.5;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"G_Floor",UVar95,size_06,pSVar14);
			UVar96.x = pUVar51.x + 2.0;
			UVar96.y = (this._go_5__25).y + 0.4;
			UVar96.z = (this._go_5__25).z + 0.0;
			size_07.z = 0.8;
			size_07.x = 0.8;
			size_07.y = 0.8;
			Wardraft_Dev_ItemPlacementSelfTest.Box(__this_02,"G_Crate",UVar96,size_07,pSVar14);
			pSVar41 =  func_0x02600adc(System_ValueTuple<string,_Vector3,_float,_string>___TypeInfo,6);
			fStack_1b8 = 0.0;
			fStack_1b4 = 0.0;
			auStack_1c0 = (undefined1  [4])0x0;
			fStack_1bc = 0.0;
			pSStack_1a8 = 0x0;
			uStack_1b0 = 0x0;
			FUN_03d03b34(pUVar51.x + -2.0,(this._go_5__25).y + 0.5,(this._go_5__25).z + 0.0,0, auStack_1c0,"Glock","50 cm above the floor", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			if (pSVar41 == null) break;
			uStack_1d8 = CONCAT44(fStack_1b4,fStack_1b8);
			pSStack_1e0 = CONCAT44(fStack_1bc,auStack_1c0);
			pSStack_1c8 = pSStack_1a8;
			pWStack_1d0 = uStack_1b0;
			if ((int)pSVar41.Length == 0) {
		code_r0x02a19038:
				ThrowIndexOutOfRangeException();
			}
			pSVar41[0].Item2.x = fStack_1b8;
			pSVar41[0].Item2.y = fStack_1b4;
			pSVar41[0].Item1 = pSStack_1e0;
			pSVar41[0].Item4 = pSStack_1a8;
			*(Wardraft_Interaction_Grabbable_o **)&pSVar41[0].Item2.z = uStack_1b0;
			func_0x026009b8(pSVar41.m_Items,0);
			pSStack_1f8 = 0x0;
			pSStack_200 = 0x0;
			pSStack_1e8 = 0x0;
			uStack_1f0 = 0;
			FUN_03d03b34((this._go_5__25).x + -1.0,(this._go_5__25).y + 0.02, (this._go_5__25).z + 0.0,0,&pSStack_200,"TEC9", "right on the floor", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			pSStack_218 = pSStack_1f8;
			pSStack_220 = pSStack_200;
			pSStack_208 = pSStack_1e8;
			uStack_210 = uStack_1f0;
			if ((uint)pSVar41.Length < 2) goto code_r0x02a19038;
			*(System_String_o **)&pSVar41[1].Item2 = pSStack_1f8;
			pSVar41[1].Item1 = pSStack_200;
			pSVar41[1].Item4 = pSStack_1e8;
			*(undefined8 *)&pSVar41[1].Item2.z = uStack_1f0;
			func_0x026009b8(pSVar41.m_Items + 1,0);
			pSStack_238 = 0x0;
			pSStack_240 = 0x0;
			pSStack_228 = 0x0;
			uStack_230 = 0;
			FUN_03d03b34((this._go_5__25).x + 0.0,(this._go_5__25).y + -0.05, (this._go_5__25).z + 0.0,0,&pSStack_240,"GlockMag", "5 cm below the floor surface", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			pSStack_258 = pSStack_238;
			pSStack_260 = pSStack_240;
			pSStack_248 = pSStack_228;
			uStack_250 = uStack_230;
			if ((uint)pSVar41.Length < 3) goto code_r0x02a19038;
			*(System_String_o **)&pSVar41[2].Item2 = pSStack_238;
			pSVar41[2].Item1 = pSStack_240;
			pSVar41[2].Item4 = pSStack_228;
			*(undefined8 *)&pSVar41[2].Item2.z = uStack_230;
			func_0x026009b8(pSVar41.m_Items + 2,0);
			pSStack_278 = 0x0;
			pSStack_280 = 0x0;
			pSStack_268 = 0x0;
			uStack_270 = 0;
			FUN_03d03b34((this._go_5__25).x + 1.0,(this._go_5__25).y + 1.2,(this._go_5__25).z + 0.0,0,&pSStack_280,"TEC9Mag","1.2 m above the floor", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			pSStack_298 = pSStack_278;
			pSStack_2a0 = pSStack_280;
			pSStack_288 = pSStack_268;
			uStack_290 = uStack_270;
			if ((uint)pSVar41.Length < 4) goto code_r0x02a19038;
			*(System_String_o **)&pSVar41[3].Item2 = pSStack_278;
			pSVar41[3].Item1 = pSStack_280;
			pSVar41[3].Item4 = pSStack_268;
			*(undefined8 *)&pSVar41[3].Item2.z = uStack_270;
			func_0x026009b8(pSVar41.m_Items + 3,0);
			pSStack_2b8 = 0x0;
			pSStack_2c0 = 0x0;
			pSStack_2a8 = 0x0;
			uStack_2b0 = 0;
			FUN_03d03b34((this._go_5__25).x + 2.0,(this._go_5__25).y + 1.0,(this._go_5__25).z + 0.0,0x3f4ccccd,&pSStack_2c0,"Glock","above a crate", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			pSStack_2d8 = pSStack_2b8;
			pSStack_2e0 = pSStack_2c0;
			pSStack_2c8 = pSStack_2a8;
			uStack_2d0 = uStack_2b0;
			if ((uint)pSVar41.Length < 5) goto code_r0x02a19038;
			*(System_String_o **)&pSVar41[4].Item2 = pSStack_2b8;
			pSVar41[4].Item1 = pSStack_2c0;
			pSVar41[4].Item4 = pSStack_2a8;
			*(undefined8 *)&pSVar41[4].Item2.z = uStack_2b0;
			func_0x026009b8(pSVar41.m_Items + 4,0);
			uStack_2f8 = 0;
			pSStack_300 = 0x0;
			pSStack_2e8 = 0x0;
			uStack_2f0 = 0;
			pSVar14 = "on the edge of a crate";
			FUN_03d03b34((this._go_5__25).x + 2.35,(this._go_5__25).y + 0.85, (this._go_5__25).z + 0.1,0x3f4ccccd,&pSStack_300,"GlockMag", "on the edge of a crate", Method_System_ValueTuple<string,_Vector3,_float,_string>__ctor__);
			if ((uint)pSVar41.Length < 6) goto code_r0x02a19038;
			pSVar41[5].Item2.x = (float)(undefined4)uStack_2f8;
			pSVar41[5].Item2.y = (float)uStack_2f8._4_4_;
			pSVar41[5].Item1 = pSStack_300;
			pSVar41[5].Item4 = pSStack_2e8;
			*(undefined8 *)&pSVar41[5].Item2.z = uStack_2f0;
			func_0x026009b8(pSVar41.m_Items + 5,0);
			this.__7__wrap41 = pSVar41;
			func_0x026009b8(&this.__7__wrap41,pSVar41);
			uVar39 = 0;
			this.__7__wrap29 = 0;
		code_r0x02a18658:
			pSVar41 = this.__7__wrap41;
			if (pSVar41 == null) break;
			uVar8 = (uint)pSVar41.Length;
			if ((int)uVar39 < (int)uVar8) {
				if (uVar8 <= uVar39) goto code_r0x02a19038;
				fVar91 = pSVar41[(int)uVar39].Item2.y;
				pSVar54 = pSVar41[(int)uVar39].Item1;
				pSVar46 = pSVar41[(int)uVar39].Item4;
				uVar27 = *(undefined8 *)&pSVar41[(int)uVar39].Item2.z;
				(this._s_5__43).Item2.x = pSVar41[(int)uVar39].Item2.x;
				(this._s_5__43).Item2.y = fVar91;
				(this._s_5__43).Item1 = pSVar54;
				(this._s_5__43).Item4 = pSVar46;
				*(undefined8 *)&(this._s_5__43).Item2.z = uVar27;
				func_0x026009b8(&this._s_5__43,0);
				pSVar46 = (this._s_5__43).Item1;
				UVar94 = (this._s_5__43).Item2;
				UVar97 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f32b8c2) << 0x20));
				if (__this_02 != null) {
					pWVar50 = Wardraft_Dev_ItemPlacementSelfTest.Make(__this_02,pSVar46,UVar94,UVar97,pSVar14);
					this._mag_5__40 = pWVar50;
					func_0x026009b8(&this._mag_5__40);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 0x12;
					goto code_r0x02a18ffc;
				}
				break;
			}
			this.__7__wrap41 = 0x0;
			func_0x026009b8(&this.__7__wrap41,0);
			if (__this_02 == null) break;
			pSVar26 = Wardraft_Dev_ItemPlacementSelfTest.CheckSceneSpawns(__this_02,method_03);
			this.__2__current = pSVar26;
			func_0x026009b8(&this.__2__current,pSVar26);
			iVar7 = 0x13;
			goto code_r0x02a18ffc;
		case 0x12:
			this.__1__state = -1;
			if (this._mag_5__40 == null) break;
			ppWVar1 = &this._mag_5__40;
			Wardraft_Interaction_Grabbable.set_HoldStill(this._mag_5__40,true);
			pWVar50 = this._mag_5__40;
			UVar94 = (this._s_5__43).Item2;
			UVar97 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f32b8c2) << 0x20));
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Interaction_ItemPlacement.PlaceOnSurface(pWVar50,UVar94,UVar97,4.0);
			pWVar50 = *ppWVar1;
			pMVar29 = extraout_x1_14;
			if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo);
				pMVar29 = extraout_x1_15;
			}
			Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(auStack_1c0,pWVar50,pMVar29);
			fVar91 = (float)uStack_1b0;
			fVar85 = (fStack_1bc - (float)uStack_1b0) - ((this._go_5__25).y + (this._s_5__43).Item3);
			__this_03 = __this_02;
			if (!bVar5) {
				__this_03 = 0x0;
			}
			if (fVar85 <= -0.006 || ((bVar5 ^ 0xffU) & 1) != 0) {
				bVar5 = false;
				__this_03 = __this_02;
			}
			else if (0.02 <= fVar85) {
				bVar5 = false;
			}
			else {
				pWVar50 = *ppWVar1;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar7 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
				bVar5 = Wardraft_Interaction_ItemPlacement.IsInsideWorld(pWVar50,iVar7);
				bVar5 = !bVar5;
			}
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar24 == null) break;
			pSVar14 = (this._s_5__43).Item1;
			if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((int)pSVar24.Length == 0) goto code_r0x02a19038;
			pSVar24[0] = pSVar14;
			func_0x026009b8(pSVar24.m_Items,pSVar14);
			pSVar14 = (this._s_5__43).Item4;
			if ((pSVar14 != null) && (lVar25 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 2) goto code_r0x02a19038;
			pSVar24[1] = pSVar14;
			func_0x026009b8(pSVar24.m_Items + 1,pSVar14);
			auStack_1c0 = (undefined1  [4])(fVar85 * 100.0);
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_1c0);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 3) goto code_r0x02a19038;
			pSVar24[2] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 2,pIVar13);
			pSStack_200 = CONCAT44(pSStack_200._4_4_,fVar91 * 200.0);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_200);
			if ((pIVar13 != null) && (lVar25 = func_0x02600b70(pIVar13,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02a1877c;
			if ((uint)pSVar24.Length < 4) goto code_r0x02a19038;
			pSVar24[3] = pIVar13;
			func_0x026009b8(pSVar24.m_Items + 3,pIVar13);
			pSVar14 = System_String.Format("G: {0} spawned {1} → lies on it (gap {2:F1} cm, height {3:F1} cm)",pSVar24);
			if (__this_03 == null) break;
			Wardraft_Dev_ItemPlacementSelfTest.Check(__this_03,bVar5,pSVar14,in_x3);
			this._mag_5__40 = 0x0;
			func_0x026009b8(ppWVar1,0);
			(this._s_5__43).Item2.x = 0.0;
			(this._s_5__43).Item2.y = 0.0;
			(this._s_5__43).Item1 = 0x0;
			(this._s_5__43).Item4 = 0x0;
			*(undefined8 *)&(this._s_5__43).Item2.z = 0;
			uVar39 = this.__7__wrap29 + 1;
			this.__7__wrap29 = uVar39;
			goto code_r0x02a18658;
		case 0x13:
			this.__1__state = -1;
			Wardraft_Weapons_LocalPlayerHead.Override = this._oldHead_5__2;
			func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
			if ((__this_02 != null) && (__this_02.spawned != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_1c0, __this_02.spawned,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
				SStack_1a0._version = (int)fStack_1b4;
				SStack_1a0._index = (int)fStack_1b8;
				SStack_1a0._list = CONCAT44(fStack_1bc,auStack_1c0);
				SStack_1a0._current = uStack_1b0;
				while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar13 = SStack_1a0._current, bVar5) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pIVar13,null);
					if (bVar5) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pIVar13);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
				if (__this_02.root != null) {
					pUVar12 =  UnityEngine_Component.get_gameObject(__this_02.root);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar12);
					pSVar42 = __this_02.report;
					pSVar14 = "ALL PASSED";
					if ((float)__this_02.failures != 0.0) {
						auStack_1c0 = (undefined1  [4])__this_02.failures;
						pIVar13 = func_0x02600b74(int_TypeInfo,auStack_1c0);
						pSVar14 = System_String.Format("{0} FAILED",pIVar13);
					}
					if (pSVar42 != null) {
						System_Text_StringBuilder.AppendLine(pSVar42,pSVar14);
						pSVar42 = __this_02.report;
						if (pSVar42 != null) {
							pSVar14 =  (*(pSVar42.klass.vtable)._3_ToString.methodPtr) (pSVar42,(pSVar42.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_ItemPlacementSelfTest._LastReport_k__BackingField = pSVar14;
							func_0x026009b8(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields,pSVar14);
							iVar7 = __this_02.failures;
							if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar23 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo;
							Wardraft_Dev_ItemPlacementSelfTest._Failures_k__BackingField = iVar7;
							if ((pWVar23._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar23 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo;
							}
							pSVar14 = pWVar23.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar14);
							if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo);
							}
							Wardraft_Dev_ItemPlacementSelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
		}
		code_r0x02a19034:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemPlacementSelfTest_<Test>d__35_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ItemPlacementSelfTest : MonoBehaviour // TypeDefIndex: 1170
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
	private Transform root; // 0x30
	private Transform head; // 0x38
	private HandGrabber hand; // 0x40
	private readonly List<GameObject> spawned; // 0x48
	private static readonly Vector3 Origin; // 0x10
	private Collider dGround; // 0x50
	private int dMiss; // 0x58
	private int dSurf; // 0x5C
	private int dBox; // 0x60
	private string dSurfName; // 0x68
	private string dBoxName; // 0x70
	private string dCentres; // 0x78

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemPlacementSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ItemPlacementSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemPlacementSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemPlacementSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemPlacementSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemPlacementSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemPlacementSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ItemPlacementSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_ItemPlacementSelfTest.Test(this,method);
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
		Wardraft_Dev_ItemPlacementSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ItemPlacementSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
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

	private GameObject Box(string name, Vector3 center, Vector3 size)
	{
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar1;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,this.root,false);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_position(pUVar1,center);
					pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar1 != null) {
						UnityEngine_Transform.set_localScale(pUVar1,size);
						return __this_00;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Grabbable Make(string key, Vector3 pos, Quaternion rot)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		int index;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		System_Collections_Generic_List_GameObject__o *__this_01;
		System_Type_o *pSVar6;
		ulong uVar7;
		UnityEngine_GameObject_array *pUVar8;
		long lVar9;
		System_RuntimeTypeHandle_o handle;
		UnityEngine_Object_o *pUVar10;
		ulong uVar11;

		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if (__this_00 != null) {
			index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,key);
			pUVar3 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,"holder");
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar4 = UnityEngine_GameObject.get_transform(obj);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pos,rot,pUVar4, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if ((pUVar3 != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedGun>__), pSVar5 != null)) {
					if (0 < (int)pSVar5.Length) {
						uVar11 = 0;
						uVar7 = pSVar5.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar11) goto LAB_02a11b3c;
							pUVar10 = pSVar5[uVar11];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar10);
							uVar1 = (uint)pSVar5.Length;
							uVar7 = (ulong)uVar1;
							uVar11 = uVar11 + 1;
						} while ((long)uVar11 < (long)(int)uVar1);
					}
					pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedMagazine>__);
					if (pSVar5 != null) {
						if (0 < (int)pSVar5.Length) {
							uVar11 = 0;
							uVar7 = pSVar5.Length & 0xffffffff;
							do {
								if (uVar7 <= uVar11) goto LAB_02a11b3c;
								pUVar10 = pSVar5[uVar11];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar10);
								uVar1 = (uint)pSVar5.Length;
								uVar7 = (ulong)uVar1;
								uVar11 = uVar11 + 1;
							} while ((long)uVar11 < (long)(int)uVar1);
						}
						pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedGrabbable>__);
						if (pSVar5 != null) {
							if (0 < (int)pSVar5.Length) {
								uVar11 = 0;
								uVar7 = pSVar5.Length & 0xffffffff;
								do {
									if (uVar7 <= uVar11) {
		LAB_02a11b3c:
										ThrowIndexOutOfRangeException();
									}
									pUVar10 = pSVar5[uVar11];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DestroyImmediate(pUVar10);
									uVar1 = (uint)pSVar5.Length;
									uVar7 = (ulong)uVar1;
									uVar11 = uVar11 + 1;
								} while ((long)uVar11 < (long)(int)uVar1);
							}
							pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
							if (pUVar4 != null) {
								UnityEngine_Transform.SetParent(pUVar4,0x0,true);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(obj);
								pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
								__this_01 = this.spawned;
								if (__this_01 != null) {
									pUVar8 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pUVar8 != null) {
										uVar1 = __this_01._size;
										if (uVar1 < (uint)pUVar8.Length) {
											__this_01._size = uVar1 + 1;
											pUVar8[(int)uVar1] = pUVar3;
											func_0x026009b8(pUVar8.m_Items + (int)uVar1,pUVar3);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_01, pUVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pMVar2 = Method_UnityEngine_GameObject_GetComponent<Grabbable>__;
										lVar9 = *(long *)(Method_UnityEngine_GameObject_GetComponent<Grabbable>__ + 0x38);
										if (lVar9 == 0) {
											func_0x02600a0c(&System_Type_TypeInfo);
											lVar9 = *(long *)(pMVar2 + 0x38);
											if (lVar9 == 0) {
												func_0x025e3510(pMVar2);
												lVar9 = *(long *)(pMVar2 + 0x38);
											}
										}
										handle.value = *(longlong *)(lVar9 + 8);
										if ((System_Type_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar6 = System_Type.GetTypeFromHandle(handle);
										FUN_0546355c(pUVar3,pSVar6,&stack0xffffffffffffffd8,0);
										return 0x0;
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

	private static Bounds ItemBounds(Grabbable g)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *this;
		System_Object_array *pSVar4;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *y;
		uint uVar6;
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
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Bounds_o UStack_a8;

		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UnityEngine_Physics.SyncTransforms();
		if ((g != null) && (this = UnityEngine_Component.get_transform(g), this != null)) {
			UVar23 = UnityEngine_Transform.get_position(this);
			fVar13 = UVar23.z;
			fVar19 = UVar23.y;
			fVar15 = UVar23.x;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar5.zeroVector).x;
			fVar17 = (pUVar5.zeroVector).y;
			fVar16 = (pUVar5.zeroVector).z;
			pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(g,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if (pSVar4 != null) {
				uVar1 = (uint)pSVar4.Length;
				fVar16 = fVar16 * 0.5;
				fVar17 = fVar17 * 0.5;
				fVar18 = fVar18 * 0.5;
				if (0 < (int)uVar1) {
					uVar6 = 0;
					bVar2 = false;
					do {
						__this_00 = pSVar4[(int)uVar6];
						if (__this_00 == null) goto LAB_02a11e54;
						bVar3 = UnityEngine_Collider.get_enabled(__this_00);
						if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(__this_00), !bVar3)) {
							x =  UnityEngine_Collider.get_attachedRigidbody(__this_00);
							y = g.body;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(x,y);
							if (!bVar3) {
								if (bVar2) {
									UnityEngine_Collider.get_bounds(&UStack_a8,__this_00);
									fVar20 = UStack_a8.m_Center.x - UStack_a8.m_Extents.x;
									fVar21 = UStack_a8.m_Center.y - UStack_a8.m_Extents.y;
									fVar22 = UStack_a8.m_Center.z - UStack_a8.m_Extents.z;
									fVar7 = UStack_a8.m_Center.x + UStack_a8.m_Extents.x;
									fVar14 = fVar15 - fVar18;
									if (fVar20 <= fVar15 - fVar18) {
										fVar14 = fVar20;
									}
									fVar8 = UStack_a8.m_Center.y + UStack_a8.m_Extents.y;
									fVar10 = fVar19 - fVar17;
									if (fVar21 <= fVar19 - fVar17) {
										fVar10 = fVar21;
									}
									fVar9 = UStack_a8.m_Center.z + UStack_a8.m_Extents.z;
									fVar11 = fVar13 - fVar16;
									if (fVar22 <= fVar13 - fVar16) {
										fVar11 = fVar22;
									}
									fVar12 = fVar18 + fVar15;
									if (fVar18 + fVar15 <= fVar20) {
										fVar12 = fVar20;
									}
									fVar15 = fVar17 + fVar19;
									if (fVar17 + fVar19 <= fVar21) {
										fVar15 = fVar21;
									}
									fVar19 = fVar16 + fVar13;
									if (fVar16 + fVar13 <= fVar22) {
										fVar19 = fVar22;
									}
									fVar13 = (fVar12 - fVar14) * 0.5;
									fVar15 = (fVar15 - fVar10) * 0.5;
									fVar19 = (fVar19 - fVar11) * 0.5;
									fVar21 = (fVar14 + fVar13) - fVar13;
									fVar13 = fVar13 + fVar14 + fVar13;
									fVar14 = (fVar10 + fVar15) - fVar15;
									fVar15 = fVar15 + fVar10 + fVar15;
									fVar20 = (fVar11 + fVar19) - fVar19;
									if (fVar7 <= fVar21) {
										fVar21 = fVar7;
									}
									if (fVar8 <= fVar14) {
										fVar14 = fVar8;
									}
									if (fVar9 <= fVar20) {
										fVar20 = fVar9;
									}
									fVar19 = fVar19 + fVar11 + fVar19;
									if (fVar13 <= fVar7) {
										fVar13 = fVar7;
									}
									if (fVar15 <= fVar8) {
										fVar15 = fVar8;
									}
									if (fVar19 <= fVar9) {
										fVar19 = fVar9;
									}
									fVar18 = (fVar13 - fVar21) * 0.5;
									fVar17 = (fVar15 - fVar14) * 0.5;
									fVar16 = (fVar19 - fVar20) * 0.5;
									fVar15 = fVar21 + fVar18;
									fVar19 = fVar14 + fVar17;
									fVar13 = fVar20 + fVar16;
								}
								else {
									UnityEngine_Collider.get_bounds(&UStack_a8,__this_00);
									fVar15 = UStack_a8.m_Center.x;
									fVar19 = UStack_a8.m_Center.y;
									fVar13 = UStack_a8.m_Center.z;
									fVar16 = UStack_a8.m_Extents.z;
									fVar17 = UStack_a8.m_Extents.y;
									fVar18 = UStack_a8.m_Extents.x;
								}
								bVar2 = true;
							}
						}
						uVar1 = (uint)pSVar4.Length;
						uVar6 = uVar6 + 1;
					} while ((int)uVar6 < (int)uVar1);
				}
				(__return_storage_ptr__.m_Center).x = fVar15;
				(__return_storage_ptr__.m_Center).y = fVar19;
				(__return_storage_ptr__.m_Center).z = fVar13;
				(__return_storage_ptr__.m_Extents).x = fVar18;
				(__return_storage_ptr__.m_Extents).y = fVar17;
				(__return_storage_ptr__.m_Extents).z = fVar16;
				return;
			}
		}
		LAB_02a11e54:
		ThrowNullReferenceException();
	}

	private void Pose(Vector3 headPos, Vector3 handPos)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Quaternion_o rotation;

		pUVar1 = this.head;
		rotation = UnityEngine_Quaternion.LookRotation(UnityEngine_Vector3.forwardVector);
		if (pUVar1 != null) {
			UnityEngine_Transform.SetPositionAndRotation(pUVar1,headPos,rotation);
			if ((this.hand != null) && (pUVar1 = UnityEngine_Component.get_transform(this.hand), pUVar1 != null)) {
				if (pcRam0000000005e1b328 == (code *)0x0) {
					pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b328)(pUVar1,&stack0xffffffffffffffd0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void HoldAndRelease(Grabbable g, Vector3 itemPos, Vector3 velocity)
	{
		UnityEngine_Vector3_o value;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		System_Action_HandGrabber__o *pSVar4;
		Wardraft_Interaction_HandGrabber_o *y;
		Wardraft_Interaction_HandGrabber_o *x;

		if (g != null) {
			Wardraft_Interaction_Grabbable.BeginInteract(g,this.hand);
			pUVar2 = UnityEngine_Component.get_transform(g);
			if (pUVar2 != null) {
				UnityEngine_Transform.set_position(pUVar2,itemPos);
				y = this.hand;
				value = UnityEngine_Vector3.zeroVector;
				x = g._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,y);
				if (bVar1) {
					return;
				}
				g._Holder_k__BackingField = 0x0;
				func_0x026009b8(&g._Holder_k__BackingField,0);
				pUVar2 = UnityEngine_Component.get_transform(g);
				if (pUVar2 != null) {
					pMVar3 = 0x1;
					UnityEngine_Transform.SetParent(pUVar2,g.originalParent,true);
					Wardraft_Interaction_Grabbable.SetPhysicsActive(g,true,pMVar3);
					if (g._SimulatePhysics_k__BackingField != false) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar3 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(y,null);
						pUVar2 = 0x0;
						if (bVar1) {
							if (y == null) goto LAB_028675d0;
							pUVar2 = UnityEngine_Component.get_transform(y);
						}
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Interaction_ItemPlacement.ResolveRelease(g,pUVar2,pMVar3);
					}
					if (g.body != null) {
						bVar1 = UnityEngine_Rigidbody.get_isKinematic(g.body);
						pMVar3 = extraout_x1;
						if (!bVar1) {
							if (g.body == null) goto LAB_028675d0;
							UnityEngine_Rigidbody.set_velocity(g.body,velocity);
							if (g.body == null) goto LAB_028675d0;
							UnityEngine_Rigidbody.set_angularVelocity(g.body,value);
							pMVar3 = extraout_x1_00;
						}
						if (g.guard != null) {
							Wardraft_Interaction_ItemWorldGuard.MarkValid(g.guard,pMVar3);
							pSVar4 = g.Released;
							if (pSVar4 == null) {
								return;
							}
							(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,y,pSVar4.method);
							return;
						}
					}
				}
		LAB_028675d0:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private bool GroundY(Vector3 p, out float y)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *x;
		float fVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Ray_o UStack_c0;
		UnityEngine_Bounds_o UStack_a8;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Interaction_ItemPlacement.GroundHeight(p,y);
		if (bVar1) {
		LAB_02a120c4:
			bVar1 = true;
		}
		else {
			*y = 0.0;
			x = this.dGround;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (this.dGround == null) {
		LAB_02a12270:
					ThrowNullReferenceException();
				}
				UnityEngine_Collider.get_bounds(&UStack_a8,this.dGround);
				__this_00 = this.dGround;
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar4 = (pUVar2.downVector).x;
				uVar5 = (pUVar2.downVector).y;
				fVar3 = (pUVar2.downVector).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_c0.m_Direction.z = SQRT(fVar3 * fVar3 + (float)uVar4 * (float)uVar4 + (float)uVar5 * (float)uVar5);
				if (UStack_c0.m_Direction.z <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					UStack_c0.m_Direction.x = (pUVar2.zeroVector).x;
					UStack_c0.m_Direction.y = (pUVar2.zeroVector).y;
					UStack_c0.m_Direction.z = (pUVar2.zeroVector).z;
				}
				else {
					UStack_c0.m_Direction.x = (float)uVar4 / UStack_c0.m_Direction.z;
					UStack_c0.m_Direction.y = (float)uVar5 / UStack_c0.m_Direction.z;
					UStack_c0.m_Direction.z = fVar3 / UStack_c0.m_Direction.z;
				}
				if (__this_00 == null) goto LAB_02a12270;
				UStack_c0.m_Origin.y = UStack_a8.m_Center.y + UStack_a8.m_Extents.y + 1.0;
				UStack_c0.m_Origin.x = p.x;
				UStack_c0.m_Origin.z = p.z;
				bVar1 = UnityEngine_Collider.Raycast(__this_00,&UStack_c0,&UStack_90, UStack_a8.m_Extents.y + UStack_a8.m_Extents.y + 2.0);
				if (bVar1) {
					UVar6 = UnityEngine_RaycastHit.get_point(&UStack_90);
					*y = UVar6.y;
					goto LAB_02a120c4;
				}
			}
			bVar1 = false;
		}
		return bVar1;
	}

	private static int SpawnPointCount()
	{
		System_Collections_Generic_List_SpawnPoint__o *pSVar1;

		if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Combat_SpawnPoint.All;
		if (pSVar1 != null) {
			return pSVar1._size;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ItemPlacementSelfTest.<Test>d__35))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemPlacementSelfTest_<Test>d__35_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ItemPlacementSelfTest.<CheckSceneSpawns>d__36))]
	private IEnumerator CheckSceneSpawns()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemPlacementSelfTest_<CheckSceneSpawns>d__36_TypeInfo, method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static bool Gap(Grabbable g, out float gap, out bool inside)
	{
		uint uVar1;
		float *pfVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		UnityEngine_Collider_o *this;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar6;
		float fVar7;
		UnityEngine_RaycastHit_o *pUVar8;
		uint uVar9;
		ulong uVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar15;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		UnityEngine_Bounds_o UStack_e8;
		UnityEngine_RaycastHit_o UStack_d0;

		method_00 = gap;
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
		if ((Wardraft_Dev_ItemPlacementSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		Wardraft_Dev_ItemPlacementSelfTest.ItemBounds(&UStack_e8,g,method_00);
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
		bVar3 = Wardraft_Interaction_ItemPlacement.IsInsideWorld(g,iVar4);
		*inside = bVar3;
		fStack_f8 = UStack_e8.m_Center.x + UStack_e8.m_Extents.x + -0.01;
		fStack_f4 = (UStack_e8.m_Center.x - UStack_e8.m_Extents.x) + 0.01;
		uVar9 = 0;
		*gap = 0.0;
		fVar7 = 3.4028235e+38;
		fStack_ec = (UStack_e8.m_Center.y - UStack_e8.m_Extents.y) + 0.01;
		fStack_f0 = UStack_e8.m_Center.z;
		fVar14 = UStack_e8.m_Center.z;
		while( true ) {
			fVar11 = UStack_e8.m_Center.x;
			if (uVar9 != 0) {
				pfVar2 = &fStack_f4;
				if (2 < uVar9) {
					pfVar2 = &fStack_f8;
				}
				fVar11 = *pfVar2;
				fVar14 = (UStack_e8.m_Center.z - UStack_e8.m_Extents.z) + 0.01;
				if ((uVar9 & 1) != 0) {
					fVar14 = UStack_e8.m_Center.z + UStack_e8.m_Extents.z + -0.01;
				}
			}
			UVar15 = UnityEngine_Vector3.downVector;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			origin.y = fStack_ec;
			origin.x = fVar11;
			origin.z = fVar14;
			pUVar5 = UnityEngine_Physics.RaycastAll(origin,UVar15,2.0,iVar4,1);
			fVar14 = fStack_f0;
			if (pUVar5 == null) break;
			if (0 < (int)pUVar5.Length) {
				uVar10 = 0;
				uVar6 = pUVar5.Length & 0xffffffff;
				pUVar8 = pUVar5.m_Items;
				do {
					UStack_d0.m_Collider = pUVar8.m_Collider;
					UStack_d0._8_8_ = *(undefined8 *)&(pUVar8.m_Point).z;
					UStack_d0.m_Point.x = (pUVar8.m_Point).x;
					UStack_d0.m_Point.y = (pUVar8.m_Point).y;
					uVar12 = pUVar8.m_FaceID;
					uVar13 = pUVar8.m_Distance;
					UStack_d0.m_Normal.y = (pUVar8.m_Normal).y;
					UStack_d0.m_Normal.z = (pUVar8.m_Normal).z;
					UStack_d0.m_UV.x = (pUVar8.m_UV).x;
					UStack_d0.m_UV.y = (pUVar8.m_UV).y;
					UStack_d0.m_FaceID = uVar12;
					UStack_d0.m_Distance = (float)uVar13;
					this = UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if (this == null) goto LAB_02a126d0;
					x =  UnityEngine_Collider.get_attachedRigidbody(this);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar3) {
						UVar15 = UnityEngine_RaycastHit.get_point(&UStack_d0);
						fVar11 = (UStack_e8.m_Center.y - UStack_e8.m_Extents.y) - UVar15.y;
						if (fVar11 <= fVar7) {
							fVar7 = fVar11;
						}
					}
					uVar1 = (uint)pUVar5.Length;
					uVar6 = (ulong)uVar1;
					uVar10 = uVar10 + 1;
					pUVar8 = pUVar8 + 1;
				} while ((long)uVar10 < (long)(int)uVar1);
			}
			uVar9 = uVar9 + 1;
			if (uVar9 == 5) {
				if (fVar7 != 3.4028235e+38) {
					*gap = fVar7;
				}
				return fVar7 != 3.4028235e+38;
			}
		}
		LAB_02a126d0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GameObject__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.spawned = __this_00;
		func_0x026009b8(&this.spawned,__this_00);
		this.dSurfName = "";
		func_0x026009b8();
		this.dBoxName = "";
		func_0x026009b8();
		this.dCentres = "";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_ItemPlacementSelfTest_StaticFields *pWVar1;

		Wardraft_Dev_ItemPlacementSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields,"");
		pWVar1 = Wardraft_Dev_ItemPlacementSelfTest_TypeInfo.static_fields;
		(pWVar1.Origin).x = 8000.0;
		(pWVar1.Origin).y = 300.0;
		(pWVar1.Origin).z = 8000.0;
		return;
	}
}

