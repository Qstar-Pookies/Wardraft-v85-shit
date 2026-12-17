// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class FakeCombatServer.Client.<>c__DisplayClass13_0 // TypeDefIndex: 900
{
	// Fields
	public FakeCombatServer.Client <>4__this; // 0x10
	public CombatMessage kind; // 0x18
	public byte[] payload; // 0x20
	public int targetActor; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Send>b__0()
	{
		int iVar1;
		int iVar2;
		byte bVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *pMVar6;
		System_Byte_array *pSVar7;
		Wardraft_Dev_FakeCombatServer_o *__this_03;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar8;
		void **ppvVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o aSStack_80 [2];

		pWVar8 = this.__4__this;
		iVar1 = this.targetActor;
		pSVar7 = this.payload;
		iVar2 = pWVar8.Actor;
		bVar3 = this.kind;
		pMVar6 = (ulong)bVar3;
		aSStack_80[0]._list = 0x0;
		aSStack_80[0]._index = 0;
		aSStack_80[0]._version = 0;
		aSStack_80[0]._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = pSVar7;
			*(byte *)&__this_00[1].klass = bVar3;
			*(int *)((long)&__this_00[1].klass + 4) = iVar2;
			func_0x026009b8(&__this_00[1].monitor,pSVar7);
			bVar5 = Wardraft_Dev_FakeCombatServer.IsConnected(__this_03,*(int *)((long)&__this_00[1].klass + 4),pMVar6);
			if (bVar5) {
				if (__this_03.clients == null) goto LAB_0292b778;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_03.clients,  Method_System_Collections_Generic_List<FakeCombatServer_Client>_GetEnumerator__);
				aSStack_80[0]._index = SStack_98._index;
				aSStack_80[0]._version = SStack_98._version;
				aSStack_80[0]._list = SStack_98._list;
				aSStack_80[0]._current = SStack_98._current;
				while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_MoveNext__), pIVar4 = aSStack_80[0]._current, bVar5) {
					__this_01 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_TypeInfo);
					System_Object.ctor(__this_01);
					ppvVar9 = &__this_01[1].monitor;
					*ppvVar9 = __this_00;
					func_0x026009b8(ppvVar9,__this_00);
					if ((char)(((Il2CppClass_1 *)&pIVar4.klass).byval_arg).bits != '\0') {
						iVar2 = *(int *)&((Il2CppClass_1 *)&pIVar4.klass).namespaze;
						if ((iVar2 != *(int *)((long)*ppvVar9 + 0x14)) && (iVar1 == 0 || iVar2 == iVar1)) {
							__this_01[1].klass = pIVar4;
							func_0x026009b8(__this_01 + 1,pIVar4);
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							pMVar6 = Method_Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_<Broadcast>b__0__;
							System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_<Broadcast>b__0__);
							Wardraft_Dev_FakeCombatServer.Enqueue(__this_03,__this_02,pMVar6);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_Dispose__);
			}
			return;
		}
		LAB_0292b778:
		ThrowNullReferenceException();
	}
}

