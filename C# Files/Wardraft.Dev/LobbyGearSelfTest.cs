// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class LobbyGearSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1216
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LobbyGearSelfTest <>4__this; // 0x20
	private ArmsTestKit.World <w>5__2; // 0x28
	private ArmsTestKit.Rig <p>5__3; // 0x30
	private NetworkedGrabbable <gun>5__4; // 0x38
	private List<Renderer> <gear>5__5; // 0x40
	private List<Renderer> <item>5__6; // 0x48
	private SkinnedMeshRenderer <body>5__7; // 0x50
	private List<Renderer> <hip>5__8; // 0x58
	private MethodInfo <setAlive>5__9; // 0x60
	private float <until>5__10; // 0x68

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
		System_String_o **ppSVar1;
		byte bVar2;
		uint uVar3;
		Il2CppType *handle;
		MethodInfo *pMVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Dev_ArmsTestKit_o *__this_00;
		System_Int32_array *everyone;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar8;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar9;
		Wardraft_Combat_PlayerCombatState_o *pWVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *pIVar12;
		long lVar13;
		System_String_o *pSVar14;
		Wardraft_Holster_GunSlots_o *pWVar15;
		Wardraft_Interaction_Grabbable_o *pWVar16;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *pSVar17;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Object_o *x;
		System_Type_o *__this_03;
		System_Object_array *pSVar19;
		undefined8 uVar20;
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
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *method_00;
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
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *extraout_x1_35;
		MethodInfo *extraout_x1_36;
		MethodInfo *extraout_x1_37;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_38;
		MethodInfo *extraout_x1_39;
		MethodInfo *extraout_x1_40;
		MethodInfo *extraout_x1_41;
		MethodInfo *extraout_x1_42;
		MethodInfo *extraout_x1_43;
		MethodInfo *extraout_x1_44;
		MethodInfo *extraout_x1_45;
		MethodInfo *extraout_x1_46;
		MethodInfo *extraout_x1_47;
		MethodInfo *extraout_x1_48;
		MethodInfo *extraout_x1_49;
		MethodInfo *extraout_x1_50;
		MethodInfo *extraout_x1_51;
		MethodInfo *extraout_x1_52;
		MethodInfo *extraout_x1_53;
		MethodInfo *extraout_x1_54;
		MethodInfo *extraout_x1_55;
		MethodInfo *extraout_x1_56;
		MethodInfo *extraout_x1_57;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_58;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_59;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_60;
		MethodInfo *extraout_x1_61;
		MethodInfo *extraout_x1_62;
		MethodInfo *extraout_x1_63;
		MethodInfo *extraout_x1_64;
		MethodInfo *extraout_x1_65;
		MethodInfo *extraout_x1_66;
		MethodInfo *extraout_x1_67;
		MethodInfo *extraout_x1_68;
		MethodInfo *extraout_x1_69;
		MethodInfo *extraout_x1_70;
		MethodInfo *extraout_x1_71;
		MethodInfo *extraout_x1_72;
		MethodInfo *extraout_x1_73;
		MethodInfo *extraout_x1_74;
		MethodInfo *extraout_x1_75;
		MethodInfo *extraout_x1_76;
		MethodInfo *extraout_x1_77;
		MethodInfo *extraout_x1_78;
		MethodInfo *extraout_x1_79;
		MethodInfo *extraout_x1_80;
		MethodInfo *extraout_x1_81;
		MethodInfo *extraout_x1_82;
		MethodInfo *extraout_x1_83;
		MethodInfo *extraout_x1_84;
		MethodInfo *extraout_x1_85;
		MethodInfo *extraout_x1_86;
		MethodInfo *method_05;
		MethodInfo *in_x3;
		MethodInfo *pMVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		ulong uVar23;
		UnityEngine_Renderer_array *pUVar24;
		Wardraft_Dev_LobbyGearSelfTest_o *__this_04;
		Wardraft_Dev_ArmsTestKit_Rig_o **ppWVar25;
		Wardraft_Network_Items_ItemNetwork_o *pWVar26;
		System_Reflection_MethodInfo_o *pSVar27;
		UnityEngine_Renderer_o *pUVar28;
		System_Collections_Generic_List_Renderer__o *pSVar29;
		System_Collections_Generic_List_Renderer__o **ppSVar30;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar31;
		UnityEngine_Object_o *pUVar32;
		System_Text_StringBuilder_o *pSVar33;
		System_Collections_Generic_List_Renderer__o **ppSVar34;
		UnityEngine_SkinnedMeshRenderer_o **ppUVar35;
		System_String_o *pSVar36;
		UnityEngine_Object_c *x_00;
		UnityEngine_Object_o *x_01;
		ulong uVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o spawnHead;
		undefined1 auVar42 [16];
		undefined1 auStack_120 [4];
		int iStack_11c;
		int iStack_118;
		uint uStack_114;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_e0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_b0;

		SStack_b0._dictionary = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._currentValue = 0x0;
		if (0xe < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LobbyGearSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) break;
			__this_04.fails = 0;
			pSVar33 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar33,"=== Lobby gear self-test (remote spectators hidden with all their gear) ===\n");
			__this_04.r = pSVar33;
			func_0x026009b8(&__this_04.r,pSVar33);
			__this_00 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_TypeInfo);
			Wardraft_Dev_ArmsTestKit.ctor(__this_00);
			everyone = func_0x02600adc(int___TypeInfo,2);
			if (everyone == null) break;
			iVar7 = (int)everyone.Length;
			if ((iVar7 != 0) && (everyone[0] = 1, iVar7 != 1)) {
				everyone[1] = 2;
				if (__this_00 != null) {
					UVar41.z = 5200.0;
					UVar41.x = 5200.0;
					UVar41.y = 400.0;
					pWVar8 = Wardraft_Dev_ArmsTestKit.Make(__this_00,"LG",1,UVar41,everyone);
					this._w_5__2 = pWVar8;
					func_0x026009b8();
					Wardraft_Dev_ArmsTestKit.ConnectAll(__this_00);
					pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar12,1.5);
					this.__2__current = pIVar12;
					func_0x026009b8(&this.__2__current,pIVar12);
					this.__1__state = 1;
					return true;
				}
				break;
			}
			goto code_r0x02a45740;
		case 1:
			this.__1__state = -1;
			if ((this._w_5__2 != null) && (pSVar17 = this._w_5__2.players, pSVar17 != null)) {
				pWVar9 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,2,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
				ppWVar25 = &this._p_5__3;
				*ppWVar25 = pWVar9;
				func_0x026009b8(ppWVar25,pWVar9);
				if ((this._w_5__2 != null) && ((*ppWVar25 != 0x0 && (pUVar18 = (*ppWVar25).root, pUVar18 != null)))) {
					pWVar26 = this._w_5__2.items;
					UVar41 = UnityEngine_Transform.get_position(pUVar18);
					pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar40 = (pUVar22.upVector).x;
					fVar39 = (pUVar22.upVector).y;
					fVar38 = (pUVar22.upVector).z;
					uStack_c8 = 0;
					SStack_e0._currentValue = 0x0;
					uStack_b8 = 0;
					uStack_c0 = 0;
					SStack_e0._index = 0;
					SStack_e0._version = 0;
					SStack_e0._dictionary = 0x0;
					if (pWVar26 != null) {
						position.x = UVar41.x + fVar40;
						position.y = UVar41.y + fVar39;
						position.z = UVar41.z + fVar38;
						WStack_110.insertMag = 0x0;
						WStack_110.holdStill = false;
						WStack_110._1_3_ = 0;
						WStack_110.tag = 0;
						WStack_110.exactPose = false;
						WStack_110._25_7_ = 0;
						WStack_110.chambered = false;
						WStack_110._17_3_ = 0;
						WStack_110.rounds = 0;
						WStack_110.reserve = 0;
						WStack_110._44_4_ = 0;
						WStack_110.grabWith = 0x0;
						pWVar31 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar26,"Glock",position, UnityEngine_Quaternion.identityQuaternion, &WStack_110);
						this._gun_5__4 = pWVar31;
						func_0x026009b8(&this._gun_5__4,pWVar31);
						if ((this._w_5__2 != null) && (pWVar26 = this._w_5__2.items, pWVar26 != null)) {
							Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar26);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar7 = 2;
							goto code_r0x02a45704;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			pWVar31 = this._gun_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar31,null);
			if (bVar5) {
				if ((this._gun_5__4 == null) || (pWVar16 = this._gun_5__4._Grabbable_k__BackingField, pWVar16 == null)) break;
				Wardraft_Interaction_Grabbable.ShowStowedView(pWVar16);
				if ((this._p_5__3 == null) || ((this._gun_5__4 == 0x0 || (pWVar15 = this._p_5__3.slots, pWVar15 == null)))) break;
				Wardraft_Holster_GunSlots.ShowStowed(pWVar15,0,this._gun_5__4._Grabbable_k__BackingField);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 3;
			goto code_r0x02a45704;
		case 3:
			this.__1__state = -1;
			pSVar29 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<Renderer>__ctor__);
			ppSVar30 = &this._gear_5__5;
			*ppSVar30 = pSVar29;
			func_0x026009b8(ppSVar30,pSVar29);
			if (((this._p_5__3 == null) || (__this_01 = this._p_5__3.model, __this_01 == null)) || (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar19 == null)) break;
			if (0 < (int)pSVar19.Length) {
				uVar37 = 0;
				uVar23 = pSVar19.Length & 0xffffffff;
				pMVar21 = extraout_x1_21;
				do {
					if (uVar23 <= uVar37) goto code_r0x02a45740;
					pUVar28 = pSVar19[uVar37];
					if (pUVar28 == null) {
		code_r0x02a43874:
						if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar21 = extraout_x1_22;
						}
						bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
						pMVar4 = Method_System_Collections_Generic_List<Renderer>_Add__;
						pMVar21 = extraout_x1_23;
						if (bVar5) {
							pSVar29 = *ppSVar30;
							if (pSVar29 == null) goto code_r0x02a4573c;
							pUVar24 = pSVar29._items;
							pSVar29._version = pSVar29._version + 1;
							if (pUVar24 == null) goto code_r0x02a4573c;
							uVar3 = pSVar29._size;
							if (uVar3 < (uint)pUVar24.Length) {
								pSVar29._size = uVar3 + 1;
								pUVar24[(int)uVar3] = pUVar28;
								func_0x026009b8(pUVar24.m_Items + (int)uVar3,pUVar28);
								pMVar21 = extraout_x1_24;
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar29, pUVar28, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								pMVar21 = extraout_x1_25;
							}
						}
					}
					else {
						bVar2 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
						if (((pUVar28.klass._2).naturalAligment < bVar2) || ((pUVar28.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SkinnedMeshRenderer_TypeInfo)) goto code_r0x02a43874;
					}
					uVar3 = (uint)pSVar19.Length;
					uVar23 = (ulong)uVar3;
					uVar37 = uVar37 + 1;
				} while ((long)uVar37 < (long)(int)uVar3);
			}
			pSVar29 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<Renderer>__ctor__);
			ppSVar34 = &this._item_5__6;
			*ppSVar34 = pSVar29;
			func_0x026009b8(ppSVar34,pSVar29);
			pWVar31 = this._gun_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar31,null);
			if (bVar5) {
				if ((this._gun_5__4 == null) || (pSVar19 = UnityEngine_Component.GetComponentsInChildren<object>(this._gun_5__4,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar19 == null)) break;
				if (0 < (int)pSVar19.Length) {
					uVar37 = 0;
					uVar23 = pSVar19.Length & 0xffffffff;
					pMVar21 = extraout_x1_26;
					do {
						if (uVar23 <= uVar37) goto code_r0x02a45740;
						pUVar28 = pSVar19[uVar37];
						if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar21 = extraout_x1_27;
						}
						bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
						pMVar4 = Method_System_Collections_Generic_List<Renderer>_Add__;
						pMVar21 = extraout_x1_28;
						if (bVar5) {
							pSVar29 = *ppSVar34;
							if (pSVar29 == null) goto code_r0x02a4573c;
							pUVar24 = pSVar29._items;
							pSVar29._version = pSVar29._version + 1;
							if (pUVar24 == null) goto code_r0x02a4573c;
							uVar3 = pSVar29._size;
							if (uVar3 < (uint)pUVar24.Length) {
								pSVar29._size = uVar3 + 1;
								pUVar24[(int)uVar3] = pUVar28;
								func_0x026009b8(pUVar24.m_Items + (int)uVar3,pUVar28);
								pMVar21 = extraout_x1_29;
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar29, pUVar28, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								pMVar21 = extraout_x1_30;
							}
						}
						uVar3 = (uint)pSVar19.Length;
						uVar23 = (ulong)uVar3;
						uVar37 = uVar37 + 1;
					} while ((long)uVar37 < (long)(int)uVar3);
				}
			}
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			ppUVar35 = &this._body_5__7;
			*ppUVar35 = pWVar10.fullRenderer;
			func_0x026009b8(ppUVar35);
			pSVar29 = this._gear_5__5;
			if (pSVar29 == null) break;
			if (pSVar29._size < 2) {
		code_r0x02a44e24:
				bVar5 = false;
			}
			else {
				if (*ppSVar34 == null) break;
				if ((*ppSVar34)._size < 1) goto code_r0x02a44e24;
				pUVar28 = *ppUVar35;
				pMVar21 = extraout_x1_31;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_32;
				}
				bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
				pSVar29 = *ppSVar30;
				if (pSVar29 == null) break;
			}
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,pSVar29._size);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (*ppSVar34 == null) break;
			uStack_114 = (*ppSVar34)._size;
			pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_114);
			pMVar21 = 0x0;
			pSVar14 = System_String.Format("A. alive: body drawn, {0} gear parts (pouch / sheath / belt...) + {1} parts of the gun on the back drawn",pIVar12,pIVar11);
			if (__this_04 == null) break;
			Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,pMVar21);
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			Wardraft_Combat_PlayerCombatState.SetSpectator(pWVar10,true);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 4;
			goto code_r0x02a44ecc;
		case 4:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_05;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			if (bVar5) {
		code_r0x02a43394:
				bVar5 = false;
			}
			else {
				pSVar29 = this._gear_5__5;
				pMVar21 = extraout_x1_06;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_07;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (iVar7 != 0) goto code_r0x02a43394;
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_08;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_78;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				bVar5 = iVar7 == 0;
			}
			auVar42 = func_0x02600adc(object___TypeInfo,5);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_09;
			}
			bVar6 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
			pSVar14 = "B. lobby spectator: body {0}, gear drawn {1}/{2}, back gun drawn {3}/{4}";
			ppSVar1 = &"DRAWN";
			if (!bVar6) {
				ppSVar1 = &"hidden";
			}
			if (pSVar19 == null) break;
			pSVar36 = *ppSVar1;
			if ((pSVar36 != null) && (lVar13 = func_0x02600b70(pSVar36,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0))
			{
		code_r0x02a45748:
				uVar20 = func_0x02600cac();
				FUN_02600b5c(uVar20,0);
			}
			if ((int)pSVar19.Length == 0) {
		code_r0x02a45740:
				ThrowIndexOutOfRangeException();
			}
			pSVar19[0] = pSVar36;
			func_0x026009b8(pSVar19.m_Items,pSVar36);
			pSVar29 = this._gear_5__5;
			pMVar21 = extraout_x1_10;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_11;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 2) goto code_r0x02a45740;
			pSVar19[1] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
			if (this._gear_5__5 == null) break;
			uStack_114 = this._gear_5__5._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
			pSVar19[2] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
			iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_00);
			pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
			pSVar19[3] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
			if (this._item_5__6 == null) break;
			iStack_11c = this._item_5__6._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 5) goto code_r0x02a45740;
			pSVar19[4] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 4,pIVar12);
			pSVar14 = System_String.Format(pSVar14,pSVar19);
			if (__this_04 == null) break;
			Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
			pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar12,1.0);
			this.__2__current = pIVar12;
			func_0x026009b8(&this.__2__current,pIVar12);
			iVar7 = 5;
			goto code_r0x02a45704;
		case 5:
			this.__1__state = -1;
			pSVar29 = this._gear_5__5;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_38;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,method);
			if (iVar7 == 0) {
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_39;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_70;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				bVar5 = iVar7 == 0;
				pMVar21 = extraout_x1_71;
			}
			else {
				bVar5 = false;
				pMVar21 = extraout_x1_39;
			}
			pSVar29 = this._gear_5__5;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_72;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			auVar42 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			uStack_114 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,auVar42._8_8_);
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			pMVar21 = 0x0;
			pSVar14 = System_String.Format("B. a second later: still all hidden ({0} / {1})",auVar42._0_8_,pIVar12);
			if (__this_04 != null) {
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,pMVar21);
				if ((this._p_5__3 != null) && (pWVar10 = this._p_5__3.state, pWVar10 != null))
				{
					Wardraft_Combat_PlayerCombatState.SetSpectator(pWVar10,false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 6;
					goto code_r0x02a45704;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_47;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			if (bVar5) {
				pSVar29 = this._gear_5__5;
				pMVar21 = extraout_x1_48;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_49;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._gear_5__5 == null) break;
				if (iVar7 != this._gear_5__5._size) goto code_r0x02a44824;
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_50;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_51;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._item_5__6 == null) break;
				bVar5 = iVar7 == this._item_5__6._size;
			}
			else {
		code_r0x02a44824:
				bVar5 = false;
			}
			auVar42 = func_0x02600adc(object___TypeInfo,4);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pSVar29 = this._gear_5__5;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_59;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (pSVar19 == null) break;
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
			pSVar19[0] = pIVar12;
			func_0x026009b8(pSVar19.m_Items,pIVar12);
			if (this._gear_5__5 == null) break;
			uStack_114 = this._gear_5__5._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if (1 < (uint)pSVar19.Length) {
				pSVar19[1] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
				iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_04);
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
				pSVar19[2] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
				if (this._item_5__6 == null) break;
				iStack_11c = this._item_5__6._size;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
				pSVar19[3] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
				pSVar14 = System_String.Format("C. in the match again: body + {0}/{1} gear + {2}/{3} gun parts drawn",pSVar19);
				if (__this_04 == null) break;
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
				pSVar29 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<Renderer>__ctor__);
				ppSVar30 = &this._hip_5__8;
				*ppSVar30 = pSVar29;
				func_0x026009b8(ppSVar30,pSVar29);
				if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
				pUVar32 =  UnityEngine_Component.GetComponent<object>(pWVar10,  Method_UnityEngine_Component_GetComponent<AmmoPouch>__);
				if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
				x =  UnityEngine_Component.GetComponent<object>(pWVar10, Method_UnityEngine_Component_GetComponent<KnifeHolster>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar32,null);
				if (bVar5) {
					if (pUVar32 == null) break;
					x_01 = pUVar32[4].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(x_01,null);
					if (bVar5) {
						if ((pUVar32[4].monitor == null) || (pSVar19 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar32[4].monitor,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar19 == null)) break;
						if (0 < (int)pSVar19.Length) {
							uVar37 = 0;
							uVar23 = pSVar19.Length & 0xffffffff;
							pMVar21 = extraout_x1_60;
							do {
								if (uVar23 <= uVar37) goto code_r0x02a45740;
								pUVar28 = pSVar19[uVar37];
								if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar21 = extraout_x1_61;
								}
								bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
								pMVar4 = Method_System_Collections_Generic_List<Renderer>_Add__;
								pMVar21 = extraout_x1_62;
								if (bVar5) {
									pSVar29 = *ppSVar30;
									if (pSVar29 == null) goto code_r0x02a4573c;
									pUVar24 = pSVar29._items;
									pSVar29._version = pSVar29._version + 1;
									if (pUVar24 == null) goto code_r0x02a4573c;
									uVar3 = pSVar29._size;
									if (uVar3 < (uint)pUVar24.Length) {
										pSVar29._size = uVar3 + 1;
										pUVar24[(int)uVar3] = pUVar28;
										func_0x026009b8(pUVar24.m_Items + (int)uVar3,pUVar28);
										pMVar21 = extraout_x1_63;
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar29, pUVar28, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										pMVar21 = extraout_x1_64;
									}
								}
								uVar3 = (uint)pSVar19.Length;
								uVar23 = (ulong)uVar3;
								uVar37 = uVar37 + 1;
							} while ((long)uVar37 < (long)(int)uVar3);
						}
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					if (x == null) break;
					x_00 = x[6].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar5) {
						if ((x[6].klass == null) || (pSVar19 = UnityEngine_Component.GetComponentsInChildren<object>(x[6].klass,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar19 == null)) break;
						if (0 < (int)pSVar19.Length) {
							uVar37 = 0;
							uVar23 = pSVar19.Length & 0xffffffff;
							pMVar21 = extraout_x1_65;
							do {
								if (uVar23 <= uVar37) goto code_r0x02a45740;
								pUVar28 = pSVar19[uVar37];
								if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar21 = extraout_x1_66;
								}
								bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
								pMVar4 = Method_System_Collections_Generic_List<Renderer>_Add__;
								pMVar21 = extraout_x1_67;
								if (bVar5) {
									pSVar29 = *ppSVar30;
									if (pSVar29 == null) goto code_r0x02a4573c;
									pUVar24 = pSVar29._items;
									pSVar29._version = pSVar29._version + 1;
									if (pUVar24 == null) goto code_r0x02a4573c;
									uVar3 = pSVar29._size;
									if (uVar3 < (uint)pUVar24.Length) {
										pSVar29._size = uVar3 + 1;
										pUVar24[(int)uVar3] = pUVar28;
										func_0x026009b8(pUVar24.m_Items + (int)uVar3,pUVar28);
										pMVar21 = extraout_x1_68;
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar29, pUVar28, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										pMVar21 = extraout_x1_69;
									}
								}
								uVar3 = (uint)pSVar19.Length;
								uVar23 = (ulong)uVar3;
								uVar37 = uVar37 + 1;
							} while ((long)uVar37 < (long)(int)uVar3);
						}
					}
				}
				handle = Wardraft_Combat_PlayerCombatState_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_03 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (__this_03 == null) break;
				pMVar21 = 0x0;
				pSVar27 = System_Type.GetMethod(__this_03,"SetAlive",0x24);
				this._setAlive_5__9 = pSVar27;
				func_0x026009b8(&this._setAlive_5__9,pSVar27);
				if (this._hip_5__8 == null) break;
				iVar7 = this._hip_5__8._size;
				SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
				pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
				pSVar14 = System_String.Format("D0. the hip gear exists on the model ({0} pouch / belt / sheath renderers drawn)",pIVar12);
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,1 < iVar7,pSVar14,pMVar21);
				if (this._p_5__3 == null) break;
				pSVar27 = this._setAlive_5__9;
				pWVar10 = this._p_5__3.state;
				pSVar19 = func_0x02600adc(object___TypeInfo,1);
				uStack_114 = uStack_114 & 0xffffff00;
				pIVar12 = func_0x02600b74(bool_TypeInfo,&uStack_114);
				if (pSVar19 == null) break;
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
				pSVar19[0] = pIVar12;
				func_0x026009b8(pSVar19.m_Items,pIVar12);
				if (pSVar27 == null) break;
				System_Reflection_MethodBase.Invoke(pSVar27,pWVar10,pSVar19);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 7;
				goto code_r0x02a45704;
			}
			goto code_r0x02a45740;
		case 7:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_33;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			if (bVar5) {
		code_r0x02a43b1c:
				bVar5 = false;
			}
			else {
				pSVar29 = this._hip_5__8;
				pMVar21 = extraout_x1_34;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_35;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (iVar7 != 0) goto code_r0x02a43b1c;
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_36;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_79;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				bVar5 = iVar7 == 0;
			}
			auVar42 = func_0x02600adc(object___TypeInfo,4);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_37;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (pSVar19 == null) break;
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
			pSVar19[0] = pIVar12;
			func_0x026009b8(pSVar19.m_Items,pIVar12);
			if (this._hip_5__8 == null) break;
			uStack_114 = this._hip_5__8._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if (1 < (uint)pSVar19.Length) {
				pSVar19[1] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
				iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_01);
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
				pSVar19[2] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
				if (this._item_5__6 == null) break;
				iStack_11c = this._item_5__6._size;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
				pSVar19[3] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
				pSVar14 = System_String.Format("D. dead in a match: body hidden, hip gear drawn {0}/{1} (must be 0), back gun drawn {2}/{3} (must be 0)",pSVar19);
				if (__this_04 == null) break;
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.6);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar7 = 8;
				goto code_r0x02a45704;
			}
			goto code_r0x02a45740;
		case 8:
			this.__1__state = -1;
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_54;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,method);
			if (iVar7 == 0) {
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_55;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_73;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				bVar5 = iVar7 == 0;
				pMVar21 = extraout_x1_74;
			}
			else {
				bVar5 = false;
				pMVar21 = extraout_x1_55;
			}
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_75;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			auVar42 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			uStack_114 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,auVar42._8_8_);
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			pMVar21 = 0x0;
			pSVar14 = System_String.Format("D. dead, the re-check later: still hidden ({0} / {1})",auVar42._0_8_,pIVar12);
			if (__this_04 == null) break;
			Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,pMVar21);
			if (this._p_5__3 == null) break;
			pWVar10 = this._p_5__3.state;
			pSVar27 = this._setAlive_5__9;
			pSVar19 = func_0x02600adc(object___TypeInfo,1);
			iStack_118 = CONCAT31(iStack_118._1_3_,1);
			pIVar12 = func_0x02600b74(bool_TypeInfo,&iStack_118);
			if (pSVar19 == null) break;
			if ((pIVar12 == null) || (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 != 0))
			{
				if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
				pSVar19[0] = pIVar12;
				func_0x026009b8(pSVar19.m_Items,pIVar12);
				if (pSVar27 != null) {
					System_Reflection_MethodBase.Invoke(pSVar27,pWVar10,pSVar19);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 9;
					goto code_r0x02a45704;
				}
				break;
			}
			goto code_r0x02a45748;
		case 9:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_16;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			if (bVar5) {
				pSVar29 = this._hip_5__8;
				pMVar21 = extraout_x1_17;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_18;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._hip_5__8 == null) break;
				if (iVar7 != this._hip_5__8._size) goto code_r0x02a445f4;
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_19;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_20;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._item_5__6 == null) break;
				bVar5 = iVar7 == this._item_5__6._size;
			}
			else {
		code_r0x02a445f4:
				bVar5 = false;
			}
			auVar42 = func_0x02600adc(object___TypeInfo,4);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_58;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (pSVar19 == null) break;
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
			pSVar19[0] = pIVar12;
			func_0x026009b8(pSVar19.m_Items,pIVar12);
			if (this._hip_5__8 == null) break;
			uStack_114 = this._hip_5__8._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if (1 < (uint)pSVar19.Length) {
				pSVar19[1] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
				iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_03);
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
				pSVar19[2] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
				if (this._item_5__6 == null) break;
				iStack_11c = this._item_5__6._size;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
				pSVar19[3] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
				pSVar14 = System_String.Format("D. alive again: body + hip gear {0}/{1} + back gun {2}/{3} drawn",pSVar19);
				if (__this_04 == null) break;
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
				if (((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) || (pUVar18 = Wardraft_Combat_PlayerCombatState.get_Head(pWVar10), pUVar18 == null)) break;
				UVar41 = UnityEngine_Transform.get_position(pUVar18);
				spawnHead.z = UVar41.z + 40.0;
				spawnHead.y = UVar41.y + 0.0;
				spawnHead.x = UVar41.x + 40.0;
				Wardraft_Combat_PlayerCombatState.Respawn(pWVar10,0.0,true,spawnHead);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 10;
				goto code_r0x02a44ecc;
			}
			goto code_r0x02a45740;
		case 10:
			this.__1__state = -1;
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			if (pWVar10.revealPending == false) {
		code_r0x02a44100:
				bVar5 = false;
			}
			else {
				pUVar28 = this._body_5__7;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_52;
				}
				bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
				if (bVar5) goto code_r0x02a44100;
				pSVar29 = this._hip_5__8;
				pMVar21 = extraout_x1_53;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_76;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (iVar7 == 0) {
					pSVar29 = this._item_5__6;
					pMVar21 = extraout_x1_77;
					if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_82;
					}
					iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
					if (iVar7 == 0) {
						if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
						bVar5 = Wardraft_Combat_PlayerCombatState.get_ModelShown(pWVar10);
						bVar5 = (bool)(~bVar5 & 1);
					}
					else {
						bVar5 = false;
					}
				}
				else {
					bVar5 = false;
				}
			}
			auVar42 = func_0x02600adc(object___TypeInfo,6);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_84;
			}
			bVar6 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
			pSVar14 = "E. respawning, pose not at the spawn yet: body {0}, hip gear {1}/{2}, back gun {3}/{4}, ModelShown {5}";
			ppSVar1 = &"DRAWN";
			if (!bVar6) {
				ppSVar1 = &"hidden";
			}
			if (pSVar19 == null) break;
			pSVar36 = *ppSVar1;
			if ((pSVar36 != null) && (lVar13 = func_0x02600b70(pSVar36,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
			pSVar19[0] = pSVar36;
			func_0x026009b8(pSVar19.m_Items,pSVar36);
			pSVar29 = this._hip_5__8;
			pMVar21 = extraout_x1_85;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_86;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 2) goto code_r0x02a45740;
			pSVar19[1] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
			if (this._hip_5__8 == null) break;
			uStack_114 = this._hip_5__8._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
			pSVar19[2] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
			iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_05);
			pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
			pSVar19[3] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
			if (this._item_5__6 == null) break;
			iStack_11c = this._item_5__6._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 5) goto code_r0x02a45740;
			pSVar19[4] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 4,pIVar12);
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			auStack_120[0] = Wardraft_Combat_PlayerCombatState.get_ModelShown(pWVar10);
			pIVar12 = func_0x02600b74(bool_TypeInfo,auStack_120);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((uint)pSVar19.Length < 6) goto code_r0x02a45740;
			pSVar19[5] = pIVar12;
			func_0x026009b8(pSVar19.m_Items + 5,pIVar12);
			pSVar14 = System_String.Format(pSVar14,pSVar19);
			if (__this_04 == null) break;
			Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
			fVar38 = UnityEngine_Time.get_time();
			this._until_5__10 = fVar38 + 1.5 + 1.0;
			goto code_r0x02a456ac;
		case 0xb:
			this.__1__state = -1;
		code_r0x02a456ac:
			if ((this._p_5__3 != null) && (pWVar10 = this._p_5__3.state, pWVar10 != null)) {
				if ((pWVar10.revealPending == false) || (fVar38 = UnityEngine_Time.get_time(), this._until_5__10 <= fVar38)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 0xc;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 0xb;
				}
		code_r0x02a45704:
				this.__1__state = iVar7;
				return true;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			if (pWVar10.revealPending == false) {
				pUVar28 = this._body_5__7;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_12;
				}
				bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
				method = extraout_x1_13;
				if (!bVar5) goto code_r0x02a44140;
				pSVar29 = this._hip_5__8;
				pMVar21 = extraout_x1_13;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_14;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._hip_5__8 == null) break;
				bVar5 = iVar7 == this._hip_5__8._size;
				method = extraout_x1_15;
			}
			else {
		code_r0x02a44140:
				bVar5 = false;
			}
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_56;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,method);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (this._hip_5__8 != null) {
				uStack_114 = this._hip_5__8._size;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_114);
				pMVar21 = 0x0;
				pSVar14 = System_String.Format("E. revealed (timeout): body + hip gear {0}/{1} drawn",pIVar12,pIVar11);
				if (__this_04 != null) {
					Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,pMVar21);
					if ((this._p_5__3 != null) && (pWVar10 = this._p_5__3.state, pWVar10 != null)) {
						Wardraft_Combat_PlayerCombatState.SetArrivalHidden(pWVar10,true);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar7 = 0xd;
		code_r0x02a44ecc:
						this.__1__state = iVar7;
						return true;
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_40;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			pMVar21 = extraout_x1_41;
			if (bVar5) {
		code_r0x02a43f0c:
				bVar5 = false;
			}
			else {
				pSVar29 = this._hip_5__8;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_42;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				pMVar21 = extraout_x1_43;
				if (iVar7 != 0) goto code_r0x02a43f0c;
				pSVar29 = this._item_5__6;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_80;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (iVar7 == 0) {
					if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
					bVar5 = Wardraft_Combat_PlayerCombatState.get_ModelShown(pWVar10);
					bVar5 = (bool)(~bVar5 & 1);
					pMVar21 = extraout_x1_83;
				}
				else {
					bVar5 = false;
					pMVar21 = extraout_x1_81;
				}
			}
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_44;
			}
			bVar6 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,pMVar21);
			pSVar14 = "F. not placed in the plane yet: body {0}, hip {1}, back gun {2}";
			ppSVar1 = &"DRAWN";
			if (!bVar6) {
				ppSVar1 = &"hidden";
			}
			pSVar36 = *ppSVar1;
			pSVar29 = this._hip_5__8;
			pMVar21 = extraout_x1_45;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_46;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			auVar42 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			uStack_114 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,auVar42._8_8_);
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			pSVar14 = System_String.Format(pSVar14,pSVar36,auVar42._0_8_,pIVar12);
			if (__this_04 == null) break;
			Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,pIVar12);
			if ((this._p_5__3 == null) || (pWVar10 = this._p_5__3.state, pWVar10 == null)) break;
			Wardraft_Combat_PlayerCombatState.SetArrivalHidden(pWVar10,false);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0xe;
			goto code_r0x02a45704;
		case 0xe:
			this.__1__state = -1;
			pUVar28 = this._body_5__7;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			bVar5 = Wardraft_Dev_LobbyGearSelfTest.Drawn(pUVar28,method);
			if (bVar5) {
				pSVar29 = this._hip_5__8;
				pMVar21 = extraout_x1_01;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_02;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._hip_5__8 == null) break;
				if (iVar7 != this._hip_5__8._size) goto code_r0x02a44210;
				pSVar29 = this._item_5__6;
				pMVar21 = extraout_x1_03;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_04;
				}
				iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
				if (this._item_5__6 == null) break;
				bVar5 = iVar7 == this._item_5__6._size;
			}
			else {
		code_r0x02a44210:
				bVar5 = false;
			}
			auVar42 = func_0x02600adc(object___TypeInfo,4);
			pMVar21 = auVar42._8_8_;
			pSVar19 = auVar42._0_8_;
			pSVar29 = this._hip_5__8;
			if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
				pMVar21 = extraout_x1_57;
			}
			iVar7 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(pSVar29,pMVar21);
			SStack_e0._dictionary =  CONCAT44(SStack_e0._dictionary._4_4_,iVar7);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (pSVar19 == null) break;
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if ((int)pSVar19.Length == 0) goto code_r0x02a45740;
			pSVar19[0] = pIVar12;
			func_0x026009b8(pSVar19.m_Items,pIVar12);
			if (this._hip_5__8 == null) break;
			uStack_114 = this._hip_5__8._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,&uStack_114);
			if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
			if (1 < (uint)pSVar19.Length) {
				pSVar19[1] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 1,pIVar12);
				iStack_118 = Wardraft_Dev_LobbyGearSelfTest.<Test>g__Count_17_0(this._item_5__6,method_02);
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 3) goto code_r0x02a45740;
				pSVar19[2] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 2,pIVar12);
				if (this._item_5__6 == null) break;
				iStack_11c = this._item_5__6._size;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_11c);
				if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar19.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a45748;
				if ((uint)pSVar19.Length < 4) goto code_r0x02a45740;
				pSVar19[3] = pIVar12;
				func_0x026009b8(pSVar19.m_Items + 3,pIVar12);
				pSVar14 = System_String.Format("F. placed: body + hip gear {0}/{1} + back gun {2}/{3} drawn",pSVar19);
				if (__this_04 == null) break;
				Wardraft_Dev_LobbyGearSelfTest.Check(__this_04,bVar5,pSVar14,in_x3);
				pWVar31 = this._gun_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar31,null);
				if (bVar5) {
					if (((this._p_5__3 == null) || (this._gun_5__4 == null)) || (pWVar15 = this._p_5__3.slots, pWVar15 == null)) break;
					Wardraft_Holster_GunSlots.ClearStowed(pWVar15,0,this._gun_5__4._Grabbable_k__BackingField);
					if ((this._gun_5__4 == null) || (pWVar16 = this._gun_5__4._Grabbable_k__BackingField, pWVar16 == null)) break;
					Wardraft_Interaction_Grabbable.HideStowedView(pWVar16);
				}
				if (((this._w_5__2 != null) && (pSVar17 = this._w_5__2.players, pSVar17 != null)) && (__this_02 = System_Collections_Generic_Dictionary<int,_object>.get_Values(pSVar17,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Values__), __this_02 != null))
				{
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_e0,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ArmsTestKit_Rig>_GetEnumerator__);
					SStack_b0._index = SStack_e0._index;
					SStack_b0._version = SStack_e0._version;
					SStack_b0._dictionary = SStack_e0._dictionary;
					SStack_b0._currentValue = SStack_e0._currentValue;
					while (bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), pIVar12 = SStack_b0._currentValue, bVar5) {
						pUVar32 = SStack_b0._currentValue[1].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar32,null);
						if (bVar5) {
							pUVar32 =  UnityEngine_Component.get_gameObject(pIVar12[1].monitor);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar32);
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
					pWVar31 = this._gun_5__4;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar31,null);
					if (bVar5) {
						if (this._gun_5__4 == null) break;
						pUVar32 =  UnityEngine_Component.get_gameObject(this._gun_5__4);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar32);
					}
					iVar7 = __this_04.fails;
					if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_LobbyGearSelfTest._Failures_k__BackingField = iVar7;
					pSVar33 = __this_04.r;
					pSVar14 = "ALL PASSED";
					if (__this_04.fails != 0) {
						pSVar14 = System_Int32.ToString((int)&__this_04.fails);
						pSVar14 = System_String.Concat(pSVar14," FAILED");
					}
					if (pSVar33 != null) {
						System_Text_StringBuilder.AppendLine(pSVar33,pSVar14);
						pSVar33 = __this_04.r;
						if (pSVar33 != null) {
							pSVar14 =  (*(pSVar33.klass.vtable)._3_ToString.methodPtr) (pSVar33,(pSVar33.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_LobbyGearSelfTest._LastReport_k__BackingField = pSVar14;
							func_0x026009b8(Wardraft_Dev_LobbyGearSelfTest_TypeInfo.static_fields,pSVar14);
							System_IO_Directory.CreateDirectory("Logs");
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_IO_File.WriteAllText("Logs/lobby_gear.txt", Wardraft_Dev_LobbyGearSelfTest. _LastReport_k__BackingField);
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar14 = Wardraft_Dev_LobbyGearSelfTest. _LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar14);
							if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_LobbyGearSelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
				break;
			}
			goto code_r0x02a45740;
		}
		code_r0x02a4573c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LobbyGearSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LobbyGearSelfTest : MonoBehaviour // TypeDefIndex: 1217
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
		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LobbyGearSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LobbyGearSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LobbyGearSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_LobbyGearSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LobbyGearSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LobbyGearSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LobbyGearSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LobbyGearSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LobbyGearSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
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

		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_LobbyGearSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_LobbyGearSelfTest.Test(this,method);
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

	private static bool Drawn(Renderer x)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (x != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(x);
			if (!bVar1) {
				return false;
			}
			bVar1 = UnityEngine_Renderer.get_forceRenderingOff(x);
			if (bVar1) {
				return false;
			}
			pUVar3 = UnityEngine_Component.get_gameObject(x);
			if (pUVar3 != null) {
				if (pcRam0000000005e1ae18 == (code *)0x0) {
					pcRam0000000005e1ae18 = (code *)func_0x026009d0(&UNK_0118724a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae18)(pUVar3);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LobbyGearSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LobbyGearSelfTest_<Test>d__17_TypeInfo,method);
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
		Wardraft_Dev_LobbyGearSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_LobbyGearSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_LobbyGearSelfTest_TypeInfo.static_fields;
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
	internal static int <Test>g__Count|17_0(List<Renderer> l)
	{
		Il2CppObject *x;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar2;
		undefined1 auVar3 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		auVar3._8_8_ = method;
		auVar3._0_8_ = l;
		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (l != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,l,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			iVar2 = 0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), x = SStack_48._current, bVar1) {
				method_00 = extraout_x1;
				if ((Wardraft_Dev_LobbyGearSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				bVar1 = Wardraft_Dev_LobbyGearSelfTest.Drawn(x,method_00);
				iVar2 = iVar2 + (uint)bVar1;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			return iVar2;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}
}

