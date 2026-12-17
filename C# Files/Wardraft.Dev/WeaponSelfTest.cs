// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class WeaponSelfTest.<Test>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1542
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WeaponSelfTest <>4__this; // 0x20
	private StringBuilder <report>5__2; // 0x28
	private HandGrabber <gunHand>5__3; // 0x30
	private HandGrabber <otherHand>5__4; // 0x38
	private MagazineWell <well>5__5; // 0x40
	private GunSlide <slide>5__6; // 0x48
	private Magazine <mag>5__7; // 0x50
	private MagazineType <accepted>5__8; // 0x58
	private int <startRounds>5__9; // 0x60
	private Transform <socket>5__10; // 0x68
	private float <idleMax>5__11; // 0x70
	private float <idleSum>5__12; // 0x74
	private int <idleFrames>5__13; // 0x78
	private int <objectsBefore>5__14; // 0x7C
	private long <monoBefore>5__15; // 0x80
	private int <gcBefore>5__16; // 0x88
	private float <dumpStart>5__17; // 0x8C
	private float <dumpMax>5__18; // 0x90
	private float <dumpSum>5__19; // 0x94
	private int <dumpFrames>5__20; // 0x98
	private int <shots>5__21; // 0x9C
	private bool <wasChambered>5__22; // 0xA0
	private int <roundsBefore>5__23; // 0xA4
	private float <pullTimer>5__24; // 0xA8
	private bool <fingerDown>5__25; // 0xAC
	private float <dumpTime>5__26; // 0xB0
	private int <i>5__27; // 0xB4
	private Magazine <fresh>5__28; // 0xB8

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
		int iVar2;
		ushort uVar3;
		ushort uVar4;
		int iVar5;
		long lVar6;
		ulonglong uVar7;
		Il2CppType *pIVar8;
		Wardraft_Weapons_MagazineType_c *pWVar9;
		UnityEngine_Transform_c *pUVar10;
		bool bVar11;
		int iVar12;
		System_Object_array *pSVar13;
		Il2CppObject *pIVar14;
		long lVar15;
		System_String_o *pSVar16;
		System_Type_o *pSVar17;
		Wardraft_Weapons_MagazineType_o *pWVar18;
		VirtualInvokeData *pVVar19;
		UnityEngine_Transform_o *pUVar20;
		Il2CppObject *pIVar21;
		Il2CppObject *pIVar22;
		longlong lVar23;
		long *plVar24;
		undefined8 *puVar25;
		Wardraft_Interaction_Grabbable_o *pWVar26;
		UnityEngine_Transform_o *pUVar27;
		undefined8 uVar28;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar29;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		Wardraft_Interaction_HandGrabber_o *b;
		MethodInfo *in_x4;
		byte bVar30;
		Wardraft_Weapons_Magazine_o *pWVar31;
		System_Collections_Generic_List_Magazine__c *pSVar32;
		Wardraft_Weapons_GunData_o *pWVar33;
		UnityEngine_Vector3_StaticFields *pUVar34;
		ulong uVar35;
		Wardraft_Weapons_MagazineType_o *pWVar36;
		int *piVar37;
		Wardraft_Dev_WeaponSelfTest_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *pWVar38;
		Wardraft_Weapons_GunSlide_o *pWVar39;
		System_Text_StringBuilder_o **ppSVar40;
		System_Text_StringBuilder_o *pSVar41;
		System_Collections_Generic_List_Magazine__o *pSVar42;
		Wardraft_Weapons_Gun_o *gun;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Weapons_Magazine_o **ppWVar43;
		Wardraft_Weapons_Magazine_o *pWVar44;
		Wardraft_Weapons_MagazineWell_o *pWVar45;
		UnityEngine_Object_o *pUVar46;
		UnityEngine_Object_o *pUVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar52;
		int iStack_11c;
		float fStack_118;
		int iStack_114;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		undefined1 auStack_100 [4];
		undefined1 auStack_fc [4];
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f8;
		undefined8 uStack_c8;
		undefined7 uStack_c0;
		undefined1 uStack_b9;
		undefined7 uStack_b8;
		undefined8 uStack_b0;
		undefined7 uStack_a8;
		undefined4 uStack_a1;
		long lStack_98;

		lVar6 = tpidr_el0;
		lStack_98 = *(long *)(lVar6 + 0x28);
		if (0xf < (uint)this.__1__state) goto LAB_02b667a4;
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_WeaponSelfTest._Running_k__BackingField = true;
			pSVar41 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar41);
			ppSVar40 = &this._report_5__2;
			*ppSVar40 = pSVar41;
			func_0x026009b8(ppSVar40,pSVar41);
			if ((__this_00 != null) && (__this_00.gun != null)) {
				pSVar41 = *ppSVar40;
				pSVar16 = UnityEngine_Object.get_name(__this_00.gun);
				if ((__this_00.gun == null) || (pWVar33 = __this_00.gun.data, pWVar33 == null)) goto LAB_02b66cf4;
				uStack_c8 = CONCAT44(uStack_c8._4_4_,pWVar33.fireMode);
				pIVar14 = func_0x02600b74(Wardraft_Weapons_FireMode_TypeInfo,&uStack_c8);
				if ((__this_00.gun == null) || (pWVar33 = __this_00.gun.data, pWVar33 == null)) goto LAB_02b66cf4;
				uStack_b0 = CONCAT44(uStack_b0._4_4_,pWVar33.roundsPerMinute);
				pIVar21 = func_0x02600b74(float_TypeInfo,&uStack_b0);
				pSVar16 = System_String.Format("=== {0} ({1}, {2} RPM) ===",pSVar16,pIVar14,pIVar21);
				if (pSVar41 == null) goto LAB_02b66cf4;
				System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
				if ((__this_00.gun == null) || (pUVar27 = UnityEngine_Component.get_transform(__this_00.gun), pUVar27 == null)) goto LAB_02b66cf4;
				UVar52 = UnityEngine_Transform.get_position(pUVar27);
				pMVar29 = extraout_x1_00;
				pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
				position.x = UVar52.x + (pUVar34.upVector).x * 0.2;
				position.y = UVar52.y + (pUVar34.upVector).y * 0.2;
				position.z = UVar52.z + (pUVar34.upVector).z * 0.2;
				pWVar38 = Wardraft_Dev_WeaponSelfTest.FakeHand("__TestGunHand",position,pMVar29);
				this._gunHand_5__3 = pWVar38;
				func_0x026009b8();
				if ((__this_00.gun == null) || (pUVar27 = UnityEngine_Component.get_transform(__this_00.gun), pUVar27 == null)) goto LAB_02b66cf4;
				UVar52 = UnityEngine_Transform.get_position(pUVar27);
				pMVar29 = extraout_x1_02;
				pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
				position_00.x = UVar52.x + (pUVar34.upVector).x * 0.2;
				position_00.y = UVar52.y + (pUVar34.upVector).y * 0.2;
				position_00.z = UVar52.z + (pUVar34.upVector).z * 0.2;
				pWVar38 = Wardraft_Dev_WeaponSelfTest.FakeHand("__TestOtherHand",position_00,pMVar29);
				this._otherHand_5__4 = pWVar38;
				func_0x026009b8();
				if (__this_00.gun == null) goto LAB_02b66cf4;
				pWVar26 =  UnityEngine_Component.GetComponent<object>(__this_00.gun,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
				if (__this_00.gun == null) goto LAB_02b66cf4;
				pWVar45 =  UnityEngine_Component.GetComponent<object>(__this_00.gun,  Method_UnityEngine_Component_GetComponent<MagazineWell>__);
				this._well_5__5 = pWVar45;
				func_0x026009b8();
				if (__this_00.gun == null) goto LAB_02b66cf4;
				pWVar39 =  UnityEngine_Component.GetComponentInChildren<object>(__this_00.gun,  Method_UnityEngine_Component_GetComponentInChildren<GunSlide>__);
				this._slide_5__6 = pWVar39;
				func_0x026009b8();
				if (pWVar26 == null) goto LAB_02b66cf4;
				Wardraft_Interaction_Grabbable.BeginInteract(pWVar26,this._gunHand_5__3);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar11 = true;
				this.__1__state = 1;
				goto LAB_02b66cb4;
			}
			goto LAB_02b66cf4;
		case 1:
			this.__1__state = -1;
			if (this._well_5__5 == null) goto LAB_02b66cf4;
			pWVar31 = this._well_5__5._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar31,null);
			if (!bVar11) goto code_r0x02b658fc;
			pWVar45 = this._well_5__5;
			if (pWVar45 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_MagazineWell.Eject(pWVar45,UnityEngine_Vector3.zeroVector);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.5);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 2;
			break;
		case 2:
			this.__1__state = -1;
		code_r0x02b658fc:
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_GunSlide.ReleaseLock(this._slide_5__6);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.1);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 3;
			break;
		case 3:
			ppWVar43 = &this._mag_5__7;
			*ppWVar43 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(ppWVar43,0);
			pIVar8 = Wardraft_Weapons_MagazineWell_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar8);
			if ((pSVar17 == null) || (plVar24 = (long *)(*(pSVar17.klass.vtable)._87_unknown.methodPtr) (pSVar17,"acceptedType",0x24, (pSVar17.klass.vtable)._87_unknown.method), plVar24 == (long *)0x0)) goto LAB_02b66cf4;
			pWVar18 =  (**(code **)(*plVar24 + 0x2c8)) (plVar24,this._well_5__5,*(undefined8 *)(*plVar24 + 0x2d0));
			pWVar9 = Wardraft_Weapons_MagazineType_TypeInfo;
			if (pWVar18 == null) {
				pWVar18 = 0x0;
				this._accepted_5__8 = 0x0;
			}
			else {
				bVar30 = (Wardraft_Weapons_MagazineType_TypeInfo._2).naturalAligment;
				if ((pWVar18.klass._2).naturalAligment < bVar30) {
					pWVar36 = 0x0;
				}
				else {
					pWVar36 = pWVar18;
					if ((pWVar18.klass._2).typeHierarchy[(ulong)bVar30 - 1] != Wardraft_Weapons_MagazineType_TypeInfo) {
						pWVar36 = 0x0;
					}
				}
				this._accepted_5__8 = pWVar36;
				if ((pWVar18.klass._2).naturalAligment < bVar30) {
					pWVar18 = 0x0;
				}
				else if ((pWVar18.klass._2).typeHierarchy[(ulong)bVar30 - 1] != pWVar9) {
					pWVar18 = 0x0;
				}
			}
			func_0x026009b8(&this._accepted_5__8,pWVar18);
			if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar42 = Wardraft_Weapons_Magazine.all;
			if (pSVar42 == null) goto LAB_02b66cf4;
			pSVar32 = pSVar42.klass;
			uVar4._0_1_ = (pSVar32._2).rank;
			uVar4._1_1_ = (pSVar32._2).minimumAlignment;
			uVar35 = (ulong)uVar4;
			if (uVar35 != 0) {
				piVar37 = &((pSVar32._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Magazine>_TypeInfo) {
						pVVar19 = &(pSVar32.vtable)._0_Equals + *piVar37;
						goto code_r0x02b664d0;
					}
					uVar35 = uVar35 - 1;
					piVar37 = piVar37 + 4;
				} while (uVar35 != 0);
			}
			pVVar19 = (VirtualInvokeData *) func_0x025e35b8(pSVar42,System_Collections_Generic_IEnumerable<Magazine>_TypeInfo,0);
		code_r0x02b664d0:
			plVar24 = (long *)(*pVVar19.methodPtr)(pSVar42,pVVar19.method);
			do {
				do {
					lVar15 = *plVar24;
					uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar35 != 0) {
						piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar37 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
								goto code_r0x02b6654c;
							}
							uVar35 = uVar35 - 1;
							piVar37 = piVar37 + 4;
						} while (uVar35 != 0);
					}
					puVar25 = (undefined8 *)func_0x025e35b8(plVar24,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b6654c:
					uVar35 = (*(code *)*puVar25)(plVar24,puVar25[1]);
					if ((uVar35 & 1) == 0) goto code_r0x02b6664c;
					lVar15 = *plVar24;
					uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar35 != 0) {
						piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_Magazine__c **)(piVar37 + -2) == System_Collections_Generic_IEnumerator<Magazine>_TypeInfo) {
								puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
								goto code_r0x02b665a8;
							}
							uVar35 = uVar35 - 1;
							piVar37 = piVar37 + 4;
						} while (uVar35 != 0);
					}
					puVar25 = (undefined8 *) func_0x025e35b8(plVar24,System_Collections_Generic_IEnumerator<Magazine>_TypeInfo, 0);
		code_r0x02b665a8:
					pWVar31 = (*(code *)*puVar25)(plVar24,puVar25[1]);
					pWVar45 = pWVar31._InsertedInto_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pWVar45,null);
				} while (!bVar11);
				pUVar46 = pWVar31.type;
				pUVar47 = this._accepted_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pUVar46,pUVar47);
			} while ((!bVar11) || (pWVar31._Rounds_k__BackingField != pWVar31.capacity));
			*ppWVar43 = pWVar31;
			func_0x026009b8(ppWVar43,pWVar31);
		code_r0x02b6664c:
			if (plVar24 != (long *)0x0) {
				lVar15 = *plVar24;
				uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
				if (uVar35 != 0) {
					piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar37 + -2) == System_IDisposable_TypeInfo) {
							puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
							goto code_r0x02b667b8;
						}
						uVar35 = uVar35 - 1;
						piVar37 = piVar37 + 4;
					} while (uVar35 != 0);
				}
				puVar25 = (undefined8 *)func_0x025e35b8(plVar24,System_IDisposable_TypeInfo,0);
		code_r0x02b667b8:
				(*(code *)*puVar25)(plVar24,puVar25[1]);
			}
			pWVar31 = *ppWVar43;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(pWVar31,null);
			if (bVar11) {
				if (Wardraft_Network_Items_ItemNetwork._Main_k__BackingField != null) {
					if (__this_00 == null) goto LAB_02b66cf4;
					gun = __this_00.gun;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun);
					bVar11 = System_String.IsNullOrEmpty(pSVar16);
					x = 0x0;
					if (!bVar11) {
						if (__this_00.gun == null) goto LAB_02b66cf4;
						__this_01 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						pUVar27 = UnityEngine_Component.get_transform(__this_00.gun);
						if (pUVar27 == null) goto LAB_02b66cf4;
						UVar52 = UnityEngine_Transform.get_position(pUVar27);
						pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar49 = (pUVar34.upVector).x;
						fVar48 = (pUVar34.upVector).y;
						fVar50 = (pUVar34.upVector).z;
						uStack_b0 = 0;
						uStack_a8 = 0;
						uStack_a1 = 0;
						uStack_c8 = 0;
						uStack_c0 = 0;
						uStack_b9 = 0;
						uStack_b8 = 0;
						if (__this_01 == null) goto LAB_02b66cf4;
						WStack_f8.insertMag._1_7_ = 0;
						WStack_f8._1_8_ = 0;
						WStack_f8.holdStill = true;
						WStack_f8.exactPose = true;
						WStack_f8.grabWith._1_7_ = 0;
						WStack_f8._25_8_ = 0;
						UVar51.x = UVar52.x + fVar49 * 0.3;
						UVar51.y = UVar52.y + fVar48 * 0.3;
						UVar51.z = UVar52.z + fVar50 * 0.3;
						WStack_f8.chambered = false;
						WStack_f8._17_3_ = 0;
						WStack_f8.rounds = -1;
						WStack_f8.reserve._0_1_ = 0;
						WStack_f8._41_7_ = 0;
						x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_01,pSVar16,UVar51, UnityEngine_Quaternion.identityQuaternion, &WStack_f8);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar11) {
						if ((x == null) || (x._Mag_k__BackingField == null)) goto LAB_02b66cf4;
						pWVar31 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(x._Mag_k__BackingField);
						*ppWVar43 = pWVar31;
						func_0x026009b8(ppWVar43,pWVar31);
					}
				}
			}
			pWVar31 = *ppWVar43;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(pWVar31,null);
			if (!bVar11) {
				pWVar31 = *ppWVar43;
				if (pWVar31 == null) goto LAB_02b66cf4;
				this._startRounds_5__9 = pWVar31._Rounds_k__BackingField;
				if (pWVar31._Grabbable_k__BackingField == null) goto LAB_02b66cf4;
				Wardraft_Interaction_Grabbable.BeginInteract(pWVar31._Grabbable_k__BackingField,this._otherHand_5__4);
				pIVar8 = Wardraft_Weapons_MagazineWell_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar17 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar8);
				if ((pSVar17 == null) || (plVar24 = (long *)(*(pSVar17.klass.vtable)._87_unknown.methodPtr) (pSVar17,"socket",0x24, (pSVar17.klass.vtable)._87_unknown.method), plVar24 == (long *)0x0)) goto LAB_02b66cf4;
				pUVar27 =  (**(code **)(*plVar24 + 0x2c8)) (plVar24,this._well_5__5,*(undefined8 *)(*plVar24 + 0x2d0));
				pUVar10 = UnityEngine_Transform_TypeInfo;
				if (pUVar27 == null) {
					this._socket_5__10 = 0x0;
				}
				else {
					bVar30 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
					if (((pUVar27.klass._2).naturalAligment < bVar30) || ((pUVar27.klass._2).typeHierarchy[(ulong)bVar30 - 1] != UnityEngine_Transform_TypeInfo)) {
		code_r0x02b66b48:
						ThrowInvalidCastException(pUVar27);
					}
					this._socket_5__10 = pUVar27;
					if (((pUVar27.klass._2).naturalAligment < bVar30) || ((pUVar27.klass._2).typeHierarchy[(ulong)bVar30 - 1] != pUVar10)) goto code_r0x02b66b48;
				}
				func_0x026009b8(&this._socket_5__10,pUVar27);
				if (*ppWVar43 == null) goto LAB_02b66cf4;
				pUVar27 = UnityEngine_Component.get_transform(*ppWVar43);
				pUVar20 = this._socket_5__10;
				if ((pUVar20 == null) || (UVar52 = UnityEngine_Transform.get_position(pUVar20), pUVar27 == null)) goto LAB_02b66cf4;
				UnityEngine_Transform.set_position(pUVar27,UVar52);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 4;
				break;
			}
			if ((this._report_5__2 == null) || (pSVar41 = System_Text_StringBuilder.AppendLine(this._report_5__2,"No full fitting mag found."), __this_00 == null)) goto LAB_02b66cf4;
			pWVar38 = this._gunHand_5__3;
			b = this._otherHand_5__4;
			goto code_r0x02b6679c;
		case 4:
			this.__1__state = -1;
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			this.__1__state = 5;
			goto code_r0x02b66cb0;
		case 5:
			this.__1__state = -1;
			if (this._well_5__5 == null) goto LAB_02b66cf4;
			pSVar41 = this._report_5__2;
			pWVar31 = this._well_5__5._Current_k__BackingField;
			pWVar44 = this._mag_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(pWVar31,pWVar44);
			uStack_b0 = CONCAT71(uStack_b0._1_7_,bVar11);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
			uStack_c8 = CONCAT44(uStack_c8._4_4_,this._startRounds_5__9);
			pIVar21 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			pSVar16 = System_String.Format("Mag inserted: {0} ({1} rounds)",pIVar14,pIVar21);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			if ((this._mag_5__7 == null) || (this._otherHand_5__4 == null)) goto LAB_02b66cf4;
			Wardraft_Interaction_HandGrabber.ClearHeld(this._otherHand_5__4,  this._mag_5__7._Grabbable_k__BackingField);
			if (this._otherHand_5__4 == null) goto LAB_02b66cf4;
			pUVar27 = UnityEngine_Component.get_transform(this._otherHand_5__4);
			if (((this._slide_5__6 == null) || (pUVar20 = UnityEngine_Component.get_transform(this._slide_5__6), pUVar20 == null)) || (UVar52 = UnityEngine_Transform.get_position(pUVar20), pUVar27 == null)) goto LAB_02b66cf4;
			UnityEngine_Transform.set_position(pUVar27,UVar52);
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_GunSlide.BeginInteract(this._slide_5__6,this._otherHand_5__4);
			this._i_5__27 = 0;
		code_r0x02b65b54:
			if ((this._otherHand_5__4 == null) || (pUVar27 = UnityEngine_Component.get_transform(this._otherHand_5__4), pUVar27 == null)) {
		LAB_02b66cf4:
				ThrowNullReferenceException();
			}
			UVar52 = UnityEngine_Transform.get_position(pUVar27);
			if ((__this_00 == null) || ((__this_00.gun == 0x0 || (pUVar20 = UnityEngine_Component.get_transform(__this_00.gun), pUVar20 == null)))) goto LAB_02b66cf4;
			UVar51 = UnityEngine_Transform.get_forward(pUVar20);
			value.x = UVar52.x - UVar51.x * 0.008;
			value.y = UVar52.y - UVar51.y * 0.008;
			value.z = UVar52.z - UVar51.z * 0.008;
			UnityEngine_Transform.set_position(pUVar27,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 6;
			break;
		case 6:
			this.__1__state = -1;
			iVar12 = this._i_5__27 + 1;
			this._i_5__27 = iVar12;
			if (iVar12 < 0xc) goto code_r0x02b65b54;
			pWVar39 = this._slide_5__6;
			pWVar38 = this._otherHand_5__4;
			if (pWVar39 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_GunSlide.EndInteract(pWVar39,pWVar38,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 7;
			break;
		case 7:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
			pSVar41 = this._report_5__2;
			uStack_b0 = CONCAT71(uStack_b0._1_7_,__this_00.gun._HasRoundChambered_k__BackingField);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
			if (this._mag_5__7 == null) goto LAB_02b66cf4;
			uStack_c8 = CONCAT44(uStack_c8._4_4_,this._mag_5__7._Rounds_k__BackingField);
			pIVar21 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			pSVar16 = "After rack: chambered={0}, mag={1}  (total {2})";
			if ((this._mag_5__7 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
			uStack_c8 = CONCAT44(uStack_c8._4_4_, this._mag_5__7._Rounds_k__BackingField + (uint)__this_00.gun._HasRoundChambered_k__BackingField);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			pSVar16 = System_String.Format(pSVar16,pIVar14,pIVar21,pIVar22);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			this._idleMax_5__11 = 0.0;
			this._idleSum_5__12 = 0.0;
			this._idleFrames_5__13 = 0;
			this._i_5__27 = 0;
			goto code_r0x02b66010;
		case 8:
			fVar49 = this._idleMax_5__11;
			this.__1__state = -1;
			fVar48 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar50 = this._idleSum_5__12;
			if (fVar49 <= fVar48) {
				fVar49 = fVar48;
			}
			this._idleMax_5__11 = fVar49;
			fVar49 = UnityEngine_Time.get_unscaledDeltaTime();
			this._idleSum_5__12 = fVar50 + fVar49;
			iVar12 = this._i_5__27 + 1;
			this._idleFrames_5__13 = this._idleFrames_5__13 + 1;
			this._i_5__27 = iVar12;
			if (0x1d < iVar12) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar13 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Transform>__);
				if (pSVar13 == null) goto LAB_02b66cf4;
				this._objectsBefore_5__14 = (int)pSVar13.Length;
				lVar23 = FUN_0546fed0(0);
				this._monoBefore_5__15 = lVar23;
				if ((System_GC_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar12 = FUN_04b8966c(0,0);
				this._gcBefore_5__16 = iVar12;
				fVar49 = UnityEngine_Time.get_time();
				this._dumpStart_5__17 = fVar49;
				this._dumpMax_5__18 = 0.0;
				this._dumpSum_5__19 = 0.0;
				this._dumpFrames_5__20 = 0;
				this._shots_5__21 = 0;
				if ((__this_00 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
				this._wasChambered_5__22 = __this_00.gun._HasRoundChambered_k__BackingField;
				if (this._mag_5__7 == null) goto LAB_02b66cf4;
				iVar12 = this._mag_5__7._Rounds_k__BackingField;
				this._fingerDown_5__25 = false;
				this._roundsBefore_5__23 = iVar12;
				this._pullTimer_5__24 = 0.0;
				goto code_r0x02b66168;
			}
		code_r0x02b66010:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 8;
			break;
		case 9:
			fVar49 = this._dumpMax_5__18;
			this.__1__state = -1;
			fVar48 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar50 = this._dumpSum_5__19;
			if (fVar49 <= fVar48) {
				fVar49 = fVar48;
			}
			this._dumpMax_5__18 = fVar49;
			fVar49 = UnityEngine_Time.get_unscaledDeltaTime();
			this._dumpSum_5__19 = fVar50 + fVar49;
			this._dumpFrames_5__20 = this._dumpFrames_5__20 + 1;
		code_r0x02b66168:
			fVar49 = UnityEngine_Time.get_time();
			if (fVar49 - this._dumpStart_5__17 < 6.0) {
				if (((__this_00 == null) || (__this_00.gun == null)) || (pWVar33 = __this_00.gun.data, pWVar33 == null)) goto LAB_02b66cf4;
				if (pWVar33.fireMode == 1) {
					this._fingerDown_5__25 = true;
					fVar49 = 1.0;
					pMVar29 = extraout_x1_07;
				}
				else {
					fVar48 = this._pullTimer_5__24;
					fVar49 = UnityEngine_Time.get_deltaTime();
					fVar48 = fVar48 + fVar49;
					this._pullTimer_5__24 = fVar48;
					if (0.5 / __this_00.semiAutoPullsPerSecond <= fVar48) {
						this._pullTimer_5__24 = 0.0;
						bVar30 = this._fingerDown_5__25 ^ 1;
						this._fingerDown_5__25 = (bool)bVar30;
					}
					else {
						bVar30 = this._fingerDown_5__25;
					}
					fVar49 = 0.0;
					pMVar29 = extraout_x1_08;
					if (bVar30 != 0) {
						fVar49 = 1.0;
					}
				}
				pWVar38 = this._gunHand_5__3;
				if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar29 = extraout_x1_09;
				}
				Wardraft_Dev_WeaponSelfTest.SetTrigger(pWVar38,fVar49,pMVar29);
				if ((this._mag_5__7 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
				iVar2 = this._mag_5__7._Rounds_k__BackingField;
				bVar11 = __this_00.gun._HasRoundChambered_k__BackingField;
				iVar12 = iVar2 + (uint)bVar11;
				iVar1 = this._roundsBefore_5__23 + (uint)this._wasChambered_5__22;
				iVar5 = iVar1 - iVar12;
				if (iVar5 != 0 && iVar12 <= iVar1) {
					this._shots_5__21 = iVar5 + this._shots_5__21;
				}
				this._roundsBefore_5__23 = iVar2;
				this._wasChambered_5__22 = bVar11;
				if (iVar12 != 0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 9;
					break;
				}
			}
			fVar49 = UnityEngine_Time.get_time();
			this._dumpTime_5__26 = fVar49 - this._dumpStart_5__17;
			pWVar38 = this._gunHand_5__3;
			pMVar29 = extraout_x1_10;
			if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar29 = extraout_x1_11;
			}
			Wardraft_Dev_WeaponSelfTest.SetTrigger(pWVar38,0.0,pMVar29);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Transform>__);
			if (pSVar13 == null) goto LAB_02b66cf4;
			uVar7 = pSVar13.Length;
			pSVar41 = this._report_5__2;
			uStack_c8._0_4_ = this._shots_5__21;
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			uStack_b0 = CONCAT44(uStack_b0._4_4_,this._dumpTime_5__26);
			pIVar21 = func_0x02600b74(float_TypeInfo,&uStack_b0);
			pSVar16 = "Shots fired: {0} in {1:F2}s  (~{2:F0} RPM measured)";
			fVar49 = 0.0;
			if (1 < this._shots_5__21) {
				fVar49 = ((float)(this._shots_5__21 + -1) / this._dumpTime_5__26) * 60.0;
			}
			uStack_c8 = CONCAT44(uStack_c8._4_4_,fVar49);
			pIVar22 = func_0x02600b74(float_TypeInfo,&uStack_c8);
			pSVar16 = System_String.Format(pSVar16,pIVar14,pIVar21,pIVar22);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			if (this._mag_5__7 == null) goto LAB_02b66cf4;
			pSVar41 = this._report_5__2;
			uStack_b0 = CONCAT44(uStack_b0._4_4_,this._mag_5__7._Rounds_k__BackingField);
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_b0);
			if ((__this_00 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
			auStack_fc[0] = __this_00.gun._HasRoundChambered_k__BackingField;
			pIVar21 = func_0x02600b74(bool_TypeInfo,auStack_fc);
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			auStack_100[0] = this._slide_5__6._IsLockedBack_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_100);
			pSVar16 = System_String.Format("Mag after: {0}, chambered={1}, slide locked back={2}",pIVar14,pIVar21,pIVar22);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			pSVar41 = this._report_5__2;
			fStack_104 = (this._idleSum_5__12 / (float)this._idleFrames_5__13) * 1000.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_104);
			fStack_108 = this._idleMax_5__11 * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_108);
			pSVar16 = System_String.Format("Frame time idle: avg {0:F1} ms, max {1:F1} ms",pIVar14,pIVar21);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			iVar12 = this._dumpFrames_5__20;
			pSVar41 = this._report_5__2;
			if (iVar12 < 2) {
				iVar12 = 1;
			}
			fStack_10c = (this._dumpSum_5__19 / (float)iVar12) * 1000.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_10c);
			fStack_110 = this._dumpMax_5__18 * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_110);
			pSVar16 = System_String.Format("Frame time during dump: avg {0:F1} ms, max {1:F1} ms",pIVar14,pIVar21);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			pSVar41 = this._report_5__2;
			iStack_114 = (int)uVar7 - this._objectsBefore_5__14;
			pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_114);
			pSVar16 = System_String.Format("New objects created during dump: {0}",pIVar14);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			pSVar41 = this._report_5__2;
			lVar15 = FUN_0546fed0(0);
			fStack_118 = (float)(lVar15 - this._monoBefore_5__15) * 0.0009765625;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_118);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_GC_TypeInfo);
			}
			iStack_11c = FUN_04b8966c(0,0);
			iStack_11c = iStack_11c - this._gcBefore_5__16;
			pIVar21 = func_0x02600b74(int_TypeInfo,&iStack_11c);
			pSVar16 = System_String.Format("Managed memory change: {0:F0} KB, GC collections: {1}",pIVar14,pIVar21);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
			pWVar38 = this._gunHand_5__3;
			pMVar29 = extraout_x1_05;
			if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar29 = extraout_x1_06;
			}
			Wardraft_Dev_WeaponSelfTest.SetTrigger(pWVar38,1.0,pMVar29);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			pWVar38 = this._gunHand_5__3;
			if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_04;
			}
			Wardraft_Dev_WeaponSelfTest.SetTrigger(pWVar38,0.0,method);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xc;
			break;
		case 0xc:
			this.__1__state = -1;
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			if (this._slide_5__6._IsLockedBack_k__BackingField == false) goto code_r0x02b66790;
			pWVar45 = this._well_5__5;
			if (pWVar45 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_MagazineWell.Eject(pWVar45,UnityEngine_Vector3.zeroVector);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.5);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 0xd;
			break;
		case 0xd:
			ppWVar43 = &this._fresh_5__28;
			*ppWVar43 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(ppWVar43,0);
			if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar42 = Wardraft_Weapons_Magazine.all;
			if (pSVar42 == null) goto LAB_02b66cf4;
			pSVar32 = pSVar42.klass;
			uVar3._0_1_ = (pSVar32._2).rank;
			uVar3._1_1_ = (pSVar32._2).minimumAlignment;
			uVar35 = (ulong)uVar3;
			if (uVar35 != 0) {
				piVar37 = &((pSVar32._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Magazine>_TypeInfo) {
						pVVar19 = &(pSVar32.vtable)._0_Equals + *piVar37;
						goto code_r0x02b661fc;
					}
					uVar35 = uVar35 - 1;
					piVar37 = piVar37 + 4;
				} while (uVar35 != 0);
			}
			pVVar19 = (VirtualInvokeData *) func_0x025e35b8(pSVar42,System_Collections_Generic_IEnumerable<Magazine>_TypeInfo,0);
		code_r0x02b661fc:
			plVar24 = (long *)(*pVVar19.methodPtr)(pSVar42,pVVar19.method);
			do {
				do {
					do {
						lVar15 = *plVar24;
						uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
						if (uVar35 != 0) {
							piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar37 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
									goto code_r0x02b66274;
								}
								uVar35 = uVar35 - 1;
								piVar37 = piVar37 + 4;
							} while (uVar35 != 0);
						}
						puVar25 = (undefined8 *)func_0x025e35b8(plVar24,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b66274:
						uVar35 = (*(code *)*puVar25)(plVar24,puVar25[1]);
						if ((uVar35 & 1) == 0) goto code_r0x02b66380;
						lVar15 = *plVar24;
						uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
						if (uVar35 != 0) {
							piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_Magazine__c **)(piVar37 + -2) == System_Collections_Generic_IEnumerator<Magazine>_TypeInfo) {
									puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
									goto code_r0x02b662d0;
								}
								uVar35 = uVar35 - 1;
								piVar37 = piVar37 + 4;
							} while (uVar35 != 0);
						}
						puVar25 = (undefined8 *) func_0x025e35b8(plVar24, System_Collections_Generic_IEnumerator<Magazine>_TypeInfo,0);
		code_r0x02b662d0:
						pWVar31 = (*(code *)*puVar25)(plVar24,puVar25[1]);
						pWVar44 = this._mag_5__7;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(pWVar31,pWVar44);
					} while (!bVar11);
					pWVar45 = pWVar31._InsertedInto_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pWVar45,null);
				} while (!bVar11);
				pUVar46 = pWVar31.type;
				pUVar47 = this._accepted_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pUVar46,pUVar47);
			} while ((!bVar11) || (pWVar31._Rounds_k__BackingField != pWVar31.capacity));
			*ppWVar43 = pWVar31;
			func_0x026009b8(ppWVar43,pWVar31);
		code_r0x02b66380:
			if (plVar24 != (long *)0x0) {
				lVar15 = *plVar24;
				uVar35 = (ulong)*(ushort *)(lVar15 + 0x12e);
				if (uVar35 != 0) {
					piVar37 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar37 + -2) == System_IDisposable_TypeInfo) {
							puVar25 = (undefined8 *)(lVar15 + (long)*piVar37 * 0x10 + 0x138);
							goto LAB_02b666a4;
						}
						uVar35 = uVar35 - 1;
						piVar37 = piVar37 + 4;
					} while (uVar35 != 0);
				}
				puVar25 = (undefined8 *)func_0x025e35b8(plVar24,System_IDisposable_TypeInfo,0);
		LAB_02b666a4:
				(*(code *)*puVar25)(plVar24,puVar25[1]);
			}
			pWVar31 = *ppWVar43;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar31,null);
			if (!bVar11) goto LAB_02b66780;
			if ((*ppWVar43 == null) || (pWVar26 = (*ppWVar43)._Grabbable_k__BackingField, pWVar26 == null)) goto LAB_02b66cf4;
			Wardraft_Interaction_Grabbable.BeginInteract(pWVar26,this._otherHand_5__4);
			if (this._fresh_5__28 == null) goto LAB_02b66cf4;
			pUVar27 = UnityEngine_Component.get_transform(this._fresh_5__28);
			if ((this._socket_5__10 == null) || (UVar52 = UnityEngine_Transform.get_position(this._socket_5__10), pUVar27 == null)) goto LAB_02b66cf4;
			UnityEngine_Transform.set_position(pUVar27,UVar52);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 0xe;
			break;
		case 0xe:
			this.__1__state = -1;
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			Wardraft_Weapons_GunSlide.ReleaseLock(this._slide_5__6);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar12 = 0xf;
			break;
		case 0xf:
			this.__1__state = -1;
			pSVar41 = this._report_5__2;
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			if (this._slide_5__6 == null) goto LAB_02b66cf4;
			uStack_b0 = CONCAT71(uStack_b0._1_7_,this._slide_5__6._IsLockedBack_k__BackingField);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
			if (pSVar13 == null) goto LAB_02b66cf4;
			if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
		code_r0x02b66d04:
				uVar28 = func_0x02600cac();
				FUN_02600b5c(uVar28,0);
			}
			if ((int)pSVar13.Length == 0) {
		code_r0x02b66d00:
				ThrowIndexOutOfRangeException();
			}
			pSVar13[0] = pIVar14;
			func_0x026009b8(pSVar13.m_Items,pIVar14);
			if ((__this_00 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
			fStack_104 = (float)CONCAT31(fStack_104._1_3_,__this_00.gun._HasRoundChambered_k__BackingField);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&fStack_104);
			if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b66d04;
			if ((uint)pSVar13.Length < 2) goto code_r0x02b66d00;
			pSVar13[1] = pIVar14;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar14);
			pWVar31 = this._fresh_5__28;
			if (pWVar31 == null) goto LAB_02b66cf4;
			uStack_c8 = CONCAT44(uStack_c8._4_4_,pWVar31._Rounds_k__BackingField);
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b66d04;
			if ((uint)pSVar13.Length < 3) goto code_r0x02b66d00;
			pSVar13[2] = pIVar14;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar14);
			pSVar16 = "Fresh mag + slide release: locked={0}, chambered={1}, mag={2} (total {3})";
			pWVar31 = this._fresh_5__28;
			if ((pWVar31 == null) || (__this_00.gun == null)) goto LAB_02b66cf4;
			uStack_c8 = CONCAT44(uStack_c8._4_4_, pWVar31._Rounds_k__BackingField + (uint)__this_00.gun._HasRoundChambered_k__BackingField);
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c8);
			if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b66d04;
			if ((uint)pSVar13.Length < 4) goto code_r0x02b66d00;
			pSVar13[3] = pIVar14;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar14);
			pSVar16 = System_String.Format(pSVar16,pSVar13);
			if (pSVar41 == null) goto LAB_02b66cf4;
			System_Text_StringBuilder.AppendLine(pSVar41,pSVar16);
		LAB_02b66780:
			this._fresh_5__28 = 0x0;
			func_0x026009b8(&this._fresh_5__28,0);
		code_r0x02b66790:
			if (__this_00 == null) goto LAB_02b66cf4;
			pWVar38 = this._gunHand_5__3;
			b = this._otherHand_5__4;
			pSVar41 = this._report_5__2;
		code_r0x02b6679c:
			Wardraft_Dev_WeaponSelfTest.Finish(__this_00,pSVar41,pWVar38,b,in_x4);
		LAB_02b667a4:
			bVar11 = false;
			goto LAB_02b66cb4;
		}
		this.__1__state = iVar12;
		code_r0x02b66cb0:
		bVar11 = true;
		LAB_02b66cb4:
		if (*(long *)(lVar6 + 0x28) != lStack_98) {
			FUN_05699c00();
		}
		return bVar11;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WeaponSelfTest_<Test>d__14_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WeaponSelfTest : MonoBehaviour // TypeDefIndex: 1543
{
	// Fields
	public Gun gun; // 0x20
	[Tooltip("Semi-auto guns: how fast the simulated finger pulls the trigger.")]
	public float semiAutoPullsPerSecond; // 0x28
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static readonly PropertyInfo TriggerProperty; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WeaponSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WeaponSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WeaponSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WeaponSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_WeaponSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WeaponSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WeaponSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WeaponSelfTest._Running_k__BackingField = value;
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

		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WeaponSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_WeaponSelfTest.Test(this,method);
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

	private static HandGrabber FakeHand(string name, Vector3 position)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		MethodInfo *extraout_x1;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.set_position(__this_00,position);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
			if (__this_01 != null) {
				UnityEngine_Behaviour.set_enabled(__this_01,false);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetTrigger(HandGrabber hand, float value)
	{
		Il2CppObject *value_00;
		MethodInfo *extraout_x1;
		System_Reflection_PropertyInfo_o *this;
		float fStack_24;

		if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WeaponSelfTest_TypeInfo,method);
		}
		this = Wardraft_Dev_WeaponSelfTest.TriggerProperty;
		fStack_24 = value;
		value_00 = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,hand,value_00);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WeaponSelfTest.<Test>d__14))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WeaponSelfTest_<Test>d__14_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish(StringBuilder report, HandGrabber a, HandGrabber b)
	{
		bool bVar1;
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Object_o *pUVar2;
		System_String_o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *x;

		if ((this.gun != null) && (__this_00 =  UnityEngine_Component.GetComponent<object>(this.gun,  Method_UnityEngine_Component_GetComponent<Grabbable>__), __this_00 != null)) {
			x = __this_00._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,a);
			if (bVar1) {
				Wardraft_Interaction_Grabbable.EndInteract(__this_00,a,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			}
			if (a != null) {
				pUVar2 =  UnityEngine_Component.get_gameObject(a);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar2);
				if (b != null) {
					pUVar2 =  UnityEngine_Component.get_gameObject(b);
					UnityEngine_Object.Destroy(pUVar2);
					if (report != null) {
						pSVar3 =  (*(report.klass.vtable)._3_ToString.methodPtr) (report,(report.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WeaponSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_WeaponSelfTest._LastReport_k__BackingField = pSVar3;
						func_0x026009b8(Wardraft_Dev_WeaponSelfTest_TypeInfo.static_fields,pSVar3);
						if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Dev_WeaponSelfTest._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						if ((Wardraft_Dev_WeaponSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_WeaponSelfTest._Running_k__BackingField = false;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.semiAutoPullsPerSecond = 6.0;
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
		Wardraft_Dev_WeaponSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_WeaponSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_WeaponSelfTest_TypeInfo.static_fields;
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