// Namespace: 
public sealed class FakeCombatServer.Client : ICombatTransport, ICombatPoseSource // TypeDefIndex: 901
{
	// Fields
	public readonly FakeCombatServer Server; // 0x10
	public readonly int Actor; // 0x18
	public CombatNetwork Core; // 0x20
	public bool Connected; // 0x28
	public Func<int, Nullable<Vector3>> ReceivedHead; // 0x30

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }

	// Methods

	public bool TryNetworkedHead(int actor, out Vector3 head)
	{
		bool bVar1;
		System_Func_int__Nullable_Vector3___o *pSVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		undefined8 uVar4;
		float fVar5;
		undefined1 auVar6 [16];

		pSVar2 = this.ReceivedHead;
		if ((pSVar2 == null) || (auVar6 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,actor,pSVar2.method), (auVar6._0_8_ & 0xff) == 0)) {
			bVar1 = false;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar4._0_4_ = (pUVar3.zeroVector).x;
			uVar4._4_4_ = (pUVar3.zeroVector).y;
			fVar5 = (pUVar3.zeroVector).z;
		}
		else {
			fVar5 = auVar6._12_4_;
			uVar4 = auVar6._4_8_;
			bVar1 = true;
		}
		head.x = (float)(int)uVar4;
		head.y = (float)(int)((ulong)uVar4 >> 0x20);
		head.z = fVar5;
		return bVar1;
	}

	public void .ctor(FakeCombatServer s, int actor)
	{
		System_Object.ctor(this);
		this.Server = s;
		func_0x026009b8(&this.Server,s);
		this.Actor = actor;
		return;
	}

	public bool get_Online()
	{
		return this.Connected;
	}

	public int get_LocalActor()
	{
		return this.Actor;
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		System_Collections_Generic_List_FakeCombatServer_Client__o *__this_00;
		Wardraft_Dev_FakeCombatServer_o *pWVar2;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		pWVar2 = this.Server;
		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		__this_00 = pWVar2.clients;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,__this_00,  Method_System_Collections_Generic_List<FakeCombatServer_Client>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_MoveNext__);
			if (!bVar1) {
				bVar1 = false;
				iVar3 = 5;
				goto LAB_0292b398;
			}
		} while (*(int *)&SStack_38._current[1].monitor != actor);
		iVar3 = 4;
		bVar1 = *(char *)&SStack_38._current[2].monitor != '\0';
		LAB_0292b398:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_Dispose__);
		return (bool)(bVar1 & iVar3 == 4);
	}

	public string GetPlayerName(int actor)
	{
		System_String_o *pSVar1;
		int iStack_14;

		iStack_14 = actor;
		pSVar1 = System_Int32.ToString((int)&iStack_14);
		pSVar1 = System_String.Concat("Player",pSVar1);
		return pSVar1;
	}

	public void Send(CombatMessage kind, byte[] payload, int targetActor = 0)
	{
		int item2;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_02;
		Wardraft_Dev_FakeCombatServer_o *pWVar5;
		float fVar6;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_Client_<>c__DisplayClass13_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			*(byte *)&__this_00[1].monitor = kind;
			__this_00[2].klass = payload;
			func_0x026009b8(__this_00 + 2,payload);
			*(int *)&__this_00[2].monitor = targetActor;
			pWVar5 = this.Server;
			__this_01 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_FakeCombatServer_Client_<>c__DisplayClass13_0_<Send>b__0__);
			if (pWVar5 != null) {
				__this_02 = pWVar5.pending;
				fVar6 = UnityEngine_Time.get_time();
				item2 = pWVar5.order;
				pWVar5.order = item2 + 1;
				System_ValueTuple<float,_int,_object>.ctor(&stack0xffffffffffffffc0, fVar6 + pWVar5.OneWayLatency,item2,__this_01, Method_System_ValueTuple<float,_int,_Action>__ctor__);
				pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
				if (__this_02 != null) {
					pSVar4 = __this_02._items;
					__this_02._version = __this_02._version + 1;
					if (pSVar4 != null) {
						uVar1 = __this_02._size;
						if (uVar1 < (uint)pSVar4.Length) {
							__this_02._size = uVar1 + 1;
							ppSVar3 = &pSVar4[(int)uVar1].Item3;
							*ppSVar3 = 0x0;
							pSVar4[(int)uVar1].Item1 = 0.0;
							pSVar4[(int)uVar1].Item2 = 0;
							func_0x026009b8(ppSVar3,0);
						}
						else {
							System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_02, (System_ValueTuple_float__int__object__o)ZEXT816(0), *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeCombatServer.<>c__DisplayClass10_0 // TypeDefIndex: 902
{
	// Fields
	public CombatMessage kind; // 0x10
	public int sender; // 0x14
	public byte[] payload; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeCombatServer.<>c__DisplayClass10_1 // TypeDefIndex: 903
{
	// Fields
	public FakeCombatServer.Client r; // 0x10
	public FakeCombatServer.<>c__DisplayClass10_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Broadcast>b__0()
	{
		int iVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		ushort uVar5;
		int iVar6;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *pWVar7;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		System_Byte_array *data;
		System_Byte_array *method_01;
		MethodInfo *method_02;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Wardraft_Dev_FakeCombatServer___c__DisplayClass10_0_o *pWVar11;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__bool__int__float__ulong__float___o *__this_01;
		Wardraft_Combat_GrenadeLedger_o *__this_02;
		float respawnDelay;
		double now;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_d0;
		bool abStack_a4 [4];
		Wardraft_Network_Items_NetReader_o WStack_a0;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_90;

		pWVar9 = this.r;
		if (pWVar9 != null) {
			if (pWVar9.Connected == false) {
				return;
			}
			pWVar11 = this.CS___8__locals1;
			if ((pWVar11 != null) && (__this_00 = pWVar9.Core, __this_00 != null)) {
				data = pWVar11.payload;
				iVar1 = pWVar11.sender;
				bVar3 = pWVar11.kind;
				pMVar8 = (ulong)bVar3;
				method_02 = 0x0;
				method_01 = data;
				WStack_a0.data = 0x0;
				WStack_a0.position = 0;
				WStack_a0.failed = false;
				WStack_a0._13_3_ = 0;
				abStack_a4[0] = false;
				bVar2 = Wardraft_Combat_CombatNetwork.get_Online(__this_00,pMVar8);
				if ((bVar2) && (iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(__this_00,method_00), iVar6 != iVar1)) {
					pMVar8 = 0x0;
					Wardraft_Network_Items_NetReader.ctor(&WStack_a0,data);
					switch(bVar3) {
					case 0xa1:
						Wardraft_Combat_CombatNetwork.ReadHit(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xa2:
						Wardraft_Combat_CombatNetwork.ReadDamaged(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xa3:
						bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
						uVar5 = Wardraft_Network_Items_NetReader.UShort(&WStack_a0);
						bVar2 = Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
						if (bVar2) {
							UVar15 = Wardraft_Network_Items_NetReader.Vector3(&WStack_a0);
							fVar12 = UVar15.x + (__this_00._WorldOrigin_k__BackingField).x;
							fVar13 = UVar15.y + (__this_00._WorldOrigin_k__BackingField).y;
							fVar14 = UVar15.z + (__this_00._WorldOrigin_k__BackingField).z;
						}
						else {
							pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar12 = (pUVar10.zeroVector).x;
							fVar13 = (pUVar10.zeroVector).y;
							fVar14 = (pUVar10.zeroVector).z;
						}
						bVar4 = Wardraft_Network_Items_NetReader.get_HasMore(&WStack_a0);
						if (bVar4) {
							iVar6 = Wardraft_Network_Items_NetReader.Int(&WStack_a0);
							pMVar8 = extraout_x1_01;
						}
						else {
							iVar6 = 0;
							pMVar8 = extraout_x1_00;
						}
						if (WStack_a0.failed == false) {
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar8 = extraout_x1_02;
							}
							if ((Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat != false) || (bVar4 = Wardraft_Combat_CombatNetwork.StaleLife(__this_00,iVar1,iVar6,abStack_a4,method_02), pMVar8 = extraout_x1_03, !bVar4)) {
								__this_02 = __this_00.Grenades;
								now = Wardraft_Combat_CombatNetwork.LedgerNow(__this_00,pMVar8);
								if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								respawnDelay = Wardraft_Combat_LocalPlayerLife.get_RespawnDelay();
								if (__this_02 == null) {
		code_r0x02bce3a0:
									ThrowNullReferenceException();
								}
								pMVar8 = 0x0;
								Wardraft_Combat_GrenadeLedger.Respawned(__this_02,iVar1,now,respawnDelay);
								pWVar7 = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,iVar1,pMVar8);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Inequality(pWVar7,null);
								if (bVar4) {
									if (pWVar7 == null) goto code_r0x02bce3a0;
									Wardraft_Combat_PlayerCombatState.SetHealth(pWVar7,(uint)bVar3);
									UVar15.y = fVar13;
									UVar15.x = fVar12;
									UVar15.z = fVar14;
									Wardraft_Combat_PlayerCombatState.Respawn(pWVar7,(float)uVar5 / 1000.0,bVar2,UVar15);
								}
								else {
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat == false) {
										__this_01 = __this_00.earlyStates;
										fVar12 = UnityEngine_Time.get_time();
										SStack_d0.Item3 = 0;
										SStack_d0.Item4 = 0.0;
										SStack_d0.Item1 = 0;
										SStack_d0.Item2 = false;
										SStack_d0._5_3_ = 0;
										SStack_d0.Item6 = 0.0;
										SStack_d0._28_4_ = 0;
										SStack_d0.Item5 = 0;
										System_ValueTuple<int,_bool,_int,_float,_ulong,_float>.ctor(&SStack_d0,(uint)bVar3,false,0,(float)uVar5 / 1000.0,0,fVar12,  Method_System_ValueTuple<int,_bool,_int,_float,_ulong,_float>__ctor__);
										if (__this_01 == null) goto code_r0x02bce3a0;
										SStack_90.Item3 = SStack_d0.Item3;
										SStack_90.Item4 = SStack_d0.Item4;
										SStack_90.Item1 = SStack_d0.Item1;
										SStack_90.Item2 = SStack_d0.Item2;
										SStack_90._5_3_ = SStack_d0._5_3_;
										SStack_90.Item6 = SStack_d0.Item6;
										SStack_90._28_4_ = SStack_d0._28_4_;
										SStack_90.Item5 = SStack_d0.Item5;
										System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.set_Item(__this_01,iVar1,&SStack_90,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_set_Item__);
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField;
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField = iVar1 + 1;
									}
								}
							}
						}
						break;
					case 0xa4:
						pWVar7 = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,iVar1,pMVar8);
						if (pWVar7 != null) {
							Wardraft_Combat_PlayerCombatState.EndProtection(pWVar7);
						}
						break;
					case 0xa5:
						Wardraft_Combat_CombatNetwork.SendState(__this_00,iVar1,pMVar8);
						Wardraft_Combat_CombatNetwork.SendCorpseToNewcomer(__this_00,iVar1,pMVar8);
						break;
					case 0xa6:
						Wardraft_Combat_CombatNetwork.ReadState(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xa7:
						Wardraft_Combat_CombatNetwork.ReadExplosion(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xa8:
						Wardraft_Combat_CombatNetwork.ReadGrenadeArmed(__this_00,&WStack_a0,(int)pMVar8,method_01);
						break;
					case 0xa9:
						Wardraft_Combat_CombatNetwork.ReadGrenadeFuse(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xaa:
						Wardraft_Combat_CombatNetwork.ReadKillPredicted(__this_00,&WStack_a0,iVar1,method_01);
						break;
					case 0xab:
					case 0xac:
					case 0xad:
					case 0xae:
					case 0xaf:
					case 0xb0:
					case 0xb1:
					case 0xb2:
						break;
					case 0xb3:
						bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
						Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
						pWVar7 = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,iVar1,pMVar8);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
						if ((bVar2) && (WStack_a0.failed == false)) {
							if (pWVar7 == null) goto code_r0x02bce3a0;
							if (pWVar7._IsDead_k__BackingField == false) {
								Wardraft_Combat_PlayerCombatState.SetHealth(pWVar7,(uint)bVar3);
							}
						}
						break;
					default:
						if (bVar3 == 0xd4) {
							Wardraft_Combat_CombatNetwork.ReadCorpseHit(__this_00,&WStack_a0,(int)pMVar8,method_01);
						}
						else if (bVar3 == 0xd6) {
							Wardraft_Combat_CombatNetwork.OnCorpsePose(__this_00,iVar1,data,method_01);
						}
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Dev
public sealed class FakeCombatServer // TypeDefIndex: 904
{
	// Fields
	public float OneWayLatency; // 0x10
	private readonly List<FakeCombatServer.Client> clients; // 0x18
	[TupleElementNames(new[] { "at", "order", "action" })]
	private readonly List<ValueTuple<float, int, Action>> pending; // 0x20
	private int order; // 0x28

	// Properties
	public int Pending { get; }

	// Methods

	public FakeCombatServer.Client AddClient(int actor)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_FakeCombatServer_Client_o *__this_00;
		System_Collections_Generic_List_FakeCombatServer_Client__o *__this_01;
		Wardraft_Dev_FakeCombatServer_Client_array *pWVar3;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_Client_TypeInfo);
		System_Object.ctor(__this_00);
		__this_00.Server = this;
		func_0x026009b8(&__this_00.Server,this);
		__this_00.Actor = actor;
		pMVar2 = Method_System_Collections_Generic_List<FakeCombatServer_Client>_Add__;
		__this_01 = this.clients;
		if (__this_01 != null) {
			pWVar3 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pWVar3 != null) {
				uVar1 = __this_01._size;
				if (uVar1 < (uint)pWVar3.Length) {
					__this_01._size = uVar1 + 1;
					pWVar3[(int)uVar1] = __this_00;
					func_0x026009b8(pWVar3.m_Items + (int)uVar1,__this_00);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_01,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_Pending()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.pending != null) {
			return this.pending._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public bool IsConnected(int actor)
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.clients,  Method_System_Collections_Generic_List<FakeCombatServer_Client>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_MoveNext__);
			if (!bVar1) {
				bVar1 = false;
				iVar2 = 5;
				goto LAB_0292b398;
			}
		} while (*(int *)&SStack_38._current[1].monitor != actor);
		iVar2 = 4;
		bVar1 = *(char *)&SStack_38._current[2].monitor != '\0';
		LAB_0292b398:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_Dispose__);
		return (bool)(bVar1 & iVar2 == 4);
	}

	private void Enqueue(Action a)
	{
		int item2;
		uint uVar1;
		System_ValueTuple_float__int__object__o item;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		float fVar5;
		System_ValueTuple_float__int__object__o SStack_40;

		__this_00 = this.pending;
		fVar5 = UnityEngine_Time.get_time();
		item2 = this.order;
		this.order = item2 + 1;
		SStack_40.Item1 = 0.0;
		SStack_40.Item2 = 0;
		SStack_40.Item3 = 0x0;
		System_ValueTuple<float,_int,_object>.ctor(&SStack_40,fVar5 + this.OneWayLatency,item2,a, Method_System_ValueTuple<float,_int,_Action>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
		if (__this_00 != null) {
			item.Item3 = SStack_40.Item3;
			item.Item1 = SStack_40.Item1;
			item.Item2 = SStack_40.Item2;
			pSVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar4 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar4.Length) {
					__this_00._size = uVar1 + 1;
					ppSVar3 = &pSVar4[(int)uVar1].Item3;
					*ppSVar3 = SStack_40.Item3;
					pSVar4[(int)uVar1].Item1 = SStack_40.Item1;
					pSVar4[(int)uVar1].Item2 = SStack_40.Item2;
					func_0x026009b8(ppSVar3,0);
				}
				else {
					System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_00,item, *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Broadcast(int sender, CombatMessage kind, byte[] payload, int target)
	{
		int iVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *pMVar4;
		void **ppvVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		pMVar4 = (ulong)kind;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = payload;
			*(byte *)&__this_00[1].klass = kind;
			*(int *)((long)&__this_00[1].klass + 4) = sender;
			func_0x026009b8(&__this_00[1].monitor,payload);
			bVar3 = Wardraft_Dev_FakeCombatServer.IsConnected(this,*(int *)((long)&__this_00[1].klass + 4),pMVar4);
			if (bVar3) {
				if (this.clients == null) goto LAB_0292b778;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.clients,  Method_System_Collections_Generic_List<FakeCombatServer_Client>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._list = SStack_98._list;
				SStack_80._current = SStack_98._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_MoveNext__), pIVar2 = SStack_80._current, bVar3) {
					__this_01 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_TypeInfo);
					System_Object.ctor(__this_01);
					ppvVar5 = &__this_01[1].monitor;
					*ppvVar5 = __this_00;
					func_0x026009b8(ppvVar5,__this_00);
					if ((char)(((Il2CppClass_1 *)&pIVar2.klass).byval_arg).bits != '\0') {
						iVar1 = *(int *)&((Il2CppClass_1 *)&pIVar2.klass).namespaze;
						if ((iVar1 != *(int *)((long)*ppvVar5 + 0x14)) && (target == 0 || iVar1 == target)) {
							__this_01[1].klass = pIVar2;
							func_0x026009b8(__this_01 + 1,pIVar2);
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							pMVar4 = Method_Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_<Broadcast>b__0__;
							System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeCombatServer_<>c__DisplayClass10_1_<Broadcast>b__0__);
							Wardraft_Dev_FakeCombatServer.Enqueue(this,__this_02,pMVar4);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeCombatServer_Client>_Dispose__);
			}
			return;
		}
		LAB_0292b778:
		ThrowNullReferenceException();
	}

	public void Pump()
	{
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Il2CppObject *pIVar1;
		int index;
		int index_00;
		float fVar2;
		System_ValueTuple_float__int__object__o SVar3;
		System_ValueTuple_float__int__object__o SVar4;

		fVar2 = UnityEngine_Time.get_time();
		__this_00 = this.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar1 = SVar3.Item3;
					if ((this.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(this.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar1 == null)) goto LAB_0292b95c;
					(*pIVar1[1].monitor)(pIVar1[4].klass,pIVar1[2].monitor);
					__this_00 = this.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292b95c;
				}
				SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar3.Item1 <= fVar2) {
					if (-1 < index) {
						if (this.pending == null) break;
						SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(this.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (this.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(this.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar4.Item2 <= SVar3.Item2) goto LAB_0292b900;
					}
					index = index_00;
				}
		LAB_0292b900:
				__this_00 = this.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292b95c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_FakeCombatServer_Client__o *__this_00;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_01;
		MethodInfo *extraout_x1;

		this.OneWayLatency = 0.04;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<FakeCombatServer_Client>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<FakeCombatServer_Client>__ctor__);
		this.clients = __this_00;
		func_0x026009b8(&this.clients,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<float,_int,_object>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>__ctor__);
		this.pending = __this_01;
		func_0x026009b8(&this.pending,__this_01);
		return;
	}
}

