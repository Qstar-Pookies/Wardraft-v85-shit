// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GunSpawnRestSelfTest.<>c // TypeDefIndex: 1015
{
	// Fields
	public static readonly GunSpawnRestSelfTest.<>c <>9; // 0x0
	public static Func<Collider, string> <>9__24_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GunSpawnRestSelfTest___c_o *this;
		Wardraft_Dev_GunSpawnRestSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_GunSpawnRestSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_GunSpawnRestSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_GunSpawnRestSelfTest_<>c_TypeInfo.static_fields;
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

	internal string <Rests>b__24_0(Collider cc)
	{
		System_String_o *pSVar1;

		if (cc != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(cc);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunSpawnRestSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1016
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GunSpawnRestSelfTest <>4__this; // 0x20
	private ItemNetwork <net>5__2; // 0x28
	private ItemPrefabLibrary <lib>5__3; // 0x30
	private int <mask>5__4; // 0x38
	private List<LootSpawnPoint> <spots>5__5; // 0x40
	private int <bad>5__6; // 0x48
	private List<string> <gunKeys>5__7; // 0x50
	private int <tried>5__8; // 0x58
	private List<NetworkedGrabbable> <spawned>5__9; // 0x60
	private int <deskN>5__10; // 0x68
	private int <deskBad>5__11; // 0x6C
	private int <settled0>5__12; // 0x70
	private string <deskWhy>5__13; // 0x78
	private List<NetworkedGrabbable> <tmp>5__14; // 0x80
	private float <tw>5__15; // 0x88
	private List.Enumerator<LootSpawnPoint> <>7__wrap15; // 0x90
	private NetworkedGrabbable <sg>5__17; // 0xA8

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
		if ((this.__1__state != 2) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		long lVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar8;
		System_Collections_Generic_List_string__o *pSVar9;
		System_Object_array *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar13;
		System_String_o *pSVar14;
		UnityEngine_Component_o *__this_00;
		System_Array_o *array;
		Wardraft_Combat_LocalPlayerLife_o *__this_01;
		Il2CppObject *pIVar15;
		UnityEngine_Transform_o *pUVar16;
		System_String_o *pSVar17;
		System_String_o *pSVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x3;
		MethodInfo *pMVar20;
		MethodInfo *in_x5;
		byte bVar21;
		System_String_array *pSVar22;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar23;
		ulong uVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		Wardraft_Dev_GunSpawnRestSelfTest_o *__this_02;
		Wardraft_Interaction_Grabbable_o *pWVar26;
		System_Collections_Generic_List_LootSpawnPoint__o *pSVar27;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar28;
		ulong uVar29;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar30;
		UnityEngine_Object_o *pUVar31;
		Wardraft_Combat_LootSpawnPoint_o *__this_03;
		System_Text_StringBuilder_o *pSVar32;
		Wardraft_Network_Items_ItemNetwork_o *pWVar33;
		char cVar34;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar35;
		undefined8 *puVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Quaternion_o UVar46;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_260;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_230;
		int iStack_1fc;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1f8;
		int iStack_1c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_1c0;
		undefined8 uStack_1a8;
		Wardraft_Dev_GunSpawnRestSelfTest__Test_d__19_o **ppWStack_1a0;
		System_String_o *pSStack_198;
		undefined8 uStack_190;
		float fStack_188;
		System_String_o *pSStack_180;
		System_String_o *pSStack_178;
		float fStack_16c;
		System_String_o *pSStack_168;
		System_Collections_Generic_List_Enumerator_T__o SStack_160;
		System_String_o *pSStack_140;
		float fStack_134;
		UnityEngine_RaycastHit_o UStack_130;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		Wardraft_Dev_GunSpawnRestSelfTest__Test_d__19_o *pWStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		long lStack_a8;

		lVar3 = tpidr_el0;
		lStack_a8 = *(long *)(lVar3 + 0x28);
		pWStack_c8 = this;
		ppWStack_1a0 = &pWStack_c8;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._current = 0x0;
		fStack_134 = 0.0;
		pSStack_140 = 0x0;
		SStack_160._list = 0x0;
		SStack_160._index = 0;
		SStack_160._version = 0;
		SStack_160._current = 0x0;
		pSStack_168 = 0x0;
		fStack_16c = 0.0;
		pSStack_180 = 0x0;
		pSStack_178 = 0x0;
		fStack_188 = 0.0;
		pSStack_198 = 0x0;
		uStack_190 = 0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		uStack_1a8 = 0;
		if (3 < (uint)this.__1__state) {
			SStack_e0._current = 0x0;
			SStack_e0._index = 0;
			SStack_e0._version = 0;
			SStack_e0._list = 0x0;
			SStack_100._current = 0x0;
			SStack_100._index = 0;
			SStack_100._version = 0;
			SStack_100._list = 0x0;
			UStack_130.m_UV.y = 0.0;
			UStack_130.m_Collider = 0;
			UStack_130.m_UV.x = 0.0;
			UStack_130.m_Distance = 0.0;
			UStack_130.m_FaceID = 0;
			UStack_130.m_Normal.y = 0.0;
			UStack_130.m_Normal.z = 0.0;
			UStack_130.m_Point.z = 0.0;
			UStack_130.m_Normal.x = 0.0;
			UStack_130.m_Point.x = 0.0;
			UStack_130.m_Point.y = 0.0;
			fStack_134 = 0.0;
			pSStack_140 = 0x0;
			SStack_160._current = 0x0;
			SStack_160._index = 0;
			SStack_160._version = 0;
			SStack_160._list = 0x0;
			pSStack_168 = 0x0;
			fStack_16c = 0.0;
			pSStack_178 = 0x0;
			pSStack_180 = 0x0;
			fStack_188 = 0.0;
			uStack_190 = 0;
			pSStack_198 = 0x0;
			uStack_1a8 = 0;
			bVar4 = false;
			goto code_r0x02984eac;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_GunSpawnRestSelfTest._Running_k__BackingField = true;
			__this_02.failures = 0;
			pSVar32 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar32,"=== Gun spawn rest self-test ===\n");
			__this_02.report = pSVar32;
			func_0x026009b8(&__this_02.report,pSVar32);
			pWStack_c8._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			pWVar8 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_c8._lib_5__3 = pWVar8;
			func_0x026009b8();
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
			pWStack_c8._mask_5__4 = iVar6;
			if (pWStack_c8._net_5__2 != null) {
				pWVar8 = pWStack_c8._lib_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar8,null);
				if (!bVar4) {
					pSVar13 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar13,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
					pWStack_c8._tmp_5__14 = pSVar13;
					func_0x026009b8(&pWStack_c8._tmp_5__14,pSVar13);
					fVar37 = UnityEngine_Time.get_time();
					pWStack_c8._tw_5__15 = fVar37;
					goto code_r0x02982940;
				}
			}
			Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,false,"needs the item network",in_x3);
			break;
		case 1:
			this.__1__state = -1;
		code_r0x02982940:
			fVar37 = UnityEngine_Time.get_time();
			if (fVar37 - pWStack_c8._tw_5__15 < 20.0) {
				pSVar13 = pWStack_c8._tmp_5__14;
				iVar6 = pSVar13._size;
				pSVar13._size = 0;
				pSVar13._version = pSVar13._version + 1;
				if (0 < iVar6) {
					in_x3 = 0x0;
					System_Array.Clear(pSVar13._items,0,iVar6);
				}
				Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(pWStack_c8._net_5__2,pWStack_c8._tmp_5__14);
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_1c0,pWStack_c8._tmp_5__14,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_e0._index = SStack_1c0._index;
				SStack_e0._version = SStack_1c0._version;
				SStack_e0._list = SStack_1c0._list;
				SStack_e0._current = SStack_1c0._current;
				iVar6 = 0;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar15 = SStack_e0._current, bVar4) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pIVar15,null);
					if (bVar4) {
						iVar7 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(pWStack_c8._net_5__2, pIVar15);
						if (999 < iVar7) {
							iVar6 = iVar6 + (uint)(*(Wardraft_Interaction_Grabbable_o **)((long)pIVar15 + 0x28)). holdStill;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				if (iVar6 < 5) {
					pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
					pWStack_c8.__2__current = pIVar15;
					func_0x026009b8(&pWStack_c8.__2__current,pIVar15);
					bVar4 = true;
					pWStack_c8.__1__state = 1;
					goto code_r0x02984eac;
				}
			}
			pWStack_c8._tmp_5__14 = 0x0;
			func_0x026009b8(&pWStack_c8._tmp_5__14,0);
			if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar27 = Wardraft_Combat_LootSpawnPoint.Sorted();
			pWStack_c8._spots_5__5 = pSVar27;
			func_0x026009b8();
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_1c0,pWStack_c8._spots_5__5,  Method_System_Collections_Generic_List<LootSpawnPoint>_GetEnumerator__);
			iVar6 = 0;
			SStack_100._index = SStack_1c0._index;
			SStack_100._version = SStack_1c0._version;
			SStack_100._list = SStack_1c0._list;
			SStack_100._current = SStack_1c0._current;
		code_r0x02982b34:
			bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_MoveNext__);
			pIVar15 = SStack_100._current;
			if (bVar4) {
				pUVar16 = UnityEngine_Component.get_transform(SStack_100._current);
				UVar45 = UnityEngine_Transform.get_position(pUVar16);
				pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
				iVar7 = pWStack_c8._mask_5__4;
				fVar39 = (pUVar25.upVector).x;
				fVar38 = (pUVar25.upVector).y;
				fVar37 = (pUVar25.upVector).z;
				if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar44.x = UVar45.x + fVar39 * 0.25;
				UVar44.y = UVar45.y + fVar38 * 0.25;
				UVar44.z = UVar45.z + fVar37 * 0.25;
				bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.Down(UVar44,iVar7,0x0,&UStack_130,in_x3);
				if (bVar4) goto code_r0x02982bdc;
				fStack_134 = INFINITY;
				goto code_r0x02982c20;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_Dispose__);
			SStack_c0._list =  CONCAT44(SStack_c0._list._4_4_,pWStack_c8._spots_5__5._size);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_c0);
			iStack_1c4 = iVar6;
			pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_1c4);
			pSVar18 = 0x0;
			pSVar17 = System_String.Format("A. all {0} loot markers sit on a surface (<= 0.7 m above it): {1} too high",pIVar15,pIVar12);
			Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,iVar6 == 0,pSVar17,pSVar18);
			pSVar13 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar13,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(pWStack_c8._net_5__2,pSVar13);
			pWStack_c8._bad_5__6 = 0;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_1c0,pSVar13,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			SStack_e0._index = SStack_1c0._index;
			SStack_e0._version = SStack_1c0._version;
			SStack_e0._list = SStack_1c0._list;
			SStack_e0._current = SStack_1c0._current;
			iVar6 = 0;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar15 = SStack_e0._current, bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pIVar15,null);
				if (!bVar4) {
					iVar7 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(pWStack_c8._net_5__2, pIVar15);
					if (999 < iVar7) {
						pWVar26 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar15 + 0x28);
						if (pWVar26.holdStill != false) {
							iVar6 = iVar6 + 1;
							iVar7 = pWStack_c8._mask_5__4;
							if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.Rests(pWVar26,iVar7,&pSStack_140,pSVar18);
							if (!bVar4) {
								pWStack_c8._bad_5__6 = pWStack_c8._bad_5__6 + 1;
								pSVar32 = __this_02.report;
								pSVar17 = UnityEngine_Object.get_name(pIVar15);
								pUVar16 = UnityEngine_Component.get_transform(pIVar15);
								UVar45 = UnityEngine_Transform.get_position(pUVar16);
								SStack_1c0._list = UVar45._0_8_;
								SStack_1c0._index = (int)UVar45.z;
								pIVar15 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_1c0);
								pSVar18 = pSStack_140;
								pSVar17 = System_String.Format("        loot {0} at {1}: {2}",pSVar17,pIVar15, pSStack_140);
								System_Text_StringBuilder.AppendLine(pSVar32,pSVar17);
							}
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			if (iVar6 < 5) {
				bVar4 = false;
			}
			else {
				bVar4 = pWStack_c8._bad_5__6 == 0;
			}
			SStack_1c0._list = CONCAT44(SStack_1c0._list._4_4_,iVar6);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
			SStack_c0._list =  CONCAT44(SStack_c0._list._4_4_,pWStack_c8._bad_5__6);
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_c0);
			in_x3 = 0x0;
			pSVar18 = System_String.Format("B. {0} loot items lying on the map rest on a surface: {1} bad",pIVar15,pIVar12);
			Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar4,pSVar18,in_x3);
			pSVar9 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar9, Method_System_Collections_Generic_List<string>__ctor__);
			pWStack_c8._gunKeys_5__7 = pSVar9;
			func_0x026009b8(&pWStack_c8._gunKeys_5__7,pSVar9);
			pWVar28 = pWStack_c8._lib_5__3.items;
			if (0 < (int)pWVar28.Length) {
				uVar29 = 0;
				uVar24 = pWVar28.Length & 0xffffffff;
				do {
					pWVar35 = pWVar28[uVar29];
					if (pWVar35 == null) {
						pUVar31 = 0x0;
					}
					else {
						pUVar31 = pWVar35.prefab;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar31,null);
					if (bVar4) {
						pUVar31 =  UnityEngine_GameObject.GetComponent<object>(pWVar35.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar31,null);
						pMVar20 = Method_System_Collections_Generic_List<string>_Add__;
						if (bVar4) {
							pSVar9 = pWStack_c8._gunKeys_5__7;
							pSVar18 = pWVar35.key;
							pSVar22 = pSVar9._items;
							pSVar9._version = pSVar9._version + 1;
							uVar2 = pSVar9._size;
							if (uVar2 < (uint)pSVar22.Length) {
								pSVar9._size = uVar2 + 1;
								pSVar22[(int)uVar2] = pSVar18;
								func_0x026009b8(pSVar22.m_Items + (int)uVar2);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar9,pSVar18,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar20 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar2 = (uint)pWVar28.Length;
					uVar24 = (ulong)uVar2;
					uVar29 = uVar29 + 1;
				} while ((long)uVar29 < (long)(int)uVar2);
			}
			pWStack_c8._tried_5__8 = 0;
			pWStack_c8._bad_5__6 = 0;
			pSVar13 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar13,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			pWStack_c8._spawned_5__9 = pSVar13;
			func_0x026009b8(&pWStack_c8._spawned_5__9,pSVar13);
			pWStack_c8._deskN_5__10 = 0;
			pWStack_c8._deskBad_5__11 = 0;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
			}
			pWStack_c8._settled0_5__12 = Wardraft_Interaction_ItemPlacement.Settles;
			pWStack_c8._deskWhy_5__13 = "";
			func_0x026009b8();
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,pWStack_c8._spots_5__5,  Method_System_Collections_Generic_List<LootSpawnPoint>_GetEnumerator__);
			SStack_1c0._version._3_1_ = SStack_c0._version._3_1_;
			SStack_1c0._8_7_ = SStack_c0._8_7_;
			SStack_1c0._current = CONCAT53(SStack_c0._current._3_5_,SStack_c0._current._0_3_);
			SStack_1c0._list = SStack_c0._list;
			(pWStack_c8.__7__wrap15)._current = SStack_1c0._current;
			(pWStack_c8.__7__wrap15)._index = SStack_c0._index;
			(pWStack_c8.__7__wrap15)._version = SStack_1c0._version;
			(pWStack_c8.__7__wrap15)._list = SStack_c0._list;
			func_0x026009b8(&pWStack_c8.__7__wrap15,0);
			this = pWStack_c8;
		case 2:
			this.__1__state = -3;
			bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&this.__7__wrap15,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_MoveNext__);
			if (bVar4) {
				__this_03 = (pWStack_c8.__7__wrap15)._current;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_1c0,pWStack_c8._gunKeys_5__7,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				SStack_160._index = SStack_1c0._index;
				SStack_160._version = SStack_1c0._version;
				SStack_160._list = SStack_1c0._list;
				puVar36 = (undefined8 *)((ulong)&WStack_1f8 | 1);
				SStack_160._current = SStack_1c0._current;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_160,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar15 = SStack_160._current, bVar4) {
					pWVar33 = pWStack_c8._net_5__2;
					pUVar16 = UnityEngine_Component.get_transform(__this_03);
					UVar45 = UnityEngine_Transform.get_position(pUVar16);
					pUVar16 = UnityEngine_Component.get_transform(__this_03);
					UVar46 = UnityEngine_Transform.get_rotation(pUVar16);
					SStack_c0._list = 0x0;
					SStack_c0._8_7_ = 0;
					SStack_c0._15_4_ = 0;
					SStack_1c0._index = 0;
					SStack_1c0._version = 0;
					SStack_1c0._current = 0x0;
					SStack_1c0._list = 0x0;
					WStack_1f8.holdStill = true;
					*(undefined4 *)((long)puVar36 + 0xf) = 0;
					puVar36[1] = 0;
					*puVar36 = 0;
					WStack_1f8.rounds = -1;
					WStack_1f8.reserve = 0;
					WStack_1f8._44_4_ = 0;
					WStack_1f8.grabWith = 0x0;
					WStack_1f8.exactPose = false;
					WStack_1f8._25_7_ = 0;
					pWVar30 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar33,pIVar15,UVar45,UVar46,&WStack_1f8);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar30,null);
					if (!bVar4) {
						pWStack_c8._tried_5__8 = pWStack_c8._tried_5__8 + 1;
						fStack_16c = 3.4028235e+38;
						pSStack_178 = "";
						pSStack_168 = pSStack_178;
						pWVar26 = pWVar30._Grabbable_k__BackingField;
						if (pWVar26.holdStill == false) {
		code_r0x02983554:
							pWStack_c8._bad_5__6 = pWStack_c8._bad_5__6 + 1;
							pSVar32 = __this_02.report;
							pSVar10 = func_0x02600adc(object___TypeInfo,4);
							pSVar10[0] = pIVar15;
							func_0x026009b8(pSVar10.m_Items,pIVar15);
							pSVar18 = UnityEngine_Object.get_name(__this_03);
							pSVar10[1] = pSVar18;
							func_0x026009b8(pSVar10.m_Items + 1,pSVar18);
							pUVar16 = UnityEngine_Component.get_transform(__this_03);
							UVar45 = UnityEngine_Transform.get_position(pUVar16);
							SStack_1c0._list = UVar45._0_8_;
							SStack_1c0._index = (int)UVar45.z;
							pIVar12 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_1c0);
							pSVar10[2] = pIVar12;
							func_0x026009b8(pSVar10.m_Items + 2,pIVar12);
							pSVar18 = "        {0} at {1} {2}: {3}";
							ppSVar1 = &"not placed";
							if (pWVar30._Grabbable_k__BackingField.holdStill != false) {
								ppSVar1 = &pSStack_168;
							}
							pSVar17 = *ppSVar1;
							pSVar10[3] = pSVar17;
							func_0x026009b8(pSVar10.m_Items + 3,pSVar17);
							pSVar18 = System_String.Format(pSVar18,pSVar10);
							System_Text_StringBuilder.AppendLine(pSVar32,pSVar18);
						}
						else {
							iVar6 = pWStack_c8._mask_5__4;
							if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.Rests(pWVar26,iVar6,&pSStack_168,&fStack_16c,&pSStack_178,in_x5);
							if (!bVar4) goto code_r0x02983554;
						}
						bVar4 = System_String.op_Equality(pIVar15,"MartenC5");
						if (bVar4) {
							pUVar16 = UnityEngine_Component.get_transform(__this_03);
							UVar45 = UnityEngine_Transform.get_position(pUVar16);
							iVar6 = pWStack_c8._mask_5__4;
							pMVar20 = extraout_x1_02;
							if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar20 = extraout_x1_03;
							}
							bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.OnDesk(UVar45,iVar6,pMVar20);
							fVar37 = fStack_16c;
							if ((bVar4) && ((pWStack_c8._deskN_5__10 = pWStack_c8._deskN_5__10 + 1, 0.006 < fStack_16c || (fStack_16c < -0.002)))) {
								pSVar17 = pWStack_c8._deskWhy_5__13;
								pWStack_c8._deskBad_5__11 = pWStack_c8._deskBad_5__11 + 1;
								pSVar18 = UnityEngine_Object.get_name(__this_03);
								SStack_1c0._list =  CONCAT44(SStack_1c0._list._4_4_,fVar37 * 100.0);
								pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
								pSVar18 = System_String.Format(" {0}: {1:F2} cm over {2};",pSVar18,pIVar15, pSStack_178);
								pSVar18 = System_String.Concat(pSVar17,pSVar18);
								pWStack_c8._deskWhy_5__13 = pSVar18;
								func_0x026009b8();
							}
						}
						pMVar20 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
						pSVar13 = pWStack_c8._spawned_5__9;
						pWVar23 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						uVar2 = pSVar13._size;
						if (uVar2 < (uint)pWVar23.Length) {
							pSVar13._size = uVar2 + 1;
							pWVar23[(int)uVar2] = pWVar30;
							func_0x026009b8(pWVar23.m_Items + (int)uVar2,pWVar30);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar13,pWVar30, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar20 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_160,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
				if (pWStack_c8._spawned_5__9 == null)
				{
					ThrowNullReferenceException();
				}
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_1c0,pWStack_c8._spawned_5__9,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_e0._index = SStack_1c0._index;
				SStack_e0._version = SStack_1c0._version;
				SStack_e0._list = SStack_1c0._list;
				SStack_e0._current = SStack_1c0._current;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), bVar4) {
					Wardraft_Network_Items_ItemNetwork.Despawn(pWStack_c8._net_5__2, SStack_e0._current);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				pSVar13 = pWStack_c8._spawned_5__9;
				iVar6 = pSVar13._size;
				pSVar13._size = 0;
				pSVar13._version = pSVar13._version + 1;
				if (0 < iVar6) {
					System_Array.Clear(pSVar13._items,0,iVar6);
				}
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				iVar6 = 2;
			}
			else {
				Wardraft_Dev_GunSpawnRestSelfTest_<Test>d__19.<>m__Finally1(pWStack_c8,method_00);
				pSVar27 = pWStack_c8._spots_5__5;
				(pWStack_c8.__7__wrap15)._list = 0x0;
				(pWStack_c8.__7__wrap15)._index = 0;
				(pWStack_c8.__7__wrap15)._version = 0;
				(pWStack_c8.__7__wrap15)._current = 0x0;
				if (pWStack_c8._tried_5__8 == pWStack_c8._gunKeys_5__7._size * pSVar27._size) {
					bVar4 = pWStack_c8._bad_5__6 == 0;
				}
				else {
					bVar4 = false;
				}
				pSVar10 = func_0x02600adc(object___TypeInfo,5);
				SStack_1c0._list =  CONCAT44(SStack_1c0._list._4_4_,pWStack_c8._gunKeys_5__7._size);
				pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
				pSVar10[0] = pIVar15;
				func_0x026009b8(pSVar10.m_Items,pIVar15);
				SStack_c0._list =  CONCAT44(SStack_c0._list._4_4_,pWStack_c8._spots_5__5._size);
				pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_c0);
				pSVar10[1] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 1,pIVar15);
				iStack_1c4 = pWStack_c8._tried_5__8;
				pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_1c4);
				pSVar10[2] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar15);
				iStack_1fc = pWStack_c8._bad_5__6;
				pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_1fc);
				pSVar10[3] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 3,pIVar15);
				pSVar18 = System_String.Join(", ",  pWStack_c8._gunKeys_5__7);
				pSVar10[4] = pSVar18;
				func_0x026009b8(pSVar10.m_Items + 4,pSVar18);
				pSVar18 = System_String.Format("C. {0} gun types x {1} spots = {2} spawns rest on a surface: {3} bad ({4})",pSVar10);
				Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar4,pSVar18,in_x3);
				if (pWStack_c8._deskN_5__10 < 1) {
					bVar4 = false;
				}
				else {
					bVar4 = pWStack_c8._deskBad_5__11 == 0;
				}
				pSVar10 = func_0x02600adc(object___TypeInfo,5);
				SStack_1c0._list =  CONCAT44(SStack_1c0._list._4_4_,pWStack_c8._deskN_5__10);
				pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
				pSVar10[0] = pIVar15;
				func_0x026009b8(pSVar10.m_Items,pIVar15);
				SStack_c0._list = CONCAT44(SStack_c0._list._4_4_,0x40c00000);
				pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_c0);
				pSVar10[1] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 1,pIVar15);
				iStack_1c4 = pWStack_c8._deskBad_5__11;
				pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_1c4);
				pSVar10[2] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar15);
				pSVar18 = "F. (v39 C4) the C5 on {0} desk spots rests within {1:F0} mm of what is under it: {2} hovering{3} (placements that settled after a box-corner lift: {4})";
				pSVar17 = pWStack_c8._deskWhy_5__13;
				pSVar14 = "";
				if (0 < pSVar17._stringLength) {
					pSVar14 = System_String.Concat(":",pSVar17);
				}
				pSVar10[3] = pSVar14;
				func_0x026009b8(pSVar10.m_Items + 3,pSVar14);
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_1c0._list =  CONCAT44(SStack_1c0._list._4_4_, Wardraft_Interaction_ItemPlacement.Settles - pWStack_c8._settled0_5__12);
				pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
				pSVar10[4] = pIVar15;
				func_0x026009b8(pSVar10.m_Items + 4,pIVar15);
				pSVar18 = System_String.Format(pSVar18,pSVar10);
				Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar4,pSVar18,in_x3);
				pSVar27 = pWStack_c8._spots_5__5;
				if (pSVar27._size < 1) {
					pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar37 = (pUVar25.zeroVector).x;
					fVar38 = (pUVar25.zeroVector).y;
					fVar39 = (pUVar25.zeroVector).z;
				}
				else {
					__this_00 =  System_Collections_Generic_List<object>.get_Item(pSVar27,0,  Method_System_Collections_Generic_List<LootSpawnPoint>_get_Item__);
					pUVar16 = UnityEngine_Component.get_transform(__this_00);
					UVar45 = UnityEngine_Transform.get_position(pUVar16);
					fVar39 = UVar45.z;
					fVar38 = UVar45.y;
					fVar37 = UVar45.x;
				}
				array = func_0x02600adc(float___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_0B79570E45277F2B58088F2578EE2CE9166D9BC8C2DFE142044CA3219F650D0B);
				if (0 < (int)*(ulong *)(array + 0x18)) {
					uVar29 = 0;
					uVar24 = *(ulong *)(array + 0x18) & 0xffffffff;
					puVar36 = (undefined8 *)((ulong)&WStack_230 | 1);
					do {
						fVar40 = *(float *)(array + uVar29 * 4 + 0x20);
						pWVar33 = pWStack_c8._net_5__2;
						pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar41 = (pUVar25.upVector).x;
						fVar42 = (pUVar25.upVector).y;
						fVar43 = (pUVar25.upVector).z;
						UVar46 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f060a92) << 0x20));
						pSVar18 = "Glock";
						SStack_c0._list = 0x0;
						SStack_c0._8_7_ = 0;
						SStack_c0._15_4_ = 0;
						SStack_1c0._index = 0;
						SStack_1c0._version = 0;
						SStack_1c0._current = 0x0;
						SStack_1c0._list = 0x0;
						WStack_230.holdStill = true;
						*(undefined4 *)((long)puVar36 + 0xf) = 0;
						puVar36[1] = 0;
						*puVar36 = 0;
						UVar45.x = fVar37 + fVar40 * fVar41;
						UVar45.y = fVar38 + fVar40 * fVar42;
						UVar45.z = fVar39 + fVar40 * fVar43;
						WStack_230.rounds = 0;
						WStack_230.reserve = 0;
						WStack_230._44_4_ = 0;
						WStack_230.grabWith = 0x0;
						WStack_230.exactPose = false;
						WStack_230._25_7_ = 0;
						pMVar20 = 0x0;
						pWVar30 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar33,pSVar18,UVar45,UVar46,&WStack_230);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
						if (bVar4) {
							pWVar26 = pWVar30._Grabbable_k__BackingField;
							if (pWVar26.holdStill == false) goto code_r0x0298407c;
							iVar6 = pWStack_c8._mask_5__4;
							if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.Rests(pWVar26,iVar6,&pSStack_180,pMVar20);
						}
						else {
		code_r0x0298407c:
							bVar4 = false;
						}
						SStack_1c0._list = CONCAT44(SStack_1c0._list._4_4_,fVar40);
						pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pWVar30,null);
						pSVar18 = "D. spawned {0} m above the ground: lies on it ({1})";
						pSVar17 = "-";
						if (bVar5) {
							pUVar16 = UnityEngine_Component.get_transform(pWVar30);
							UVar45 = UnityEngine_Transform.get_position(pUVar16);
							fStack_188 = UVar45.z;
							uStack_190 = UVar45._0_8_;
							pSVar17 = func_0x029028d4(&uStack_190,0,0,0);
						}
						pMVar20 = 0x0;
						pSVar18 = System_String.Format(pSVar18,pIVar15,pSVar17);
						Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar4,pSVar18,pMVar20);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
						if (bVar4) {
							Wardraft_Network_Items_ItemNetwork.Despawn(pWStack_c8._net_5__2,pWVar30);
						}
						uVar24 = (ulong)*(uint *)(array + 0x18);
						uVar29 = uVar29 + 1;
					} while ((long)uVar29 < (long)(int)*(uint *)(array + 0x18));
				}
				pWVar33 = pWStack_c8._net_5__2;
				SStack_c0._list = 0x0;
				SStack_c0._8_7_ = 0;
				SStack_c0._15_4_ = 0;
				SStack_1c0._index = 0;
				SStack_1c0._version = 0;
				SStack_1c0._current = 0x0;
				SStack_1c0._list = 0x0;
				WStack_260.holdStill = true;
				WStack_260.insertMag._1_7_ = 0;
				WStack_260._1_8_ = 0;
				WStack_260.chambered = false;
				WStack_260._17_3_ = 0;
				WStack_260.rounds = 0;
				WStack_260.grabWith = 0x0;
				WStack_260.exactPose = false;
				WStack_260._25_7_ = 0;
				WStack_260.reserve = 0;
				WStack_260._44_4_ = 0;
				pMVar20 = 0x0;
				position.z = 5000.0;
				position.x = 5000.0;
				position.y = 50.0;
				pWVar30 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar33,"Glock",position, UnityEngine_Quaternion.identityQuaternion, &WStack_260);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
				if (bVar4) {
					bVar21 = pWVar30._Grabbable_k__BackingField.holdStill ^ 1;
				}
				else {
					bVar21 = 0;
				}
				Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar21 != 0,"D. no surface at all below: NOT held still (falls instead of floating)",pMVar20);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
				if (bVar4) {
					Wardraft_Network_Items_ItemNetwork.Despawn(pWStack_c8._net_5__2,pWVar30);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LocalPlayerLife>__);
				bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (!bVar4) break;
				Wardraft_Combat_LocalPlayerLife.SpawnGun(__this_01);
				pWStack_c8._sg_5__17 = __this_01._LastSpawnGun_k__BackingField;
				func_0x026009b8();
				pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
				pWStack_c8.__2__current = pIVar15;
				func_0x026009b8(&pWStack_c8.__2__current,pIVar15);
				iVar6 = 3;
			}
			pWStack_c8.__1__state = iVar6;
			bVar4 = true;
			goto code_r0x02984eac;
		case 3:
			this.__1__state = -1;
			pWVar30 = this._sg_5__17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
			if (bVar4) {
				pWVar26 = pWStack_c8._sg_5__17._Grabbable_k__BackingField;
				cVar34 = pWVar26._IsStowed_k__BackingField;
			}
			else {
				cVar34 = '\0';
			}
			pWVar30 = pWStack_c8._sg_5__17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar30,null);
			if ((cVar34 == '\0') && (bVar4)) {
				pWVar26 = pWStack_c8._sg_5__17._Grabbable_k__BackingField;
				if (pWVar26.holdStill == false) {
					bVar4 = false;
				}
				else {
					iVar6 = pWStack_c8._mask_5__4;
					if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Dev_GunSpawnRestSelfTest.Rests(pWVar26,iVar6,&pSStack_198,in_x3);
				}
			}
			SStack_1c0._list = CONCAT71(SStack_1c0._list._1_7_,cVar34);
			pIVar15 = func_0x02600b74(bool_TypeInfo,&SStack_1c0);
			pWVar30 = pWStack_c8._sg_5__17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar30,null);
			pSVar18 = "E. respawn pistol on the back slot ({0}) or resting on the ground ({1})";
			pSVar17 = "-";
			if (bVar5) {
				pUVar16 = UnityEngine_Component.get_transform(pWStack_c8._sg_5__17);
				UVar45 = UnityEngine_Transform.get_position(pUVar16);
				fStack_188 = UVar45.z;
				uStack_190 = UVar45._0_8_;
				pSVar17 = func_0x029028d4(&uStack_190,0,0,0);
			}
			pMVar20 = 0x0;
			pSVar18 = System_String.Format(pSVar18,pIVar15,pSVar17);
			Wardraft_Dev_GunSpawnRestSelfTest.Check(__this_02,bVar4,pSVar18,pMVar20);
			pWStack_c8._sg_5__17 = 0x0;
			func_0x026009b8(&pWStack_c8._sg_5__17,0);
		}
		iVar6 = __this_02.failures;
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_GunSpawnRestSelfTest._Failures_k__BackingField = iVar6;
		pSVar32 = __this_02.report;
		pSVar18 = "ALL PASSED";
		if (__this_02.failures != 0) {
			SStack_1c0._list =  CONCAT44(SStack_1c0._list._4_4_,__this_02.failures);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
			pSVar18 = System_String.Format("{0} FAILED",pIVar15);
		}
		System_Text_StringBuilder.AppendLine(pSVar32,pSVar18);
		pSVar32 = __this_02.report;
		pSVar18 =  (*(pSVar32.klass.vtable)._3_ToString.methodPtr) (pSVar32,(pSVar32.klass.vtable)._3_ToString.method);
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField = pSVar18;
		func_0x026009b8(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo.static_fields,pSVar18);
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar18 = Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar18);
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo);
		}
		bVar4 = false;
		Wardraft_Dev_GunSpawnRestSelfTest._Running_k__BackingField = false;
		code_r0x02984eac:
		if (*(long *)(lVar3 + 0x28) != lStack_a8) {
			FUN_05699c00();
		}
		return bVar4;
		code_r0x02982bdc:
		pUVar16 = UnityEngine_Component.get_transform(pIVar15);
		UVar45 = UnityEngine_Transform.get_position(pUVar16);
		UVar44 = UnityEngine_RaycastHit.get_point(&UStack_130);
		fStack_134 = UVar45.y - UVar44.y;
		if (0.7 < fStack_134) {
		code_r0x02982c20:
			iVar6 = iVar6 + 1;
			pSVar32 = __this_02.report;
			pSVar10 = func_0x02600adc(object___TypeInfo,4);
			pSVar18 = UnityEngine_Object.get_name(pIVar15);
			if ((pSVar18 != null) && (lVar11 = func_0x02600b70(pSVar18,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
			{
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			pSVar10[0] = pSVar18;
			func_0x026009b8(pSVar10.m_Items,pSVar18);
			pSVar18 = *(System_String_o **)((long)pIVar15 + 0x20);
			if ((pSVar18 != null) && (lVar11 = func_0x02600b70(pSVar18,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
			{
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			pSVar10[1] = pSVar18;
			func_0x026009b8(pSVar10.m_Items + 1,pSVar18);
			pUVar16 = UnityEngine_Component.get_transform(pIVar15);
			UVar45 = UnityEngine_Transform.get_position(pUVar16);
			SStack_1c0._list = UVar45._0_8_;
			SStack_1c0._index = (int)UVar45.z;
			pIVar15 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_1c0);
			if ((pIVar15 != null) && (lVar11 = func_0x02600b70(pIVar15,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
			{
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			pSVar10[2] = pIVar15;
			fVar37 = (float)func_0x026009b8(pSVar10.m_Items + 2,pIVar15);
			pSVar17 = "        marker {0} ({1}) at {2}: {3}";
			pSVar18 = "no surface";
			if (bVar4) {
				pSVar18 = System_Single.ToString(fVar37,&fStack_134,"F2");
				pSVar18 = System_String.Concat(pSVar18," m up");
			}
			if ((pSVar18 != null) && (lVar11 = func_0x02600b70(pSVar18,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
			{
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			pSVar10[3] = pSVar18;
			func_0x026009b8(pSVar10.m_Items + 3,pSVar18);
			pSVar18 = System_String.Format(pSVar17,pSVar10);
			System_Text_StringBuilder.AppendLine(pSVar32,pSVar18);
		}
		goto code_r0x02982b34;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GunSpawnRestSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GunSpawnRestSelfTest : MonoBehaviour // TypeDefIndex: 1017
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
	private const float MaxAbove = 0.02;
	private const float MaxBelow = 0.03;
	private const float MaxInside = 0.01;
	private static readonly RaycastHit[] hits; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GunSpawnRestSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunSpawnRestSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunSpawnRestSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunSpawnRestSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunSpawnRestSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GunSpawnRestSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_GunSpawnRestSelfTest.Test(this,method);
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
		Wardraft_Dev_GunSpawnRestSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(GunSpawnRestSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GunSpawnRestSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static bool Down(Vector3 from, int mask, Grabbable own, out RaycastHit best)
	{
		undefined8 *puVar1;
		UnityEngine_Vector3_o direction;
		bool bVar2;
		uint uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		float fVar7;
		float fVar8;
		UnityEngine_RaycastHit_o UStack_b0;

		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		*(undefined8 *)&(best.m_UV).y = 0;
		best.m_Distance = 0.0;
		(best.m_UV).x = 0.0;
		*(undefined8 *)&(best.m_Point).z = 0;
		(best.m_Point).x = 0.0;
		(best.m_Point).y = 0.0;
		best.m_FaceID = 0;
		best.m_Distance = 0.0;
		(best.m_Normal).y = 0.0;
		(best.m_Normal).z = 0.0;
		direction = UnityEngine_Vector3.downVector;
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Dev_GunSpawnRestSelfTest.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,direction,pUVar4,400.0,mask,1);
		if ((int)uVar3 < 1) {
			fVar8 = 3.4028235e+38;
		}
		else {
			uVar5 = 0;
			fVar8 = 3.4028235e+38;
			lVar6 = 0x20;
			do {
				if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Dev_GunSpawnRestSelfTest.hits;
				if (pUVar4 == null) {
		LAB_02980914:
					ThrowNullReferenceException();
				}
				puVar1 = (undefined8 *)((long)pUVar4.m_Items + lVar6 + -0x20);
				UStack_b0.m_Collider = *(int *)(puVar1 + 5);
				UStack_b0._8_8_ = puVar1[1];
				UStack_b0.m_Point._0_8_ = *puVar1;
				UStack_b0.m_Normal._4_8_ = puVar1[2];
				UStack_b0.m_UV.x = (float)puVar1[4];
				UStack_b0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
				UStack_b0.m_FaceID = (uint)puVar1[3];
				UStack_b0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
				x = UnityEngine_RaycastHit.get_collider(&UStack_b0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(own,null);
					if (bVar2) {
						this = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						if (((this == null) || (__this_00 = UnityEngine_Component.get_transform(this), own == null)) || (parent = UnityEngine_Component.get_transform(own), __this_00 == null)) goto LAB_02980914;
						bVar2 = UnityEngine_Transform.IsChildOf(__this_00,parent);
						if (bVar2) goto LAB_029808c0;
					}
					fVar7 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
					if (fVar7 < fVar8) {
						fVar8 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
						*(undefined8 *)&(best.m_Point).z = UStack_b0._8_8_;
						(best.m_Point).x = UStack_b0.m_Point.x;
						(best.m_Point).y = UStack_b0.m_Point.y;
						best.m_FaceID = UStack_b0.m_FaceID;
						best.m_Distance = UStack_b0.m_Distance;
						(best.m_Normal).y = UStack_b0.m_Normal.y;
						(best.m_Normal).z = UStack_b0.m_Normal.z;
						*(ulong *)&(best.m_UV).y = CONCAT44(UStack_b0.m_Collider,UStack_b0.m_UV.y);
						best.m_Distance = UStack_b0.m_Distance;
						(best.m_UV).x = UStack_b0.m_UV.x;
					}
				}
		LAB_029808c0:
				uVar5 = uVar5 + 1;
				lVar6 = lVar6 + 0x2c;
			} while (uVar3 != uVar5);
		}
		return fVar8 < 3.4028235e+38;
	}

	private static bool OnDesk(Vector3 spot, int mask)
	{
		bool bVar1;
		UnityEngine_Collider_o *this;
		UnityEngine_Transform_o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o from;
		UnityEngine_RaycastHit_o UStack_80;

		UStack_80.m_UV.y = 0.0;
		UStack_80.m_Collider = 0;
		UStack_80.m_UV.x = 0.0;
		UStack_80.m_Point.z = 0.0;
		UStack_80.m_Normal.x = 0.0;
		UStack_80.m_Point.x = 0.0;
		UStack_80.m_Point.y = 0.0;
		UStack_80.m_FaceID = 0;
		UStack_80.m_Distance = 0.0;
		UStack_80.m_Normal.y = 0.0;
		UStack_80.m_Normal.z = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar4 = (pUVar3.upVector).x;
		fVar5 = (pUVar3.upVector).y;
		fVar6 = (pUVar3.upVector).z;
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		from.y = spot.y + fVar5 * 0.25;
		from.x = spot.x + fVar4 * 0.25;
		from.z = spot.z + fVar6 * 0.25;
		bVar1 = Wardraft_Dev_GunSpawnRestSelfTest.Down(from,mask,0x0,&UStack_80,in_x3);
		if (bVar1) {
			this = UnityEngine_RaycastHit.get_collider(&UStack_80);
			if (this == null) {
		LAB_02980b20:
				ThrowNullReferenceException();
			}
			__this_00 = UnityEngine_Component.get_transform(this);
			while( true ) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (!bVar1) goto LAB_02980af8;
				if (__this_00 == null) goto LAB_02980b20;
				pSVar2 = UnityEngine_Object.get_name(__this_00);
				bVar1 = System_String.op_Equality(pSVar2,"Desk");
				if (bVar1) break;
				pSVar2 = UnityEngine_Object.get_name(__this_00);
				bVar1 = System_String.op_Equality(pSVar2,"DeskTop");
				if (bVar1) break;
				pSVar2 = UnityEngine_Object.get_name(__this_00);
				bVar1 = System_String.op_Equality(pSVar2,"MonitorWall");
				if (bVar1) break;
				__this_00 = UnityEngine_Transform.get_parent(__this_00);
			}
			bVar1 = true;
		}
		else {
		LAB_02980af8:
			bVar1 = false;
		}
		return bVar1;
	}

	private static bool Rests(Grabbable g, int mask, out string why)
	{
		bool bVar1;
		MethodInfo *in_x5;
		System_String_o *pSStack_40;
		float fStack_34;

		fStack_34 = 0.0;
		pSStack_40 = 0x0;
		if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Dev_GunSpawnRestSelfTest.Rests(g,mask,why,&fStack_34,&pSStack_40,in_x5);
		return bVar1;
	}

	private static bool Rests(Grabbable g, int mask, out string why, out float touchGap, out string touchOver)
	{
		UnityEngine_Vector3_o center;
		MethodInfo *pMVar1;
		System_String_o *format;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		System_Object_array *pSVar4;
		System_Collections_Generic_List_Vector3__o *__this_00;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *parent;
		Il2CppObject *pIVar8;
		long lVar9;
		System_Func_Collider__string__o **ppSVar10;
		System_Collections_Generic_IEnumerable_TResult__o *source;
		System_Collections_Generic_IEnumerable_TSource__o *source_00;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar11;
		undefined8 uVar12;
		MethodInfo *method_00;
		System_Object_array *pSVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		System_String_o **ppSVar15;
		ulonglong uVar16;
		UnityEngine_Vector3_array *pUVar17;
		byte bVar18;
		uint uVar19;
		int iVar20;
		int iVar21;
		uint uVar22;
		System_Func_Collider__string__o *__this_01;
		Wardraft_Dev_GunSpawnRestSelfTest___c_o *object;
		UnityEngine_Collider_o *pUVar23;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Component_o *__this_03;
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
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Quaternion_o UVar43;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Vector3_o halfExtents;
		System_String_o *pSStack_200;
		float fStack_1f4;
		float fStack_1f0;
		int iStack_1ac;
		float fStack_1a8;
		byte abStack_1a4 [4];
		float fStack_1a0;
		float fStack_19c;
		undefined1 auStack_198 [8];
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		undefined8 uStack_180;
		undefined4 uStack_174;
		UnityEngine_Vector3_o UStack_170;
		UnityEngine_Bounds_o UStack_160;
		UnityEngine_RaycastHit_o UStack_140;
		undefined1 auStack_110 [16];
		float fStack_100;
		float fStack_fc;
		undefined8 uStack_f8;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		UnityEngine_RaycastHit_o UStack_d0;

		method_00 = touchGap;
		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._current = 0x0;
		UStack_160.m_Center.x = 0.0;
		UStack_160.m_Center.y = 0.0;
		UStack_160.m_Center.z = 0.0;
		UStack_160.m_Extents.x = 0.0;
		UStack_160.m_Extents.y = 0.0;
		UStack_160.m_Extents.z = 0.0;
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
		auStack_110._8_4_ = 0;
		auStack_110._12_4_ = 0;
		auStack_110._0_8_ = 0x0;
		uStack_f8 = 0;
		fStack_100 = 0.0;
		fStack_fc = 0.0;
		UStack_140.m_UV.y = 0.0;
		UStack_140.m_Collider = 0;
		UStack_140.m_UV.x = 0.0;
		UStack_140.m_Point.z = 0.0;
		UStack_140.m_Normal.x = 0.0;
		UStack_140.m_Point.x = 0.0;
		UStack_140.m_Point.y = 0.0;
		UStack_140.m_FaceID = 0;
		UStack_140.m_Distance = 0.0;
		UStack_140.m_Normal.y = 0.0;
		UStack_140.m_Normal.z = 0.0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		uStack_174 = 0;
		*why = "";
		func_0x026009b8(why,"");
		*touchGap = 3.4028235e+38;
		*touchOver = "";
		func_0x026009b8(touchOver,"");
		this =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<Collider>__ctor__);
		if ((g == null) || (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(g,false,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar4 == null)) goto LAB_02981f2c;
		uVar22 = (uint)pSVar4.Length;
		if (0 < (int)uVar22) {
			uVar19 = 0;
			do {
				if (uVar22 <= uVar19) goto LAB_02981f30;
				pUVar23 = pSVar4[(int)uVar19];
				if (pUVar23 == null) goto LAB_02981f2c;
				bVar2 = UnityEngine_Collider.get_enabled(pUVar23);
				if ((bVar2) && (bVar2 = UnityEngine_Collider.get_isTrigger(pUVar23), pMVar1 = Method_System_Collections_Generic_List<Collider>_Add__, !bVar2)) {
					if (this == null) goto LAB_02981f2c;
					pSVar13 = this._items;
					this._version = this._version + 1;
					if (pSVar13 == null) goto LAB_02981f2c;
					uVar22 = this._size;
					if (uVar22 < (uint)pSVar13.Length) {
						this._size = uVar22 + 1;
						pSVar13[(int)uVar22] = pUVar23;
						func_0x026009b8(pSVar13.m_Items + (int)uVar22,pUVar23);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(this,pUVar23, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
					}
				}
				uVar22 = (uint)pSVar4.Length;
				uVar19 = uVar19 + 1;
			} while ((int)uVar19 < (int)uVar22);
		}
		if (this == null) goto LAB_02981f2c;
		if (this._size == 0) {
			ppSVar15 = &"no colliders";
			*why = "no colliders";
		LAB_02981518:
			func_0x026009b8(why,*ppSVar15);
			return false;
		}
		pUVar23 =  System_Collections_Generic_List<object>.get_Item(this,0, Method_System_Collections_Generic_List<Collider>_get_Item__);
		if (pUVar23 == null) goto LAB_02981f2c;
		UnityEngine_Collider.get_bounds(auStack_198,pUVar23);
		fVar35 = fStack_184;
		fVar33 = fStack_188;
		fVar30 = fStack_18c;
		fVar34 = fStack_190;
		fVar31 = (float)auStack_198._4_4_;
		fVar36 = (float)auStack_198._0_4_;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_198,this, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		SStack_f0._current = CONCAT44(fStack_184,fStack_188);
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), bVar2) {
			UnityEngine_Collider.get_bounds(auStack_198,SStack_f0._current);
			fVar37 = (float)auStack_198._0_4_ - fStack_18c;
			fVar38 = (float)auStack_198._4_4_ - fStack_188;
			fVar39 = fStack_190 - fStack_184;
			fVar24 = (float)auStack_198._0_4_ + fStack_18c;
			fVar25 = fVar36 - fVar30;
			if (fVar37 <= fVar36 - fVar30) {
				fVar25 = fVar37;
			}
			fVar26 = (float)auStack_198._4_4_ + fStack_188;
			fVar40 = fVar31 - fVar33;
			if (fVar38 <= fVar31 - fVar33) {
				fVar40 = fVar38;
			}
			fVar28 = fStack_190 + fStack_184;
			fVar27 = fVar34 - fVar35;
			if (fVar39 <= fVar34 - fVar35) {
				fVar27 = fVar39;
			}
			fVar29 = fVar30 + fVar36;
			if (fVar30 + fVar36 <= fVar37) {
				fVar29 = fVar37;
			}
			fVar36 = fVar33 + fVar31;
			if (fVar33 + fVar31 <= fVar38) {
				fVar36 = fVar38;
			}
			fVar31 = fVar35 + fVar34;
			if (fVar35 + fVar34 <= fVar39) {
				fVar31 = fVar39;
			}
			fVar30 = (fVar29 - fVar25) * 0.5;
			fVar33 = (fVar36 - fVar40) * 0.5;
			fVar35 = (fVar31 - fVar27) * 0.5;
			fVar36 = (fVar25 + fVar30) - fVar30;
			fVar30 = fVar30 + fVar25 + fVar30;
			fVar31 = (fVar40 + fVar33) - fVar33;
			fVar33 = fVar33 + fVar40 + fVar33;
			fVar34 = (fVar27 + fVar35) - fVar35;
			if (fVar24 <= fVar36) {
				fVar36 = fVar24;
			}
			if (fVar26 <= fVar31) {
				fVar31 = fVar26;
			}
			if (fVar28 <= fVar34) {
				fVar34 = fVar28;
			}
			fVar35 = fVar35 + fVar27 + fVar35;
			if (fVar30 <= fVar24) {
				fVar30 = fVar24;
			}
			if (fVar33 <= fVar26) {
				fVar33 = fVar26;
			}
			if (fVar35 <= fVar28) {
				fVar35 = fVar28;
			}
			fVar30 = (fVar30 - fVar36) * 0.5;
			fVar33 = (fVar33 - fVar31) * 0.5;
			fVar35 = (fVar35 - fVar34) * 0.5;
			fVar36 = fVar36 + fVar30;
			fVar31 = fVar31 + fVar33;
			fVar34 = fVar34 + fVar35;
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		iVar21 = 0;
		fVar31 = (fVar31 - fVar33) + -1.0;
		do {
			fVar33 = (float)iVar21 * 0.125;
			if ((float)iVar21 * 0.125 < 0.0) {
				fVar33 = 0.0;
			}
			iVar20 = 0;
			fVar33 = (fVar36 - fVar30) + ((fVar30 + fVar36) - (fVar36 - fVar30)) * fVar33;
			do {
				fVar25 = (float)iVar20 * 0.125;
				if (fVar25 < 0.0) {
					fVar25 = 0.0;
				}
				fVar38 = (fVar34 - fVar35) + ((fVar35 + fVar34) - (fVar34 - fVar35)) * fVar25;
				System_Collections_Generic_List<object>.GetEnumerator(auStack_198,this,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
				SStack_f0._version = (int)fStack_18c;
				SStack_f0._index = (int)fStack_190;
				SStack_f0._list = CONCAT44(auStack_198._4_4_,auStack_198._0_4_);
				SStack_f0._current = CONCAT44(fStack_184,fStack_188);
				fVar25 = 0.0;
				fVar24 = 3.4028235e+38;
				fVar37 = 0.0;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), pIVar8 = SStack_f0._current, bVar2) {
					bVar18 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
					if ((((((SStack_f0._current).klass)._2).naturalAligment < bVar18) || ((((SStack_f0._current).klass)._2).typeHierarchy [(ulong)bVar18 - 1] != UnityEngine_MeshCollider_TypeInfo)) || (bVar2 = UnityEngine_MeshCollider.get_convex(SStack_f0._current), bVar2)) {
						UVar41.y = fVar31;
						UVar41.x = fVar33;
						UVar41.z = fVar38;
						UVar41 = UnityEngine_Collider.ClosestPoint(pIVar8,UVar41);
						fVar26 = UVar41.z;
						fVar40 = UVar41.y;
						fVar39 = UVar41.x;
					}
					else {
						UVar42.y = fVar31;
						UVar42.x = fVar33;
						UVar42.z = fVar38;
						UVar41 = UnityEngine_Collider.ClosestPointOnBounds(pIVar8,UVar42);
						fVar26 = UVar41.z;
						fVar40 = UVar41.y;
						fVar39 = UVar41.x;
					}
					if (fVar40 < fVar24) {
						fVar25 = fVar26;
						fVar24 = fVar40;
						fVar37 = fVar39;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
				pMVar1 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (__this_00 == null) goto LAB_02981f2c;
				pUVar17 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar17 == null) goto LAB_02981f2c;
				uVar22 = __this_00._size;
				if (uVar22 < (uint)pUVar17.Length) {
					__this_00._size = uVar22 + 1;
					pUVar17[(int)uVar22].x = fVar37;
					pUVar17[(int)uVar22].y = fVar24;
					pUVar17[(int)uVar22].z = fVar25;
				}
				else {
					item.y = fVar24;
					item.x = fVar37;
					item.z = fVar25;
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
				}
				iVar20 = iVar20 + 1;
			} while (iVar20 != 9);
			iVar21 = iVar21 + 1;
		} while (iVar21 != 9);
		pSStack_200 = "nothing";
		System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_198,__this_00, Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
		auStack_110._12_4_ = fStack_18c;
		auStack_110._8_4_ = fStack_190;
		auStack_110._0_8_ = CONCAT44(auStack_198._4_4_,auStack_198._0_4_);
		fStack_100 = fStack_188;
		fStack_fc = fStack_184;
		fStack_1f4 = 0.0;
		fStack_1f0 = 3.4028235e+38;
		uStack_f8 = uStack_180;
		while (bVar2 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), fVar31 = fStack_fc, fVar36 = fStack_100, bVar2) {
			fVar34 = (float)uStack_f8;
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = (pUVar14.upVector).x;
			fVar33 = (pUVar14.upVector).y;
			fVar30 = (pUVar14.upVector).z;
			if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			from.x = fVar36 + fVar35 * 0.5;
			from.y = fVar31 + fVar33 * 0.5;
			from.z = fVar34 + fVar30 * 0.5;
			bVar2 = Wardraft_Dev_GunSpawnRestSelfTest.Down(from,mask,g,&UStack_140,method_00);
			if (bVar2) {
				UVar41 = UnityEngine_RaycastHit.get_point(&UStack_140);
				fVar36 = fVar31 - UVar41.y;
				if (ABS(fVar31 - UVar41.y) < ABS(fStack_1f0)) {
					pUVar5 =  UnityEngine_RaycastHit.get_collider(&UStack_140);
					pSStack_200 = UnityEngine_Object.get_name(pUVar5);
					fStack_1f0 = fVar36;
				}
				if (fVar36 <= fStack_1f4) {
					fStack_1f4 = fVar36;
				}
			}
		}
		System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
		if (fStack_1f0 == 3.4028235e+38) {
			ppSVar15 = &"no surface below";
			*why = "no surface below";
			goto LAB_02981518;
		}
		*touchGap = fStack_1f0;
		*touchOver = pSStack_200;
		func_0x026009b8();
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar36 = Wardraft_Interaction_ItemPlacement.MaxPenetration(g,mask);
		System_Collections_Generic_List<object>.GetEnumerator(auStack_198,this, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		SStack_f0._version = (int)fStack_18c;
		SStack_f0._index = (int)fStack_190;
		SStack_f0._list = CONCAT44(auStack_198._4_4_,auStack_198._0_4_);
		SStack_f0._current = CONCAT44(fStack_184,fStack_188);
		bVar18 = 0;
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), pIVar8 = SStack_f0._current, bVar2) {
			UnityEngine_Collider.get_bounds(auStack_198,SStack_f0._current);
			UStack_160.m_Center.y = (float)auStack_198._4_4_;
			UStack_160.m_Center.x = (float)auStack_198._0_4_;
			UStack_160.m_Extents.y = fStack_188;
			UStack_160.m_Extents.z = fStack_184;
			UStack_160.m_Center.z = fStack_190;
			UStack_160.m_Extents.x = fStack_18c;
			UnityEngine_Bounds.Expand(&UStack_160,0.1);
			fVar30 = UStack_160.m_Extents.z;
			fVar34 = UStack_160.m_Extents.y;
			fVar31 = UStack_160.m_Extents.x;
			center.z = UStack_160.m_Center.z;
			center.x = UStack_160.m_Center.x;
			center.y = UStack_160.m_Center.y;
			UVar43 = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			halfExtents.y = fVar34;
			halfExtents.x = fVar31;
			halfExtents.z = fVar30;
			pUVar6 = UnityEngine_Physics.OverlapBox(center,halfExtents,UVar43,mask,1);
			uVar16 = pUVar6.Length;
			if (0 < (int)uVar16) {
				uVar22 = 0;
				do {
					__this_03 = pUVar6[(int)uVar22];
					if (((__this_03.klass._2).naturalAligment < (byte)UnityEngine_TerrainCollider_TypeInfo[0x130]) || ((__this_03.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] != UnityEngine_TerrainCollider_TypeInfo)) {
						pUVar7 = UnityEngine_Component.get_transform(__this_03);
						parent = UnityEngine_Component.get_transform(g);
						bVar2 = UnityEngine_Transform.IsChildOf(pUVar7,parent);
						if (!bVar2) {
							pUVar7 = UnityEngine_Component.get_transform(pIVar8);
							UVar41 = UnityEngine_Transform.get_position(pUVar7);
							pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar30 = (pUVar14.downVector).x;
							fVar34 = (pUVar14.downVector).y;
							fVar31 = (pUVar14.downVector).z;
							pUVar7 = UnityEngine_Component.get_transform(pIVar8);
							UVar43 = UnityEngine_Transform.get_rotation(pUVar7);
							pUVar7 = UnityEngine_Component.get_transform(__this_03);
							UVar42 = UnityEngine_Transform.get_position(pUVar7);
							pUVar7 = UnityEngine_Component.get_transform(__this_03);
							rotationB = UnityEngine_Transform.get_rotation(pUVar7);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							positionA.x = UVar41.x + fVar30 * 0.02;
							positionA.y = UVar41.y + fVar34 * 0.02;
							positionA.z = UVar41.z + fVar31 * 0.02;
							method_00 = &uStack_174;
							bVar2 = UnityEngine_Physics.ComputePenetration(pIVar8,positionA,UVar43, __this_03,UVar42,rotationB,&UStack_170, (float *)method_00);
							bVar18 = bVar18 | bVar2;
						}
					}
					uVar19 = (uint)pUVar6.Length;
					uVar16 = (ulonglong)uVar19;
					uVar22 = uVar22 + 1;
				} while ((int)uVar22 < (int)uVar19);
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		pSVar11 = "";
		pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(g,false,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
		if (pSVar4 == null) goto LAB_02981f2c;
		uVar22 = (uint)pSVar4.Length;
		if ((int)uVar22 < 1) {
		LAB_02981b14:
			fVar31 = NAN;
		}
		else {
			uVar19 = 0;
			bVar2 = false;
			fVar35 = 0.0;
			fVar30 = 0.0;
			fVar25 = 0.0;
			fVar34 = 0.0;
			fVar33 = 0.0;
			fVar31 = 0.0;
			do {
				if (uVar22 <= uVar19) goto LAB_02981f30;
				__this_02 = pSVar4[(int)uVar19];
				if (__this_02 == null) goto LAB_02981f2c;
				bVar3 = UnityEngine_Renderer.get_enabled(__this_02);
				if ((bVar3) && (__this_02.klass != UnityEngine_ParticleSystemRenderer_TypeInfo)) {
					if (bVar2) {
						UnityEngine_Renderer.get_bounds(auStack_198,__this_02);
						fVar38 = (float)auStack_198._0_4_ - fStack_18c;
						fVar39 = (float)auStack_198._4_4_ - fStack_188;
						fVar40 = fStack_190 - fStack_184;
						fVar37 = (float)auStack_198._0_4_ + fStack_18c;
						fVar24 = fVar31 - fVar25;
						if (fVar38 <= fVar31 - fVar25) {
							fVar24 = fVar38;
						}
						fVar27 = (float)auStack_198._4_4_ + fStack_188;
						fVar26 = fVar33 - fVar30;
						if (fVar39 <= fVar33 - fVar30) {
							fVar26 = fVar39;
						}
						fVar29 = fStack_190 + fStack_184;
						fVar28 = fVar34 - fVar35;
						if (fVar40 <= fVar34 - fVar35) {
							fVar28 = fVar40;
						}
						fVar32 = fVar25 + fVar31;
						if (fVar25 + fVar31 <= fVar38) {
							fVar32 = fVar38;
						}
						fVar31 = fVar30 + fVar33;
						if (fVar30 + fVar33 <= fVar39) {
							fVar31 = fVar39;
						}
						fVar30 = fVar35 + fVar34;
						if (fVar35 + fVar34 <= fVar40) {
							fVar30 = fVar40;
						}
						fVar35 = (fVar32 - fVar24) * 0.5;
						fVar38 = (fVar31 - fVar26) * 0.5;
						fVar39 = (fVar30 - fVar28) * 0.5;
						fVar31 = (fVar24 + fVar35) - fVar35;
						fVar35 = fVar35 + fVar24 + fVar35;
						fVar33 = (fVar26 + fVar38) - fVar38;
						fVar38 = fVar38 + fVar26 + fVar38;
						fVar34 = (fVar28 + fVar39) - fVar39;
						if (fVar37 <= fVar31) {
							fVar31 = fVar37;
						}
						if (fVar27 <= fVar33) {
							fVar33 = fVar27;
						}
						if (fVar29 <= fVar34) {
							fVar34 = fVar29;
						}
						fVar39 = fVar39 + fVar28 + fVar39;
						if (fVar35 <= fVar37) {
							fVar35 = fVar37;
						}
						if (fVar38 <= fVar27) {
							fVar38 = fVar27;
						}
						if (fVar39 <= fVar29) {
							fVar39 = fVar29;
						}
						fVar25 = (fVar35 - fVar31) * 0.5;
						fVar30 = (fVar38 - fVar33) * 0.5;
						fVar35 = (fVar39 - fVar34) * 0.5;
						fVar31 = fVar31 + fVar25;
						fVar34 = fVar34 + fVar35;
						fVar33 = fVar33 + fVar30;
					}
					else {
						UnityEngine_Renderer.get_bounds(auStack_198,__this_02);
						fVar31 = (float)auStack_198._0_4_;
						fVar34 = fStack_190;
						fVar30 = fStack_188;
						fVar33 = (float)auStack_198._4_4_;
						fVar35 = fStack_184;
						fVar25 = fStack_18c;
					}
					bVar2 = true;
				}
				uVar22 = (uint)pSVar4.Length;
				uVar19 = uVar19 + 1;
			} while ((int)uVar19 < (int)uVar22);
			if (!bVar2) goto LAB_02981b14;
			if ((Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			from_00.y = (fVar33 - fVar30) + 0.5;
			from_00.x = fVar31;
			from_00.z = fVar34;
			bVar2 = Wardraft_Dev_GunSpawnRestSelfTest.Down(from_00,mask,g,&UStack_d0,method_00);
			if (!bVar2) goto LAB_02981b14;
			UVar41 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			pUVar5 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
			if (pUVar5 == null) goto LAB_02981f2c;
			pSVar11 = UnityEngine_Object.get_name(pUVar5);
			fVar31 = ((fVar33 - fVar30) - UVar41.y) * 100.0;
		}
		pSVar4 = func_0x02600adc(object___TypeInfo,9);
		auStack_198._0_4_ = fStack_1f0 * 100.0;
		pIVar8 = func_0x02600b74(float_TypeInfo,auStack_198);
		if (pSVar4 == null) {
		LAB_02981f2c:
			ThrowNullReferenceException();
		}
		if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) {
		LAB_02981f5c:
			uVar12 = func_0x02600cac();
			FUN_02600b5c(uVar12,0);
		}
		if ((int)pSVar4.Length != 0) {
			pSVar4[0] = pIVar8;
			func_0x026009b8(pSVar4.m_Items,pIVar8);
			if ((pSStack_200 != null) && (lVar9 = func_0x02600b70(pSStack_200,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
			if (1 < (uint)pSVar4.Length) {
				pSVar4[1] = pSStack_200;
				func_0x026009b8(pSVar4.m_Items + 1,pSStack_200);
				fStack_19c = fStack_1f4 * 100.0;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_19c);
				if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
				if (2 < (uint)pSVar4.Length) {
					pSVar4[2] = pIVar8;
					func_0x026009b8(pSVar4.m_Items + 2,pIVar8);
					fStack_1a0 = fVar36 * 100.0;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_1a0);
					if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
					if (3 < (uint)pSVar4.Length) {
						pSVar4[3] = pIVar8;
						func_0x026009b8(pSVar4.m_Items + 3,pIVar8);
						abStack_1a4[0] = bVar18;
						pIVar8 = func_0x02600b74(bool_TypeInfo,abStack_1a4);
						if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
						if (4 < (uint)pSVar4.Length) {
							pSVar4[4] = pIVar8;
							func_0x026009b8(pSVar4.m_Items + 4,pIVar8);
							fStack_1a8 = fVar31;
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_1a8);
							if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
							if (5 < (uint)pSVar4.Length) {
								pSVar4[5] = pIVar8;
								func_0x026009b8(pSVar4.m_Items + 5,pIVar8);
								if ((pSVar11 != null) && (lVar9 = func_0x02600b70(pSVar11,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
								if (6 < (uint)pSVar4.Length) {
									pSVar4[6] = pSVar11;
									func_0x026009b8(pSVar4.m_Items + 6,pSVar11);
									iStack_1ac = this._size;
									pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_1ac);
									if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
									if (7 < (uint)pSVar4.Length) {
										pSVar4[7] = pIVar8;
										func_0x026009b8(pSVar4.m_Items + 7,pIVar8);
										if ((Wardraft_Dev_GunSpawnRestSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										format = "closest underside point {0:F1} cm over {1}, deepest {2:F1} cm, {3:F1} cm inside a prop, prop contact {4}; visible bottom {5:F1} cm over {6} (colliders {7}: {8})";
										pSVar11 = ",";
										__this_01 = Wardraft_Dev_GunSpawnRestSelfTest_<>c. __9__24_0;
										if (__this_01 == null) {
											if ((Wardraft_Dev_GunSpawnRestSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											object = Wardraft_Dev_GunSpawnRestSelfTest_<>c.__9;
											__this_01 =  func_0x02600c80(System_Func<Collider,_string>_TypeInfo);
											System_Func<object,_object>.ctor(__this_01,object, (longlong) Method_Wardraft_Dev_GunSpawnRestSelfTest_<>c_<Rests>b__24_0__, 0x0);
											ppSVar10 = &Wardraft_Dev_GunSpawnRestSelfTest_<>c. __9__24_0;
											*ppSVar10 = __this_01;
											func_0x026009b8(ppSVar10,__this_01);
										}
										source = System_Linq_Enumerable.Select<object,_object>(this, __this_01,  Method_System_Linq_Enumerable_Select<Collider,_string>__);
										source_00 = System_Linq_Enumerable.Distinct<object>(source, Method_System_Linq_Enumerable_Distinct<string>__);
										values =  System_Linq_Enumerable.Take<object>(source_00,6,  Method_System_Linq_Enumerable_Take<string>__);
										pSVar11 = System_String.Join(pSVar11,values);
										if ((pSVar11 != null) && (lVar9 = func_0x02600b70(pSVar11,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02981f5c;
										if (8 < (uint)pSVar4.Length) {
											pSVar4[8] = pSVar11;
											func_0x026009b8(pSVar4.m_Items + 8,pSVar11);
											pSVar11 = System_String.Format(format,pSVar4);
											*why = pSVar11;
											func_0x026009b8();
											if (bVar18 == 0) {
												if (0.02 < fStack_1f0) {
													return false;
												}
												if (fStack_1f0 < -0.03) {
													return false;
												}
											}
											return -0.03 <= fStack_1f4 && fVar36 <= 0.01;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02981f30:
		ThrowIndexOutOfRangeException();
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
		Wardraft_Dev_GunSpawnRestSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_GunSpawnRestSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_GunSpawnRestSelfTest_TypeInfo.static_fields;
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

