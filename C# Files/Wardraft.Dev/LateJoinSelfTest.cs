// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class LateJoinSelfTest.Fake : ICombatTransport // TypeDefIndex: 1208
{
	// Fields
	public readonly int actor; // 0x10
	public readonly List<CombatNetwork> peers; // 0x18
	public Func<CombatMessage, bool> Drop; // 0x20

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }

	// Methods

	public void .ctor(int a)
	{
		System_Collections_Generic_List_CombatNetwork__o *__this_00;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatNetwork>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<CombatNetwork>__ctor__);
		this.peers = __this_00;
		func_0x026009b8(&this.peers,__this_00);
		System_Object.ctor(this);
		this.actor = a;
		return;
	}

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public bool IsActorInRoom(int a)
	{
		return true;
	}

	public string GetPlayerName(int a)
	{
		System_String_o *pSVar1;
		int iStack_14;

		iStack_14 = a;
		pSVar1 = System_Int32.ToString((int)&iStack_14);
		pSVar1 = System_String.Concat("P",pSVar1);
		return pSVar1;
	}

	public void Send(CombatMessage kind, byte[] payload, int target = 0)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		ulong uVar3;
		System_Func_CombatMessage__bool__o *pSVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		pSVar4 = this.Drop;
		if ((pSVar4 == null) || (uVar3 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,kind,pSVar4.method), (uVar3 & 1) == 0)) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.peers,  Method_System_Collections_Generic_List<CombatNetwork>_GetEnumerator__);
		LAB_02a3d7f4:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_MoveNext__);
			__this_00 = SStack_58._current;
			if (bVar1) {
				if (target != 0) goto code_r0x02a3d80c;
				goto LAB_02a3d82c;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_Dispose__);
		}
		return;
		code_r0x02a3d80c:
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_58._current);
		if (iVar2 == target) {
		LAB_02a3d82c:
			Wardraft_Combat_CombatNetwork.OnMessage(__this_00,kind,this.actor,payload);
		}
		goto LAB_02a3d7f4;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class LateJoinSelfTest.<>c // TypeDefIndex: 1209
{
	// Fields
	public static readonly LateJoinSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__26_2; // 0x8
	public static Func<int, GunData> <>9__26_3; // 0x10
	public static Func<CombatMessage, bool> <>9__26_0; // 0x18
	public static Func<int, GunData> <>9__26_4; // 0x20
	public static Func<CombatMessage, bool> <>9__26_1; // 0x28

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LateJoinSelfTest___c_o *this;
		Wardraft_Dev_LateJoinSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_LateJoinSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <A2>b__26_2(int _)
	{
		return 0x0;
	}

	internal GunData <A2>b__26_3(int _)
	{
		return 0x0;
	}

	internal bool <A2>b__26_0(CombatMessage k)
	{
		return k == 0xa3;
	}

	internal GunData <A2>b__26_4(int _)
	{
		return 0x0;
	}

	internal bool <A2>b__26_1(CombatMessage k)
	{
		return k == 0xa6;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LateJoinSelfTest.<>c__DisplayClass27_0 // TypeDefIndex: 1210
{
	// Fields
	public HashSet<int> inRoom; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <A3A4>b__0(int a)
	{
		undefined4 uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		int iVar5;
		System_Collections_Generic_HashSet_int__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		int iVar16;
		uint uVar17;

		pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
		pSVar6 = this.inRoom;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_04683804(pSVar6,a,*(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_0467f0dc:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar16 = 0;
			if (uVar17 != 0) {
				iVar16 = iVar5 / (int)uVar17;
			}
			uVar3 = iVar5 - iVar16 * uVar17;
			if (uVar17 <= uVar3) {
		LAB_0467f09c:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar3] - 1;
			if (-1 < (int)uVar17) {
				pSVar15 = pSVar6._slots;
				if (pSVar15 == null) goto LAB_0467f0dc;
				uVar10 = pSVar15.Length;
				iVar16 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					if ((&pSVar15[0].hashCode)[(ulong)uVar17 * 3] == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_0467f0dc;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
						uVar1 = *(undefined4 *)((long)&pSVar15[0].value + (ulong)uVar17 * 0xc);
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar2._0_1_ = (pSVar11._2).rank;
						uVar2._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar2;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_0467f038;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_0467f038:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,uVar1,a,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar15.Length;
					}
					if ((int)(uint)uVar10 <= iVar16) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02600b5c(__this_00,pMVar4);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					uVar17 = (&pSVar15[0].next)[(ulong)uVar17 * 3];
					iVar16 = iVar16 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LateJoinSelfTest.<A1>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1211
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool legacy; // 0x20
	public LateJoinSelfTest <>4__this; // 0x28
	private int[] <actors>5__2; // 0x30
	private Vector3[] <origins>5__3; // 0x38
	private int <coll0>5__4; // 0x40
	private int <disagree>5__5; // 0x44
	private int <spawned>5__6; // 0x48
	private int <wrongBlock>5__7; // 0x4C
	private int <joinerProblems>5__8; // 0x50
	private int <joins>5__9; // 0x54
	private int <round>5__10; // 0x58
	[TupleElementNames(new[] { "actor", "id", "key" })]
	private List<ValueTuple<int, int, string>> <mine>5__11; // 0x60
	private int <actor>5__12; // 0x68
	private FakeItemServer.Client <jc>5__13; // 0x70
	private ItemNetwork <jcore>5__14; // 0x78
	private NetworkedGrabbable <pistol>5__15; // 0x80
	private NetworkedGrabbable <knife>5__16; // 0x88
	[TupleElementNames(new[] { "c", "core" })]
	private ValueTuple<FakeItemServer.Client, ItemNetwork> <a>5__17; // 0x90
	[TupleElementNames(new[] { "c", "core" })]
	private ValueTuple<FakeItemServer.Client, ItemNetwork> <b>5__18; // 0xA0
	private MethodInfo <send>5__19; // 0xB0
	[TupleElementNames(new[] { "c", "core" })]
	private ValueTuple<FakeItemServer.Client, ItemNetwork> <c>5__20; // 0xB8
	private bool <seen>5__21; // 0xC8
	private int <lf0>5__22; // 0xCC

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
		long lVar1;
		UnityEngine_Quaternion_o UVar2;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_int__int__object__o item_00;
		Il2CppType *handle;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		Wardraft_Dev_FakeItemServer_o *__this_01;
		System_Collections_Generic_List_ValueTuple_int__int__string___o *pSVar7;
		System_Type_o *__this_02;
		System_Reflection_MethodInfo_o *pSVar8;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_03;
		System_Object_array *parameters;
		long lVar9;
		System_Collections_Generic_List_int__o *__this_04;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		System_Collections_Generic_List_GameObject__o *pSVar14;
		Wardraft_Network_Items_ItemNetwork_o *pWVar15;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar16;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *pIVar20;
		System_String_o *pSVar21;
		System_String_o **ppSVar22;
		System_String_o *pSVar23;
		undefined8 uVar24;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar25;
		int iVar26;
		ulong uVar27;
		UnityEngine_GameObject_array *pUVar28;
		UnityEngine_Vector3_array *pUVar29;
		System_ValueTuple_FakeItemServer_Client__ItemNetwork__array *pSVar30;
		System_Int32_array *pSVar31;
		System_ValueTuple_int__int__string__array *pSVar32;
		UnityEngine_Vector3_StaticFields *pUVar33;
		uint uVar34;
		ulong uVar35;
		System_Reflection_MethodInfo_o **ppSVar36;
		System_Text_StringBuilder_o *__this_05;
		Wardraft_Dev_FakeItemServer_o **ppWVar37;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar38;
		System_Int32_array **ppSVar39;
		Wardraft_Dev_FakeItemServer_Client_o **ppWVar40;
		UnityEngine_Vector3_array **ppUVar41;
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *pSVar42;
		long lVar43;
		Wardraft_Dev_LateJoinSelfTest_o *__this_06;
		undefined8 *puVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Vector3_o position_03;
		UnityEngine_Vector3_o position_04;
		System_ValueTuple_object__object__o SVar52;
		System_ValueTuple_FakeItemServer_Client__ItemNetwork__o SVar53;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_2b0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_280;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_250;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_220;
		System_ValueTuple_object__object__o SStack_1f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1e0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_180;
		System_Collections_Generic_List_Enumerator_T__o SStack_160;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_148;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_128;
		undefined1 auStack_120 [15];
		uint uStack_111;
		undefined4 uStack_10d;
		undefined8 uStack_100;
		undefined7 uStack_f8;
		undefined4 uStack_f1;
		undefined8 uStack_e8;
		undefined7 uStack_e0;
		undefined4 uStack_d9;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_b8;
		long lStack_a8;

		lVar1 = tpidr_el0;
		lStack_a8 = *(long *)(lVar1 + 0x28);
		SStack_180._list = 0x0;
		SStack_180._index = 0;
		SStack_180._version = 0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		SStack_140._list = 0x0;
		pWStack_128 = 0x0;
		SStack_140._current = 0x0;
		SStack_160._index = 0;
		SStack_160._version = 0;
		SStack_160._list = 0x0;
		pWStack_148 = 0x0;
		SStack_160._current = 0x0;
		SStack_180._current = 0x0;
		if (10 < (uint)this.__1__state) {
			bVar3 = false;
			goto LAB_02a4014c;
		}
		__this_06 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_06 != null) {
				__this_05 = __this_06.r;
				ppSVar22 = &"FIXED";
				if (this.legacy != false) {
					ppSVar22 = &"LEGACY (v63 ids)";
				}
				pSVar21 = System_String.Concat("A1 item ids, actors 1 / 65 / 129, ",*ppSVar22);
				if (__this_05 != null) {
					System_Text_StringBuilder.AppendLine(__this_05,pSVar21);
					Wardraft_Network_Items_ItemNetwork.LegacyIdAllocation = this.legacy;
					__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
					Wardraft_Dev_FakeItemServer.ctor(__this_01);
					ppWVar37 = &__this_06.server;
					*ppWVar37 = __this_01;
					func_0x026009b8(ppWVar37,__this_01);
					pSVar31 = func_0x02600adc(int___TypeInfo,3);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar31, _Field_<PrivateImplementationDetails>_56F33CA4AAE50A699666BB0E910C3AA9E49A659214C51B6EA9CC7DF4A355FE27);
					ppSVar39 = &this._actors_5__2;
					*ppSVar39 = pSVar31;
					func_0x026009b8(ppSVar39,pSVar31);
					pUVar29 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
					if (pUVar29 != null) {
						uVar34 = (uint)pUVar29.Length;
						if (uVar34 != 0) {
							pUVar29[0].z = 4000.0;
							pUVar29[0].x = 4000.0;
							pUVar29[0].y = 400.0;
							if (uVar34 != 1) {
								pUVar29[1].z = 4000.0;
								pUVar29[1].x = 4100.0;
								pUVar29[1].y = 400.0;
								if (2 < uVar34) {
									pUVar29[2].z = 4000.0;
									pUVar29[2].x = 4200.0;
									pUVar29[2].y = 400.0;
									ppUVar41 = &this._origins_5__3;
									*ppUVar41 = pUVar29;
									func_0x026009b8(ppUVar41);
									pSVar31 = this._actors_5__2;
									if (pSVar31 != null) {
										lVar9 = 0;
										uVar35 = 0xffffffffffffffff;
										lVar43 = 0x20;
										do {
											uVar27 = uVar35 + 1;
											if ((long)(int)pSVar31.Length <= (long)uVar27) {
												if (__this_06.nets != null) {
													System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_d0, __this_06.nets,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
													SStack_140._version._3_1_ = SStack_d0._version._3_1_;
													SStack_140._8_7_ = SStack_d0._8_7_;
													SStack_140._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
													SStack_140._current =  CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
													pWStack_128 = pWStack_b8;
													while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__), bVar3) {
														Wardraft_Dev_FakeItemServer.Join(*ppWVar37, SStack_140._current);
													}
													System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
													pIVar18 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar18,0.6);
													this.__2__current = pIVar18;
													func_0x026009b8(&this.__2__current,pIVar18);
													bVar3 = true;
													this.__1__state = 1;
													goto LAB_02a4014c;
												}
												break;
											}
											pUVar12 = UnityEngine_GameObject.CreatePrimitive(3);
											if (pUVar12 == null) break;
											pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
											pUVar29 = *ppUVar41;
											if (pUVar29 == null) break;
											if ((uint)pUVar29.Length <= uVar27) goto LAB_02a40190;
											uVar24 = *(undefined8 *)((long)&pUVar29[0].x + lVar9);
											fVar49 = *(float *)((long)&pUVar29[0].z + lVar9);
											if (pUVar13 == null) break;
											pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar45 = (pUVar33.downVector).x;
											uVar47 = (pUVar33.downVector).y;
											value.z = fVar49 + (pUVar33.downVector).z * 0.5;
											value.x = (float)uVar24 + (float)uVar45 * 0.5;
											value.y = (float)((ulong)uVar24 >> 0x20) + (float)uVar47 * 0.5;
											UnityEngine_Transform.set_position(pUVar13,value);
											pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
											if (pUVar13 == null) break;
											value_00.z = 40.0;
											value_00.x = 40.0;
											value_00.y = 1.0;
											UnityEngine_Transform.set_localScale(pUVar13,value_00);
											pMVar25 = Method_System_Collections_Generic_List<GameObject>_Add__;
											pSVar14 = __this_06.made;
											if (pSVar14 == null) break;
											pUVar28 = pSVar14._items;
											pSVar14._version = pSVar14._version + 1;
											if (pUVar28 == null) break;
											uVar34 = pSVar14._size;
											if (uVar34 < (uint)pUVar28.Length) {
												pSVar14._size = uVar34 + 1;
												pUVar28[(int)uVar34] = pUVar12;
												func_0x026009b8(pUVar28.m_Items + (int)uVar34,pUVar12);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar14, pUVar12, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
											}
											pSVar31 = *ppSVar39;
											if (pSVar31 == null) break;
											if ((uint)pSVar31.Length <= uVar27) goto LAB_02a40190;
											if (*ppWVar37 == null) break;
											pWVar17 = Wardraft_Dev_FakeItemServer.AddClient(*ppWVar37,*(int *)((long)pSVar31.m_Items + lVar43 + -0x20));
											pSVar31 = *ppSVar39;
											if (pSVar31 == null) break;
											if ((uint)pSVar31.Length <= uVar27) goto LAB_02a40190;
											pSVar21 = System_Int32.ToString((int)pSVar31 + (int)lVar43);
											pSVar21 = System_String.Concat("LJ",pSVar21);
											pWVar15 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
											Wardraft_Network_Items_ItemNetwork.ctor(pWVar15,pWVar17,pSVar21);
											pUVar29 = *ppUVar41;
											if (pUVar29 == null) break;
											uVar35 = uVar35 + 1;
											if ((uint)pUVar29.Length <= uVar35) goto LAB_02a40190;
											if (pWVar15 == null) break;
											uVar24 = *(undefined8 *)((long)&pUVar29[0].x + lVar9);
											fVar49 = *(float *)((long)&pUVar29[0].z + lVar9);
											(pWVar15._WorldOrigin_k__BackingField).x = (float)(int)uVar24;
											(pWVar15._WorldOrigin_k__BackingField).y = (float)(int)((ulong)uVar24 >> 0x20);
											(pWVar15._WorldOrigin_k__BackingField).z = fVar49;
											if (pWVar17 == null) break;
											pWVar17.Core = pWVar15;
											func_0x026009b8(&pWVar17.Core,pWVar15);
											pSVar42 = __this_06.nets;
											SStack_d0._8_7_ = 0;
											SStack_d0._version._3_1_ = 0;
											SStack_d0._list._0_4_ = 0;
											SStack_d0._list._4_4_ = 0;
											System_ValueTuple<object,_object>.ctor(&SStack_d0, pWVar17,pWVar15,  Method_System_ValueTuple<FakeItemServer_Client,_ItemNetwork>__ctor__);
											pMVar25 = Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Add__;
											if (pSVar42 == null) break;
											item.Item1._4_4_ = SStack_d0._list._4_4_;
											item.Item1._0_4_ = (int)SStack_d0._list;
											item.Item2._0_7_ = SStack_d0._8_7_;
											item.Item2._7_1_ = SStack_d0._version._3_1_;
											pSVar30 = pSVar42._items;
											pSVar42._version = pSVar42._version + 1;
											if (pSVar30 == null) break;
											uVar34 = pSVar42._size;
											if (uVar34 < (uint)pSVar30.Length) {
												pSVar42._size = uVar34 + 1;
												pSVar30[(int)uVar34].Item1 =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
												pSVar30[(int)uVar34].Item2 =  CONCAT17(SStack_d0._version._3_1_,SStack_d0._8_7_);
												func_0x026009b8(pSVar30.m_Items + (int)uVar34,0);
											}
											else {
												System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar42,item, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
											}
											pSVar31 = *ppSVar39;
											lVar9 = lVar9 + 0xc;
											lVar43 = lVar43 + 4;
										} while (pSVar31 != null);
									}
									goto LAB_02a3fe04;
								}
							}
						}
						goto LAB_02a40190;
					}
				}
			}
			goto LAB_02a3fe04;
		case 1:
			this.__1__state = -1;
			iVar6 = Wardraft_Network_Items_ItemNetwork. _IdCollisions_k__BackingField;
			this._spawned_5__6 = 0;
			this._wrongBlock_5__7 = 0;
			this._coll0_5__4 = iVar6;
			this._disagree_5__5 = 0;
			__this_04 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(__this_04,Method_System_Collections_Generic_List<int>__ctor__);
			this._round_5__10 = 0;
			goto code_r0x02a3f6f4;
		case 2:
			pSVar7 = this._mine_5__11;
			this.__1__state = -1;
			if (pSVar7 == null) goto LAB_02a3fe04;
			FUN_0357b804(&SStack_d0,pSVar7, Method_System_Collections_Generic_List<ValueTuple<int,_int,_string>>_GetEnumerator__);
			SStack_160._version._3_1_ = SStack_d0._version._3_1_;
			SStack_160._8_7_ = SStack_d0._8_7_;
			SStack_160._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
			SStack_160._current = CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
			pWStack_148 = pWStack_b8;
			while (uVar35 = FUN_0444c4d8(&SStack_160, Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int,_string>>_MoveNext__), pWVar15 = pWStack_148, (uVar35 & 1) != 0) {
				if (__this_06.nets == null)
				{
					ThrowNullReferenceException();
				}
				iVar6 = (int)SStack_160._current;
				iVar26 = SStack_160._current._4_4_;
				System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_d0,__this_06.nets,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
				SStack_140._version._3_1_ = SStack_d0._version._3_1_;
				SStack_140._8_7_ = SStack_d0._8_7_;
				SStack_140._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
				SStack_140._current = CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
				pWStack_128 = pWStack_b8;
				while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__), __this_00 = pWStack_128, bVar3) {
					pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWStack_128,iVar26);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar16,null);
					if (bVar3) {
						pSVar21 = Wardraft_Network_Items_ItemNetwork.RuntimeKey(__this_00,pWVar16);
					}
					else {
						pSVar21 = 0x0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
					if (((bVar3) || (bVar3 = System_String.op_Inequality(pSVar21,pWVar15), bVar3)) || (iVar5 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(__this_00,pWVar16), iVar5 != iVar6)) {
						this._disagree_5__5 = this._disagree_5__5 + 1;
					}
				}
				System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<int,_int,_object>>.Dispose(&SStack_160,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int,_string>>_Dispose__);
			this._mine_5__11 = 0x0;
			func_0x026009b8(&this._mine_5__11,0);
			iVar6 = this._round_5__10 + 1;
			this._round_5__10 = iVar6;
			if (0x27 < iVar6) {
				SStack_d0._list._0_4_ = this._spawned_5__6;
				pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_d0);
				auStack_120._0_4_ = Wardraft_Network_Items_ItemNetwork._IdCollisions_k__BackingField - this._coll0_5__4;
				pIVar19 = func_0x02600b74(int_TypeInfo,auStack_120);
				uStack_e8 = CONCAT44(uStack_e8._4_4_,this._disagree_5__5);
				pIVar20 = func_0x02600b74(int_TypeInfo,&uStack_e8);
				pSVar21 = System_String.Format("same-frame spawns: {0}, collisions {1}, disagreements {2}",pIVar18,pIVar19,pIVar20);
				if (__this_06 != null) {
					Wardraft_Dev_LateJoinSelfTest.Note(__this_06,pSVar21,pIVar19);
					pSVar42 = __this_06.nets;
					if (pSVar42 != null) {
						uVar34 = 0;
						puVar44 = (undefined8 *)((ulong)&WStack_1e0 | 1);
						do {
							SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(pSVar42,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
							pWVar15 = SVar52.Item2;
							if (uVar34 == 0x96) {
								if (pWVar15 != null) {
									Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar15);
									pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
									this.__2__current = pIVar18;
									func_0x026009b8(&this.__2__current,pIVar18);
									iVar6 = 3;
									goto LAB_02a40144;
								}
								break;
							}
							pUVar29 = this._origins_5__3;
							if (pUVar29 == null) break;
							if ((int)pUVar29.Length == 0) goto LAB_02a40190;
							fVar49 = pUVar29[0].x;
							fVar51 = pUVar29[0].y;
							fVar50 = pUVar29[0].z;
							UVar2 = UnityEngine_Quaternion.identityQuaternion;
							auStack_120._0_8_ = 0x0;
							auStack_120._8_7_ = 0;
							uStack_111 = 0;
							SStack_d0._8_7_ = 0;
							SStack_d0._list._0_4_ = 0;
							SStack_d0._list._4_4_ = 0;
							SStack_d0._version._3_1_ = 0;
							SStack_d0._current._0_7_ = 0;
							if (pWVar15 == null) break;
							WStack_1e0.holdStill = true;
							*(undefined4 *)((long)puVar44 + 0xf) = 0;
							pSVar21 = "GlockMag";
							puVar44[1] = 0;
							*puVar44 = 0;
							WStack_1e0._25_8_ = 0;
							position_03.y = fVar51 + 0.1;
							position_03.z = (float)(uVar34 / 0xf) * 0.4 + 4.0 + fVar50;
							position_03.x = (float)(int)(uVar34 + uVar34 / 0xf + (uVar34 / 0xf) * -0x10) * 0.4 + -3.0 + fVar49;
							WStack_1e0.rounds = 1;
							WStack_1e0.exactPose = false;
							WStack_1e0._41_7_ = 0;
							WStack_1e0.grabWith._1_7_ = 0;
							WStack_1e0.reserve._0_1_ = 0;
							pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar15,pSVar21,position_03,UVar2,&WStack_1e0);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pWVar16,null);
							if (bVar3) {
								this._spawned_5__6 = this._spawned_5__6 + 1;
							}
							uVar34 = uVar34 + 1;
							pSVar42 = __this_06.nets;
						} while (pSVar42 != null);
					}
				}
				goto LAB_02a3fe04;
			}
		code_r0x02a3f6f4:
			pSVar7 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<int,_int,_string>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<int,_int,_object>>.ctor(pSVar7,  Method_System_Collections_Generic_List<ValueTuple<int,_int,_string>>__ctor__);
			this._mine_5__11 = pSVar7;
			func_0x026009b8(&this._mine_5__11,pSVar7);
			if ((__this_06 != null) && (pSVar42 = __this_06.nets, pSVar42 != null)) {
				lVar9 = 0;
				uVar35 = 0;
				puVar44 = (undefined8 *)((ulong)&WStack_1b0 | 1);
				do {
					if ((long)pSVar42._size <= (long)uVar35) {
						System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_d0,pSVar42,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
						SStack_140._version._3_1_ = SStack_d0._version._3_1_;
						SStack_140._8_7_ = SStack_d0._8_7_;
						SStack_140._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
						SStack_140._current = CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
						pWStack_128 = pWStack_b8;
						while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__), bVar3) {
							Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWStack_128);
						}
						System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
						pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar18,0.15);
						this.__2__current = pIVar18;
						func_0x026009b8(&this.__2__current,pIVar18);
						iVar6 = 2;
						goto LAB_02a40144;
					}
					ppSVar22 = &"Glock";
					if ((this._round_5__10 & 1U) != 0) {
						ppSVar22 = &"StoatA2";
					}
					pSVar21 = *ppSVar22;
					SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(pSVar42,(int)uVar35,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
					pUVar29 = this._origins_5__3;
					if (pUVar29 == null) break;
					if ((uint)pUVar29.Length <= uVar35) goto LAB_02a40190;
					fVar49 = *(float *)((long)&pUVar29[0].x + lVar9);
					fVar51 = *(float *)((long)&pUVar29[0].y + lVar9);
					fVar50 = *(float *)((long)&pUVar29[0].z + lVar9);
					iVar6 = this._round_5__10;
					UVar2 = UnityEngine_Quaternion.identityQuaternion;
					auStack_120._0_8_ = 0x0;
					auStack_120._8_7_ = 0;
					uStack_111 = 0;
					SStack_d0._8_7_ = 0;
					SStack_d0._list._0_4_ = 0;
					SStack_d0._list._4_4_ = 0;
					SStack_d0._version._3_1_ = 0;
					SStack_d0._current._0_7_ = 0;
					if (SVar52.Item2 == null) break;
					WStack_1b0.holdStill = true;
					WStack_1b0._25_8_ = 0;
					*(undefined4 *)((long)puVar44 + 0xf) = 0;
					puVar44[1] = 0;
					*puVar44 = 0;
					position_02.z = fVar50 + (float)(iVar6 / 10) * 0.6;
					position_02.y = fVar51 + 0.3;
					position_02.x = fVar49 + (float)(iVar6 % 10) * 0.6 + -3.0;
					WStack_1b0.rounds = 0;
					WStack_1b0.exactPose = false;
					WStack_1b0._41_7_ = 0;
					WStack_1b0.grabWith._1_7_ = 0;
					WStack_1b0.reserve._0_1_ = 0;
					pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(SVar52.Item2,pSVar21, position_02,UVar2,&WStack_1b0);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
					if (!bVar3) {
						pSVar31 = this._actors_5__2;
						this._spawned_5__6 = this._spawned_5__6 + 1;
						if (pSVar31 == null) break;
						if ((uint)pSVar31.Length <= uVar35) goto LAB_02a40190;
						if (pWVar16 == null) break;
						pSVar7 = this._mine_5__11;
						SStack_d0._8_7_ = 0;
						SStack_d0._version._3_1_ = 0;
						SStack_d0._list._0_4_ = 0;
						SStack_d0._list._4_4_ = 0;
						System_ValueTuple<int,_int,_object>.ctor(&SStack_d0,pSVar31[uVar35], pWVar16.itemId,pSVar21, Method_System_ValueTuple<int,_int,_string>__ctor__);
						pMVar25 = Method_System_Collections_Generic_List<ValueTuple<int,_int,_string>>_Add__;
						if (pSVar7 == null) break;
						item_00.Item2 = SStack_d0._list._4_4_;
						item_00.Item1 = (int)SStack_d0._list;
						item_00.Item3._0_7_ = SStack_d0._8_7_;
						item_00.Item3._7_1_ = SStack_d0._version._3_1_;
						pSVar32 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar32 == null) break;
						uVar34 = pSVar7._size;
						if (uVar34 < (uint)pSVar32.Length) {
							pSVar7._size = uVar34 + 1;
							ppSVar22 = &pSVar32[(int)uVar34].Item3;
							*ppSVar22 = CONCAT17(SStack_d0._version._3_1_,SStack_d0._8_7_);
							pSVar32[(int)uVar34].Item1 = (int)SStack_d0._list;
							pSVar32[(int)uVar34].Item2 = SStack_d0._list._4_4_;
							func_0x026009b8(ppSVar22,0);
						}
						else {
							System_Collections_Generic_List<ValueTuple<int,_int,_object>>.AddWithResize(pSVar7,item_00, *(MethodInfo_347ACAC **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
						}
						if (this.legacy == false) {
							iVar6 = Wardraft_Network_Items_ItemNetwork.SpawnerOfId(pWVar16.itemId);
							pSVar31 = this._actors_5__2;
							if (pSVar31 == null) break;
							if ((uint)pSVar31.Length <= uVar35) goto LAB_02a40190;
							if (iVar6 != pSVar31[uVar35]) {
								this._wrongBlock_5__7 = this._wrongBlock_5__7 + 1;
							}
						}
					}
					uVar35 = uVar35 + 1;
					lVar9 = lVar9 + 0xc;
					pSVar42 = __this_06.nets;
				} while (pSVar42 !=  0x0);
			}
		LAB_02a3fe04:
			ThrowNullReferenceException();
		case 3:
			iVar6 = 1;
			iVar26 = 0;
			this._joinerProblems_5__8 = 0;
			this._joins_5__9 = 0;
			this.__1__state = -1;
			this._round_5__10 = 1;
			goto code_r0x02a3eb74;
		case 4:
			this.__1__state = -1;
			lVar9 = func_0x02600adc(System_ValueTuple<NetworkedGrabbable,_string>___TypeInfo,2);
			SStack_d0._8_7_ = 0;
			SStack_d0._version._3_1_ = 0;
			SStack_d0._list._0_4_ = 0;
			SStack_d0._list._4_4_ = 0;
			System_ValueTuple<object,_object>.ctor(&SStack_d0, this._pistol_5__15,"Glock", Method_System_ValueTuple<NetworkedGrabbable,_string>__ctor__);
			if (lVar9 == 0) goto LAB_02a3fe04;
			if (*(int *)(lVar9 + 0x18) != 0) {
				*(ulong *)(lVar9 + 0x28) = CONCAT17(SStack_d0._version._3_1_,SStack_d0._8_7_);
				*(undefined8 *)(lVar9 + 0x20) = CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
				func_0x026009b8((undefined8 *)(lVar9 + 0x20),0);
				auStack_120._0_8_ = 0x0;
				auStack_120._8_7_ = 0;
				uStack_111 = uStack_111 & 0xffffff00;
				System_ValueTuple<object,_object>.ctor(auStack_120, this._knife_5__16,"Knife", Method_System_ValueTuple<NetworkedGrabbable,_string>__ctor__);
				if (1 < *(uint *)(lVar9 + 0x18)) {
					*(ulong *)(lVar9 + 0x38) = CONCAT17((undefined1)uStack_111,auStack_120._8_7_);
					*(undefined8 *)(lVar9 + 0x30) = auStack_120._0_8_;
					func_0x026009b8((undefined8 *)(lVar9 + 0x30),0);
					if (0 < (int)*(ulong *)(lVar9 + 0x18)) {
						uVar35 = 0;
						uVar27 = *(ulong *)(lVar9 + 0x18) & 0xffffffff;
						puVar44 = (undefined8 *)(lVar9 + 0x28);
						do {
							if (uVar27 <= uVar35) goto LAB_02a40190;
							pUVar11 = puVar44[-1];
							pSVar21 = *puVar44;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
							if (bVar3) {
		code_r0x02a3e350:
								this._joinerProblems_5__8 = this._joinerProblems_5__8 + 1;
							}
							else {
								if ((__this_06 == null) || (__this_06.nets == null)) goto LAB_02a3fe04;
								SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
								if ((pUVar11 == null) || (SVar52.Item2 == null)) goto LAB_02a3fe04;
								pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(SVar52.Item2, *(int *)&pUVar11[1].monitor);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
								if (bVar3) goto code_r0x02a3e350;
								if (__this_06.nets == null) goto LAB_02a3fe04;
								SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
								if (SVar52.Item2 == null) goto LAB_02a3fe04;
								pSVar23 = Wardraft_Network_Items_ItemNetwork.RuntimeKey(SVar52.Item2,pWVar16);
								bVar3 = System_String.op_Inequality(pSVar23,pSVar21);
								if (bVar3) goto code_r0x02a3e350;
								if (__this_06.nets == null) goto LAB_02a3fe04;
								SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
								if (SVar52.Item2 == null) goto LAB_02a3fe04;
								iVar6 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(SVar52.Item2,pWVar16);
								if (iVar6 != this._actor_5__12) goto code_r0x02a3e350;
							}
							uVar27 = (ulong)*(uint *)(lVar9 + 0x18);
							uVar35 = uVar35 + 1;
							puVar44 = puVar44 + 2;
						} while ((long)uVar35 < (long)(int)*(uint *)(lVar9 + 0x18));
					}
					pSVar10 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar10,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
					if ((__this_06 != null) && (__this_06.nets != null)) {
						SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
						if ((SVar52.Item2 != null) && (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(SVar52.Item2,pSVar10), pSVar10 != null)) {
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_d0,pSVar10,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
							SStack_180._version._3_1_ = SStack_d0._version._3_1_;
							SStack_180._8_7_ = SStack_d0._8_7_;
							SStack_180._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
							SStack_180._current = CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
		code_r0x02a3e404:
							do {
								bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
								pIVar18 = SStack_180._current;
								if (!bVar3) goto code_r0x02a3eea0;
								SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
								if (SVar52.Item2 == null) {
									ThrowNullReferenceException(SVar52.Item1);
								}
								iVar6 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(SVar52.Item2, pIVar18);
								if (iVar6 == 1) {
									pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(this._jcore_5__14,*(int *)((long)pIVar18 + 0x20));
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
									if (!bVar3) {
										pSVar21 = Wardraft_Network_Items_ItemNetwork.RuntimeKey(this._jcore_5__14,pWVar16);
										SVar52 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
										if (SVar52.Item2 == null) {
											ThrowNullReferenceException(SVar52.Item1);
										}
										pSVar23 = Wardraft_Network_Items_ItemNetwork.RuntimeKey(SVar52.Item2, pIVar18);
										bVar3 = System_String.op_Inequality(pSVar21,pSVar23);
										if (!bVar3) goto code_r0x02a3e404;
									}
									this._joinerProblems_5__8 = this._joinerProblems_5__8 + 1;
								}
							} while( true );
						}
					}
					goto LAB_02a3fe04;
				}
			}
			goto LAB_02a40190;
		case 5:
			this.__1__state = -1;
			pSVar10 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar10,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			if ((this._jcore_5__14 == null) || (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(this._jcore_5__14,pSVar10), pSVar10 == null)) goto LAB_02a3fe04;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_d0,pSVar10,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			SStack_180._version._3_1_ = SStack_d0._version._3_1_;
			SStack_180._8_7_ = SStack_d0._8_7_;
			SStack_180._list =  CONCAT44(SStack_d0._list._4_4_,(int)SStack_d0._list);
			SStack_180._current = CONCAT17(SStack_d0._current._7_1_,SStack_d0._current._0_7_);
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar18 = SStack_180._current, bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pIVar18,null);
				if (bVar3) {
					pUVar11 =  UnityEngine_Component.get_gameObject(pIVar18);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar11);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			if ((__this_06 == null) || (pSVar42 = __this_06.nets, pSVar42 == null)) goto LAB_02a3fe04;
			System_Collections_Generic_List<ValueTuple<object,_object>>.RemoveAt(pSVar42,pSVar42._size + -1,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_RemoveAt__);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 6;
			break;
		case 6:
			this.__1__state = -1;
			this._jc_5__13 = 0x0;
			func_0x026009b8(&this._jc_5__13,0);
			this._jcore_5__14 = 0x0;
			func_0x026009b8(&this._jcore_5__14,0);
			this._pistol_5__15 = 0x0;
			func_0x026009b8(&this._pistol_5__15,0);
			this._knife_5__16 = 0x0;
			func_0x026009b8(&this._knife_5__16,0);
			iVar6 = this._round_5__10 + 1;
			this._round_5__10 = iVar6;
			if (0x10 < iVar6) {
				SStack_d0._list._0_4_ = this._spawned_5__6;
				iVar6 = Wardraft_Network_Items_ItemNetwork. _IdCollisions_k__BackingField;
				this._disagree_5__5 = this._joinerProblems_5__8 + this._disagree_5__5;
				iVar6 = iVar6 - this._coll0_5__4;
				pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_d0);
				auStack_120._0_4_ = this._joins_5__9;
				pIVar19 = func_0x02600b74(int_TypeInfo,auStack_120);
				pSVar21 = System_String.Format("{0} spawns + {1} bouncing joiners (actors 65-1089) spawning pistol + knife on arrival into a room with 150+ items: ",pIVar18,pIVar19);
				uStack_e8 = CONCAT44(uStack_e8._4_4_,iVar6);
				pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_e8);
				uStack_100 = CONCAT44(uStack_100._4_4_,this._disagree_5__5);
				pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_100);
				SStack_1f0.Item1._0_4_ = this._joinerProblems_5__8;
				pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1f0);
				pSVar23 = System_String.Format("spawn records that hit an existing id: {0}, items a screen shows wrong / missing: {1} (joiner checks {2})",pIVar18,pIVar19,pIVar20);
				pMVar25 = 0x0;
				pSVar21 = System_String.Concat(pSVar21,pSVar23);
				if (__this_06 == null) goto LAB_02a3fe04;
				Wardraft_Dev_LateJoinSelfTest.Note(__this_06,pSVar21,pMVar25);
				if (this.legacy == false) {
					if (iVar6 == 0) {
						bVar3 = this._disagree_5__5 == 0;
					}
					else {
						bVar3 = false;
					}
					uStack_e8 = CONCAT44(uStack_e8._4_4_,iVar6);
					pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_e8);
					uStack_100 = CONCAT44(uStack_100._4_4_,this._disagree_5__5);
					pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_100);
					pMVar25 = 0x0;
					pSVar21 = System_String.Format("A1 AFTER: 0 id collisions, every client agrees on every id ({0} / {1})",pIVar18,pIVar19);
					Wardraft_Dev_LateJoinSelfTest.Check(__this_06,bVar3,pSVar21,pMVar25);
					iVar6 = this._wrongBlock_5__7;
					SStack_1f0.Item1._0_4_ = iVar6;
					pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_1f0);
					pSVar21 = System_String.Format("A1 AFTER: every id is in its spawner's own block ({0} outside)",pIVar18);
					Wardraft_Dev_LateJoinSelfTest.Check(__this_06,iVar6 == 0,pSVar21,pMVar25);
					if (__this_06.nets == null) goto LAB_02a3fe04;
					SVar53 = (System_ValueTuple_FakeItemServer_Client__ItemNetwork__o) System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,0,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
					this._a_5__17 = SVar53;
					func_0x026009b8(&this._a_5__17,0);
					if (__this_06.nets == null) goto LAB_02a3fe04;
					SVar53 = (System_ValueTuple_FakeItemServer_Client__ItemNetwork__o) System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,1,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
					this._b_5__18 = SVar53;
					func_0x026009b8(&this._b_5__18,0);
					pUVar29 = this._origins_5__3;
					if (pUVar29 == null) goto LAB_02a3fe04;
					if ((int)pUVar29.Length == 0) goto LAB_02a40190;
					pWVar15 = (this._a_5__17).Item2;
					fVar51 = pUVar29[0].x;
					fVar49 = pUVar29[0].y;
					fVar50 = pUVar29[0].z;
					auStack_120._0_8_ = 0x0;
					auStack_120._8_7_ = 0;
					uStack_111 = 0;
					SStack_d0._8_7_ = 0;
					SStack_d0._list._0_4_ = 0;
					SStack_d0._list._4_4_ = 0;
					SStack_d0._version._3_1_ = 0;
					SStack_d0._current._0_7_ = 0;
					if (pWVar15 == null) goto LAB_02a3fe04;
					position_04.z = fVar50 + 5.0;
					WStack_280._25_8_ = 0;
					WStack_280.holdStill = true;
					position_04.x = fVar51 + 0.0;
					WStack_280.grabWith._1_7_ = 0;
					position_04.y = fVar49 + 0.3;
					WStack_280.exactPose = false;
					WStack_280.insertMag._1_7_ = 0;
					WStack_280._1_8_ = 0;
					WStack_280.chambered = false;
					WStack_280._17_3_ = 0;
					WStack_280.rounds = 0;
					WStack_280.reserve._0_1_ = 0;
					WStack_280._41_7_ = 0;
					pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar15,"Glock",position_04, UnityEngine_Quaternion.identityQuaternion, &WStack_280);
					this._knife_5__16 = pWVar16;
					func_0x026009b8(&this._knife_5__16,pWVar16);
					pWVar15 = (this._a_5__17).Item2;
					if (pWVar15 == null) goto LAB_02a3fe04;
					Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar15);
					pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
					this.__2__current = pIVar18;
					func_0x026009b8(&this.__2__current,pIVar18);
					iVar6 = 7;
					break;
				}
				if (iVar6 < 1) {
					bVar3 = 0 < this._disagree_5__5;
				}
				else {
					bVar3 = true;
				}
				SStack_d0._list._0_4_ = iVar6;
				pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_d0);
				auStack_120._0_4_ = this._disagree_5__5;
				pIVar19 = func_0x02600b74(int_TypeInfo,auStack_120);
				pMVar25 = 0x0;
				pSVar21 = System_String.Format("A1 BEFORE: with the v63 allocation joiners 65, 129, ... reuse live ids of actor 1 (collisions {0}, items wrong / missing {1})",pIVar18,pIVar19);
				Wardraft_Dev_LateJoinSelfTest.Check(__this_06,bVar3,pSVar21,pMVar25);
				goto code_r0x02a3feec;
			}
			iVar26 = (uint)(8 < iVar6) << 9;
		code_r0x02a3eb74:
			this._actor_5__12 = (iVar6 << 6 | 1U) + iVar26;
			pUVar12 = UnityEngine_GameObject.CreatePrimitive(3);
			if (pUVar12 == null) goto LAB_02a3fe04;
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
			if (pUVar13 == null) goto LAB_02a3fe04;
			pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar49 = (float)iVar6 * 100.0 + 5000.0;
			uVar46 = (pUVar33.downVector).y;
			uVar48 = (pUVar33.downVector).z;
			value_01.y = (float)uVar46 * 0.5 + 400.0;
			value_01.x = fVar49 + (pUVar33.downVector).x * 0.5;
			value_01.z = (float)uVar48 * 0.5 + 4000.0;
			UnityEngine_Transform.set_position(pUVar13,value_01);
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
			if (((pUVar13 == null) || (value_02.z = 40.0, value_02.x = 40.0, value_02.y = 1.0, UnityEngine_Transform.set_localScale(pUVar13,value_02), pMVar25 = Method_System_Collections_Generic_List<GameObject>_Add__, __this_06 == null)) || (pSVar14 = __this_06.made, pSVar14 == null)) goto LAB_02a3fe04;
			pUVar28 = pSVar14._items;
			pSVar14._version = pSVar14._version + 1;
			if (pUVar28 == null) goto LAB_02a3fe04;
			uVar34 = pSVar14._size;
			if (uVar34 < (uint)pUVar28.Length) {
				pSVar14._size = uVar34 + 1;
				pUVar28[(int)uVar34] = pUVar12;
				func_0x026009b8(pUVar28.m_Items + (int)uVar34,pUVar12);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar14,pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
			}
			if (__this_06.server == null) goto LAB_02a3fe04;
			pWVar17 = Wardraft_Dev_FakeItemServer.AddClient(__this_06.server,this._actor_5__12);
			ppWVar40 = &this._jc_5__13;
			*ppWVar40 = pWVar17;
			func_0x026009b8(ppWVar40,pWVar17);
			pWVar17 = *ppWVar40;
			pSVar21 = System_Int32.ToString((int)&this._actor_5__12);
			pSVar21 = System_String.Concat("LJ",pSVar21);
			pWVar15 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
			Wardraft_Network_Items_ItemNetwork.ctor(pWVar15,pWVar17,pSVar21);
			if (pWVar15 == null) goto LAB_02a3fe04;
			(pWVar15._WorldOrigin_k__BackingField).x = fVar49;
			(pWVar15._WorldOrigin_k__BackingField).y = 400.0;
			(pWVar15._WorldOrigin_k__BackingField).z = 4000.0;
			ppWVar38 = &this._jcore_5__14;
			*ppWVar38 = pWVar15;
			func_0x026009b8(ppWVar38,pWVar15);
			if (this._jc_5__13 == null) goto LAB_02a3fe04;
			this._jc_5__13.Core = *ppWVar38;
			func_0x026009b8();
			pSVar42 = __this_06.nets;
			SStack_1f0.Item1._0_4_ = 0;
			SStack_1f0.Item1._4_4_ = 0;
			SStack_1f0.Item2 = 0x0;
			System_ValueTuple<object,_object>.ctor(&SStack_1f0,*ppWVar40,*ppWVar38,  Method_System_ValueTuple<FakeItemServer_Client,_ItemNetwork>__ctor__);
			pMVar25 = Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Add__;
			if (pSVar42 == null) goto LAB_02a3fe04;
			SVar52.Item1._4_4_ = SStack_1f0.Item1._4_4_;
			SVar52.Item1._0_4_ = (int)SStack_1f0.Item1;
			SVar52.Item2 = SStack_1f0.Item2;
			pSVar30 = pSVar42._items;
			pSVar42._version = pSVar42._version + 1;
			if (pSVar30 == null) goto LAB_02a3fe04;
			uVar34 = pSVar42._size;
			if (uVar34 < (uint)pSVar30.Length) {
				pSVar42._size = uVar34 + 1;
				pSVar30[(int)uVar34].Item1 =  CONCAT44(SStack_1f0.Item1._4_4_,(int)SStack_1f0.Item1);
				pSVar30[(int)uVar34].Item2 = SStack_1f0.Item2;
				func_0x026009b8(pSVar30.m_Items + (int)uVar34,0);
			}
			else {
				System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar42,SVar52, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
			}
			if (__this_06.server == null) goto LAB_02a3fe04;
			Wardraft_Dev_FakeItemServer.Join(__this_06.server,*ppWVar40);
			if (*ppWVar38 == null) goto LAB_02a3fe04;
			Wardraft_Network_Items_ItemNetwork.Tick(*ppWVar38,0.0);
			pWVar15 = *ppWVar38;
			uStack_e8 = 0;
			uStack_e0 = 0;
			uStack_d9 = 0;
			SStack_d0._8_7_ = 0;
			SStack_d0._list._0_4_ = 0;
			SStack_d0._list._4_4_ = 0;
			SStack_d0._version._3_1_ = 0;
			SStack_d0._current._0_7_ = 0;
			if (pWVar15 == null) goto LAB_02a3fe04;
			WStack_220.holdStill = true;
			WStack_220.insertMag._1_7_ = 0;
			WStack_220._1_8_ = 0;
			WStack_220._25_8_ = 0;
			WStack_220.chambered = false;
			WStack_220._17_3_ = 0;
			WStack_220.rounds = 0;
			WStack_220.exactPose = false;
			position_00.x = fVar49 + 0.0;
			WStack_220.grabWith._1_7_ = 0;
			WStack_220.reserve._0_1_ = 0;
			WStack_220._41_7_ = 0;
			position_00.y = 400.3;
			position_00.z = 4000.0;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar15,"Glock",position_00, UnityEngine_Quaternion.identityQuaternion, &WStack_220);
			this._pistol_5__15 = pWVar16;
			func_0x026009b8(&this._pistol_5__15,pWVar16);
			pWVar15 = this._jcore_5__14;
			uStack_100 = 0;
			uStack_f8 = 0;
			uStack_f1 = 0;
			auStack_120._0_8_ = 0x0;
			auStack_120._8_7_ = 0;
			uStack_111 = 0;
			uStack_10d = 0;
			if (pWVar15 == null) goto LAB_02a3fe04;
			WStack_250.holdStill = true;
			WStack_250.insertMag._1_7_ = 0;
			WStack_250._1_8_ = 0;
			position_01.x = fVar49 + 0.5;
			WStack_250.grabWith._1_7_ = 0;
			WStack_250._25_8_ = 0;
			WStack_250.exactPose = false;
			WStack_250.chambered = false;
			WStack_250._17_3_ = 0;
			WStack_250.rounds = 0;
			WStack_250.reserve._0_1_ = 0;
			WStack_250._41_7_ = 0;
			position_01.y = 400.3;
			position_01.z = 4000.0;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar15,"Knife",position_01, UnityEngine_Quaternion.identityQuaternion, &WStack_250);
			this._knife_5__16 = pWVar16;
			func_0x026009b8(&this._knife_5__16,pWVar16);
			if (this._jcore_5__14 == null) goto LAB_02a3fe04;
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(this._jcore_5__14);
			this._joins_5__9 = this._joins_5__9 + 1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.6);
			this.__2__current = pIVar18;
			func_0x026009b8(&this.__2__current,pIVar18);
			iVar6 = 4;
			break;
		case 7:
			this.__1__state = -1;
			this._round_5__10 = Wardraft_Network_Items_ItemNetwork. _DespawnMismatches_k__BackingField;
			handle = Wardraft_Network_Items_ItemNetwork_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (__this_02 == null) goto LAB_02a3fe04;
			pSVar8 = System_Type.GetMethod(__this_02,"SendDespawn",0x34);
			ppSVar36 = &this._send_5__19;
			*ppSVar36 = pSVar8;
			func_0x026009b8(ppSVar36,pSVar8);
			pWVar15 = (this._b_5__18).Item2;
			if ((pWVar15 == null) || (__this_03 = Wardraft_Network_Items_ItemNetwork.get_Library(pWVar15), __this_03 == null)) goto LAB_02a3fe04;
			iVar6 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,"StoatA2");
			pSVar8 = *ppSVar36;
			if (pSVar8 != null) {
				pWVar15 = (this._b_5__18).Item2;
				parameters = func_0x02600adc(object___TypeInfo,2);
				if (this._knife_5__16 == null) goto LAB_02a3fe04;
				SStack_d0._list._0_4_ = this._knife_5__16.itemId;
				pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_d0);
				if (parameters == null) goto LAB_02a3fe04;
				if ((pIVar18 != null) && (lVar9 = func_0x02600b70(pIVar18,(((parameters.obj).klass)._1).element_class), lVar9 == 0)) {
		code_r0x02a401f4:
					uVar24 = func_0x02600cac();
					FUN_02600b5c(uVar24,0);
				}
				if ((int)parameters.Length == 0) goto LAB_02a40190;
				parameters[0] = pIVar18;
				func_0x026009b8(parameters.m_Items,pIVar18);
				auStack_120._0_4_ = iVar6;
				pIVar18 = func_0x02600b74(int_TypeInfo,auStack_120);
				if ((pIVar18 != null) && (lVar9 = func_0x02600b70(pIVar18,(((parameters.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x02a401f4;
				if ((uint)parameters.Length < 2) goto LAB_02a40190;
				parameters[1] = pIVar18;
				func_0x026009b8(parameters.m_Items + 1,pIVar18);
				System_Reflection_MethodBase.Invoke(pSVar8,pWVar15,parameters);
			}
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			this.__2__current = pIVar18;
			func_0x026009b8(&this.__2__current,pIVar18);
			iVar6 = 8;
			break;
		case 8:
			this.__1__state = -1;
			bVar3 = System_Reflection_MethodInfo.op_Inequality(this._send_5__19,null);
			if (bVar3) {
				if ((this._knife_5__16 == null) || (pWVar15 = (this._a_5__17).Item2, pWVar15 == null)) goto LAB_02a3fe04;
				pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._knife_5__16.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar16,null);
				if (!bVar3) goto code_r0x02a3efb4;
				bVar3 = this._round_5__10 < Wardraft_Network_Items_ItemNetwork. _DespawnMismatches_k__BackingField;
			}
			else {
		code_r0x02a3efb4:
				bVar3 = false;
			}
			if ((this._knife_5__16 == null) || (pWVar15 = (this._a_5__17).Item2, pWVar15 == null)) goto LAB_02a3fe04;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._knife_5__16.itemId);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
			uStack_100 = CONCAT71(uStack_100._1_7_,bVar4);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&uStack_100);
			uStack_e8 = CONCAT44(uStack_e8._4_4_, Wardraft_Network_Items_ItemNetwork. _DespawnMismatches_k__BackingField - this._round_5__10);
			pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_e8);
			pMVar25 = 0x0;
			pSVar21 = System_String.Format("A1 a despawn naming another prefab is ignored (gun still there {0}, mismatches +{1})",pIVar18,pIVar19);
			if (__this_06 == null) goto LAB_02a3fe04;
			Wardraft_Dev_LateJoinSelfTest.Check(__this_06,bVar3,pSVar21,pMVar25);
			if (__this_06.nets == null) goto LAB_02a3fe04;
			SVar53 = (System_ValueTuple_FakeItemServer_Client__ItemNetwork__o) System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(__this_06.nets,2,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_get_Item__);
			this._c_5__20 = SVar53;
			func_0x026009b8(&this._c_5__20,0);
			pUVar29 = this._origins_5__3;
			if (pUVar29 == null) goto LAB_02a3fe04;
			if ((uint)pUVar29.Length < 3) {
		LAB_02a40190:
				ThrowIndexOutOfRangeException();
			}
			pWVar15 = (this._c_5__20).Item2;
			fVar49 = pUVar29[2].x;
			fVar51 = pUVar29[2].y;
			fVar50 = pUVar29[2].z;
			auStack_120._0_8_ = 0x0;
			auStack_120._8_7_ = 0;
			uStack_111 = 0;
			SStack_d0._8_7_ = 0;
			SStack_d0._list._0_4_ = 0;
			SStack_d0._list._4_4_ = 0;
			SStack_d0._version._3_1_ = 0;
			SStack_d0._current._0_7_ = 0;
			if (pWVar15 == null) goto LAB_02a3fe04;
			WStack_2b0._25_8_ = 0;
			position.y = fVar51 + 1.5;
			position.x = fVar49 + 2.0;
			position.z = fVar50 + 2.0;
			WStack_2b0.holdStill = true;
			WStack_2b0.exactPose = true;
			WStack_2b0.insertMag._1_7_ = 0;
			WStack_2b0._1_8_ = 0;
			WStack_2b0.chambered = false;
			WStack_2b0._17_3_ = 0;
			WStack_2b0.rounds = 0;
			WStack_2b0.grabWith._1_7_ = 0;
			WStack_2b0.reserve._0_1_ = 0;
			WStack_2b0._41_7_ = 0;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar15,"StoatA2",position, UnityEngine_Quaternion.identityQuaternion, &WStack_2b0);
			this._pistol_5__15 = pWVar16;
			func_0x026009b8(&this._pistol_5__15,pWVar16);
			pWVar15 = (this._c_5__20).Item2;
			if (pWVar15 == null) goto LAB_02a3fe04;
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar15);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.25);
			this.__2__current = pIVar18;
			func_0x026009b8(&this.__2__current,pIVar18);
			iVar6 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if (this._pistol_5__15 == null) goto LAB_02a3fe04;
			iVar6 = this._pistol_5__15.itemId;
			pWVar15 = (this._a_5__17).Item2;
			this._actor_5__12 = iVar6;
			if (pWVar15 == null) goto LAB_02a3fe04;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,iVar6);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar16,null);
			this._seen_5__21 = bVar3;
			this._lf0_5__22 = Wardraft_Network_Items_ItemNetwork. _LeaverFloatersRemoved_k__BackingField;
			if ((__this_06 == null) || (__this_06.server == null)) goto LAB_02a3fe04;
			Wardraft_Dev_FakeItemServer.Leave(__this_06.server,(this._c_5__20).Item1);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.5);
			this.__2__current = pIVar18;
			func_0x026009b8(&this.__2__current,pIVar18);
			iVar6 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if (this._seen_5__21 == false) {
		code_r0x02a3f574:
				bVar3 = false;
			}
			else {
				pWVar15 = (this._a_5__17).Item2;
				if (pWVar15 == null) goto LAB_02a3fe04;
				pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._actor_5__12);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
				if (!bVar3) goto code_r0x02a3f574;
				pWVar15 = (this._b_5__18).Item2;
				if (pWVar15 == null) goto LAB_02a3fe04;
				pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._actor_5__12);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
				if (bVar3) {
					bVar3 = this._lf0_5__22 < Wardraft_Network_Items_ItemNetwork. _LeaverFloatersRemoved_k__BackingField;
				}
				else {
					bVar3 = false;
				}
			}
			SStack_d0._list._0_4_ = CONCAT31(SStack_d0._list._1_3_,this._seen_5__21);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&SStack_d0);
			pWVar15 = (this._a_5__17).Item2;
			if (pWVar15 == null) goto LAB_02a3fe04;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._actor_5__12);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
			auStack_120[0] = bVar4;
			pIVar19 = func_0x02600b74(bool_TypeInfo,auStack_120);
			pWVar15 = (this._b_5__18).Item2;
			if (pWVar15 == null) goto LAB_02a3fe04;
			pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(pWVar15,this._actor_5__12);
			bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
			uStack_e8 = CONCAT71(uStack_e8._1_7_,bVar4);
			pIVar20 = func_0x02600b74(bool_TypeInfo,&uStack_e8);
			pSVar21 = System_String.Format("A1 a leaver's untouched floating gun is removed on every screen (was seen {0}, now A {1} B {2})",pIVar18,pIVar19,pIVar20);
			if (__this_06 == null) goto LAB_02a3fe04;
			Wardraft_Dev_LateJoinSelfTest.Check(__this_06,bVar3,pSVar21,pIVar20);
			(this._a_5__17).Item1 = 0x0;
			this._knife_5__16 = 0x0;
			(this._b_5__18).Item2 = 0x0;
			(this._b_5__18).Item1 = 0x0;
			(this._a_5__17).Item2 = 0x0;
			func_0x026009b8(&this._knife_5__16,0);
			this._send_5__19 = 0x0;
			func_0x026009b8(&this._send_5__19,0);
			this._pistol_5__15 = 0x0;
			(this._c_5__20).Item1 = 0x0;
			(this._c_5__20).Item2 = 0x0;
			func_0x026009b8(&this._pistol_5__15,0);
		code_r0x02a3feec:
			bVar3 = false;
			Wardraft_Network_Items_ItemNetwork.LegacyIdAllocation = false;
			goto LAB_02a4014c;
		}
		LAB_02a40144:
		this.__1__state = iVar6;
		bVar3 = true;
		LAB_02a4014c:
		if (*(long *)(lVar1 + 0x28) == lStack_a8) {
			return bVar3;
		}
		FUN_05699c00();
		code_r0x02a3eea0:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
		if (__this_06.server == null) goto LAB_02a3fe04;
		Wardraft_Dev_FakeItemServer.Leave(__this_06.server,this._jc_5__13);
		pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
		UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
		this.__2__current = pIVar18;
		func_0x026009b8(&this.__2__current,pIVar18);
		iVar6 = 5;
		goto LAB_02a40144;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LateJoinSelfTest_<A1>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class LateJoinSelfTest.<A2>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1212
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LateJoinSelfTest <>4__this; // 0x20
	public bool legacy; // 0x28
	private Func<bool> <blocked0>5__2; // 0x30
	private GameObject <prefab>5__3; // 0x38
	private CombatNetwork <obs>5__4; // 0x40
	private LateJoinSelfTest.Fake <rT>5__5; // 0x48
	private CombatNetwork <rem>5__6; // 0x50
	private GameObject <model>5__7; // 0x58
	private PlayerCombatState <st>5__8; // 0x60
	private bool <diedHere>5__9; // 0x68
	private bool <remDied>5__10; // 0x69
	private bool <stillDead>5__11; // 0x6A
	private float <until>5__12; // 0x6C
	private CombatNetwork <obs2>5__13; // 0x70
	private GameObject <model2>5__14; // 0x78
	private PlayerCombatState <st2>5__15; // 0x80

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
		uint uVar2;
		byte bVar3;
		UnityEngine_Quaternion_o UVar4;
		bool bVar5;
		System_Func_bool__o **ppSVar6;
		System_Func_int__GunData__o **ppSVar7;
		Wardraft_Dev_LateJoinSelfTest_Fake_o *pWVar8;
		System_Func_CombatMessage__bool__o **ppSVar9;
		UnityEngine_GameObject_o *pUVar10;
		System_Collections_Generic_List_GameObject__o *pSVar11;
		Wardraft_Combat_PlayerCombatState_o *pWVar12;
		System_String_o *pSVar13;
		UnityEngine_Transform_o *pUVar14;
		System_Object_array *pSVar15;
		System_Type_o *pSVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *pIVar18;
		System_Collections_Generic_List_CombatNetwork__o *pSVar19;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar20;
		long lVar21;
		undefined8 uVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar23;
		Il2CppObject *in_x3;
		int iVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		UnityEngine_GameObject_array *pUVar26;
		Wardraft_Combat_CombatNetwork_array *pWVar27;
		Wardraft_Dev_LateJoinSelfTest_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o **ppWVar28;
		Wardraft_Dev_LateJoinSelfTest_Fake_o *pWVar29;
		Wardraft_Combat_CombatNetwork_o *pWVar30;
		UnityEngine_GameObject_o *pUVar31;
		System_Text_StringBuilder_o *__this_01;
		UnityEngine_GameObject_o **ppUVar32;
		System_Func_CombatMessage__bool__o *pSVar33;
		System_Func_int__GunData__o *pSVar34;
		Wardraft_Dev_LateJoinSelfTest___c_o *pWVar35;
		UnityEngine_Object_o *pUVar36;
		Wardraft_Combat_CombatNetwork_o **ppWVar37;
		uint uVar38;
		Wardraft_Dev_LateJoinSelfTest_Fake_o **ppWVar39;
		Wardraft_Combat_CombatNetwork_o **ppWVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o spawnHead;
		UnityEngine_Vector3_o spawnHead_00;
		int iStack_a4;
		byte abStack_a0 [4];
		byte abStack_9c [4];
		undefined1 auStack_98 [4];
		undefined1 auStack_94 [4];
		undefined1 auStack_90 [4];
		undefined1 auStack_8c [4];
		undefined1 auStack_88 [4];
		undefined1 auStack_84 [4];

		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 != null) {
				__this_01 = __this_00.r;
				ppSVar1 = &"FIXED";
				if (this.legacy != false) {
					ppSVar1 = &"LEGACY (v63)";
				}
				pSVar13 = System_String.Concat("A2 invisible players, ",*ppSVar1);
				if (__this_01 != null) {
					pMVar23 = 0x0;
					System_Text_StringBuilder.AppendLine(__this_01,pSVar13);
					bVar5 = this.legacy;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar20 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
					pWVar20.LegacyNoHeartbeat = bVar5;
					this._blocked0_5__2 = pWVar20.LocalDamageBlocked;
					func_0x026009b8();
					ppSVar6 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
					*ppSVar6 = 0x0;
					func_0x026009b8(ppSVar6,0);
					pUVar10 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
					ppUVar32 = &this._prefab_5__3;
					*ppUVar32 = pUVar10;
					func_0x026009b8(ppUVar32,pUVar10);
					pWVar29 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_Fake_TypeInfo);
					Wardraft_Dev_LateJoinSelfTest_Fake.ctor(pWVar29,1,pMVar23);
					pWVar30 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					pSVar13 = "LJObs";
					Wardraft_Combat_CombatNetwork.ctor(pWVar30,pWVar29,"LJObs");
					if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar34 = Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_2;
					if (pSVar34 == null) {
						if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_Dev_LateJoinSelfTest_<>c.__9;
						pSVar34 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
						pSVar13 = Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_2__;
						System_Func<int,_object>.ctor(pSVar34,pWVar35, (longlong)Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_2__, 0x0);
						ppSVar7 = &Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_2;
						*ppSVar7 = pSVar34;
						func_0x026009b8(ppSVar7,pSVar34);
					}
					if (pWVar30 != null) {
						pWVar30.GunLookup = pSVar34;
						func_0x026009b8(&pWVar30.GunLookup,pSVar34);
						ppWVar37 = &this._obs_5__4;
						*ppWVar37 = pWVar30;
						func_0x026009b8(ppWVar37,pWVar30);
						pWVar8 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_Fake_TypeInfo);
						Wardraft_Dev_LateJoinSelfTest_Fake.ctor(pWVar8,7,pSVar13);
						ppWVar39 = &this._rT_5__5;
						*ppWVar39 = pWVar8;
						func_0x026009b8(ppWVar39,pWVar8);
						pWVar8 = *ppWVar39;
						pWVar30 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
						Wardraft_Combat_CombatNetwork.ctor(pWVar30,pWVar8,"LJRem");
						if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar34 = Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_3;
						if (pSVar34 == null) {
							if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar35 = Wardraft_Dev_LateJoinSelfTest_<>c.__9;
							pSVar34 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
							System_Func<int,_object>.ctor(pSVar34,pWVar35, (longlong)Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_3__, 0x0);
							ppSVar7 = &Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_3;
							*ppSVar7 = pSVar34;
							func_0x026009b8(ppSVar7,pSVar34);
						}
						if (pWVar30 != null) {
							pWVar30.GunLookup = pSVar34;
							func_0x026009b8(&pWVar30.GunLookup,pSVar34);
							ppWVar40 = &this._rem_5__6;
							*ppWVar40 = pWVar30;
							func_0x026009b8(ppWVar40,pWVar30);
							pMVar23 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
							if ((this._rT_5__5 != null) && (pSVar19 = this._rT_5__5.peers, pSVar19 != null)) {
								pWVar30 = *ppWVar37;
								pWVar27 = pSVar19._items;
								pSVar19._version = pSVar19._version + 1;
								if (pWVar27 != null) {
									uVar2 = pSVar19._size;
									if (uVar2 < (uint)pWVar27.Length) {
										pSVar19._size = uVar2 + 1;
										pWVar27[(int)uVar2] = pWVar30;
										func_0x026009b8(pWVar27.m_Items + (int)uVar2);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar19, pWVar30, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
									}
									pMVar23 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
									if ((pWVar29 != null) && (pSVar19 = pWVar29.peers, pSVar19 != null)) {
										pWVar30 = *ppWVar40;
										pWVar27 = pSVar19._items;
										pSVar19._version = pSVar19._version + 1;
										if (pWVar27 != null) {
											uVar2 = pSVar19._size;
											if (uVar2 < (uint)pWVar27.Length) {
												pSVar19._size = uVar2 + 1;
												pWVar27[(int)uVar2] = pWVar30;
												func_0x026009b8(pWVar27.m_Items + (int)uVar2);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar19, pWVar30, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
											}
											pUVar10 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
											UnityEngine_GameObject.ctor(pUVar10,"LJ_A2");
											if (pUVar10 != null) {
												UnityEngine_GameObject.SetActive(pUVar10,false);
												pMVar23 = Method_System_Collections_Generic_List<GameObject>_Add__;
												pSVar11 = __this_00.made;
												if (pSVar11 != null) {
													pUVar26 = pSVar11._items;
													pSVar11._version = pSVar11._version + 1;
													if (pUVar26 != null) {
														uVar2 = pSVar11._size;
														if (uVar2 < (uint)pUVar26.Length) {
															pSVar11._size = uVar2 + 1;
															pUVar26[(int)uVar2] = pUVar10;
															func_0x026009b8(pUVar26.m_Items + (int)uVar2,pUVar10);
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(pSVar11, pUVar10, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
														}
														pUVar31 = *ppUVar32;
														UVar4 = UnityEngine_Quaternion.identityQuaternion;
														pUVar14 = UnityEngine_GameObject.get_transform(pUVar10);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														position.z = 4050.0;
														position.x = 4000.0;
														position.y = 401.0;
														pUVar31 =  UnityEngine_Object.Instantiate<object>(pUVar31,position,UVar4,pUVar14,  Method_UnityEngine_Object_Instantiate<GameObject>__);
														ppUVar32 = &this._model_5__7;
														*ppUVar32 = pUVar31;
														func_0x026009b8(ppUVar32,pUVar31);
														if ((*ppUVar32 != null) && (pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar32,true, 

																										Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar15 != null)) {
															uVar2 = (uint)pSVar15.Length;
															if (0 < (int)uVar2) {
																uVar38 = 0;
																do {
																	if (uVar2 <= uVar38) goto code_r0x02a41b70;
																	pUVar36 = pSVar15[(int)uVar38];
																	if ((pUVar36 == null) || (pSVar16 = System_Object.GetType(pUVar36), pSVar16 == null)) goto code_r0x02a41b6c;
																	pSVar13 =  (*(pSVar16.klass.vtable)._7_unknown.methodPtr) (pSVar16,(pSVar16.klass.vtable)._7_unknown. method);
																	bVar5 = System_String.op_Equality(pSVar13,"NetworkedPlayer");
																	if (((bVar5) || (((bVar5 = System_String.op_Equality(pSVar13,"VoiceNetworkObject"), bVar5 || (bVar5 = System_String.op_Equality(pSVar13,"PhotonVRPlayerName"), bVar5)) || (bVar5 = System_String.op_Equality(pSVar13,"Speaker"), bVar5)))) || ((bVar5 = System_String.op_Equality(pSVar13,"VoiceSpeakerSetup"), bVar5 || (bVar5 = System_String.op_Equality(pSVar13,"PhotonVRPlayerBody"), bVar5)))) {
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.DestroyImmediate(pUVar36);
																	}
																	uVar2 = (uint)pSVar15.Length;
																	uVar38 = uVar38 + 1;
																} while ((int)uVar38 < (int)uVar2);
															}
															UnityEngine_GameObject.SetActive(pUVar10,true);
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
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
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this._model_5__7 != null) {
				pWVar12 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._model_5__7,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerCombatState>__);
				ppWVar28 = &this._st_5__8;
				*ppWVar28 = pWVar12;
				func_0x026009b8(ppWVar28,pWVar12);
				if (*ppWVar28 != null) {
					Wardraft_Combat_PlayerCombatState.Init(*ppWVar28,this._obs_5__4,7,false);
					if (this._obs_5__4 != null) {
						Wardraft_Combat_CombatNetwork.Tick(this._obs_5__4);
						if (this._rem_5__6 != null) {
							Wardraft_Combat_CombatNetwork.Tick(this._rem_5__6);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar24 = 2;
							goto code_r0x02a41b38;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._rem_5__6 == null) break;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(this._rem_5__6,500);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar24 = 3;
			goto code_r0x02a41b38;
		case 3:
			pWVar12 = this._st_5__8;
			this.__1__state = -1;
			if (pWVar12 != null) {
				if (pWVar12._IsDead_k__BackingField == false) {
					pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar42 = pUVar25.zeroVector;
					if (cRam0000000005e09133 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09133 = '\x01';
						pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar12,0,0,0,0,UVar42,pUVar25.forwardVector,true, (UnityEngine_Vector3_o)ZEXT812(0),0,(UnityEngine_Vector3_o)ZEXT812(0),0);
					pWVar12 = this._st_5__8;
					if (pWVar12 == null) break;
				}
				this._diedHere_5__9 = pWVar12._IsDead_k__BackingField;
				if (this._rem_5__6 != null) {
					this._remDied_5__10 = this._rem_5__6._LocalDead_k__BackingField;
					pWVar29 = this._rT_5__5;
					if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar33 = Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_0;
					if (pSVar33 == null) {
						if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_Dev_LateJoinSelfTest_<>c.__9;
						pSVar33 =  func_0x02600c80(System_Func<CombatMessage,_bool>_TypeInfo);
						FUN_04608888(pSVar33,pWVar35,Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_0__,0);
						ppSVar9 = &Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_0;
						*ppSVar9 = pSVar33;
						func_0x026009b8(ppSVar9,pSVar33);
					}
					if (pWVar29 != null) {
						ppSVar9 = &pWVar29.Drop;
						*ppSVar9 = pSVar33;
						func_0x026009b8(ppSVar9,pSVar33);
						if (this._model_5__7 != null) {
							pWVar30 = this._rem_5__6;
							pUVar14 = UnityEngine_GameObject.get_transform(this._model_5__7);
							if (pUVar14 != null) {
								UVar42 = UnityEngine_Transform.get_position(pUVar14);
								if (pWVar30 != null) {
									pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
									spawnHead.z = UVar42.z + (pUVar25.upVector).z * 1.6;
									spawnHead.y = UVar42.y + (pUVar25.upVector).y * 1.6;
									spawnHead.x = UVar42.x + (pUVar25.upVector).x * 1.6;
									Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar30,0.0,spawnHead);
									if (this._rT_5__5 != null) {
										ppSVar9 = &this._rT_5__5.Drop;
										*ppSVar9 = 0x0;
										func_0x026009b8(ppSVar9,0);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar24 = 4;
										goto code_r0x02a41b38;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._st_5__8 == null) break;
			this._stillDead_5__11 = this._st_5__8._IsDead_k__BackingField;
			fVar41 = UnityEngine_Time.get_unscaledTime();
			this._until_5__12 = fVar41 + 4.0 + 1.5;
			goto code_r0x02a40d9c;
		case 5:
			this.__1__state = -1;
		code_r0x02a40d9c:
			fVar41 = UnityEngine_Time.get_unscaledTime();
			if (this._until_5__12 <= fVar41) {
				bVar3 = this._stillDead_5__11 & this._diedHere_5__9;
				if (this.legacy == false) {
					if (bVar3 == 0) {
						bVar5 = false;
					}
					else {
						if (this._st_5__8 == null) break;
						bVar5 = this._st_5__8._IsDead_k__BackingField == false;
					}
					pSVar15 = func_0x02600adc(object___TypeInfo,4);
					auStack_90[0] = this._remDied_5__10;
					pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_90);
					if (pSVar15 == null) break;
					if ((pIVar17 != null) && (lVar21 = func_0x02600b70(pIVar17,(((pSVar15.obj).klass)._1).element_class), lVar21 == 0)) {
		code_r0x02a41b74:
						uVar22 = func_0x02600cac();
						FUN_02600b5c(uVar22,0);
					}
					if ((int)pSVar15.Length == 0) {
		code_r0x02a41b70:
						ThrowIndexOutOfRangeException();
					}
					pSVar15[0] = pIVar17;
					func_0x026009b8(pSVar15.m_Items,pIVar17);
					auStack_94[0] = this._diedHere_5__9;
					pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_94);
					if ((pIVar17 != null) && (lVar21 = func_0x02600b70(pIVar17,(((pSVar15.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02a41b74;
					if ((uint)pSVar15.Length < 2) goto code_r0x02a41b70;
					pSVar15[1] = pIVar17;
					func_0x026009b8(pSVar15.m_Items + 1,pIVar17);
					auStack_98[0] = this._stillDead_5__11;
					pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_98);
					if ((pIVar17 != null) && (lVar21 = func_0x02600b70(pIVar17,(((pSVar15.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02a41b74;
					if ((uint)pSVar15.Length < 3) goto code_r0x02a41b70;
					pSVar15[2] = pIVar17;
					func_0x026009b8(pSVar15.m_Items + 2,pIVar17);
					if (this._st_5__8 == null) break;
					abStack_9c[0] = this._st_5__8._IsDead_k__BackingField ^ 1;
					pIVar17 = func_0x02600b74(bool_TypeInfo,abStack_9c);
					if ((pIVar17 != null) && (lVar21 = func_0x02600b70(pIVar17,(((pSVar15.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02a41b74;
					if ((uint)pSVar15.Length < 4) goto code_r0x02a41b70;
					pSVar15[3] = pIVar17;
					func_0x026009b8(pSVar15.m_Items + 3,pIVar17);
					pSVar13 = System_String.Format("A2 AFTER: a lost Respawned is repaired by the state heartbeat within 4 s (died on its own machine {0}, here {1}, missed respawn {2}, alive now {3})",pSVar15);
				}
				else {
					pWVar12 = this._st_5__8;
					if (bVar3 == 0) {
						if (pWVar12 == null) break;
						bVar5 = false;
					}
					else {
						if (pWVar12 == null) break;
						bVar5 = pWVar12._IsDead_k__BackingField != false;
					}
					auStack_84[0] = pWVar12._IsDead_k__BackingField;
					pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_84);
					auStack_88[0] = this._remDied_5__10;
					pIVar18 = func_0x02600b74(bool_TypeInfo,auStack_88);
					auStack_8c[0] = this._diedHere_5__9;
					in_x3 = func_0x02600b74(bool_TypeInfo,auStack_8c);
					pSVar13 = System_String.Format("A2 BEFORE: a lost Respawned leaves the player shown DEAD (= invisible) for good (dead after 5 s: {0}; died on its own machine {1}, here {2})",pIVar17,pIVar18,in_x3);
				}
				if (__this_00 != null) {
					Wardraft_Dev_LateJoinSelfTest.Check(__this_00,bVar5,pSVar13,in_x3);
					pWVar29 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_Fake_TypeInfo);
					Wardraft_Dev_LateJoinSelfTest_Fake.ctor(pWVar29,2,pSVar13);
					pWVar30 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					Wardraft_Combat_CombatNetwork.ctor(pWVar30,pWVar29,"LJObs2");
					if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar34 = Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_4;
					if (pSVar34 == null) {
						if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_Dev_LateJoinSelfTest_<>c.__9;
						pSVar34 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
						System_Func<int,_object>.ctor(pSVar34,pWVar35, (longlong)Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_4__, 0x0);
						ppSVar7 = &Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_4;
						*ppSVar7 = pSVar34;
						func_0x026009b8(ppSVar7,pSVar34);
					}
					if (pWVar30 != null) {
						pWVar30.GunLookup = pSVar34;
						func_0x026009b8(&pWVar30.GunLookup,pSVar34);
						ppWVar37 = &this._obs2_5__13;
						*ppWVar37 = pWVar30;
						func_0x026009b8(ppWVar37,pWVar30);
						pMVar23 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
						if ((this._rT_5__5 != null) && (pSVar19 = this._rT_5__5.peers, pSVar19 != null)) {
							pWVar30 = *ppWVar37;
							pWVar27 = pSVar19._items;
							pSVar19._version = pSVar19._version + 1;
							if (pWVar27 != null) {
								uVar2 = pSVar19._size;
								if (uVar2 < (uint)pWVar27.Length) {
									pSVar19._size = uVar2 + 1;
									pWVar27[(int)uVar2] = pWVar30;
									func_0x026009b8(pWVar27.m_Items + (int)uVar2);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar19, pWVar30, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
								}
								if (this._rem_5__6 != null) {
									Wardraft_Combat_CombatNetwork.DebugDamageLocal(this._rem_5__6,500);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar24 = 6;
									goto code_r0x02a41b38;
								}
							}
						}
					}
				}
			}
			else if (this._rem_5__6 != null) {
				Wardraft_Combat_CombatNetwork.Tick(this._rem_5__6);
				if (this._obs_5__4 != null) {
					Wardraft_Combat_CombatNetwork.Tick(this._obs_5__4);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar24 = 5;
		code_r0x02a41b38:
					this.__1__state = iVar24;
					return true;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pWVar29 = this._rT_5__5;
			if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pSVar33 = Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_1;
			if (pSVar33 == null) {
				if ((Wardraft_Dev_LateJoinSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				pWVar35 = Wardraft_Dev_LateJoinSelfTest_<>c.__9;
				pSVar33 =  func_0x02600c80(System_Func<CombatMessage,_bool>_TypeInfo,method);
				FUN_04608888(pSVar33,pWVar35,Method_Wardraft_Dev_LateJoinSelfTest_<>c_<A2>b__26_1__,0);
				ppSVar9 = &Wardraft_Dev_LateJoinSelfTest_<>c.__9__26_1;
				*ppSVar9 = pSVar33;
				func_0x026009b8(ppSVar9,pSVar33);
			}
			if (pWVar29 != null) {
				ppSVar9 = &pWVar29.Drop;
				*ppSVar9 = pSVar33;
				func_0x026009b8(ppSVar9,pSVar33);
				if (this._model_5__7 != null) {
					pWVar30 = this._rem_5__6;
					pUVar14 = UnityEngine_GameObject.get_transform(this._model_5__7);
					if (pUVar14 != null) {
						UVar42 = UnityEngine_Transform.get_position(pUVar14);
						if (pWVar30 != null) {
							pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
							spawnHead_00.z = UVar42.z + (pUVar25.upVector).z * 1.6;
							spawnHead_00.y = UVar42.y + (pUVar25.upVector).y * 1.6;
							spawnHead_00.x = UVar42.x + (pUVar25.upVector).x * 1.6;
							Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar30,0.0,spawnHead_00);
							if (this._rT_5__5 != null) {
								ppSVar9 = &this._rT_5__5.Drop;
								*ppSVar9 = 0x0;
								func_0x026009b8(ppSVar9,0);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar24 = 7;
								goto code_r0x02a41b38;
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
			UnityEngine_GameObject.ctor(pUVar10,"LJ_A2b");
			if (((pUVar10 != null) && (UnityEngine_GameObject.SetActive(pUVar10,false), pMVar23 = Method_System_Collections_Generic_List<GameObject>_Add__, __this_00 != null)) && (pSVar11 = __this_00.made, pSVar11 != null))
			{
				pUVar26 = pSVar11._items;
				pSVar11._version = pSVar11._version + 1;
				if (pUVar26 != null) {
					uVar2 = pSVar11._size;
					if (uVar2 < (uint)pUVar26.Length) {
						pSVar11._size = uVar2 + 1;
						pUVar26[(int)uVar2] = pUVar10;
						func_0x026009b8(pUVar26.m_Items + (int)uVar2,pUVar10);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar11,pUVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
					}
					pUVar31 = this._prefab_5__3;
					UVar4 = UnityEngine_Quaternion.identityQuaternion;
					pUVar14 = UnityEngine_GameObject.get_transform(pUVar10);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UVar42.z = 4060.0;
					UVar42.x = 4000.0;
					UVar42.y = 401.0;
					pUVar31 =  UnityEngine_Object.Instantiate<object>(pUVar31,UVar42,UVar4,pUVar14,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					ppUVar32 = &this._model2_5__14;
					*ppUVar32 = pUVar31;
					func_0x026009b8(ppUVar32,pUVar31);
					if ((*ppUVar32 != null) && (pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar32,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar15 != null)) {
						uVar2 = (uint)pSVar15.Length;
						if (0 < (int)uVar2) {
							uVar38 = 0;
							do {
								if (uVar2 <= uVar38) goto code_r0x02a41b70;
								pUVar36 = pSVar15[(int)uVar38];
								if ((pUVar36 == null) || (pSVar16 = System_Object.GetType(pUVar36), pSVar16 == null)) goto code_r0x02a41b6c;
								pSVar13 =  (*(pSVar16.klass.vtable)._7_unknown.methodPtr) (pSVar16,(pSVar16.klass.vtable)._7_unknown.method);
								bVar5 = System_String.op_Equality(pSVar13,"NetworkedPlayer");
								if ((bVar5) || ((((bVar5 = System_String.op_Equality(pSVar13,"VoiceNetworkObject"), bVar5 || (bVar5 = System_String.op_Equality(pSVar13,"PhotonVRPlayerName"), bVar5)) || (bVar5 = System_String.op_Equality(pSVar13,"Speaker"), bVar5)) || ((bVar5 = System_String.op_Equality(pSVar13,"VoiceSpeakerSetup"), bVar5 || (bVar5 = System_String.op_Equality(pSVar13,"PhotonVRPlayerBody"), bVar5))))))
								{
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DestroyImmediate(pUVar36);
								}
								uVar2 = (uint)pSVar15.Length;
								uVar38 = uVar38 + 1;
							} while ((int)uVar38 < (int)uVar2);
						}
						UnityEngine_GameObject.SetActive(pUVar10,true);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 8;
						return true;
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (this._model2_5__14 != null) {
				pWVar12 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._model2_5__14,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerCombatState>__);
				ppWVar28 = &this._st2_5__15;
				*ppWVar28 = pWVar12;
				func_0x026009b8(ppWVar28,pWVar12);
				if (*ppWVar28 != null) {
					Wardraft_Combat_PlayerCombatState.Init(*ppWVar28,this._obs2_5__13,7,false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar24 = 9;
					goto code_r0x02a41b38;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this._st2_5__15 != null) {
				bVar5 = this._st2_5__15._IsDead_k__BackingField;
				if (this.legacy == false) {
					abStack_a0[0] = bVar5 ^ 1;
					pIVar17 = func_0x02600b74(bool_TypeInfo,abStack_a0);
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iStack_a4 = Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField;
					pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_a4);
					pMVar23 = 0x0;
					pSVar13 = System_String.Format("A2 AFTER: a Respawned that came before the player's model is kept: the joiner shows them alive ({0}, kept {1})",pIVar17,pIVar18);
					if (__this_00 == null) break;
					Wardraft_Dev_LateJoinSelfTest.Check(__this_00,bVar5 == false,pSVar13,pMVar23);
				}
				else {
					pMVar23 = 0x0;
					ppSVar1 = &"alive";
					if (bVar5 != false) {
						ppSVar1 = &"DEAD (invisible)";
					}
					pSVar13 = System_String.Concat("A2 BEFORE: joiner shows the early-respawned player ",*ppSVar1);
					if (__this_00 == null) break;
					Wardraft_Dev_LateJoinSelfTest.Note(__this_00,pSVar13,pMVar23);
				}
				if ((this._rT_5__5 != null) && (pSVar19 = this._rT_5__5.peers, pSVar19 != null)) {
					System_Collections_Generic_List<object>.Remove(pSVar19, this._obs2_5__13,  Method_System_Collections_Generic_List<CombatNetwork>_Remove__);
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar20 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
					pWVar20.LegacyNoHeartbeat = false;
					pWVar20.LocalDamageBlocked = this._blocked0_5__2;
					func_0x026009b8();
					return false;
				}
			}
		}
		code_r0x02a41b6c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LateJoinSelfTest_<A2>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class LateJoinSelfTest.<Cleanup>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1213
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LateJoinSelfTest <>4__this; // 0x20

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
		Il2CppObject *pIVar1;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		bool bVar2;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		UnityEngine_Object_o *obj;
		int iVar3;
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *pSVar4;
		System_Collections_Generic_List_GameObject__o *pSVar5;
		Wardraft_Dev_LateJoinSelfTest_o *pWVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		Wardraft_Network_Items_ItemNetwork_o *pWStack_68;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._list = 0x0;
		pWStack_68 = 0x0;
		SStack_80._current = 0x0;
		SStack_c0._current = 0x0;
		bVar2 = false;
		if (this.__1__state == 1) {
			iVar3 = -1;
		LAB_02a41fb8:
			this.__1__state = iVar3;
			return bVar2;
		}
		if (this.__1__state != 0) {
			return false;
		}
		pWVar6 = this.__4__this;
		this.__1__state = -1;
		if ((pWVar6 != null) && (pWVar6.nets != null)) {
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_e0,pWVar6.nets,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
			SStack_80._index = SStack_e0._index;
			SStack_80._version = SStack_e0._version;
			SStack_80._list = SStack_e0._list;
			pWStack_68 = pWStack_c8;
			SStack_80._current = SStack_e0._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_MoveNext__), __this_00 = pWStack_68, bVar2) {
				result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
				Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(__this_00,result);
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_a0._index = SStack_e0._index;
				SStack_a0._version = SStack_e0._version;
				SStack_a0._list = SStack_e0._list;
				SStack_a0._current = SStack_e0._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar1 = SStack_a0._current, bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pIVar1,null);
					if (bVar2) {
						obj =  UnityEngine_Component.get_gameObject(pIVar1);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(obj);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_Dispose__);
			pSVar4 = pWVar6.nets;
			if (pSVar4 != null) {
				iVar3 = pSVar4._size;
				pSVar4._size = 0;
				pSVar4._version = pSVar4._version + 1;
				if (0 < iVar3) {
					System_Array.Clear(pSVar4._items,0,iVar3);
				}
				pWVar6.server = 0x0;
				func_0x026009b8(&pWVar6.server,0);
				if (pWVar6.made != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,pWVar6.made,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
					SStack_c0._index = SStack_e0._index;
					SStack_c0._version = SStack_e0._version;
					SStack_c0._list = SStack_e0._list;
					SStack_c0._current = SStack_e0._current;
					while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar1 = SStack_c0._current, bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar1,null);
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pIVar1);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
					pSVar5 = pWVar6.made;
					if (pSVar5 != null) {
						iVar3 = pSVar5._size;
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						if (0 < iVar3) {
							System_Array.Clear(pSVar5._items,0,iVar3);
						}
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar3 = 1;
						bVar2 = true;
						goto LAB_02a41fb8;
					}
				}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LateJoinSelfTest_<Cleanup>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class LateJoinSelfTest.<Test>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1214
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LateJoinSelfTest <>4__this; // 0x20
	private bool <legacy0>5__2; // 0x28
	private bool <hb0>5__3; // 0x29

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
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		int iVar4;
		Wardraft_Dev_LateJoinSelfTest_o *__this_00;
		System_Text_StringBuilder_o *pSVar5;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LateJoinSelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.fails = 0;
				pSVar5 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				method_00 = 0x0;
				System_Text_StringBuilder.ctor(pSVar5,"=== overnight_1205 late join / bounce self-test (simulated players) ===\n");
				__this_00.r = pSVar5;
				func_0x026009b8(&__this_00.r,pSVar5);
				this._legacy0_5__2 = Wardraft_Network_Items_ItemNetwork.LegacyIdAllocation;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._hb0_5__3 = Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat;
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.A1(__this_00,true,method_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.Cleanup(__this_00,method);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 2;
		code_r0x02a4243c:
				this.__1__state = iVar4;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.A1(__this_00,false,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 3;
				goto code_r0x02a4243c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.Cleanup(__this_00,method);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 4;
				goto code_r0x02a4243c;
			}
			break;
		case 4:
			this.__1__state = -1;
			Wardraft_Network_Items_ItemNetwork.LegacyIdAllocation = this._legacy0_5__2;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.A2(__this_00,true,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				this.__1__state = 5;
				return true;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_LateJoinSelfTest.A2(__this_00,false,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 6;
				goto code_r0x02a4243c;
			}
			break;
		case 6:
			this.__1__state = -1;
			bVar1 = this._hb0_5__3;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat = bVar1;
			if (__this_00 != null) {
				Wardraft_Dev_LateJoinSelfTest.A3A4(__this_00,method);
				iVar4 = __this_00.fails;
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LateJoinSelfTest._Failures_k__BackingField = iVar4;
				pSVar5 = __this_00.r;
				pSVar3 = "ALL PASSED";
				if (__this_00.fails != 0) {
					pSVar3 = System_Int32.ToString((int)&__this_00.fails);
					pSVar3 = System_String.Concat(pSVar3," FAILED");
				}
				if (pSVar5 != null) {
					System_Text_StringBuilder.AppendLine(pSVar5,pSVar3);
					pSVar5 = __this_00.r;
					if (pSVar5 != null) {
						pSVar3 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField = pSVar3;
						func_0x026009b8(Wardraft_Dev_LateJoinSelfTest_TypeInfo.static_fields,pSVar3);
						System_IO_Directory.CreateDirectory("Logs");
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText("Logs/latejoin_selftest.txt", Wardraft_Dev_LateJoinSelfTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Dev_LateJoinSelfTest. _LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_LateJoinSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LateJoinSelfTest_<Test>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LateJoinSelfTest : MonoBehaviour // TypeDefIndex: 1215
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
	private FakeItemServer server; // 0x30
	[TupleElementNames(new[] { "c", "core" })]
	private readonly List<ValueTuple<FakeItemServer.Client, ItemNetwork>> nets; // 0x38
	private readonly List<GameObject> made; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LateJoinSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_LateJoinSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LateJoinSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LateJoinSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LateJoinSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LateJoinSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_LateJoinSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_LateJoinSelfTest_TypeInfo.static_fields;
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
		Wardraft_Dev_LateJoinSelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.r;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.r;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LateJoinSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_LateJoinSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_LateJoinSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_LateJoinSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_LateJoinSelfTest.Test(this,method);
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
		if (this.nets != null) {
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_40,this.nets,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_GetEnumerator__);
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

	[IteratorStateMachine(typeof(LateJoinSelfTest.<Test>d__22))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<Test>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LateJoinSelfTest.<Cleanup>d__23))]
	private IEnumerator Cleanup()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<Cleanup>d__23_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LateJoinSelfTest.<A1>d__24))]
	private IEnumerator A1(bool legacy)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<A1>d__24_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_LateJoinSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		*(bool *)&__this_00[1].monitor = legacy;
		return __this_00;
	}

	[IteratorStateMachine(typeof(LateJoinSelfTest.<A2>d__26))]
	private IEnumerator A2(bool legacy)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<A2>d__26_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[1].field_0x10 = legacy;
		return __this_00;
	}

	private void A3A4()
	{
		System_String_o **ppSVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		ushort uVar11;
		ushort uVar12;
		bool bVar13;
		bool bVar14;
		bool bVar15;
		int iVar16;
		int iVar17;
		Il2CppObject *pIVar18;
		Wardraft_Match_MatchRoster_o *pWVar19;
		System_String_o *pSVar20;
		Il2CppClass *__this_00;
		System_Func_int__bool__o *__this_01;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar21;
		VirtualInvokeData *pVVar22;
		Il2CppObject *arg1;
		long *plVar23;
		undefined8 *puVar24;
		Wardraft_Match_RosterEntry_o *pWVar25;
		System_Text_StringBuilder_o *__this_02;
		System_Object_array *args;
		Wardraft_Match_RosterEntry_o *pWVar26;
		Wardraft_Match_RosterEntry_o *e;
		Wardraft_Match_RosterEntry_o *e_00;
		Wardraft_Match_RosterEntry_o *e_01;
		Wardraft_Match_MatchRoster_o *__this_03;
		undefined8 uVar27;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar28;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar29;
		long lVar30;
		System_Collections_Generic_List_RosterEntry__c *pSVar31;
		ulong uVar32;
		int *piVar33;
		Il2CppObject *pIVar34;
		System_Collections_Generic_List_RosterEntry__o *pSVar35;
		byte bVar36;
		System_Func_int__bool__o *pSVar37;
		System_String_o *pSVar38;
		System_String_o *pSVar39;
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		int iStack_64;

		iStack_68 = 0;
		pIVar18 =  func_0x02600c80(Wardraft_Dev_LateJoinSelfTest_<>c__DisplayClass27_0_TypeInfo,method);
		System_Object.ctor(pIVar18);
		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"A3 player count / A4 places + medals");
			pWVar19 = func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
			Wardraft_Match_MatchRoster.ctor(pWVar19);
			iStack_64 = 1;
			do {
				iVar16 = iStack_64;
				pSVar20 = System_Int32.ToString((int)&iStack_64);
				pSVar20 = System_String.Concat("P",pSVar20);
				if (pWVar19 == null) goto LAB_02a3d0c4;
				Wardraft_Match_MatchRoster.Join(pWVar19,iVar16 + 100,iVar16,pSVar20);
				iStack_64 = iStack_64 + 1;
			} while (iStack_64 < 0xc);
			__this_00 = func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
			System_Collections_Generic_HashSet<int>.ctor(__this_00, Method_System_Collections_Generic_HashSet<int>__ctor__);
			if (pIVar18 != null) {
				pIVar34 = pIVar18 + 1;
				pIVar34.klass = __this_00;
				func_0x026009b8(pIVar34,__this_00);
				iVar16 = 1;
				do {
					if (pIVar34.klass == null) goto LAB_02a3d0c4;
					System_Collections_Generic_HashSet<int>.Add(pIVar34.klass,iVar16, Method_System_Collections_Generic_HashSet<int>_Add__);
					iVar16 = iVar16 + 1;
				} while (iVar16 != 0xb);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar37 = Wardraft_Match_MatchRoster.ActorPresent;
				__this_01 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
				System_Func<int,_bool>.ctor(__this_01,pIVar18, (longlong)Method_Wardraft_Dev_LateJoinSelfTest_<>c__DisplayClass27_0_<A3A4>b__0__, 0x0);
				Wardraft_Match_MatchRoster.ActorPresent = __this_01;
				func_0x026009b8(Wardraft_Match_MatchRoster_TypeInfo.static_fields,__this_01);
				iVar16 = Wardraft_Match_MatchRoster.get_Version(pWVar19);
				iVar17 = Wardraft_Match_MatchRoster.get_PresentCount(pWVar19);
				if (iVar17 == 10) {
					pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
					if (pSVar21 == null) goto LAB_02a3d0c4;
					pSVar29 = pSVar21.klass;
					uVar2._0_1_ = (pSVar29._2).rank;
					uVar2._1_1_ = (pSVar29._2).minimumAlignment;
					uVar32 = (ulong)uVar2;
					if (uVar32 != 0) {
						piVar33 = &((pSVar29._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo)
							{
								pVVar22 = pSVar29.vtable + *piVar33;
								goto LAB_02a3beb4;
							}
							uVar32 = uVar32 - 1;
							piVar33 = piVar33 + 4;
						} while (uVar32 != 0);
					}
					pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_02a3beb4:
					iVar17 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
					bVar13 = iVar17 == 10;
				}
				else {
					bVar13 = false;
				}
				iStack_6c = Wardraft_Match_MatchRoster.get_PresentCount(pWVar19);
				pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_6c);
				pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
				if (pSVar21 != null) {
					pSVar29 = pSVar21.klass;
					uVar3._0_1_ = (pSVar29._2).rank;
					uVar3._1_1_ = (pSVar29._2).minimumAlignment;
					uVar32 = (ulong)uVar3;
					if (uVar32 != 0) {
						piVar33 = &((pSVar29._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo)
							{
								pVVar22 = pSVar29.vtable + *piVar33;
								goto LAB_02a3bf54;
							}
							uVar32 = uVar32 - 1;
							piVar33 = piVar33 + 4;
						} while (uVar32 != 0);
					}
					pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_02a3bf54:
					iStack_70 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
					arg1 = func_0x02600b74(int_TypeInfo,&iStack_70);
					pMVar28 = 0x0;
					pSVar20 = System_String.Format("A3 a leaver the authority has not cleared yet is not counted: {0} shown, {1} rows (11 entries)",pIVar18,arg1);
					if (this != null) {
						Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,pSVar20,pMVar28);
						if (pIVar34.klass != null) {
							System_Collections_Generic_HashSet<int>.Remove(pIVar34.klass,10, Method_System_Collections_Generic_HashSet<int>_Remove__);
							iVar17 = Wardraft_Match_MatchRoster.get_Version(pWVar19);
							if (iVar17 == iVar16) {
								bVar13 = false;
							}
							else {
								pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
								if (pSVar21 == null) goto LAB_02a3d0c4;
								pSVar29 = pSVar21.klass;
								uVar4._0_1_ = (pSVar29._2).rank;
								uVar4._1_1_ = (pSVar29._2).minimumAlignment;
								uVar32 = (ulong)uVar4;
								if (uVar32 != 0) {
									piVar33 = &((pSVar29._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
											pVVar22 = pSVar29.vtable + *piVar33;
											goto LAB_02a3c060;
										}
										uVar32 = uVar32 - 1;
										piVar33 = piVar33 + 4;
									} while (uVar32 != 0);
								}
								pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_02a3c060:
								iVar16 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
								bVar13 = iVar16 == 9;
							}
							pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
							if (pSVar21 != null) {
								pSVar29 = pSVar21.klass;
								uVar5._0_1_ = (pSVar29._2).rank;
								uVar5._1_1_ = (pSVar29._2).minimumAlignment;
								uVar32 = (ulong)uVar5;
								if (uVar32 != 0) {
									piVar33 = &((pSVar29._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
											pVVar22 = pSVar29.vtable + *piVar33;
											goto LAB_02a3c0e0;
										}
										uVar32 = uVar32 - 1;
										piVar33 = piVar33 + 4;
									} while (uVar32 != 0);
								}
								pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_02a3c0e0:
								iStack_6c = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
								pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_6c);
								pSVar20 = System_String.Format("A3 the board redraws the moment Photon drops a player ({0} rows)",pIVar18);
								if (this != null) {
									Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,pSVar20,pMVar28);
									if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Match_MatchRoster.ActorPresent = pSVar37;
									func_0x026009b8(Wardraft_Match_MatchRoster_TypeInfo.static_fields,pSVar37);
									pWVar19 =  func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
									Wardraft_Match_MatchRoster.ctor(pWVar19);
									iStack_68 = 1;
									do {
										iVar16 = iStack_68;
										pSVar20 = System_Int32.ToString((int)&iStack_68);
										pSVar20 = System_String.Concat("Q",pSVar20);
										if (pWVar19 == null) goto LAB_02a3d0c4;
										Wardraft_Match_MatchRoster.Join(pWVar19,iVar16 + 200,iVar16,pSVar20);
										iStack_68 = iStack_68 + 1;
									} while (iStack_68 < 7);
									pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
									if (pSVar21 != null) {
										pSVar29 = pSVar21.klass;
										uVar6._0_1_ = (pSVar29._2).rank;
										uVar6._1_1_ = (pSVar29._2).minimumAlignment;
										uVar32 = (ulong)uVar6;
										if (uVar32 != 0) {
											piVar33 = &((pSVar29._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType ==  System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
													pVVar22 = pSVar29.vtable + *piVar33;
													goto LAB_02a3c238;
												}
												uVar32 = uVar32 - 1;
												piVar33 = piVar33 + 4;
											} while (uVar32 != 0);
										}
										pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_02a3c238:
										plVar23 = (long *)(*pVVar22.methodPtr)(pSVar21,pVVar22.method);
										bVar36 = 0;
										bVar13 = true;
										do {
											lVar30 = *plVar23;
											uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
											if (uVar32 != 0) {
												piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
												do {
													if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
														puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
														goto LAB_02a3c2a0;
													}
													uVar32 = uVar32 - 1;
													piVar33 = piVar33 + 4;
												} while (uVar32 != 0);
											}
											puVar24 = (undefined8 *) func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a3c2a0:
											uVar32 = (*(code *)*puVar24)(plVar23,puVar24[1]);
											if ((uVar32 & 1) == 0) goto LAB_02a3c398;
											lVar30 = *plVar23;
											uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
											if (uVar32 != 0) {
												piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
												do {
													if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **) (piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
														puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
														goto LAB_02a3c304;
													}
													uVar32 = uVar32 - 1;
													piVar33 = piVar33 + 4;
												} while (uVar32 != 0);
											}
											puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_02a3c304:
											pWVar25 =  (*(code *)*puVar24)(plVar23,puVar24[1]);
											if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar14 = Wardraft_Match_MatchRoster.ShowsPlace(pWVar25);
											if (bVar14) {
												if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar14 = Wardraft_Match_MatchRoster.AnyKills(pSVar21);
												bVar14 = Wardraft_Match_MatchRoster.ShowsPlaceNumber(pWVar25,bVar14);
											}
											else {
												bVar14 = false;
											}
											bVar13 = (bVar13 & bVar14) != 0;
											if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar14 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar25);
											bVar36 = bVar36 | bVar14;
										} while( true );
									}
								}
							}
						}
					}
				}
			}
		}
		goto LAB_02a3d0c4;
		LAB_02a3c398:
		if (plVar23 != (long *)0x0) {
			lVar30 = *plVar23;
			uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
			if (uVar32 != 0) {
				piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
						puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
						goto LAB_02a3c3ec;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02a3c3ec:
			(*(code *)*puVar24)(plVar23,puVar24[1]);
		}
		if (this != null) {
			Wardraft_Dev_LateJoinSelfTest.Check(this,(bool)(bVar13 & (bVar36 ^ 0xff)),"A4 0 kills: every row has its number, nobody has a medal",pSVar20);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,5,1,false);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,6,1,false);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,5,2,false);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,6,2,false);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,3,3,true);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,5,3,false);
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,6,3,false);
			pMVar28 = 0x4;
			pSVar20 = 0x0;
			Wardraft_Match_MatchRoster.RecordDeath(pWVar19,5,4,false);
			pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(pWVar19);
			__this_02 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_02);
			if (pSVar21 != null) {
				pSVar29 = pSVar21.klass;
				uVar7._0_1_ = (pSVar29._2).rank;
				uVar7._1_1_ = (pSVar29._2).minimumAlignment;
				uVar32 = (ulong)uVar7;
				if (uVar32 != 0) {
					piVar33 = &((pSVar29._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar22 = pSVar29.vtable + *piVar33;
							goto LAB_02a3c564;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				pMVar28 = 0x0;
				pVVar22 = (VirtualInvokeData *)func_0x025e35b8(pSVar21);
		LAB_02a3c564:
				plVar23 = (long *)(*pVVar22.methodPtr)(pSVar21,pVVar22.method);
				do {
					lVar30 = *plVar23;
					uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
					if (uVar32 != 0) {
						piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
								goto LAB_02a3c5c4;
							}
							uVar32 = uVar32 - 1;
							piVar33 = piVar33 + 4;
						} while (uVar32 != 0);
					}
					pMVar28 = 0x0;
					puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_02a3c5c4:
					uVar32 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					if ((uVar32 & 1) == 0) {
						if (plVar23 == (long *)0x0) goto LAB_02a3c87c;
						lVar30 = *plVar23;
						uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
						if (uVar32 == 0) goto LAB_02a3c854;
						piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
						goto LAB_02a3c83c;
					}
					lVar30 = *plVar23;
					uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
					if (uVar32 != 0) {
						piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
								goto LAB_02a3c628;
							}
							uVar32 = uVar32 - 1;
							piVar33 = piVar33 + 4;
						} while (uVar32 != 0);
					}
					puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_02a3c628:
					pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					args = func_0x02600adc(object___TypeInfo,5);
					pSVar38 = pWVar25.name;
					if ((pSVar38 != null) && (lVar30 = func_0x02600b70(pSVar38,(((args.obj).klass)._1).element_class), lVar30 == 0))
					{
						uVar27 = func_0x02600cac();
						FUN_02600b5c(uVar27,0);
					}
					args[0] = pSVar38;
					func_0x026009b8(args.m_Items,pSVar38);
					iStack_6c = pWVar25.kills;
					pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_6c);
					if ((pIVar18 != null) && (lVar30 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar30 == 0))
					{
						uVar27 = func_0x02600cac();
						FUN_02600b5c(uVar27,0);
					}
					args[1] = pIVar18;
					func_0x026009b8(args.m_Items + 1,pIVar18);
					iStack_70 = pWVar25.deaths;
					pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_70);
					if ((pIVar18 != null) && (lVar30 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar30 == 0))
					{
						uVar27 = func_0x02600cac();
						FUN_02600b5c(uVar27,0);
					}
					args[2] = pIVar18;
					func_0x026009b8(args.m_Items + 2,pIVar18);
					iStack_74 = pWVar25.place;
					pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_74);
					if ((pIVar18 != null) && (lVar30 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar30 == 0))
					{
						uVar27 = func_0x02600cac();
						FUN_02600b5c(uVar27,0);
					}
					args[3] = pIVar18;
					func_0x026009b8(args.m_Items + 3,pIVar18);
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar25);
					pSVar38 = "{0} {1}/{2} #{3}{4}; ";
					ppSVar1 = &" medal";
					if (!bVar13) {
						ppSVar1 = &"";
					}
					pSVar39 = *ppSVar1;
					if ((pSVar39 != null) && (lVar30 = func_0x02600b70(pSVar39,(((args.obj).klass)._1).element_class), lVar30 == 0))
					{
						uVar27 = func_0x02600cac();
						FUN_02600b5c(uVar27,0);
					}
					args[4] = pSVar39;
					func_0x026009b8(args.m_Items + 4,pSVar39);
					pSVar38 = System_String.Format(pSVar38,args);
					pMVar28 = 0x0;
					System_Text_StringBuilder.Append(__this_02,pSVar38);
				} while( true );
			}
		}
		goto LAB_02a3d0c4;
		while( true ) {
			uVar32 = uVar32 - 1;
			piVar33 = piVar33 + 4;
			if (uVar32 == 0) break;
		LAB_02a3c83c:
			if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
				goto LAB_02a3c870;
			}
		}
		LAB_02a3c854:
		pMVar28 = 0x0;
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23);
		LAB_02a3c870:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_02a3c87c:
		if (__this_02 == null) goto LAB_02a3d0c4;
		pSVar38 =  (*(__this_02.klass.vtable)._3_ToString.methodPtr) (__this_02,(__this_02.klass.vtable)._3_ToString.method);
		Wardraft_Dev_LateJoinSelfTest.Note(this,pSVar38,pMVar28);
		pWVar25 = Wardraft_Match_MatchRoster.ByActor(pWVar19,1);
		pWVar26 = Wardraft_Match_MatchRoster.ByActor(pWVar19,2);
		e = Wardraft_Match_MatchRoster.ByActor(pWVar19,3);
		e_00 = Wardraft_Match_MatchRoster.ByActor(pWVar19,4);
		e_01 = Wardraft_Match_MatchRoster.ByActor(pWVar19,5);
		if (pWVar25 == null) goto LAB_02a3d0c4;
		if (pWVar25.place == 1) {
			if (pWVar26 == null) goto LAB_02a3d0c4;
			if (pWVar26.place == 1) {
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar25);
				if (bVar13) {
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar26);
					goto joined_r0x02a3c9a4;
				}
			}
			bVar13 = false;
		}
		else {
			bVar13 = false;
		}
		joined_r0x02a3c9a4:
		if ((this == null) || (Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 exact tie (2/0 and 2/0) shares place 1 AND the gold medal",pSVar20), e == null)) goto LAB_02a3d0c4;
		if (e.place == 3) {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(e);
		}
		else {
			bVar13 = false;
		}
		Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 same kills, more deaths (2/1) = below them: place 3, bronze",pSVar20);
		if (e_00 == null) goto LAB_02a3d0c4;
		if (e_00.place == 4) {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(e_00);
			if (!bVar13) {
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar13 = Wardraft_Match_MatchRoster.ShowsPlace(e_00);
				goto LAB_02a3ca80;
			}
		}
		bVar13 = false;
		LAB_02a3ca80:
		Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 place 4 = number, no medal",pSVar20);
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar13 = Wardraft_Match_MatchRoster.EarnsMedal(e_01);
		if (bVar13) {
			bVar13 = false;
		}
		else {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar13 = Wardraft_Match_MatchRoster.ShowsPlace(e_01);
		}
		Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 0 kills = number, never a medal",pSVar20);
		iVar16 = 1;
		bVar13 = true;
		do {
			pSVar29 = pSVar21.klass;
			uVar8._0_1_ = (pSVar29._2).rank;
			uVar8._1_1_ = (pSVar29._2).minimumAlignment;
			uVar32 = (ulong)uVar8;
			if (uVar32 != 0) {
				piVar33 = &((pSVar29._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar29.vtable + *piVar33;
						goto LAB_02a3cb44;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_02a3cb44:
			iVar17 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
			if (iVar17 <= iVar16) break;
			pSVar29 = pSVar21.klass;
			uVar9._0_1_ = (pSVar29._2).rank;
			uVar9._1_1_ = (pSVar29._2).minimumAlignment;
			uVar32 = (ulong)uVar9;
			if (uVar32 != 0) {
				piVar33 = &((pSVar29._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar29.vtable + *piVar33;
						goto LAB_02a3cbb0;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_02a3cbb0:
			pWVar25 =  (*pVVar22.methodPtr)(pSVar21,iVar16 + -1,pVVar22.method);
			pSVar29 = pSVar21.klass;
			uVar10._0_1_ = (pSVar29._2).rank;
			uVar10._1_1_ = (pSVar29._2).minimumAlignment;
			uVar32 = (ulong)uVar10;
			if (uVar32 != 0) {
				piVar33 = &((pSVar29._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar22 = pSVar29.vtable + *piVar33;
						goto LAB_02a3cc18;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_02a3cc18:
			pWVar26 = (*pVVar22.methodPtr)(pSVar21,iVar16,pVVar22.method);
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
			}
			iVar17 = Wardraft_Match_MatchRoster.Compare(pWVar25,pWVar26);
			bVar13 = (bool)(bVar13 & iVar17 < 1);
			iVar16 = iVar16 + 1;
		} while( true );
		Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 sorted by kills, then fewer deaths",pSVar20);
		__this_03 = func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
		Wardraft_Match_MatchRoster.ctor(__this_03);
		pSVar35 = pWVar19.entries;
		if (pSVar35 != null) {
			pSVar31 = pSVar35.klass;
			uVar11._0_1_ = (pSVar31._2).rank;
			uVar11._1_1_ = (pSVar31._2).minimumAlignment;
			uVar32 = (ulong)uVar11;
			if (uVar32 != 0) {
				piVar33 = &((pSVar31._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar22 = &(pSVar31.vtable)._0_Equals + *piVar33;
						goto LAB_02a3ccec;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar35,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_02a3ccec:
			plVar23 = (long *)(*pVVar22.methodPtr)(pSVar35,pVVar22.method);
			do {
				lVar30 = *plVar23;
				uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
				if (uVar32 != 0) {
					piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
							goto LAB_02a3cd4c;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a3cd4c:
				uVar32 = (*(code *)*puVar24)(plVar23,puVar24[1]);
				if ((uVar32 & 1) == 0) {
					if (plVar23 == (long *)0x0) goto LAB_02a3ce50;
					lVar30 = *plVar23;
					uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
					if (uVar32 == 0) goto LAB_02a3ce28;
					piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
					goto LAB_02a3ce10;
				}
				lVar30 = *plVar23;
				uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
				if (uVar32 != 0) {
					piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
							goto LAB_02a3cdb0;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				puVar24 = (undefined8 *) func_0x025e35b8(plVar23,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_02a3cdb0:
				lVar30 = (*(code *)*puVar24)(plVar23,puVar24[1]);
				pSVar20 = *(System_String_o **)(lVar30 + 0x18);
				pWVar25 = Wardraft_Match_MatchRoster.Join(__this_03,*(int *)(lVar30 + 0x10),*(int *)(lVar30 + 0x14),pSVar20);
				uVar27 = *(undefined8 *)(lVar30 + 0x20);
				pWVar25.kills = (int)uVar27;
				pWVar25.deaths = (int)((ulong)uVar27 >> 0x20);
			} while( true );
		}
		goto LAB_02a3d0c4;
		code_r0x02a3cfdc:
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar14 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar26);
		bVar15 = Wardraft_Match_MatchRoster.EarnsMedal(pWVar25);
		if (bVar14 != bVar15) {
		LAB_02a3d010:
			bVar13 = false;
		}
		goto LAB_02a3ceec;
		while( true ) {
			uVar32 = uVar32 - 1;
			piVar33 = piVar33 + 4;
			if (uVar32 == 0) break;
		LAB_02a3d03c:
			if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
				goto LAB_02a3d070;
			}
		}
		LAB_02a3d054:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02a3d070:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_02a3d07c:
		Wardraft_Dev_LateJoinSelfTest.Check(this,bVar13,"A4 a late joiner (fresh roster from the authority's numbers) shows the same places + medals at once",pSVar20);
		return;
		while( true ) {
			uVar32 = uVar32 - 1;
			piVar33 = piVar33 + 4;
			if (uVar32 == 0) break;
		LAB_02a3ce10:
			if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
				goto LAB_02a3ce44;
			}
		}
		LAB_02a3ce28:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02a3ce44:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_02a3ce50:
		if (__this_03 != null) {
			Wardraft_Match_MatchRoster.Changed(__this_03);
			pSVar21 = Wardraft_Match_MatchRoster.get_Ranked(__this_03);
			if (pSVar21 != null) {
				pSVar29 = pSVar21.klass;
				uVar12._0_1_ = (pSVar29._2).rank;
				uVar12._1_1_ = (pSVar29._2).minimumAlignment;
				uVar32 = (ulong)uVar12;
				if (uVar32 != 0) {
					piVar33 = &((pSVar29._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar22 = pSVar29.vtable + *piVar33;
							goto LAB_02a3ced8;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_02a3ced8:
				plVar23 = (long *)(*pVVar22.methodPtr)(pSVar21,pVVar22.method);
				bVar13 = true;
		LAB_02a3ceec:
				lVar30 = *plVar23;
				uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
				if (uVar32 != 0) {
					piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
							goto LAB_02a3cf3c;
						}
						uVar32 = uVar32 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar32 != 0);
				}
				puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a3cf3c:
				uVar32 = (*(code *)*puVar24)(plVar23,puVar24[1]);
				if ((uVar32 & 1) != 0) {
					lVar30 = *plVar23;
					uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
					if (uVar32 != 0) {
						piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar24 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
								goto LAB_02a3cfa0;
							}
							uVar32 = uVar32 - 1;
							piVar33 = piVar33 + 4;
						} while (uVar32 != 0);
					}
					puVar24 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_02a3cfa0:
					pWVar25 = (*(code *)*puVar24)(plVar23,puVar24[1]);
					pWVar26 = Wardraft_Match_MatchRoster.ByUid(pWVar19,pWVar25.uid);
					if (pWVar26.place == pWVar25.place) goto code_r0x02a3cfdc;
					goto LAB_02a3d010;
				}
				if (plVar23 == (long *)0x0) goto LAB_02a3d07c;
				lVar30 = *plVar23;
				uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
				if (uVar32 == 0) goto LAB_02a3d054;
				piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
				goto LAB_02a3d03c;
			}
		}
		LAB_02a3d0c4:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_FakeItemServer_Client__ItemNetwork___o *__this_00;
		System_Collections_Generic_List_GameObject__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<FakeItemServer_Client,_ItemNetwork>>__ctor__);
		this.nets = __this_00;
		func_0x026009b8(&this.nets,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.made = __this_01;
		func_0x026009b8(&this.made,__this_01);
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
		Wardraft_Dev_LateJoinSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_LateJoinSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_LateJoinSelfTest_TypeInfo.static_fields;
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

