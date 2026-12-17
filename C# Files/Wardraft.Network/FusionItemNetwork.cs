// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
[DefaultExecutionOrder(500)]
public class FusionItemNetwork : MonoBehaviour, IItemTransport, HolderRegistry.IOutput // TypeDefIndex: 404
{
	// Fields
	public const float ItemSendRate = 20;
	[CompilerGenerated]
	private ItemNetwork <Core>k__BackingField; // 0x20
	[CompilerGenerated]
	private HolderRegistry <Holders>k__BackingField; // 0x28
	private readonly Dictionary<int, GunSlots> racks; // 0x30
	private FusionSession hookedSession; // 0x38
	private bool wasOnline; // 0x40

	// Properties
	public ItemNetwork Core { get; set; }
	public HolderRegistry Holders { get; set; }
	private FusionSession Session { get; }
	public bool InRoom { get; }
	public bool Connecting { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }
	public float SendRate { get; }

	// Methods

	[CompilerGenerated]
	public ItemNetwork get_Core()
	{
		return this._Core_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Core(ItemNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar4;

		ppWVar4 = &this._Core_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public HolderRegistry get_Holders()
	{
		return this._Holders_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Holders(HolderRegistry value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_HolderRegistry_o **ppWVar4;

		ppWVar4 = &this._Holders_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		System_Action_NetworkRunner__int__byte__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar5;
		Wardraft_Network_Items_ItemNetwork_o *pWVar6;
		Wardraft_Network_HolderRegistry_o *pWVar7;
		System_Action_int__bool__int__o *__this_00;
		System_Func_int__bool__o *__this_01;
		System_Delegate_o *b;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__int__byte__byte____o *a;
		System_Func_int__bool__o **ppSVar8;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar9;
		Wardraft_Network_HolderRegistry_o **ppWVar10;

		pWVar6 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo,method);
		Wardraft_Network_Items_ItemNetwork.ctor(pWVar6,this,"ItemNetwork");
		ppWVar9 = &this._Core_k__BackingField;
		*ppWVar9 = pWVar6;
		func_0x026009b8(ppWVar9,pWVar6);
		pWVar6 = *ppWVar9;
		Wardraft_Network_Items_ItemNetwork._Main_k__BackingField = pWVar6;
		func_0x026009b8(Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields,pWVar6);
		pWVar7 =  func_0x02600c80(Wardraft_Network_HolderRegistry_TypeInfo);
		Wardraft_Network_HolderRegistry.ctor(pWVar7,this);
		ppWVar10 = &this._Holders_k__BackingField;
		*ppWVar10 = pWVar7;
		func_0x026009b8(ppWVar10,pWVar7);
		pWVar7 = *ppWVar10;
		__this_00 =  func_0x02600c80(System_Action<int,_bool,_int>_TypeInfo);
		System_Action<int,_bool,_int>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_<Awake>b__12_0__, 0x0);
		if (pWVar7 != null) {
			Wardraft_Network_HolderRegistry.add_ValueChanged(pWVar7,__this_00);
			pWVar7 = this._Holders_k__BackingField;
			__this_01 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_01,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_<Awake>b__12_1__, 0x0);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.KeepZeroEntry;
				*ppSVar8 = __this_01;
				func_0x026009b8(ppSVar8,__this_01);
				b =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
				System_Action<object,_int,_byte,_object>.ctor(b,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_OnReceived__, 0x0);
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				a = Wardraft_Network_FusionMessages.Received;
				do {
					pSVar3 = System_Delegate.Combine(a,b);
					pSVar1 = System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo;
					if (pSVar3 == null) {
						lVar4 = 0;
					}
					else {
						lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
						if (lVar4 == 0) {
							ThrowInvalidCastException(pSVar3,pSVar1);
						}
					}
					if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  func_0x025c3720(Wardraft_Network_FusionMessages_TypeInfo.static_fields,lVar4,a);
					bVar2 = a != pSVar5;
					a = pSVar5;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_NetworkRunner__int__byte__byte____o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar4;

		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo,method);
		method_01 = Method_Wardraft_Network_FusionItemNetwork_OnReceived__;
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_OnReceived__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Network_FusionMessages.remove_Received(value,method_00);
		Wardraft_Network_FusionItemNetwork.Hook(this,0x0,method_01);
		pWVar4 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
		if (pWVar4._Main_k__BackingField != this._Core_k__BackingField) {
			return;
		}
		if (cRam0000000005e0951b == '\0') {
			func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
			cRam0000000005e0951b = '\x01';
			pWVar4 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
		}
		pWVar4._Main_k__BackingField = 0x0;
		pWVar4 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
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

	private void LateUpdate()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		byte bVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		Wardraft_Network_FusionItemNetwork_o *__this_00;
		Wardraft_Network_FusionSession_o *pWVar10;
		VirtualInvokeData *pVVar11;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar12;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar13;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar14;
		Il2CppObject *arg2;
		System_String_o *pSVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *in_x2;
		MethodInfo *pMVar16;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar17;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar18;
		ulong uVar19;
		int *piVar20;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Network_HolderRegistry_o *__this_02;
		Wardraft_Network_Items_IItemTransport_o *pWVar21;
		System_String_o *pSVar22;
		Il2CppClass *x_00;
		System_String_o *arg0;
		float fVar23;
		float fVar24;
		float fVar25;
		undefined1 auVar26 [16];

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		Wardraft_Network_FusionItemNetwork.Hook(this,Wardraft_Network_FusionSession._Main_k__BackingField, in_x2);
		pWVar10 = Wardraft_Network_FusionItemNetwork.get_Session(__this_00,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar5) {
			pWVar10 = Wardraft_Network_FusionItemNetwork.get_Session((ulong)bVar5,method_01);
			if (pWVar10 == null) goto LAB_02749808;
			bVar5 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar10,method_02);
		}
		else {
			bVar5 = false;
		}
		if (this.wasOnline != bVar5) {
			this.wasOnline = bVar5;
			if (this._Holders_k__BackingField == null) goto LAB_02749808;
			Wardraft_Network_HolderRegistry.Reset(this._Holders_k__BackingField);
			if (this.racks == null) goto LAB_02749808;
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.racks,  Method_System_Collections_Generic_Dictionary<int,_GunSlots>_Clear__);
		}
		if (bVar5 != false) {
			__this_02 = this._Holders_k__BackingField;
			fVar23 = UnityEngine_Time.get_realtimeSinceStartup();
			if (__this_02 == null) goto LAB_02749808;
			Wardraft_Network_HolderRegistry.Tick(__this_02,fVar23);
		}
		__this_01 = this._Core_k__BackingField;
		fVar23 = UnityEngine_Time.get_deltaTime();
		if (__this_01 == null) {
		LAB_02749808:
			ThrowNullReferenceException();
		}
		pWVar21 = __this_01._Transport_k__BackingField;
		if (pWVar21 != null) {
			pWVar17 = pWVar21.klass;
			uVar1._0_1_ = (pWVar17._2).rank;
			uVar1._1_1_ = (pWVar17._2).minimumAlignment;
			uVar19 = (ulong)uVar1;
			if (uVar19 != 0) {
				piVar20 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar11 = pWVar17.vtable + *piVar20;
						goto LAB_0278f20c;
					}
					uVar19 = uVar19 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar19 != 0);
			}
			pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Network_Items_IItemTransport_TypeInfo,0);
		LAB_0278f20c:
			bVar6 = (*pVVar11.methodPtr)(pWVar21,pVVar11.method);
			pMVar16 = method_03;
			if ((bool)(bVar6 & 1) != (__this_01._Active_k__BackingField != false)) {
				if ((bVar6 & 1) == 0) {
					Wardraft_Network_Items_ItemNetwork.Deactivate(__this_01,method_03);
					pMVar16 = extraout_x1_03;
				}
				else {
					Wardraft_Network_Items_ItemNetwork.Activate(__this_01,method_03);
					pMVar16 = extraout_x1_02;
				}
			}
			Wardraft_Network_Items_ItemNetwork.TickExpiry(__this_01,pMVar16);
			if (__this_01._Active_k__BackingField == false) {
				return;
			}
			fVar24 = UnityEngine_Time.get_time();
			pSVar12 = __this_01.list;
			if (pSVar12 != null) {
				iVar7 = pSVar12._size + -1;
				if (iVar7 < 0) {
		LAB_0278f368:
					if (__this_01.nextDriftCheck <= fVar24) {
						pSVar12 = __this_01.list;
						__this_01.nextDriftCheck = fVar24 + 1.0;
						if (pSVar12 == null) goto LAB_0278f498;
						iVar7 = pSVar12._size + -1;
						if (-1 < iVar7) {
							do {
								if (iVar7 < pSVar12._size) {
									x =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar5 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar5) {
										if (__this_01.list == null) break;
										pMVar16 = Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__;
										pWVar13 =  System_Collections_Generic_List<object>.get_Item(__this_01.list, iVar7, Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
										Wardraft_Network_Items_ItemNetwork.CheckDrift(__this_01,pWVar13,pMVar16);
									}
								}
								iVar7 = iVar7 + -1;
								if (iVar7 < 0) goto LAB_0278f40c;
								pSVar12 = __this_01.list;
							} while (pSVar12 != null);
							goto LAB_0278f498;
						}
					}
		LAB_0278f40c:
					pSVar12 = __this_01.list;
					if (pSVar12 != null) {
						iVar7 = 0;
						while (iVar7 < pSVar12._size) {
							pIVar14 = System_Collections_Generic_List<object>.get_Item(pSVar12,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
							if (pIVar14 == null) goto LAB_0278f498;
							x_00 = pIVar14[3].klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
							if (bVar5) {
								if (((__this_01.list == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item( __this_01.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__), pIVar14 == null)) || (pIVar14[3].klass == null)) goto LAB_0278f498;
								Wardraft_Network_Items_NetworkedGun.NetTick(pIVar14[3].klass,fVar24);
							}
							pSVar12 = __this_01.list;
							iVar7 = iVar7 + 1;
							if (pSVar12 == null) goto LAB_0278f498;
						}
						pWVar21 = __this_01._Transport_k__BackingField;
						if (pWVar21 != null) {
							pWVar17 = pWVar21.klass;
							uVar2._0_1_ = (pWVar17._2).rank;
							uVar2._1_1_ = (pWVar17._2).minimumAlignment;
							uVar19 = (ulong)uVar2;
							if (uVar19 == 0) goto LAB_0278f4d4;
							piVar20 = &((pWVar17._1).interfaceOffsets).offset;
							goto LAB_0278f4bc;
						}
					}
				}
				else {
					do {
						pWVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pMVar16 = 0x0;
						bVar5 = UnityEngine_Object.op_Equality(pWVar13,null);
						if (bVar5) {
							if (__this_01.list == null) break;
							System_Collections_Generic_List<object>.RemoveAt(__this_01.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_RemoveAt__);
						}
						else {
							Wardraft_Network_Items_ItemNetwork.Reconcile(__this_01,pWVar13,fVar24,pMVar16);
							Wardraft_Network_Items_ItemNetwork.ApplyAuthority(__this_01,pWVar13,pMVar16);
						}
						iVar7 = iVar7 + -1;
						if (iVar7 < 0) goto LAB_0278f368;
						pSVar12 = __this_01.list;
					} while (pSVar12 != null);
				}
			}
		}
		LAB_0278f498:
		ThrowNullReferenceException();
		while( true ) {
			uVar19 = uVar19 - 1;
			piVar20 = piVar20 + 4;
			if (uVar19 == 0) break;
		LAB_0278f4bc:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
				pVVar11 = pWVar17.vtable + (*piVar20 + 6);
				goto LAB_0278f510;
			}
		}
		LAB_0278f4d4:
		pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Network_Items_IItemTransport_TypeInfo,6);
		LAB_0278f510:
		fVar24 = (float)(*pVVar11.methodPtr)(pWVar21,pVVar11.method);
		if (fVar24 <= 1.0) {
			fVar24 = 1.0;
		}
		fVar24 = 1.0 / fVar24;
		fVar23 = __this_01.streamTimer + fVar23;
		__this_01.streamTimer = fVar23;
		pMVar16 = method_04;
		if (fVar24 <= fVar23) {
			fVar25 = fVar23 - fVar24;
			if (fVar24 <= fVar23 - fVar24) {
				fVar25 = fVar24;
			}
			__this_01.streamTimer = fVar25;
			Wardraft_Network_Items_ItemNetwork.SendStream(__this_01,fVar24,method_04);
			pMVar16 = extraout_x1_04;
		}
		Wardraft_Network_Items_ItemNetwork.FlushSpawns(__this_01,pMVar16);
		Wardraft_Network_Items_ItemNetwork.TickImpacts(__this_01,method_05);
		if (0.0 <= __this_01.reaskSince) {
			fVar23 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar23 - __this_01.reaskSince <= 20.0) {
				pWVar21 = __this_01._Transport_k__BackingField;
				if (pWVar21 == null) {
		LAB_02792fe4:
					ThrowNullReferenceException();
				}
				pWVar17 = pWVar21.klass;
				uVar3._0_1_ = (pWVar17._2).rank;
				uVar3._1_1_ = (pWVar17._2).minimumAlignment;
				uVar19 = (ulong)uVar3;
				if (uVar19 != 0) {
					piVar20 = &((pWVar17._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar11 = pWVar17.vtable + (*piVar20 + 3);
							goto LAB_02792dc4;
						}
						uVar19 = uVar19 - 1;
						piVar20 = piVar20 + 4;
					} while (uVar19 != 0);
				}
				pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02792dc4:
				iVar7 = (*pVVar11.methodPtr)(pWVar21,pVVar11.method);
				if ((iVar7 != 0) && (iVar7 != __this_01.reaskLeaver)) {
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_01,method_06);
					if (iVar7 != iVar8) {
						pWVar21 = __this_01._Transport_k__BackingField;
						if (pWVar21 == null) goto LAB_02792fe4;
						pWVar17 = pWVar21.klass;
						uVar4._0_1_ = (pWVar17._2).rank;
						uVar4._1_1_ = (pWVar17._2).minimumAlignment;
						uVar19 = (ulong)uVar4;
						if (uVar19 != 0) {
							piVar20 = &((pWVar17._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar11 = pWVar17.vtable + (*piVar20 + 4);
									goto LAB_02792e50;
								}
								uVar19 = uVar19 - 1;
								piVar20 = piVar20 + 4;
							} while (uVar19 != 0);
						}
						pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02792e50:
						uVar19 = (*pVVar11.methodPtr)(pWVar21,iVar7,pVVar11.method);
						if ((uVar19 & 1) == 0) {
							return;
						}
					}
					__this_01.askedMaster = iVar7;
					__this_01.reaskSince = -1.0;
					pWVar18 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar8 = pWVar18._SnapshotReasks_k__BackingField;
					if (cRam0000000005e0969d == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e0969d = '\x01';
						pWVar18 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar18._SnapshotReasks_k__BackingField = iVar8 + 1;
					arg0 = __this_01.Name;
					auVar26 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_01,auVar26._8_8_);
					pSVar22 = "[{0}] the master we asked (actor {1}) left inside our join window: asking {2} for the item records again.";
					pSVar15 = "everybody (we are the master now)";
					if (iVar7 != iVar8) {
						pSVar15 = System_Int32.ToString((int)&stack0xffffffffffffffcc);
						pSVar15 = System_String.Concat("the new master ",pSVar15);
					}
					pSVar22 = System_String.Format(pSVar22,arg0,auVar26._0_8_,pSVar15);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar22);
					auVar26 = func_0x02600adc(byte___TypeInfo,0);
					iVar9 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_01,auVar26._8_8_);
					iVar8 = 0;
					if (iVar7 != iVar9) {
						iVar8 = iVar7;
					}
					Wardraft_Network_Items_ItemNetwork.Send(__this_01,0x9c,auVar26._0_8_,true,iVar8,in_x5);
				}
			}
			else {
				__this_01.reaskSince = -1.0;
				pSVar22 = __this_01.Name;
				pIVar14 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
				arg2 = func_0x02600b74(float_TypeInfo,&stack0xffffffffffffffc4);
				pSVar22 = System_String.Format("[{0}] item re-ask after actor {1} left: no new master in {2:F0} s, given up.",pSVar22,pIVar14,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar22);
			}
		}
		return;
	}

	private FusionSession get_Session()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		return Wardraft_Network_FusionSession._Main_k__BackingField;
	}

	private void Hook(FusionSession s)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Action_int__o *pSVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_int__o *pSVar6;
		MethodInfo *method_00;
		System_Action_int__o **ppSVar7;
		Wardraft_Network_FusionSession_o **ppWVar8;
		System_Action_int__o *a;
		Wardraft_Network_FusionSession_o *pWVar9;

		ppWVar8 = &this.hookedSession;
		pWVar9 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(s,pWVar9);
		if (!bVar2) {
			pWVar9 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
			if (bVar2) {
				pWVar9 = this.hookedSession;
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				method_00 = Method_Wardraft_Network_FusionItemNetwork_OnPlayerLeft__;
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_OnPlayerLeft__, 0x0);
				if (pWVar9 == null) goto LAB_02749698;
				Wardraft_Network_FusionSession.remove_PlayerLeft(pWVar9,pSVar3,method_00);
			}
			*ppWVar8 = s;
			func_0x026009b8(ppWVar8,s);
			pWVar9 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
			if (bVar2) {
				pWVar9 = this.hookedSession;
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionItemNetwork_OnPlayerLeft__, 0x0);
				if (pWVar9 != null) {
					ppSVar7 = &pWVar9.PlayerLeft;
					a = *ppSVar7;
					do {
						pSVar4 = System_Delegate.Combine(a,pSVar3);
						pSVar1 = System_Action<int>_TypeInfo;
						if (pSVar4 == null) {
							lVar5 = 0;
						}
						else {
							lVar5 = func_0x02600b70(pSVar4,System_Action<int>_TypeInfo);
							if (lVar5 == 0) {
								ThrowInvalidCastException(pSVar4,pSVar1);
							}
						}
						pSVar6 = func_0x025c3720(ppSVar7,lVar5,a);
						bVar2 = a != pSVar6;
						a = pSVar6;
					} while (bVar2);
					return;
				}
		LAB_02749698:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public bool get_InRoom()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(0x1,method_00);
		if (pWVar2 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar2,method_01);
			if (!bVar1) {
				return false;
			}
			if (this._Holders_k__BackingField != null) {
				return this._Holders_k__BackingField._Ready_k__BackingField != false;
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_Connecting()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		float fVar3;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(auVar4._0_8_,auVar4._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if ((!bVar1) || (bVar1 = Wardraft_Network_FusionItemNetwork.get_InRoom(this,method_00), bVar1))
		{
			return false;
		}
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_01);
		if (pWVar2 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_IsOffline(pWVar2,method_02);
			if (bVar1) {
				return false;
			}
			pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_03);
			if (pWVar2 != null) {
				if (pWVar2._State_k__BackingField == 0) {
					return false;
				}
				pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(pWVar2,method_04);
				if (pWVar2 != null) {
					bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar2,method_05);
					if (!bVar1) {
						fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
						return fVar3 < 15.0;
					}
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public int get_LocalActor()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Nullable_int__o SVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) goto LAB_02745390;
		key = Fusion_NetworkRunner.get_LocalPlayer(pWVar2._Runner_k__BackingField);
		FStack_28 = key;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw < 1) {
			return 0;
		}
		if (pWVar2.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar2.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar3 = Fusion_NetworkRunner.GetPlayerActorId(pWVar2._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar3.value;
			if (iStack_24 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			iStack_24 = 0;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			if (iStack_24 < 2) {
				iStack_24 = 1;
			}
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar2._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar2._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar2.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar2.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar2.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar2.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public int get_MasterActor()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Nullable_int__o SVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionItemNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
		if (bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) {
		LAB_027452e8:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) goto LAB_027452e8;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
		if (bVar1) {
			pFVar4 = pWVar2._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
			if (!bVar1) {
				return 0;
			}
			if (pWVar2._Runner_k__BackingField == null) {
		LAB_02745390:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
			if (!bVar1) {
				return 0;
			}
			if (pWVar2._Runner_k__BackingField == null) goto LAB_02745390;
			key = Fusion_NetworkRunner.get_LocalPlayer(pWVar2._Runner_k__BackingField);
		}
		else {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_027452e8;
			key = Fusion_NetworkRunner.GetMasterClient(pWVar2._Runner_k__BackingField);
		}
		FStack_28.Raw = key.Raw;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw < 1) {
			return 0;
		}
		if (pWVar2.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar2.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar3 = Fusion_NetworkRunner.GetPlayerActorId(pWVar2._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar3.value;
			if (iStack_24 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			iStack_24 = 0;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			if (iStack_24 < 2) {
				iStack_24 = 1;
			}
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar2._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar2._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar2.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar2.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar2.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar2.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		Fusion_PlayerRef_o FVar3;
		Wardraft_Network_FusionSession_o *pWVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		undefined1 auVar6 [16];

		pMVar5 = (ulong)(uint)actor;
		pWVar4 = Wardraft_Network_FusionItemNetwork.get_Session(this,pMVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar5 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar1) {
			return false;
		}
		pWVar4 = Wardraft_Network_FusionItemNetwork.get_Session(0x1,method_00);
		if (pWVar4 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar4,method_01);
			if (!bVar1) {
				return false;
			}
			pWVar4 = Wardraft_Network_FusionItemNetwork.get_Session((ulong)bVar1,method_02);
			if (pWVar4 != null) {
				if (actor < 1) {
					bVar1 = false;
				}
				else {
					FVar2 = Wardraft_Network_FusionSession.PlayerOf(pWVar4,actor,pMVar5);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar3 = Fusion_PlayerRef.get_None();
					bVar1 = FVar2.Raw != FVar3.Raw;
				}
				return bVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *__this_00;
		Fusion_NetworkRunner_o *x;
		float fVar4;
		double dVar5;
		double dVar6;
		undefined1 auVar7 [16];
		double dStack_38;
		double in_stack_ffffffffffffffe8;

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionItemNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar2) {
			fVar4 = UnityEngine_Time.get_time();
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar6 = (double)(fVar4 * 1000.0);
			dVar5 = (double)func_0x05699b50(dVar6,&stack0xffffffffffffffe8);
			if (0.0 <= fVar4 * 1000.0) {
				if (dVar5 != 0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + 0.5);
					goto LAB_02749ed8;
				}
				dVar5 = 1.0;
			}
			else {
				if (dVar5 != -0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + -0.5);
					goto LAB_02749ed8;
				}
				dVar5 = -1.0;
			}
			if (((long)in_stack_ffffffffffffffe8 & 1U) != 0) {
				in_stack_ffffffffffffffe8 = in_stack_ffffffffffffffe8 + dVar5;
			}
		LAB_02749ed8:
			iVar1 = -0x80000000;
			if (in_stack_ffffffffffffffe8 != INFINITY) {
				iVar1 = (int)in_stack_ffffffffffffffe8;
			}
			return iVar1;
		}
		pWVar3 = Wardraft_Network_FusionItemNetwork.get_Session((ulong)bVar2,method_00);
		__this_00 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar2) {
			bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (bVar2) {
				x = pWVar3.clockReadyRunner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,__this_00);
				if (bVar2) {
					fVar4 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
					iVar1 = -0x80000000;
					if (fVar4 * 1000.0 != INFINITY) {
						iVar1 = (int)(fVar4 * 1000.0);
					}
					pWVar3.lastServerMs = iVar1;
					pWVar3.clockReadyRunner = __this_00;
					func_0x026009b8(&pWVar3.clockReadyRunner,__this_00);
					return pWVar3.lastServerMs;
				}
				fVar4 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
				iVar1 = -0x80000000;
				if (fVar4 * 1000.0 != INFINITY) {
					iVar1 = (int)(fVar4 * 1000.0);
				}
				goto LAB_02748a70;
			}
		}
		fVar4 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)(fVar4 * 1000.0);
		dVar5 = (double)func_0x05699b50(dVar6,&dStack_38);
		if (0.0 <= fVar4 * 1000.0) {
			if (dVar5 == 0.5) {
				dVar5 = 1.0;
				goto LAB_02748a30;
			}
			dStack_38 = (double)(long)(dVar6 + 0.5);
		}
		else if (dVar5 == -0.5) {
			dVar5 = -1.0;
		LAB_02748a30:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar5;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar6 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar1 = (int)dStack_38;
		}
		LAB_02748a70:
		pWVar3.lastServerMs = iVar1;
		return iVar1;
	}

	public float get_SendRate()
	{
		return 20.0;
	}

	public void Send(ItemMessage kind, byte[] payload, bool reliable, int targetActor = 0)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o target;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionMessages_c *pWVar6;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		MethodInfo *pMVar8;
		long lVar9;
		System_Boolean_array *pSVar10;
		Fusion_NetworkRunner_o *__this_01;
		undefined1 auVar11 [16];
		Fusion_RpcInfo_o FStack_160;
		Fusion_RpcInfo_o FStack_140;
		Fusion_RpcInfo_o FStack_120;
		Fusion_RpcInfo_o FStack_100;
		Fusion_RpcInfo_o FStack_e0;
		Fusion_RpcInfo_o FStack_c0;
		Fusion_RpcInfo_o FStack_a0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		byte abStack_54 [12];

		pMVar7 = (ulong)kind;
		pMVar8 = pMVar7;
		__this_00 = Wardraft_Network_FusionItemNetwork.get_Session(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar4) {
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				target = Fusion_PlayerRef.get_None();
				if (targetActor != 0) {
					target = Wardraft_Network_FusionSession.PlayerOf(__this_00,targetActor,pMVar8);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar5 = Fusion_PlayerRef.get_None();
					if (target.Raw == FVar5.Raw) {
						return;
					}
				}
				__this_01 = __this_00._Runner_k__BackingField;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = (ulong)(uint)target.Raw;
				uStack_78 = 0;
				uStack_80 = 0;
				uStack_68 = 0;
				uStack_70 = 0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar4) {
					if (__this_01 == null) {
		LAB_02747df0:
						ThrowNullReferenceException();
					}
					bVar4 = Fusion_NetworkRunner.get_IsRunning(__this_01);
					if ((bVar4) && (bVar4 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_01), pMVar3 = Method_System_Array_Empty<byte>__, !bVar4)) {
						if (payload == null) {
							lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar9 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar9 = *(long *)(pMVar3 + 0x38);
							}
							lVar9 = *(long *)(lVar9 + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							if (*(int *)(lVar9 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar9 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							payload = **(undefined8 **)(lVar9 + 0xb8);
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Network_FusionMessages. _MessagesSent_k__BackingField;
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = iVar1 + 1;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						if (payload == null) goto LAB_02747df0;
						uVar2 = payload.Length;
						iVar1 = pWVar6.static_fields._BytesSent_k__BackingField;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						pWVar6.static_fields._BytesSent_k__BackingField = iVar1 + (int)uVar2;
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FVar5 = Fusion_PlayerRef.get_None();
						if ((int)payload.Length < 0x191) {
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (reliable) {
								if (target.Raw != FVar5.Raw) {
									FStack_a0.Channel = 0;
									FStack_a0._12_4_ = 0;
									FStack_a0.Tick.Raw = 0;
									FStack_a0.Source.Raw = 0;
									FStack_a0.IsInvokeLocal = false;
									FStack_a0._25_7_ = 0;
									FStack_a0._validationResult = 0;
									if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									FStack_100.Channel = FStack_a0.Channel;
									FStack_100._12_4_ = FStack_a0._12_4_;
									FStack_100.Tick.Raw = FStack_a0.Tick.Raw;
									FStack_100.Source.Raw = FStack_a0.Source.Raw;
									FStack_100.IsInvokeLocal = FStack_a0.IsInvokeLocal;
									FStack_100._25_7_ = FStack_a0._25_7_;
									FStack_100._validationResult = FStack_a0._validationResult;
									Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target,kind,payload,&FStack_100,method);
								}
								else {
									FStack_a0.Channel = 0;
									FStack_a0._12_4_ = 0;
									FStack_a0.Tick.Raw = 0;
									FStack_a0.Source.Raw = 0;
									FStack_a0.IsInvokeLocal = false;
									FStack_a0._25_7_ = 0;
									FStack_a0._validationResult = 0;
									if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									FStack_120.Channel = FStack_a0.Channel;
									FStack_120._12_4_ = FStack_a0._12_4_;
									FStack_120.Tick.Raw = FStack_a0.Tick.Raw;
									FStack_120.Source.Raw = FStack_a0.Source.Raw;
									FStack_120.IsInvokeLocal = FStack_a0.IsInvokeLocal;
									FStack_120._25_7_ = FStack_a0._25_7_;
									FStack_120._validationResult = FStack_a0._validationResult;
									Wardraft_Network_FusionMessages.RpcReliable(__this_01,kind,payload,&FStack_120,pMVar8);
								}
							}
							else if (target.Raw != FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_140.Channel = FStack_a0.Channel;
								FStack_140._12_4_ = FStack_a0._12_4_;
								FStack_140.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_140.Source.Raw = FStack_a0.Source.Raw;
								FStack_140.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_140._25_7_ = FStack_a0._25_7_;
								FStack_140._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcUnreliableTo(__this_01,target,kind,payload,&FStack_140,method);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_160.Channel = FStack_a0.Channel;
								FStack_160._12_4_ = FStack_a0._12_4_;
								FStack_160.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_160.Source.Raw = FStack_a0.Source.Raw;
								FStack_160.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_160._25_7_ = FStack_a0._25_7_;
								FStack_160._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcUnreliable(__this_01,kind,payload,&FStack_160,pMVar8);
							}
						}
						else {
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Network_FusionMessages. _LargeSent_k__BackingField;
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
							pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
							Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
							if (pSVar10 == null) goto LAB_02747df0;
							if ((uint)pSVar10.Length <= (uint)kind) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar7[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)kind) goto LAB_02747df4;
								pMVar7[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = kind;
								arg0 = func_0x02600b74(byte_TypeInfo,abStack_54);
								FStack_a0.Tick.Raw = (int)payload.Length;
								arg1 = func_0x02600b74(int_TypeInfo,&FStack_a0);
								message = System_String.Format("[Net] message code {0} ({1} B) went on the large-data channel (not ordered with small messages).",arg0,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_e0.Channel = FStack_a0.Channel;
								FStack_e0._12_4_ = FStack_a0._12_4_;
								FStack_e0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_e0.Source.Raw = FStack_a0.Source.Raw;
								FStack_e0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_e0._25_7_ = FStack_a0._25_7_;
								FStack_e0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,kind,payload,&FStack_e0,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_c0.Channel = FStack_a0.Channel;
								FStack_c0._12_4_ = FStack_a0._12_4_;
								FStack_c0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_c0.Source.Raw = FStack_a0.Source.Raw;
								FStack_c0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_c0._25_7_ = FStack_a0._25_7_;
								FStack_c0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target,kind,payload,&FStack_c0,method);
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	public void CompareAndSetHolder(int itemId, bool hasExpected, int expected, int value)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		bool bVar4;
		undefined4 uVar5;
		Wardraft_Network_FusionSession_o *pWVar6;
		Wardraft_Network_HolderRegistry_o *__this_01;
		System_Byte_array *pSVar7;
		VirtualInvokeData *pVVar8;
		MethodInfo *pMVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar10;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar14;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_02;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar15;
		undefined1 auVar16 [16];
		undefined1 auStack_58 [8];
		System_Collections_Generic_KeyValuePair_int__int__o SStack_50;
		bool bStack_48;
		bool bStack_47;
		undefined2 uStack_46;
		int iStack_44;
		Wardraft_Network_FusionItemNetwork_o *__this_00;

		method_04 = (ulong)(uint)value;
		method_03 = (ulong)hasExpected;
		pMVar9 = (ulong)(uint)itemId;
		__this_00 = this;
		method_00 = pMVar9;
		pWVar6 = Wardraft_Network_FusionItemNetwork.get_Session(__this_00,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar4) {
			return;
		}
		pWVar6 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_01);
		if (pWVar6 != null) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar6,method_02);
			if (!bVar4) {
				return;
			}
			__this_01 = this._Holders_k__BackingField;
			if (__this_01 != null) {
				bVar4 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_01,pMVar9);
				if (bVar4) {
					iStack_44 = 0;
					if (__this_01.table != null) {
						bVar4 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(__this_01.table,itemId,&iStack_44,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
						if (hasExpected) {
							if (!bVar4 || iStack_44 != expected) {
								return;
							}
						}
						else if (bVar4) {
							return;
						}
						__this_02 = __this_01.changes;
						if (__this_02 != null) {
							__this_02._size = 0;
							__this_02._version = __this_02._version + 1;
							SStack_50.key = 0;
							SStack_50.value = 0;
							System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_50,itemId,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
							pMVar9 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
							pSVar11 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar11 != null) {
								uVar3 = __this_02._size;
								if (uVar3 < (uint)pSVar11.Length) {
									__this_02._size = uVar3 + 1;
									pSVar11[(int)uVar3] = SStack_50;
								}
								else {
									method_04 = *(MethodInfo **)(*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_02,SStack_50,method_04);
								}
								Wardraft_Network_HolderRegistry.Commit(__this_01,__this_01.changes,method_04);
								return;
							}
						}
					}
					ThrowNullReferenceException();
				}
				SStack_50 = (System_Collections_Generic_KeyValuePair_int__int__o) ((ulong)(uint)expected << 0x20);
				bStack_48 = true;
				uStack_46 = 0;
				auStack_58._0_4_ = itemId;
				auStack_58._4_4_ = value;
				bStack_47 = hasExpected;
				Wardraft_Network_HolderRegistry.AddPending(__this_01,auStack_58,method_03);
				if (__this_01.writer != null) {
					Wardraft_Network_Items_NetWriter.Clear(__this_01.writer);
					if (__this_01.writer != null) {
						Wardraft_Network_Items_NetWriter.Int(__this_01.writer,itemId);
						if (__this_01.writer != null) {
							Wardraft_Network_Items_NetWriter.Bool(__this_01.writer,hasExpected);
							if (__this_01.writer != null) {
								Wardraft_Network_Items_NetWriter.Int(__this_01.writer,expected);
								if (__this_01.writer != null) {
									Wardraft_Network_Items_NetWriter.Int(__this_01.writer,value);
									if (__this_01.writer != null) {
										pWVar14 = __this_01.output;
										pSVar7 = Wardraft_Network_Items_NetWriter.ToArray(__this_01.writer);
										pWVar15 = __this_01.output;
										if (pWVar15 != null) {
											pWVar10 = pWVar15.klass;
											uVar1._0_1_ = (pWVar10._2).rank;
											uVar1._1_1_ = (pWVar10._2).minimumAlignment;
											uVar12 = (ulong)uVar1;
											if (uVar12 != 0) {
												piVar13 = &((pWVar10._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
														pVVar8 = pWVar10.vtable + (*piVar13 + 1);
														goto LAB_027758c4;
													}
													uVar12 = uVar12 - 1;
													piVar13 = piVar13 + 4;
												} while (uVar12 != 0);
											}
											pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar15, Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_027758c4:
											uVar5 = (*pVVar8.methodPtr)(pWVar15,pVVar8.method);
											if (pWVar14 != null) {
												pWVar10 = pWVar14.klass;
												uVar2._0_1_ = (pWVar10._2).rank;
												uVar2._1_1_ = (pWVar10._2).minimumAlignment;
												uVar12 = (ulong)uVar2;
												if (uVar12 != 0) {
													piVar13 = &((pWVar10._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
															pVVar8 = pWVar10.vtable + (*piVar13 + 2);
															goto LAB_02775928;
														}
														uVar12 = uVar12 - 1;
														piVar13 = piVar13 + 4;
													} while (uVar12 != 0);
												}
												pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar14, Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		LAB_02775928:
												(*pVVar8.methodPtr)(pWVar14,200,pSVar7,uVar5,pVVar8.method);
												return;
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
		}
		ThrowNullReferenceException();
	}

	public void SetHolder(int itemId, int value)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		Wardraft_Network_HolderRegistry_o *__this_01;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar5;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_02;
		undefined1 auVar6 [16];
		System_Collections_Generic_KeyValuePair_int__int__o SStack_38;
		Wardraft_Network_FusionItemNetwork_o *__this_00;

		method_02 = (ulong)(uint)value;
		__this_00 = this;
		pMVar4 = (ulong)(uint)itemId;
		pWVar3 = Wardraft_Network_FusionItemNetwork.get_Session(__this_00,pMVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (bVar2) {
			return;
		}
		pWVar3 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_00);
		if (pWVar3 != null) {
			bVar2 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar3,method_01);
			if (!bVar2) {
				return;
			}
			__this_01 = this._Holders_k__BackingField;
			if (__this_01 != null) {
				__this_02 = __this_01.changes;
				if (__this_02 != null) {
					__this_02._size = 0;
					__this_02._version = __this_02._version + 1;
					SStack_38.key = 0;
					SStack_38.value = 0;
					System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_38,itemId,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
					pMVar4 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
					pSVar5 = __this_02._items;
					__this_02._version = __this_02._version + 1;
					if (pSVar5 != null) {
						uVar1 = __this_02._size;
						if (uVar1 < (uint)pSVar5.Length) {
							__this_02._size = uVar1 + 1;
							pSVar5[(int)uVar1] = SStack_38;
						}
						else {
							method_02 = *(MethodInfo **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_02,SStack_38,method_02);
						}
						Wardraft_Network_HolderRegistry.SetMany(__this_01,  __this_01.changes,method_02);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void SetHolders(IReadOnlyList<KeyValuePair<int, int>> values)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		Wardraft_Network_FusionSession_o *pWVar10;
		VirtualInvokeData *pVVar11;
		Wardraft_Network_HolderRegistry_o *__this_00;
		int extraout_var;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar12;
		MethodInfo *in_x4;
		System_Collections_Generic_IReadOnlyList_KeyValuePair_int__int___c *pSVar13;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar14;
		ulong uVar15;
		int *piVar16;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar17;
		undefined1 auVar18 [16];
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_68;
		undefined8 uStack_50;
		undefined4 uStack_48;

		auVar18._8_8_ = values;
		auVar18._0_8_ = this;
		pWVar10 = Wardraft_Network_FusionItemNetwork.get_Session(auVar18._0_8_,auVar18._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar7 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar7) {
			return;
		}
		pWVar10 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_00);
		if (pWVar10 != null) {
			bVar7 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar10,method_01);
			if (!bVar7) {
				return;
			}
			if (values != null) {
				pSVar13 = values.klass;
				uVar1._0_1_ = (pSVar13._2).rank;
				uVar1._1_1_ = (pSVar13._2).minimumAlignment;
				uVar15 = (ulong)uVar1;
				if (uVar15 != 0) {
					piVar16 = &((pSVar13._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
							pVVar11 = pSVar13.vtable + *piVar16;
							goto LAB_0274a2d8;
						}
						uVar15 = uVar15 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar15 != 0);
				}
				pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_0274a2d8:
				iVar8 = (*pVVar11.methodPtr)(values,pVVar11.method);
				if (iVar8 == 0) {
					return;
				}
				__this_00 = this._Holders_k__BackingField;
				if (__this_00 != null) {
					pMVar12 = 0x0;
					if (values != null) {
						pSVar13 = values.klass;
						uVar2._0_1_ = (pSVar13._2).rank;
						uVar2._1_1_ = (pSVar13._2).minimumAlignment;
						uVar15 = (ulong)uVar2;
						if (uVar15 != 0) {
							piVar16 = &((pSVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
									pVVar11 = pSVar13.vtable + *piVar16;
									goto LAB_02776178;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						pMVar12 = 0x0;
						pVVar11 = (VirtualInvokeData *)func_0x025e35b8(values);
		LAB_02776178:
						iVar8 = (*pVVar11.methodPtr)(values,pVVar11.method);
						if (iVar8 == 0) {
							return;
						}
						bVar7 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_00,method_02);
						if (bVar7) {
							Wardraft_Network_HolderRegistry.ApplySets(__this_00,values,pMVar12);
							return;
						}
						iVar8 = 0;
						do {
							pSVar13 = values.klass;
							uVar3._0_1_ = (pSVar13._2).rank;
							uVar3._1_1_ = (pSVar13._2).minimumAlignment;
							uVar15 = (ulong)uVar3;
							if (uVar15 != 0) {
								piVar16 = &((pSVar13._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo)
									{
										pVVar11 = pSVar13.vtable + *piVar16;
										goto LAB_02776204;
									}
									uVar15 = uVar15 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar15 != 0);
							}
							pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_02776204:
							iVar9 = (*pVVar11.methodPtr)(values,pVVar11.method);
							if (iVar9 <= iVar8) goto LAB_02776308;
							uStack_48._0_1_ = false;
							uStack_48._1_1_ = false;
							uStack_48._2_2_ = 0;
							uStack_50._0_4_ = 0;
							uStack_50._4_4_ = 0;
							pSVar13 = values.klass;
							uVar4._0_1_ = (pSVar13._2).rank;
							uVar4._1_1_ = (pSVar13._2).minimumAlignment;
							uVar15 = (ulong)uVar4;
							if (uVar15 != 0) {
								piVar16 = &((pSVar13._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
										pVVar11 = pSVar13.vtable + *piVar16;
										goto LAB_0277626c;
									}
									uVar15 = uVar15 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar15 != 0);
							}
							pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_0277626c:
							iVar9 = (*pVVar11.methodPtr)(values,iVar8,pVVar11.method);
							pSVar13 = values.klass;
							uVar5._0_1_ = (pSVar13._2).rank;
							uVar5._1_1_ = (pSVar13._2).minimumAlignment;
							uVar15 = (ulong)uVar5;
							if (uVar15 != 0) {
								piVar16 = &((pSVar13._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
										pVVar11 = pSVar13.vtable + *piVar16;
										goto LAB_027762cc;
									}
									uVar15 = uVar15 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar15 != 0);
							}
							pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_027762cc:
							pMVar12 = pVVar11.method;
							(*pVVar11.methodPtr)(values,iVar8);
							WStack_68.sentTo = (int)uStack_50;
							WStack_68.expected = uStack_50._4_4_;
							WStack_68.cas = uStack_48._0_1_;
							WStack_68.hasExpected = uStack_48._1_1_;
							WStack_68._18_2_ = uStack_48._2_2_;
							WStack_68.id = iVar9;
							WStack_68.value = extraout_var;
							Wardraft_Network_HolderRegistry.AddPending(__this_00,&WStack_68,pMVar12);
							iVar8 = iVar8 + 1;
						} while( true );
					}
					goto LAB_027763a0;
				}
			}
		}
		ThrowNullReferenceException();
		LAB_02776308:
		pWVar17 = __this_00.output;
		if (pWVar17 != null) {
			pWVar14 = pWVar17.klass;
			uVar6._0_1_ = (pWVar14._2).rank;
			uVar6._1_1_ = (pWVar14._2).minimumAlignment;
			uVar15 = (ulong)uVar6;
			if (uVar15 != 0) {
				piVar16 = &((pWVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar11 = pWVar14.vtable + (*piVar16 + 1);
						goto LAB_02776368;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar17,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_02776368:
			iVar8 = (*pVVar11.methodPtr)(pWVar17,pVVar11.method);
			Wardraft_Network_HolderRegistry.SendList(__this_00,0xc9,values,iVar8,in_x4);
			return;
		}
		LAB_027763a0:
		ThrowNullReferenceException();
	}

	public void ReadAllHolderValues(Action<int, int> onValue)
	{
		bool bVar1;
		Wardraft_Network_HolderRegistry_o *pWVar2;
		System_Collections_Generic_Dictionary_int__int__o *__this_00;
		undefined1 auStack_60 [32];
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_40;

		pWVar2 = this._Holders_k__BackingField;
		SStack_40._version = 0;
		SStack_40._index = 0;
		SStack_40._dictionary = 0x0;
		SStack_40._current.value = 0x0;
		SStack_40._current.key = 0x0;
		__this_00 = pWVar2.table;
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<int,_int>.GetEnumerator(auStack_60, __this_00,  Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__);
			SStack_40._version = auStack_60._8_4_;
			SStack_40._index = auStack_60._12_4_;
			SStack_40._dictionary = auStack_60._0_8_;
			SStack_40._current.value = auStack_60._24_8_;
			SStack_40._current.key = auStack_60._16_8_;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_Enumerator<int,_int>.MoveNext(&SStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_Dictionary_Enumerator<int,_int>.Dispose(&SStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
					return;
				}
				if (onValue == null) break;
				(*(code *)onValue.invoke_impl) (onValue.method_code,SStack_40._current.key,(ulong)SStack_40._current.key >> 0x20, onValue.method);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public Transform GetPlayerHand(int actor, bool left)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Network_NetworkedPlayer_o *x;
		UnityEngine_Transform_o *pUVar3;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_NetworkedPlayer.Find(actor);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		pUVar3 = 0x0;
		if (!bVar2) {
			lVar1 = 0x78;
			if (!left) {
				lVar1 = 0x80;
			}
			pUVar3 = *(UnityEngine_Transform_o **)((long)&x.klass + lVar1);
		}
		return pUVar3;
	}

	public IStowRack GetPlayerRack(int actor)
	{
		bool bVar1;
		Wardraft_Network_NetworkedPlayer_o *x;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Object_o *pUStack_38;

		pUStack_38 = 0x0;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_NetworkedPlayer.Find(actor);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return 0x0;
		}
		if (this.racks != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.racks,actor, (Il2CppObject **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<int,_GunSlots>_TryGetValue__);
			pUVar2 = pUStack_38;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (!bVar1) {
					return pUStack_38;
				}
			}
			if (x != null) {
				pUVar2 =  UnityEngine_Component.GetComponentInChildren<object>(x,true,  Method_UnityEngine_Component_GetComponentInChildren<GunSlots>__);
				pUStack_38 = pUVar2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					if (this.racks == null) goto LAB_0274a5a0;
					System_Collections_Generic_Dictionary<int,_object>.set_Item(this.racks,actor, pUStack_38,  Method_System_Collections_Generic_Dictionary<int,_GunSlots>_set_Item__);
				}
				return pUStack_38;
			}
		}
		LAB_0274a5a0:
		ThrowNullReferenceException();
	}

	private void Wardraft.Network.HolderRegistry.IOutput.Send(byte code, byte[] payload, int target)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o target_00;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionMessages_c *pWVar6;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *pMVar7;
		MethodInfo *pMVar8;
		MethodInfo *in_x5;
		long lVar9;
		System_Boolean_array *pSVar10;
		Fusion_NetworkRunner_o *__this_01;
		undefined1 auVar11 [16];
		Fusion_RpcInfo_o FStack_120;
		Fusion_RpcInfo_o FStack_100;
		Fusion_RpcInfo_o FStack_e0;
		Fusion_RpcInfo_o FStack_c0;
		Fusion_RpcInfo_o FStack_a0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		byte abStack_54 [12];

		pMVar7 = (ulong)code;
		pMVar8 = pMVar7;
		__this_00 = Wardraft_Network_FusionItemNetwork.get_Session(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar4) {
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				target_00 = Fusion_PlayerRef.get_None();
				if (target != 0) {
					target_00 = Wardraft_Network_FusionSession.PlayerOf(__this_00,target,pMVar8);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar5 = Fusion_PlayerRef.get_None();
					if (target_00.Raw == FVar5.Raw) {
						return;
					}
				}
				__this_01 = __this_00._Runner_k__BackingField;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = (ulong)(uint)target_00.Raw;
				uStack_78 = 0;
				uStack_80 = 0;
				uStack_68 = 0;
				uStack_70 = 0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar4) {
					if (__this_01 == null) {
		LAB_02747df0:
						ThrowNullReferenceException();
					}
					bVar4 = Fusion_NetworkRunner.get_IsRunning(__this_01);
					if ((bVar4) && (bVar4 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_01), pMVar3 = Method_System_Array_Empty<byte>__, !bVar4)) {
						if (payload == null) {
							lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar9 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar9 = *(long *)(pMVar3 + 0x38);
							}
							lVar9 = *(long *)(lVar9 + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							if (*(int *)(lVar9 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar9 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							payload = **(undefined8 **)(lVar9 + 0xb8);
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Network_FusionMessages. _MessagesSent_k__BackingField;
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = iVar1 + 1;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						if (payload == null) goto LAB_02747df0;
						uVar2 = payload.Length;
						iVar1 = pWVar6.static_fields._BytesSent_k__BackingField;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						pWVar6.static_fields._BytesSent_k__BackingField = iVar1 + (int)uVar2;
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FVar5 = Fusion_PlayerRef.get_None();
						if ((int)payload.Length < 0x191) {
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target_00.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_120.Channel = FStack_a0.Channel;
								FStack_120._12_4_ = FStack_a0._12_4_;
								FStack_120.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_120.Source.Raw = FStack_a0.Source.Raw;
								FStack_120.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_120._25_7_ = FStack_a0._25_7_;
								FStack_120._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcReliable(__this_01,code,payload,&FStack_120,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_100.Channel = FStack_a0.Channel;
								FStack_100._12_4_ = FStack_a0._12_4_;
								FStack_100.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_100.Source.Raw = FStack_a0.Source.Raw;
								FStack_100.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_100._25_7_ = FStack_a0._25_7_;
								FStack_100._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target_00,code,payload,&FStack_100,in_x5);
							}
						}
						else {
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Network_FusionMessages. _LargeSent_k__BackingField;
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
							pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
							Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
							if (pSVar10 == null) goto LAB_02747df0;
							if ((uint)pSVar10.Length <= (uint)code) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar7[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)code) goto LAB_02747df4;
								pMVar7[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = code;
								arg0 = func_0x02600b74(byte_TypeInfo,abStack_54);
								FStack_a0.Tick.Raw = (int)payload.Length;
								arg1 = func_0x02600b74(int_TypeInfo,&FStack_a0);
								message = System_String.Format("[Net] message code {0} ({1} B) went on the large-data channel (not ordered with small messages).",arg0,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target_00.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_e0.Channel = FStack_a0.Channel;
								FStack_e0._12_4_ = FStack_a0._12_4_;
								FStack_e0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_e0.Source.Raw = FStack_a0.Source.Raw;
								FStack_e0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_e0._25_7_ = FStack_a0._25_7_;
								FStack_e0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,code,payload,&FStack_e0,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_c0.Channel = FStack_a0.Channel;
								FStack_c0._12_4_ = FStack_a0._12_4_;
								FStack_c0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_c0.Source.Raw = FStack_a0.Source.Raw;
								FStack_c0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_c0._25_7_ = FStack_a0._25_7_;
								FStack_c0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target_00,code,payload,&FStack_c0,in_x5);
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	private void SendRaw(byte code, byte[] payload, bool reliable, int targetActor)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o target;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionMessages_c *pWVar6;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		MethodInfo *pMVar8;
		long lVar9;
		System_Boolean_array *pSVar10;
		Fusion_NetworkRunner_o *__this_01;
		undefined1 auVar11 [16];
		Fusion_RpcInfo_o FStack_160;
		Fusion_RpcInfo_o FStack_140;
		Fusion_RpcInfo_o FStack_120;
		Fusion_RpcInfo_o FStack_100;
		Fusion_RpcInfo_o FStack_e0;
		Fusion_RpcInfo_o FStack_c0;
		Fusion_RpcInfo_o FStack_a0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		byte abStack_54 [12];

		pMVar7 = (ulong)code;
		pMVar8 = pMVar7;
		__this_00 = Wardraft_Network_FusionItemNetwork.get_Session(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar4) {
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				target = Fusion_PlayerRef.get_None();
				if (targetActor != 0) {
					target = Wardraft_Network_FusionSession.PlayerOf(__this_00,targetActor,pMVar8);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar5 = Fusion_PlayerRef.get_None();
					if (target.Raw == FVar5.Raw) {
						return;
					}
				}
				__this_01 = __this_00._Runner_k__BackingField;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = (ulong)(uint)target.Raw;
				uStack_78 = 0;
				uStack_80 = 0;
				uStack_68 = 0;
				uStack_70 = 0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar4) {
					if (__this_01 == null) {
		LAB_02747df0:
						ThrowNullReferenceException();
					}
					bVar4 = Fusion_NetworkRunner.get_IsRunning(__this_01);
					if ((bVar4) && (bVar4 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_01), pMVar3 = Method_System_Array_Empty<byte>__, !bVar4)) {
						if (payload == null) {
							lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar9 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar9 = *(long *)(pMVar3 + 0x38);
							}
							lVar9 = *(long *)(lVar9 + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							if (*(int *)(lVar9 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar9 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							payload = **(undefined8 **)(lVar9 + 0xb8);
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Network_FusionMessages. _MessagesSent_k__BackingField;
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = iVar1 + 1;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						if (payload == null) goto LAB_02747df0;
						uVar2 = payload.Length;
						iVar1 = pWVar6.static_fields._BytesSent_k__BackingField;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						pWVar6.static_fields._BytesSent_k__BackingField = iVar1 + (int)uVar2;
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FVar5 = Fusion_PlayerRef.get_None();
						if ((int)payload.Length < 0x191) {
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (reliable) {
								if (target.Raw != FVar5.Raw) {
									FStack_a0.Channel = 0;
									FStack_a0._12_4_ = 0;
									FStack_a0.Tick.Raw = 0;
									FStack_a0.Source.Raw = 0;
									FStack_a0.IsInvokeLocal = false;
									FStack_a0._25_7_ = 0;
									FStack_a0._validationResult = 0;
									if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									FStack_100.Channel = FStack_a0.Channel;
									FStack_100._12_4_ = FStack_a0._12_4_;
									FStack_100.Tick.Raw = FStack_a0.Tick.Raw;
									FStack_100.Source.Raw = FStack_a0.Source.Raw;
									FStack_100.IsInvokeLocal = FStack_a0.IsInvokeLocal;
									FStack_100._25_7_ = FStack_a0._25_7_;
									FStack_100._validationResult = FStack_a0._validationResult;
									Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target,code,payload,&FStack_100,method);
								}
								else {
									FStack_a0.Channel = 0;
									FStack_a0._12_4_ = 0;
									FStack_a0.Tick.Raw = 0;
									FStack_a0.Source.Raw = 0;
									FStack_a0.IsInvokeLocal = false;
									FStack_a0._25_7_ = 0;
									FStack_a0._validationResult = 0;
									if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									FStack_120.Channel = FStack_a0.Channel;
									FStack_120._12_4_ = FStack_a0._12_4_;
									FStack_120.Tick.Raw = FStack_a0.Tick.Raw;
									FStack_120.Source.Raw = FStack_a0.Source.Raw;
									FStack_120.IsInvokeLocal = FStack_a0.IsInvokeLocal;
									FStack_120._25_7_ = FStack_a0._25_7_;
									FStack_120._validationResult = FStack_a0._validationResult;
									Wardraft_Network_FusionMessages.RpcReliable(__this_01,code,payload,&FStack_120,pMVar8);
								}
							}
							else if (target.Raw != FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_140.Channel = FStack_a0.Channel;
								FStack_140._12_4_ = FStack_a0._12_4_;
								FStack_140.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_140.Source.Raw = FStack_a0.Source.Raw;
								FStack_140.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_140._25_7_ = FStack_a0._25_7_;
								FStack_140._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcUnreliableTo(__this_01,target,code,payload,&FStack_140,method);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_160.Channel = FStack_a0.Channel;
								FStack_160._12_4_ = FStack_a0._12_4_;
								FStack_160.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_160.Source.Raw = FStack_a0.Source.Raw;
								FStack_160.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_160._25_7_ = FStack_a0._25_7_;
								FStack_160._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcUnreliable(__this_01,code,payload,&FStack_160,pMVar8);
							}
						}
						else {
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Network_FusionMessages. _LargeSent_k__BackingField;
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
							pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
							Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
							if (pSVar10 == null) goto LAB_02747df0;
							if ((uint)pSVar10.Length <= (uint)code) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar7[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)code) goto LAB_02747df4;
								pMVar7[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = code;
								arg0 = func_0x02600b74(byte_TypeInfo,abStack_54);
								FStack_a0.Tick.Raw = (int)payload.Length;
								arg1 = func_0x02600b74(int_TypeInfo,&FStack_a0);
								message = System_String.Format("[Net] message code {0} ({1} B) went on the large-data channel (not ordered with small messages).",arg0,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_e0.Channel = FStack_a0.Channel;
								FStack_e0._12_4_ = FStack_a0._12_4_;
								FStack_e0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_e0.Source.Raw = FStack_a0.Source.Raw;
								FStack_e0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_e0._25_7_ = FStack_a0._25_7_;
								FStack_e0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,code,payload,&FStack_e0,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_c0.Channel = FStack_a0.Channel;
								FStack_c0._12_4_ = FStack_a0._12_4_;
								FStack_c0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_c0.Source.Raw = FStack_a0.Source.Raw;
								FStack_c0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_c0._25_7_ = FStack_a0._25_7_;
								FStack_c0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target,code,payload,&FStack_c0,method);
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	private void OnReceived(NetworkRunner runner, int sender, byte code, byte[] payload)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		int value;
		undefined4 uVar11;
		int iVar12;
		Wardraft_Network_FusionSession_o *pWVar13;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_HolderRegistry_o *__this_01;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar14;
		VirtualInvokeData *pVVar15;
		System_Collections_Generic_KeyValuePair_int__int__o SVar16;
		System_Collections_Generic_KeyValuePair_int__int__o SVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		MethodInfo *method_00;
		MethodInfo *pMVar19;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		undefined8 uVar20;
		MethodInfo *extraout_x1;
		MethodInfo *method_06;
		System_Byte_array *method_07;
		MethodInfo *method_08;
		MethodInfo *pMVar21;
		MethodInfo *in_x6;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar22;
		code *pcVar23;
		ulong uVar24;
		int *piVar25;
		uint uVar26;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar27;
		System_Collections_Generic_Dictionary_int__int__o *__this_02;
		Wardraft_Network_Items_NetworkedGun_o *pWVar28;
		Fusion_NetworkRunner_o *y;
		float fVar29;
		undefined1 auVar30 [16];
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		int iStack_64;
		Wardraft_Network_Items_NetReader_o WStack_60;

		auVar30._8_8_ = runner;
		auVar30._0_8_ = this;
		pMVar21 = (ulong)(uint)sender;
		pWVar13 = Wardraft_Network_FusionItemNetwork.get_Session(auVar30._0_8_,auVar30._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar8 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar8) {
			return;
		}
		pWVar13 = Wardraft_Network_FusionItemNetwork.get_Session(0x0,method_00);
		if (pWVar13 == null) {
		LAB_0274a6ec:
			ThrowNullReferenceException();
		}
		y = pWVar13._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar8 = UnityEngine_Object.op_Inequality(runner,y);
		if (bVar8) {
			return;
		}
		if (4 < (byte)(code + 0x38)) {
			uVar26 = (uint)code;
			if (10 < (uVar26 + 0x6a & 0xff)) {
				return;
			}
			__this_00 = this._Core_k__BackingField;
			if (__this_00 == null) goto LAB_0274a6ec;
			pMVar19 = (ulong)uVar26;
			method_08 = 0x0;
			method_07 = payload;
			if (__this_00._Active_k__BackingField == false) {
				return;
			}
			iVar12 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,pMVar19);
			if (iVar12 == sender) {
				return;
			}
			Wardraft_Network_Items_NetReader.ctor(&stack0xffffffffffffffc0,payload,pMVar21);
			switch(uVar26) {
			case 0x96:
				Wardraft_Network_Items_ItemNetwork.ReadImpacts(__this_00,&stack0xffffffffffffffc0, (int)pMVar21,method_07);
				break;
			case 0x97:
				bVar8 = false;
				goto code_r0x02796620;
			case 0x98:
				bVar8 = true;
		code_r0x02796620:
				Wardraft_Network_Items_ItemNetwork.ReadStream(__this_00,&stack0xffffffffffffffc0,sender, bVar8,method_08);
				break;
			case 0x99:
			case 0x9a:
				iVar12 = Wardraft_Network_Items_NetReader.ItemId(&stack0xffffffffffffffc0,method_06);
				x = Wardraft_Network_Items_ItemNetwork.Find(__this_00,iVar12,pMVar21);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar8 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar8) {
					if (x == null) {
		code_r0x027966b0:
						ThrowNullReferenceException();
					}
					pWVar28 = x._Gun_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pWVar28,null);
					if (bVar8) {
						pWVar28 = x._Gun_k__BackingField;
						if (pWVar28 == null) goto code_r0x027966b0;
						if (uVar26 == 0x99) {
							Wardraft_Network_Items_NetworkedGun.OnRemoteShots(pWVar28,&stack0xffffffffffffffc0,sender);
						}
						else {
							Wardraft_Network_Items_NetworkedGun.OnRemoteState(pWVar28,&stack0xffffffffffffffc0,sender);
						}
					}
				}
				break;
			case 0x9b:
				Wardraft_Network_Items_ItemNetwork.ReadHold(__this_00,&stack0xffffffffffffffc0,sender, method_07);
				break;
			case 0x9c:
				Wardraft_Network_Items_ItemNetwork.SendSpawnRecords(__this_00,sender,pMVar21);
				Wardraft_Network_Items_ItemNetwork.SendSnapshot(__this_00,sender,pMVar21);
				break;
			case 0x9d:
				Wardraft_Network_Items_ItemNetwork.ReadSnapshot(__this_00,&stack0xffffffffffffffc0,sender, method_07);
				break;
			case 0x9e:
				Wardraft_Network_Items_ItemNetwork.ReadSpawns(__this_00,&stack0xffffffffffffffc0,sender, method_07);
				break;
			case 0x9f:
				Wardraft_Network_Items_ItemNetwork.ReadDespawn(__this_00,&stack0xffffffffffffffc0,sender, method_07);
				break;
			case 0xa0:
				Wardraft_Network_Items_ItemNetwork.ReadExpire(__this_00,&stack0xffffffffffffffc0,pMVar21);
			}
			return;
		}
		__this_01 = this._Holders_k__BackingField;
		if (__this_01 == null) goto LAB_0274a6ec;
		pMVar21 = 0x0;
		pMVar19 = 0x0;
		WStack_60.data = 0x0;
		WStack_60.position = 0;
		WStack_60.failed = false;
		WStack_60._13_3_ = 0;
		iStack_64 = 0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_60,payload);
		iStack_68 = sender;
		switch(code) {
		case 200:
			iVar12 = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			bVar8 = Wardraft_Network_Items_NetReader.Bool(&WStack_60);
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			value = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			if (WStack_60.failed != false) {
				return;
			}
			bVar9 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_01,method_02);
			if (bVar9) {
				Wardraft_Network_HolderRegistry.ApplyCas(__this_01,iVar12,bVar8,iVar10,value,sender,in_x6);
				return;
			}
			fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
			if (((0.0 < __this_01.lastTickReal) && (3.0 < fVar29 - __this_01.lastTickReal)) || (fVar29 - __this_01.resumedAtReal < 1.5)) {
				__this_01._StaleForwardsDropped_k__BackingField = __this_01._StaleForwardsDropped_k__BackingField + 1;
				return;
			}
			pWVar27 = __this_01.output;
			if (pWVar27 == null) {
		code_r0x02777384:
				ThrowNullReferenceException();
			}
			pWVar22 = pWVar27.klass;
			uVar2._0_1_ = (pWVar22._2).rank;
			uVar2._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar2;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 1);
						goto code_r0x027771a4;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x027771a4:
			iVar12 = (*pVVar15.methodPtr)(pWVar27,pVVar15.method);
			if (iVar12 == 0) {
				return;
			}
			pWVar27 = __this_01.output;
			if (pWVar27 == null) goto code_r0x02777384;
			pWVar22 = pWVar27.klass;
			uVar4._0_1_ = (pWVar22._2).rank;
			uVar4._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar4;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 1);
						goto code_r0x02777274;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x02777274:
			uVar11 = (*pVVar15.methodPtr)(pWVar27,pVVar15.method);
			pWVar22 = pWVar27.klass;
			uVar6._0_1_ = (pWVar22._2).rank;
			uVar6._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar6;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 2);
						goto code_r0x02777334;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		code_r0x02777334:
			pcVar23 = pVVar15.methodPtr;
			pMVar21 = pVVar15.method;
			uVar20 = 200;
			goto code_r0x02777358;
		case 0xc9:
			pSVar14 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_01);
			if (WStack_60.failed != false) {
				return;
			}
			bVar8 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_01,method_03);
			if (bVar8) {
				Wardraft_Network_HolderRegistry.ApplySets(__this_01, pSVar14, pMVar19);
				return;
			}
			fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
			if (((0.0 < __this_01.lastTickReal) && (3.0 < fVar29 - __this_01.lastTickReal)) || (fVar29 - __this_01.resumedAtReal < 1.5)) {
				__this_01._StaleForwardsDropped_k__BackingField = __this_01._StaleForwardsDropped_k__BackingField + 1;
				pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_68);
				message = System_String.Format("[Holders] stale set from actor {0} not forwarded (we were paused).",pIVar18);
				goto code_r0x02777164;
			}
			pWVar27 = __this_01.output;
			if (pWVar27 == null) goto code_r0x02777384;
			pWVar22 = pWVar27.klass;
			uVar3._0_1_ = (pWVar22._2).rank;
			uVar3._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar3;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 1);
						goto code_r0x0277720c;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x0277720c:
			iVar12 = (*pVVar15.methodPtr)(pWVar27,pVVar15.method);
			if (iVar12 == 0) {
				return;
			}
			pWVar27 = __this_01.output;
			if (pWVar27 == null) goto code_r0x02777384;
			pWVar22 = pWVar27.klass;
			uVar5._0_1_ = (pWVar22._2).rank;
			uVar5._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar5;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 1);
						goto code_r0x027772d4;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x027772d4:
			uVar11 = (*pVVar15.methodPtr)(pWVar27,pVVar15.method);
			pWVar22 = pWVar27.klass;
			uVar7._0_1_ = (pWVar22._2).rank;
			uVar7._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar7;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 2);
						goto code_r0x02777350;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		code_r0x02777350:
			pcVar23 = pVVar15.methodPtr;
			pMVar21 = pVVar15.method;
			uVar20 = 0xc9;
		code_r0x02777358:
			(*pcVar23)(pWVar27,uVar20,payload,uVar11,pMVar21);
			break;
		case 0xca:
			pSVar14 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_01);
			if (WStack_60.failed == false) {
				if (pSVar14 == null) goto code_r0x02777384;
				if (0 < pSVar14._size) {
					iVar12 = 0;
					do {
						SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar12,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
						SVar17 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar12,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
						Wardraft_Network_HolderRegistry.Store(__this_01,SVar16.key,SVar17.value,sender,pMVar21);
						iVar12 = iVar12 + 1;
					} while (iVar12 < pSVar14._size);
				}
			}
			break;
		case 0xcb:
			bVar8 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_01,method_01);
			if (bVar8) {
				pSVar14 = Wardraft_Network_HolderRegistry.TableForAnswer(__this_01,method_04);
				Wardraft_Network_HolderRegistry.SendList(__this_01,0xcc, pSVar14, sender,pMVar21);
			}
			break;
		case 0xcc:
			pSVar14 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_01);
			if (WStack_60.failed != false) {
				return;
			}
			if (__this_01._Ready_k__BackingField == false) {
				if ((__this_01.table != null) && (System_Collections_Generic_Dictionary<int,_int>.Clear(__this_01.table,  Method_System_Collections_Generic_Dictionary<int,_int>_Clear__), pSVar14 != null)) {
					if (0 < pSVar14._size) {
						iVar12 = 0;
						do {
							__this_02 = __this_01.table;
							SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar12,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
							SVar17 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar12,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
							if (__this_02 == null) goto code_r0x02777384;
							System_Collections_Generic_Dictionary<int,_int>.set_Item(__this_02,SVar16.key,SVar17.value,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
							iVar12 = iVar12 + 1;
						} while (iVar12 < pSVar14._size);
					}
					__this_01._Ready_k__BackingField = true;
					fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
					__this_01.tableAtReal = fVar29;
					return;
				}
				goto code_r0x02777384;
			}
			bVar8 = Wardraft_Network_HolderRegistry.get_IsMaster(__this_01,method_05);
			if (bVar8) {
				return;
			}
			pWVar27 = __this_01.output;
			if (pWVar27 == null) goto code_r0x02777384;
			pWVar22 = pWVar27.klass;
			uVar1._0_1_ = (pWVar22._2).rank;
			uVar1._1_1_ = (pWVar22._2).minimumAlignment;
			uVar24 = (ulong)uVar1;
			if (uVar24 != 0) {
				piVar25 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar15 = pWVar22.vtable + (*piVar25 + 1);
						goto code_r0x0277702c;
					}
					uVar24 = uVar24 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar24 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x0277702c:
			iVar12 = (*pVVar15.methodPtr)(pWVar27,pVVar15.method);
			if (iVar12 != sender) {
				return;
			}
			__this_01.refreshWanted = false;
			if (pSVar14 == null) goto code_r0x02777384;
			if (pSVar14._size < 1) {
				iVar12 = 0;
			}
			else {
				iVar10 = 0;
				iVar12 = 0;
				do {
					SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar10,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					SVar17 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar14,iVar10,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					if (__this_01.table == null) goto code_r0x02777384;
					bVar8 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(__this_01.table,SVar16.key,&iStack_64,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
					if ((!bVar8) || (iStack_64 != SVar17.value)) {
						iVar12 = iVar12 + 1;
						Wardraft_Network_HolderRegistry.Store(__this_01,SVar16.key,SVar17.value,sender,pMVar21);
					}
					iVar10 = iVar10 + 1;
				} while (iVar10 < pSVar14._size);
			}
			__this_01._TableRefreshChanges_k__BackingField = __this_01._TableRefreshChanges_k__BackingField + iVar12;
			pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_68);
			iStack_6c = pSVar14._size;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_6c);
			iStack_70 = iVar12;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_70);
			message = System_String.Format("[Holders] table re-sync from master {0}: {1} values, {2} differed.",pIVar18,arg1,arg2);
		code_r0x02777164:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
		}
		return;
	}

	private void OnPlayerLeft(int actor)
	{
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *method_00;
		System_Action_int__o *pSVar1;
		float fVar2;

		if (this.racks != null) {
			System_Collections_Generic_Dictionary<int,_object>.Remove(this.racks,actor,  Method_System_Collections_Generic_Dictionary<int,_GunSlots>_Remove__);
			__this_00 = this._Core_k__BackingField;
			if (__this_00 != null) {
				method_00 = 0x0;
				if (__this_00._Active_k__BackingField != false) {
					if ((__this_00.askedMaster == actor) && (fVar2 = UnityEngine_Time.get_realtimeSinceStartup(), fVar2 - __this_00.snapshotAskedAt < 20.0)) {
						__this_00.reaskLeaver = actor;
						fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
						__this_00.reaskSince = fVar2;
					}
					Wardraft_Network_Items_ItemNetwork.OnPlayerLeftItems(__this_00,actor,method_00);
					pSVar1 = __this_00.PlayerLeft;
					if (pSVar1 != null) {
						(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,actor,pSVar1.method);
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__GunSlots__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_GunSlots>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_GunSlots>__ctor__);
		this.racks = __this_00;
		func_0x026009b8(&this.racks,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	private void <Awake>b__12_0(int id, bool has, int value)
	{
		int iVar1;
		uint value_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		MethodInfo *method_04;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar9;
		float fVar10;
		int iStack_48;
		uint uStack_44;

		method_04 = (ulong)(uint)value;
		pMVar8 = (ulong)has;
		__this_00 = this._Core_k__BackingField;
		uStack_44 = 0;
		item = Wardraft_Network_Items_ItemNetwork.Find(__this_00,id,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		iVar1 = value >> 3;
		if (has) {
			if ((value & 7U) == 0) {
		LAB_02793aec:
				if (item == null) goto LAB_02793de0;
			}
			else {
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_00);
				if (iVar4 != iVar1) {
		LAB_02793ae0:
					Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(__this_00,item,pMVar8);
					goto LAB_02793aec;
				}
				if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_02793de0;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar2) goto LAB_02793ae0;
			}
			bVar2 = false;
			if (item.hasDesired != false) {
				if (item.desired == value) {
					bVar2 = (value & 7U) != 0;
				}
				else {
					bVar2 = false;
				}
			}
			bVar2 = !bVar2;
		}
		else {
			if (item == null) goto LAB_02793de0;
			bVar2 = true;
		}
		item.confirmed = value;
		item.casInFlight = false;
		item.hasConfirmed = has;
		item.releasedEarly = false;
		if (has) {
			if (iVar1 != 0) {
				item.lastActor = iVar1;
			}
			fVar10 = UnityEngine_Time.get_time();
			Wardraft_Network_Items_ItemNetwork.Reconcile(__this_00,item,fVar10,pMVar8);
			if (((item.hasDesired == false) && (__this_00._Active_k__BackingField != false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_01), iVar1 == iVar4)) {
				pMVar8 = &uStack_44;
				bVar3 = Wardraft_Network_Items_ItemNetwork.LocalExpected(__this_00,item,(int *)pMVar8,method_04);
				value_00 = uStack_44;
				if ((uStack_44 != value) && (bVar3)) {
					__this_00._OwnValueFixes_k__BackingField = __this_00._OwnValueFixes_k__BackingField + 1;
					args = func_0x02600adc(object___TypeInfo,5);
					if (args == null) goto LAB_02793de0;
					pSVar9 = __this_00.Name;
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02793de8:
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
					if ((int)args.Length == 0) {
		LAB_02793de4:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pSVar9;
					func_0x026009b8(args.m_Items,pSVar9);
					pSVar9 = UnityEngine_Object.get_name(item);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 2) goto LAB_02793de4;
					args[1] = pSVar9;
					func_0x026009b8(args.m_Items + 1,pSVar9);
					iStack_48 = item.itemId;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
					if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 3) goto LAB_02793de4;
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value,method_02);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 4) goto LAB_02793de4;
					args[3] = pSVar9;
					func_0x026009b8(args.m_Items + 3,pSVar9);
					pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value_00,method_03);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 5) goto LAB_02793de4;
					args[4] = pSVar9;
					func_0x026009b8(args.m_Items + 4,pSVar9);
					pSVar9 = System_String.Format("[{0}] '{1}' (id {2}): our own older holder value {3} arrived while it is {4} here: claiming it again.",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar9);
					pMVar8 = (ulong)value_00;
					Wardraft_Network_Items_ItemNetwork.Want(__this_00,item,value_00,method_04);
				}
			}
		}
		else {
			fVar10 = UnityEngine_Time.get_time();
			Wardraft_Network_Items_ItemNetwork.Reconcile(__this_00,item,fVar10,pMVar8);
		}
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(__this_00,item,pMVar8);
		if (!bVar2) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) {
		LAB_02793de0:
					ThrowNullReferenceException();
				}
				Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
			}
		}
		return;
	}

	[CompilerGenerated]
	private bool <Awake>b__12_1(int id)
	{
		bool bVar1;
		byte bVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar3;

		bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntimeId(id);
		if (bVar1) {
			if (this._Core_k__BackingField != null) {
				pWVar3 = Wardraft_Network_Items_ItemNetwork.Find(this._Core_k__BackingField,id);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pWVar3,0);
				return (bool)(~bVar2 & 1);
			}
			ThrowNullReferenceException();
		}
		return true;
	}
}

