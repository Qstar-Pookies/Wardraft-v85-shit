// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[DefaultExecutionOrder(810)]
public class MapDoors : MonoBehaviour // TypeDefIndex: 595
{
	// Fields
	public RollDoor[] doors; // 0x20
	[CompilerGenerated]
	private static MapDoors <Current>k__BackingField; // 0x0
	[CompilerGenerated]
	private bool <Ready>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <SnapshotReceived>k__BackingField; // 0x29
	[CompilerGenerated]
	private int <Crushes>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <ItemsPushed>k__BackingField; // 0x30
	private readonly NetWriter writer; // 0x38
	private readonly Dictionary<RollDoor, bool> ignoring; // 0x40
	private float requestAgainAt; // 0x48
	private int requestTries; // 0x4C
	public const int MinReverseMs = 450;
	public const int MaxPressAgeMs = 600;
	private static readonly RaycastHit[] groundHits; // 0x8
	private static readonly Collider[] overlap; // 0x10
	private static readonly HashSet<Grabbable> seen; // 0x18

	// Properties
	public static MapDoors Current { get; set; }
	public bool Ready { get; set; }
	public bool SnapshotReceived { get; set; }
	public int Crushes { get; set; }
	public int ItemsPushed { get; set; }

	// Methods

	[CompilerGenerated]
	public static MapDoors get_Current()
	{
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Maps_MapDoors._Current_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Current(MapDoors value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapDoors_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
		}
		Wardraft_Maps_MapDoors._Current_k__BackingField = value;
		pWVar4 = Wardraft_Maps_MapDoors_TypeInfo.static_fields;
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
	public bool get_Ready()
	{
		return this._Ready_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ready(bool value)
	{
		this._Ready_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_SnapshotReceived()
	{
		return this._SnapshotReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SnapshotReceived(bool value)
	{
		this._SnapshotReceived_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Crushes()
	{
		return this._Crushes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Crushes(int value)
	{
		this._Crushes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_ItemsPushed()
	{
		return this._ItemsPushed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ItemsPushed(int value)
	{
		this._ItemsPushed_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_FireSystem_PatchFilter_o *__this_00;
		System_Delegate_o *pSVar3;
		Wardraft_Combat_FireSystem_PatchFilter_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Maps_RollDoor_array *pWVar5;
		Wardraft_Maps_RollDoor_o *x;
		Wardraft_Combat_FireSystem_PatchFilter_o *a;
		ulong uVar6;

		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
		}
		Wardraft_Maps_MapDoors._Current_k__BackingField = this;
		func_0x026009b8(Wardraft_Maps_MapDoors_TypeInfo.static_fields,this);
		pWVar5 = this.doors;
		if (pWVar5 != null) {
			uVar6 = 0;
			do {
				uVar1 = (uint)pWVar5.Length;
				if ((long)(int)uVar1 <= (long)uVar6) {
					__this_00 =  func_0x02600c80(Wardraft_Combat_FireSystem_PatchFilter_TypeInfo);
					Wardraft_Combat_FireSystem_PatchFilter.ctor(__this_00,this, (longlong)Method_Wardraft_Maps_MapDoors_KeepFireOnItsSide__);
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					a = Wardraft_Combat_FireSystem.Filter;
					do {
						pSVar3 = System_Delegate.Combine(a,__this_00);
						if (pSVar3 != null) {
							if (pSVar3.klass != Wardraft_Combat_FireSystem_PatchFilter_TypeInfo) {
								ThrowInvalidCastException(pSVar3);
							}
						}
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 =  func_0x025c3720(Wardraft_Combat_FireSystem_TypeInfo.static_fields,pSVar3,a);
						bVar2 = a != pWVar4;
						a = pWVar4;
					} while (bVar2);
					return;
				}
				if (uVar1 <= uVar6) {
		LAB_02834a54:
					ThrowIndexOutOfRangeException();
				}
				x = pWVar5[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				pWVar5 = this.doors;
				if (bVar2) {
					if (pWVar5 == null) break;
					if ((uint)pWVar5.Length <= uVar6) goto LAB_02834a54;
					if (pWVar5[uVar6] == null) break;
					pWVar5[uVar6].id = (int)uVar6;
				}
				uVar6 = uVar6 + 1;
			} while (pWVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		Il2CppObject *d;
		bool bVar1;
		Wardraft_Combat_FireSystem_PatchFilter_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_Maps_MapDoors_o *x;
		GorillaLocomotion_Player_o *loco;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_80;

		SStack_80._getEnumeratorRetType = 0;
		SStack_80._36_4_ = 0;
		SStack_80._version = 0;
		SStack_80._index = 0;
		SStack_80._dictionary = 0x0;
		SStack_80._current.value = 0x0;
		SStack_80._current.key = 0x0;
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Maps_MapDoors._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Maps_MapDoors._Current_k__BackingField = 0x0;
			func_0x026009b8(Wardraft_Maps_MapDoors_TypeInfo.static_fields,0);
		}
		__this_00 =  func_0x02600c80(Wardraft_Combat_FireSystem_PatchFilter_TypeInfo);
		method_00 = 0x0;
		Wardraft_Combat_FireSystem_PatchFilter.ctor(__this_00,this, (longlong)Method_Wardraft_Maps_MapDoors_KeepFireOnItsSide__);
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_FireSystem.remove_Filter(__this_00);
		this._Ready_k__BackingField = false;
		if (this.ignoring != null) {
			loco = GorillaLocomotion_Player._instance;
			System_Collections_Generic_Dictionary<object,_bool>.GetEnumerator(&SStack_80,this.ignoring,  Method_System_Collections_Generic_Dictionary<RollDoor,_bool>_GetEnumerator__);
			while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_bool>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_Enumerator<RollDoor,_bool>_MoveNext__), d = SStack_80._current.key, bVar1) {
				if ((char)SStack_80._current.value != '\0') {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(d,null);
					if (bVar1) {
						if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Maps_MapDoors.SetIgnore(d,loco,false,method_00);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_bool>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_Enumerator<RollDoor,_bool>_Dispose__);
			if (this.ignoring != null) {
				System_Collections_Generic_Dictionary<object,_bool>.Clear(this.ignoring,  Method_System_Collections_Generic_Dictionary<RollDoor,_bool>_Clear__);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		uint uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x6;
		ulong uVar6;
		Wardraft_Maps_IMapEventTransport_c *pWVar7;
		int *piVar8;
		Wardraft_Maps_IMapEventTransport_o *pWVar9;
		Wardraft_Maps_RollDoor_o *__this_00;
		Wardraft_Maps_RollDoor_array *pWVar10;
		ulong uVar11;
		float fVar12;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		iVar4 = Wardraft_Maps_MapEvents.get_NowMs();
		pWVar10 = this.doors;
		if (pWVar10 == null) {
		LAB_028350b0:
			ThrowNullReferenceException();
		}
		if (0 < (int)pWVar10.Length) {
			uVar11 = 0;
			uVar6 = pWVar10.Length & 0xffffffff;
			do {
				__this_00 = pWVar10[uVar11];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar3) {
					if (__this_00 == null) goto LAB_028350b0;
					Wardraft_Maps_RollDoor.Apply(__this_00,(Wardraft_Maps_DoorRecord_o)ZEXT812(0xc000000000000001),iVar4,false, false,in_x6);
				}
				uVar1 = (uint)pWVar10.Length;
				uVar6 = (ulong)uVar1;
				uVar11 = uVar11 + 1;
			} while ((long)uVar11 < (long)(int)uVar1);
		}
		this._Ready_k__BackingField = true;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Maps_MapEvents.FlushDoors(this);
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Maps_MapEvents.get_Online();
		if (bVar3) {
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Maps_MapEvents.get_IsMaster();
			if (!bVar3) {
				payload = func_0x02600adc(byte___TypeInfo,0);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				pWVar9 = Wardraft_Maps_MapEvents.Transport;
				pWVar7 = pWVar9.klass;
				uVar2._0_1_ = (pWVar7._2).rank;
				uVar2._1_1_ = (pWVar7._2).minimumAlignment;
				uVar11 = (ulong)uVar2;
				if (uVar11 != 0) {
					piVar8 = &((pWVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar5 = pWVar7.vtable + (*piVar8 + 2);
							goto LAB_028353cc;
						}
						uVar11 = uVar11 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar11 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_028353cc:
				iVar4 = (*pVVar5.methodPtr)(pWVar9,pVVar5.method);
				Wardraft_Maps_MapEvents.Send(0xb1,payload,iVar4);
				this.requestTries = this.requestTries + 1;
				fVar12 = UnityEngine_Time.get_time();
				this.requestAgainAt = fVar12 + 4.0;
			}
		}
		return;
	}

	private void RequestState()
	{
		ushort uVar1;
		bool bVar2;
		int target;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar3;
		MethodInfo *extraout_x1;
		Wardraft_Maps_IMapEventTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Maps_IMapEventTransport_o *pWVar7;
		float fVar8;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		bVar2 = Wardraft_Maps_MapEvents.get_Online();
		if (bVar2) {
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Maps_MapEvents.get_IsMaster();
			if (!bVar2) {
				payload = func_0x02600adc(byte___TypeInfo,0);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				pWVar7 = Wardraft_Maps_MapEvents.Transport;
				pWVar4 = pWVar7.klass;
				uVar1._0_1_ = (pWVar4._2).rank;
				uVar1._1_1_ = (pWVar4._2).minimumAlignment;
				uVar5 = (ulong)uVar1;
				if (uVar5 != 0) {
					piVar6 = &((pWVar4._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar3 = pWVar4.vtable + (*piVar6 + 2);
							goto LAB_028353cc;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_028353cc:
				target = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
				Wardraft_Maps_MapEvents.Send(0xb1,payload,target);
				this.requestTries = this.requestTries + 1;
				fVar8 = UnityEngine_Time.get_time();
				this.requestAgainAt = fVar8 + 4.0;
			}
		}
		return;
	}

	public bool AcceptsPress(RollDoor d, int now)
	{
		bool bVar1;
		MethodInfo *method_00;
		float fVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(d,null);
		if (bVar1) {
			fVar2 = Wardraft_Maps_RollDoor.ProgressAt(d,now,method_00);
			if (1.0 <= fVar2) {
				bVar1 = true;
			}
			else {
				bVar1 = 0x1c1 < now - d._LastPressMs_k__BackingField;
			}
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static DoorRecord NextMove(RollDoor d, int pressMs, int presser)
	{
		ulong uVar1;
		float fVar2;
		Wardraft_Maps_DoorRecord_o WVar3;

		if (d != null) {
			uVar1._0_1_ = (d._Record_k__BackingField).targetOpen;
			uVar1._1_3_ = *(undefined3 *)&(d._Record_k__BackingField).field_0x1;
			uVar1._4_4_ = (d._Record_k__BackingField).startMs;
			fVar2 = Wardraft_Maps_RollDoor.ProgressAt(d,pressMs,(ulong)(uint)presser);
			if (fVar2 < 1.0) {
				pressMs = Wardraft_Maps_RollDoor.ReverseStartMs(d,(uVar1 & 1) == 0,pressMs,method);
			}
			WVar3._0_8_ = (uVar1 & 1 | (ulong)(uint)pressMs << 0x20) ^ 1;
			WVar3.presser = presser;
			return WVar3;
		}
		ThrowNullReferenceException();
	}

	public void RequestToggle(RollDoor d)
	{
		uint uVar1;
		uint pressMs;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		uint now;
		int iVar5;
		undefined4 uVar6;
		uint nowMs;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar7;
		System_Byte_array *pSVar8;
		undefined8 uVar9;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		MethodInfo *in_x6;
		Wardraft_Maps_IMapEventTransport_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Maps_IMapEventTransport_o *pWVar14;
		float fVar15;
		Wardraft_Maps_DoorRecord_o WVar16;
		Wardraft_Maps_MapDoors_o *__this_00;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		now = Wardraft_Maps_MapEvents.get_NowMs();
		__this_00 = (ulong)now;
		bVar4 = Wardraft_Maps_MapDoors.AcceptsPress(__this_00,d,now,in_x3);
		if (!bVar4) {
			return;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Maps_MapEvents.get_IsMaster();
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
		}
		iVar5 = Wardraft_Maps_MapEvents.get_LocalActor();
		if (bVar4) {
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			nowMs = Wardraft_Maps_MapEvents.get_NowMs();
			uVar1 = now;
			if (600 < (int)(nowMs - now)) {
				uVar1 = nowMs;
			}
			pressMs = nowMs;
			if ((int)now <= (int)nowMs) {
				pressMs = uVar1;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar10 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(d,null);
			if (bVar4) {
				return;
			}
			if (d != null) {
				fVar15 = Wardraft_Maps_RollDoor.ProgressAt(d,nowMs,pMVar10);
				if ((fVar15 < 1.0) && ((int)(pressMs - d._LastPressMs_k__BackingField) < 0x1c2)) {
					return;
				}
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar16 = Wardraft_Maps_MapDoors.NextMove(d,pressMs,iVar5,__this_00);
				pMVar10 = 0x1;
				Wardraft_Maps_RollDoor.Apply(d,WVar16,nowMs,true,true,in_x6);
				d._LastPressMs_k__BackingField = pressMs;
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.writer);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Byte(this.writer,1);
						Wardraft_Maps_MapDoors.Write(this,d.id,WVar16,pMVar10);
						if (this.writer != null) {
							pSVar8 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
							}
							uVar9 = 0xb0;
							uVar6 = 0;
		Wardraft_Maps_MapEvents__Send:
							method_00 = Wardraft_Maps_MapEvents_TypeInfo;
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							bVar4 = Wardraft_Maps_MapEvents.get_Online(method_00);
							if (!bVar4) {
								return;
							}
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_Maps_MapEvents.Transport;
							Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar5 + 1;
							pWVar11 = pWVar14.klass;
							uVar2._0_1_ = (pWVar11._2).rank;
							uVar2._1_1_ = (pWVar11._2).minimumAlignment;
							uVar12 = (ulong)uVar2;
							if (uVar12 != 0) {
								piVar13 = &((pWVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
										pVVar7 = pWVar11.vtable + (*piVar13 + 4);
										goto LAB_0282c8b8;
									}
									uVar12 = uVar12 - 1;
									piVar13 = piVar13 + 4;
								} while (uVar12 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
							(*pVVar7.methodPtr)(pWVar14,uVar9,pSVar8,uVar6,pVVar7.method);
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WVar16 = Wardraft_Maps_MapDoors.NextMove(d,now,iVar5,in_x3);
		if (d != null) {
			Wardraft_Maps_RollDoor.Apply(d,WVar16,now,true,true,in_x6);
			d._LastPressMs_k__BackingField = now;
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Clear(this.writer);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)d.id);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Int(this.writer,now);
						if (this.writer != null) {
							pSVar8 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
							pWVar14 = Wardraft_Maps_MapEvents.Transport;
							if (pWVar14 != null) {
								pWVar11 = pWVar14.klass;
								uVar3._0_1_ = (pWVar11._2).rank;
								uVar3._1_1_ = (pWVar11._2).minimumAlignment;
								uVar12 = (ulong)uVar3;
								if (uVar12 != 0) {
									piVar13 = &((pWVar11._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
											pVVar7 = pWVar11.vtable + (*piVar13 + 2);
											goto LAB_02834150;
										}
										uVar12 = uVar12 - 1;
										piVar13 = piVar13 + 4;
									} while (uVar12 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_02834150:
								uVar6 = (*pVVar7.methodPtr)(pWVar14,pVVar7.method);
								uVar9 = 0xaf;
								goto Wardraft_Maps_MapEvents__Send;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void MasterStart(RollDoor d, int presser, int pressMs)
	{
		int pressMs_00;
		int iVar1;
		ushort uVar2;
		bool bVar3;
		int nowMs;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar4;
		System_Byte_array *pSVar5;
		MethodInfo *method_01;
		MethodInfo *pMVar6;
		MethodInfo *in_x6;
		Wardraft_Maps_IMapEventTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Maps_IMapEventTransport_o *pWVar10;
		float fVar11;
		Wardraft_Maps_DoorRecord_o rec;

		pMVar6 = (ulong)(uint)pressMs;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		nowMs = Wardraft_Maps_MapEvents.get_NowMs();
		iVar1 = pressMs;
		if (600 < nowMs - pressMs) {
			iVar1 = nowMs;
		}
		pressMs_00 = nowMs;
		if (pressMs <= nowMs) {
			pressMs_00 = iVar1;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(d,null);
		if (bVar3) {
			return;
		}
		if (d != null) {
			fVar11 = Wardraft_Maps_RollDoor.ProgressAt(d,nowMs,method_01);
			if ((fVar11 < 1.0) && (pressMs_00 - d._LastPressMs_k__BackingField < 0x1c2)) {
				return;
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			rec = Wardraft_Maps_MapDoors.NextMove(d,pressMs_00,presser,pMVar6);
			pMVar6 = 0x1;
			Wardraft_Maps_RollDoor.Apply(d,rec,nowMs,true,true,in_x6);
			d._LastPressMs_k__BackingField = pressMs_00;
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Clear(this.writer);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Byte(this.writer,1);
					Wardraft_Maps_MapDoors.Write(this,d.id,rec,pMVar6);
					if (this.writer != null) {
						pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
						}
						method_00 = Wardraft_Maps_MapEvents_TypeInfo;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Maps_MapEvents.get_Online(method_00);
						if (!bVar3) {
							return;
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Maps_MapEvents.Transport;
						Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
						pWVar7 = pWVar10.klass;
						uVar2._0_1_ = (pWVar7._2).rank;
						uVar2._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar2;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
									pVVar4 = pWVar7.vtable + (*piVar9 + 4);
									goto LAB_0282c8b8;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
						(*pVVar4.methodPtr)(pWVar10,0xb0,pSVar5,0,pVVar4.method);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Write(int id, DoorRecord r)
	{
		uint uVar1;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		System_Byte_array *pSVar2;

		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)id);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Bool(this.writer,(bool)(r.targetOpen & 1));
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Int(this.writer,r.startMs);
					__this_00 = this.writer;
					if (__this_00 != null) {
						Wardraft_Network_Items_NetWriter.Ensure(__this_00,4);
						uVar1 = __this_00._Length_k__BackingField;
						pSVar2 = __this_00.buffer;
						__this_00._Length_k__BackingField = uVar1 + 1;
						if (pSVar2 != null) {
							if (uVar1 < (uint)pSVar2.Length) {
								pSVar2[(int)uVar1] = (byte)r.presser;
								uVar1 = __this_00._Length_k__BackingField;
								pSVar2 = __this_00.buffer;
								__this_00._Length_k__BackingField = uVar1 + 1;
								if (pSVar2 == null) goto LAB_0278cdcc;
								if (uVar1 < (uint)pSVar2.Length) {
									pSVar2[(int)uVar1] = r.presser._1_1_;
									uVar1 = __this_00._Length_k__BackingField;
									pSVar2 = __this_00.buffer;
									__this_00._Length_k__BackingField = uVar1 + 1;
									if (pSVar2 == null) goto LAB_0278cdcc;
									if (uVar1 < (uint)pSVar2.Length) {
										pSVar2[(int)uVar1] = r.presser._2_1_;
										uVar1 = __this_00._Length_k__BackingField;
										pSVar2 = __this_00.buffer;
										__this_00._Length_k__BackingField = uVar1 + 1;
										if (pSVar2 == null) goto LAB_0278cdcc;
										if (uVar1 < (uint)pSVar2.Length) {
											pSVar2[(int)uVar1] = r.presser._3_1_;
											return;
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
		LAB_0278cdcc:
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		int nowMs;
		MethodInfo *method_00;
		GorillaLocomotion_Player_o *method_01;
		Wardraft_Combat_CombatNetwork_o *in_x3;
		MethodInfo *in_x4;
		ulong uVar3;
		GorillaLocomotion_Player_o *loco;
		Wardraft_Combat_CombatNetwork_o *core;
		Wardraft_Maps_RollDoor_o *__this_00;
		Wardraft_Maps_RollDoor_array *pWVar4;
		ulong uVar5;
		float fVar6;

		if ((((0.0 < this.requestAgainAt) && (this._SnapshotReceived_k__BackingField == false)) && (fVar6 = UnityEngine_Time.get_time(), this.requestAgainAt < fVar6)) && (this.requestTries < 4)) {
			Wardraft_Maps_MapDoors.RequestState(this,method_00);
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		nowMs = Wardraft_Maps_MapEvents.get_NowMs();
		loco = GorillaLocomotion_Player._instance;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = this.doors;
		if (pWVar4 != null) {
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				core = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				do {
					__this_00 = pWVar4[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00 == null) goto LAB_02835a98;
						Wardraft_Maps_RollDoor.Tick(__this_00,nowMs,true,in_x3);
						Wardraft_Maps_MapDoors.LetLocalPlayerThrough(this,__this_00,loco,in_x3);
						if ((__this_00._Moving_k__BackingField != false) && (((__this_00._Record_k__BackingField).targetOpen & 1U) == 0)) {
							method_01 = loco;
							in_x3 = core;
							Wardraft_Maps_MapDoors.CheckCrush(this,__this_00,loco,core,in_x4);
							Wardraft_Maps_MapDoors.PushItems(this,__this_00,method_01);
						}
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02835a98:
		ThrowNullReferenceException();
	}

	private void LetLocalPlayerThrough(RollDoor d, Player loco)
	{
		bool bVar1;
		MethodInfo *pMVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *pUVar3;
		bool abStack_34 [4];

		abStack_34[0] = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(loco,null);
		if (bVar1) {
			return;
		}
		if (d != null) {
			x = d.curtainCollider;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if (loco != null) {
				pUVar3 = loco.headCollider;
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Maps_MapDoors.Under(d,pUVar3,pMVar2);
				if (bVar1) {
					bVar1 = true;
				}
				else {
					pUVar3 = loco.bodyCollider;
					if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Maps_MapDoors.Under(d,pUVar3,pMVar2);
				}
				if (this.ignoring != null) {
					pMVar2 = Method_System_Collections_Generic_Dictionary<RollDoor,_bool>_TryGetValue__;
					System_Collections_Generic_Dictionary<object,_bool>.TryGetValue(this.ignoring, d,abStack_34,  Method_System_Collections_Generic_Dictionary<RollDoor,_bool>_TryGetValue__);
					if (abStack_34[0] == bVar1) {
						return;
					}
					if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Maps_MapDoors.SetIgnore(d,loco,bVar1,pMVar2);
					if (this.ignoring != null) {
						System_Collections_Generic_Dictionary<object,_bool>.set_Item(this.ignoring, d,bVar1,  Method_System_Collections_Generic_Dictionary<RollDoor,_bool>_set_Item__);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Under(RollDoor d, Collider c)
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Bounds_o UStack_68;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar1) {
			UVar5 = Wardraft_Maps_RollDoor.WorldToLocal(d,UStack_68.m_Center,method_00);
			if (UStack_68.m_Extents.y <= UStack_68.m_Extents.z) {
				UStack_68.m_Extents.y = UStack_68.m_Extents.z;
			}
			fVar4 = UStack_68.m_Extents.x;
			if (UStack_68.m_Extents.x <= UStack_68.m_Extents.y) {
				fVar4 = UStack_68.m_Extents.y;
			}
			if ((ABS(UVar5.x) <= fVar4 + (d.shape).halfWidth) && (fVar2 = Wardraft_Maps_RollDoor.get_CurtainZ(d,method_01), ABS(UVar5.z - fVar2) <= fVar4 + (d.shape).halfThick + 0.008 + 0.02)) {
				fVar3 = d._Openness_k__BackingField;
				fVar2 = d.closedBottom;
				if (fVar3 < 0.0) {
					fVar3 = 0.0;
				}
				if (UVar5.y - fVar4 < fVar2 + (d.openBottom - fVar2) * fVar3 + 0.05) {
					return fVar2 + -0.3 < fVar4 + UVar5.y;
				}
			}
		}
		return false;
	}

	private static void SetIgnore(RollDoor d, Player loco, bool ignore)
	{
		bool bVar1;
		UnityEngine_CapsuleCollider_o *pUVar2;
		UnityEngine_BoxCollider_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Collider_o *collider1;
		UnityEngine_Collider_o *collider2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(d,null);
		if (!bVar1) {
			if (d == null) {
		LAB_02834f74:
				ThrowNullReferenceException();
			}
			pUVar4 = d.curtainCollider;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(loco,null);
				if (!bVar1) {
					if (loco == null) goto LAB_02834f74;
					pUVar4 = loco.headCollider;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						collider1 = d.curtainCollider;
						collider2 = loco.headCollider;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Physics.IgnoreCollision(collider1,collider2,ignore);
					}
					pUVar4 = loco.bodyCollider;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						pUVar3 = d.curtainCollider;
						pUVar2 = loco.bodyCollider;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pcRam0000000005e1c2f0 == (code *)0x0) {
							pcRam0000000005e1c2f0 = (code *)func_0x026009d0(&UNK_01171d0c /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
						}
						(*pcRam0000000005e1c2f0)(pUVar3,pUVar2,ignore);
						return;
					}
				}
			}
		}
		return;
	}

	private void CheckCrush(RollDoor d, Player loco, CombatNetwork core)
	{
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		bool bVar1;
		undefined1 auVar2 [12];
		UnityEngine_Vector3_o origin;
		bool bVar3;
		bool bVar4;
		bool hasBody;
		int iVar5;
		int actor;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Combat_PlayerCombatState_o *p;
		Wardraft_Combat_Gore_GoreHit_o gore;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined8 in_d1;
		undefined4 uVar17;
		ulong uVar15;
		ulong uVar16;
		float fVar18;
		float fVar19;
		undefined4 uVar22;
		ulong uVar20;
		ulong uVar21;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o bodyTop;

		uVar17 = (undefined4)((ulong)in_d1 >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(loco,null);
		if ((((core != null) && (!bVar4)) && (core._LocalDead_k__BackingField == false)) && (bVar4 = Wardraft_Combat_CombatNetwork.get_LocalProtected(core), !bVar4)) {
			Wardraft_Maps_DoorSettings.Get();
			if (loco == null) goto LAB_028364f8;
			x = loco.headCollider;
			x_00 = loco.bodyCollider;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar25 = (pUVar8.zeroVector).x;
			fVar26 = (pUVar8.zeroVector).y;
			uVar15 = (ulong)(uint)fVar26;
			fVar27 = (pUVar8.zeroVector).z;
			uVar16 = (ulong)(uint)fVar27;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			hasBody = UnityEngine_Object.op_Inequality(x_00,null);
			fVar9 = 0.0;
			uVar20 = uVar16;
			fVar13 = fVar25;
			fVar24 = fVar26;
			fVar10 = fVar25;
			if (bVar4) {
				if (x == null) goto LAB_028364f8;
				pUVar7 = UnityEngine_Component.get_transform(x);
				uVar22 = (undefined4)(uVar16 >> 0x20);
				UVar28 = UnityEngine_SphereCollider.get_center(x);
				if (pUVar7 == null) goto LAB_028364f8;
				UVar28 = UnityEngine_Transform.TransformPoint(pUVar7,UVar28.x,UVar28.y,UVar28.z);
				uVar20 = CONCAT44(uVar22,UVar28.z);
				uVar15 = CONCAT44(uVar17,UVar28.y);
				fVar13 = UVar28.x;
				uVar16 = uVar15;
				uVar21 = uVar20;
				fVar9 = UnityEngine_SphereCollider.get_radius(x);
				uVar22 = (undefined4)(uVar21 >> 0x20);
				uVar17 = (undefined4)(uVar16 >> 0x20);
				pUVar7 = UnityEngine_Component.get_transform(x);
				if (pUVar7 == null) goto LAB_028364f8;
				UVar29 = UnityEngine_Transform.get_lossyScale(pUVar7);
				fVar9 = fVar9 * UVar29.x;
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar10 = fVar13 - fVar9 * (pUVar8.upVector).x;
				fVar24 = UVar28.y - fVar9 * (pUVar8.upVector).y;
				uVar16 = (ulong)(uint)(UVar28.z - fVar9 * (pUVar8.upVector).z);
			}
			if (hasBody) {
				fVar18 = (float)uVar16;
				if (x_00 == null) goto LAB_028364f8;
				fVar11 = UnityEngine_CapsuleCollider.get_radius(x_00);
				uVar17 = (undefined4)(uVar16 >> 0x20);
				pUVar7 = UnityEngine_Component.get_transform(x_00);
				if (pUVar7 == null) goto LAB_028364f8;
				UVar28 = UnityEngine_Transform.get_lossyScale(pUVar7);
				pUVar7 = UnityEngine_Component.get_transform(x_00);
				UVar29 = UnityEngine_CapsuleCollider.get_center(x_00);
				if (pUVar7 == null) goto LAB_028364f8;
				UVar29 = UnityEngine_Transform.TransformPoint(pUVar7,UVar29.x,UVar29.y,UVar29.z);
				fVar25 = UnityEngine_CapsuleCollider.get_height(x_00);
				pUVar7 = UnityEngine_Component.get_transform(x_00);
				if (pUVar7 == null) goto LAB_028364f8;
				fVar11 = fVar11 * UVar28.x;
				UVar28 = UnityEngine_Transform.get_lossyScale(pUVar7);
				fVar25 = fVar25 * 0.5 * UVar28.y - fVar11;
				fVar27 = fVar25;
				if (fVar25 <= 0.0) {
					fVar27 = 0.0;
				}
				fVar23 = fVar11 + fVar27;
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar25 = (pUVar8.upVector).x;
				fVar26 = (pUVar8.upVector).y;
				fVar19 = (pUVar8.upVector).z;
				fVar14 = UVar29.y - fVar23 * fVar26;
				bVar3 = fVar24 <= fVar14;
				bVar1 = ((bVar4 ^ 0xffU) & 1) == 0;
				fVar26 = UVar29.y + fVar27 * fVar26;
				fVar12 = UVar29.x - fVar23 * fVar25;
				if (bVar3 && bVar1) {
					fVar12 = fVar10;
				}
				uVar20 = uVar20 & 0xffffffff;
				fVar25 = UVar29.x + fVar27 * fVar25;
				fVar27 = UVar29.z + fVar27 * fVar19;
				uVar15 = uVar15 & 0xffffffff;
				fVar10 = UVar29.z - fVar23 * fVar19;
				if (bVar3 && bVar1) {
					fVar10 = fVar18;
				}
				uVar16 = (ulong)(uint)fVar10;
				if (bVar3 && bVar1) {
					fVar14 = fVar24;
				}
			}
			else {
				fVar11 = 0.0;
				fVar14 = fVar24;
				fVar12 = fVar10;
				if (!bVar4 && !hasBody) {
					return;
				}
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar28.y = fVar14;
			UVar28.x = fVar12;
			UVar28.z = (float)uVar16;
			UVar29.y = (undefined4)uVar15;
			UVar29.x = fVar13;
			UVar29.z = (float)uVar20;
			bodyTop.y = fVar26;
			bodyTop.x = fVar25;
			bodyTop.z = fVar27;
			bVar4 = Wardraft_Maps_MapDoors.WouldCrush(d,bVar4,UVar29,fVar9,hasBody,bodyTop,fVar11,UVar28,loco,method);
			if (bVar4) {
				if (d == null) {
		LAB_028364f8:
					ThrowNullReferenceException();
				}
				iVar6 = (d._Record_k__BackingField).presser;
				iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(core);
				fVar26 = d.closedBottom;
				fVar27 = d.openBottom;
				fVar25 = d._Openness_k__BackingField;
				if (d._Openness_k__BackingField < 0.0) {
					fVar25 = 0.0;
				}
				fVar13 = Wardraft_Maps_RollDoor.get_CurtainZ(d,method_00);
				auVar2._4_4_ = fVar13;
				auVar2._0_4_ = fVar26 + (fVar27 - fVar26) * fVar25;
				auVar2._8_4_ = 0;
				UVar28 = Wardraft_Maps_RollDoor.LocalToWorld(d,(UnityEngine_Vector3_o)(auVar2 << 0x20),method_01);
				actor = Wardraft_Combat_CombatNetwork.get_LocalActor(core);
				p = Wardraft_Combat_CombatNetwork.FindPlayer(core,actor);
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo);
				}
				gore = Wardraft_Combat_Gore_GoreSystem.CrushHitFor(p);
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar29 = pUVar8.zeroVector;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				origin.y = UVar28.y + (pUVar8.upVector).y * 0.5;
				origin.x = UVar28.x + (pUVar8.upVector).x * 0.5;
				origin.z = UVar28.z + (pUVar8.upVector).z * 0.5;
				iVar6 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(core,10000,iVar6,1,0,UVar29,pUVar8.upVector,origin,6, iVar6 == 0 || iVar5 == iVar6,0x0,false,0,gore);
				if (0 < iVar6) {
					this._Crushes_k__BackingField = this._Crushes_k__BackingField + 1;
				}
			}
		}
		return;
	}

	public static bool WouldCrush(RollDoor d, bool hasHead, Vector3 headC, float headR, bool hasBody, Vector3 bodyTop, float bodyR, Vector3 lowest, Player loco)
	{
		bool bVar1;
		Wardraft_Maps_DoorSettings_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(d,null);
		if (bVar1) {
			return false;
		}
		if (d != null) {
			if (d._Moving_k__BackingField == false) {
				return false;
			}
			if (((d._Record_k__BackingField).targetOpen & 1U) != 0) {
				return false;
			}
			pWVar2 = Wardraft_Maps_DoorSettings.Get();
			if (pWVar2 != null) {
				fVar6 = pWVar2.crushGroundReach;
				method_00 = extraout_x1;
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				fVar6 = Wardraft_Maps_MapDoors.GroundUnder(lowest,fVar6,loco,method_00);
				if (hasHead) {
					bVar1 = Wardraft_Maps_RollDoor.CrushesSphere(d,headC,headR,pWVar2.crushDepth,fVar6,method_01);
					if (bVar1) {
						return true;
					}
					if (!hasBody) {
						return false;
					}
				}
				else if (!hasBody) {
					return false;
				}
				fVar5 = pWVar2.crushDepth;
				if (((d._Moving_k__BackingField == false) || (((d._Record_k__BackingField).targetOpen & 1U) != 0)) || (0x7f800000 < (uint)ABS(fVar6)))
				{
					return false;
				}
				pUVar3 = UnityEngine_Component.get_transform(d);
				if (pUVar3 != null) {
					UVar8 = UnityEngine_Transform.InverseTransformPoint(pUVar3,bodyTop);
					fVar4 = d._Openness_k__BackingField;
					fVar7 = fVar4;
					if (1.0 < fVar4) {
						fVar7 = 1.0;
					}
					if (fVar4 < 0.0) {
						fVar7 = 0.0;
					}
					if ((d.shape).halfWidth < ABS(UVar8.x)) {
						return false;
					}
					fVar7 = d.closedBottom + (d.openBottom - d.closedBottom) * fVar7;
					if (fVar7 <= UVar8.y) {
						return false;
					}
					pUVar3 = UnityEngine_Component.get_transform(d);
					if (pUVar3 != null) {
						UVar8.y = fVar6;
						UVar8.x = bodyTop.x;
						UVar8.z = bodyTop.z;
						UVar8 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar8);
						if (fVar7 <= UVar8.y) {
							return false;
						}
						fVar6 = Wardraft_Maps_RollDoor.TopUnderDoor(d,bodyTop,bodyR,method_02);
						if (0x7f800000 < (uint)ABS(fVar6)) {
							return false;
						}
						return fVar7 <= fVar6 - fVar5;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static float GroundUnder(Vector3 from, float reach, Player loco)
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		UnityEngine_Object_o *pUVar6;
		ulong uVar7;
		long lVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar12;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(loco,null);
		if (bVar1) {
			if (loco == null) {
		LAB_028374e4:
				ThrowNullReferenceException();
			}
			iVar2 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
			if (iVar2 != 0) {
				iVar2 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
				goto LAB_028371cc;
			}
		}
		iVar2 = -5;
		LAB_028371cc:
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar11 = (pUVar4.upVector).x;
		fVar9 = (pUVar4.upVector).y;
		fVar10 = (pUVar4.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar12 = pUVar4.downVector;
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Maps_MapDoors.groundHits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		origin.y = from.y + fVar9 * 0.02;
		origin.x = from.x + fVar11 * 0.02;
		origin.z = from.z + fVar10 * 0.02;
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(origin,UVar12,pUVar5,reach + 0.02,iVar2,1);
		if ((int)uVar3 < 1) {
			fVar9 = NAN;
		}
		else {
			uVar7 = 0;
			fVar10 = 3.4028235e+38;
			fVar9 = NAN;
			lVar8 = 0x20;
			do {
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar5 = Wardraft_Maps_MapDoors.groundHits;
				if (pUVar5 == null) goto LAB_028374e4;
				if ((uint)pUVar5.Length <= uVar7) goto LAB_028374e8;
				x =  UnityEngine_RaycastHit.get_collider(((long)pUVar5.m_Items + lVar8 + -0x20));
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = Wardraft_Maps_MapDoors.groundHits;
					if (pUVar5 == null) goto LAB_028374e4;
					if ((uint)pUVar5.Length <= uVar7) goto LAB_028374e8;
					fVar11 = UnityEngine_RaycastHit.get_distance(((long)pUVar5.m_Items + lVar8 + -0x20));
					if (fVar11 < fVar10) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(loco,null);
						method_00 = extraout_x1_00;
						if (bVar1) {
							if (loco == null) goto LAB_028374e4;
							pUVar6 = loco.headCollider;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(x,pUVar6);
							if (!bVar1) {
								pUVar6 = loco.bodyCollider;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Equality(x,pUVar6);
								method_00 = extraout_x1_01;
								if (!bVar1) goto LAB_02837414;
							}
						}
						else {
		LAB_02837414:
							if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_02;
							}
							bVar1 = Wardraft_Maps_MapDoors.IsCurtain(x,method_00);
							if (!bVar1) {
								if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar5 = Wardraft_Maps_MapDoors.groundHits;
								if (pUVar5 == null) goto LAB_028374e4;
								if ((uint)pUVar5.Length <= uVar7) {
		LAB_028374e8:
									ThrowIndexOutOfRangeException();
								}
								fVar10 = UnityEngine_RaycastHit.get_distance( ((long)pUVar5.m_Items + lVar8 + -0x20));
								pUVar5 = Wardraft_Maps_MapDoors.groundHits;
								if (pUVar5 == null) goto LAB_028374e4;
								if ((uint)pUVar5.Length <= uVar7) goto LAB_028374e8;
								UVar12 = UnityEngine_RaycastHit.get_point( ((long)pUVar5.m_Items + lVar8 + -0x20));
								fVar9 = UVar12.y;
							}
						}
					}
				}
				uVar7 = uVar7 + 1;
				lVar8 = lVar8 + 0x2c;
			} while (uVar3 != uVar7);
		}
		return fVar9;
	}

	private static bool IsCurtain(Collider c)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		ulong uVar3;
		Wardraft_Maps_MapDoors_o *x;
		Wardraft_Maps_RollDoor_o *x_00;
		UnityEngine_Object_o *x_01;
		Wardraft_Maps_RollDoor_array *pWVar4;
		ulong uVar5;

		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Maps_MapDoors._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if ((x == null) || (pWVar4 = x.doors, pWVar4 == null)) {
		LAB_028377b0:
				ThrowNullReferenceException();
			}
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				do {
					x_00 = pWVar4[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar2) {
						if (x_00 == null) goto LAB_028377b0;
						x_01 = x_00.curtainCollider;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x_01,c);
						if (bVar2) {
							return true;
						}
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
		}
		return false;
	}

	private void PushItems(RollDoor d)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		bool bVar4;
		uint uVar5;
		Wardraft_Maps_MapDoors_o *method_00;
		Wardraft_Maps_DoorSettings_o *pWVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Interaction_Grabbable_o *__this_00;
		System_Object_array *pSVar8;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		System_Collections_Generic_HashSet_object__o *pSVar9;
		ulong uVar10;
		ulong uVar11;
		UnityEngine_Collider_array *pUVar12;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		uint uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o vector;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o orientation;
		UnityEngine_Bounds_o UStack_b8;
		UnityEngine_Vector3_o UVar33;

		method_00 = this;
		pWVar6 = Wardraft_Maps_DoorSettings.Get(method_00);
		if (d != null) {
			fVar16 = d._Openness_k__BackingField;
			fVar26 = d.closedBottom;
			fVar25 = (d.shape).halfThick;
			if (fVar16 < 0.0) {
				fVar16 = 0.0;
			}
			fVar28 = fVar26 + (d.openBottom - fVar26) * fVar16;
			fVar16 = Wardraft_Maps_RollDoor.get_CurtainZ(d,method_01);
			fVar14 = (d.shape).halfWidth;
			fVar27 = d.closedBottom;
			auVar2._4_4_ = fVar16;
			auVar2._0_4_ = (fVar26 + fVar28) * 0.5;
			auVar2._8_4_ = 0;
			UVar32 = Wardraft_Maps_RollDoor.LocalToWorld(d,(UnityEngine_Vector3_o)(auVar2 << 0x20),method_02);
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar12 = Wardraft_Maps_MapDoors.overlap;
			pUVar7 = UnityEngine_Component.get_transform(d);
			if (pUVar7 != null) {
				fVar16 = (fVar28 - fVar27) * 0.5;
				fVar25 = fVar25 + 0.008;
				if (fVar16 <= 0.01) {
					fVar16 = 0.01;
				}
				orientation = UnityEngine_Transform.get_rotation(pUVar7);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar33.y = fVar16;
				UVar33.x = fVar14;
				UVar33.z = fVar25 + 0.01;
				uVar5 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar32,UVar33,pUVar12,orientation,-1,1);
				pSVar9 =  Wardraft_Maps_MapDoors.seen;
				if (pSVar9 != null) {
					System_Collections_Generic_HashSet<object>.Clear(pSVar9, Method_System_Collections_Generic_HashSet<Grabbable>_Clear__);
					if (0 < (int)uVar5) {
						uVar13 = 0;
						do {
							if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar12 = Wardraft_Maps_MapDoors.overlap;
							if (pUVar12 == null) goto LAB_02836c54;
							if ((uint)pUVar12.Length <= uVar13) {
		LAB_02836c58:
								ThrowIndexOutOfRangeException();
							}
							if (pUVar12[(int)uVar13] == null) goto LAB_02836c54;
							__this_00 =  UnityEngine_Component.GetComponentInParent<object>(pUVar12[(int)uVar13],  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
							if (!bVar3) {
								if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar9 =  Wardraft_Maps_MapDoors.seen;
								if (pSVar9 == null) goto LAB_02836c54;
								bVar3 = System_Collections_Generic_HashSet<object>.Add(pSVar9,__this_00,  Method_System_Collections_Generic_HashSet<Grabbable>_Add__);
								if (bVar3) {
									if (__this_00 == null) goto LAB_02836c54;
									x = __this_00.body;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(x,null);
									if ((((!bVar3) && (bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00), !bVar3)) && (__this_00._IsAttached_k__BackingField == false)) && ((__this_00._HeldElsewhere_k__BackingField == false && (__this_00._SimulatePhysics_k__BackingField != false)))) {
										pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
										if (pSVar8 == null) goto LAB_02836c54;
										if ((int)pSVar8.Length < 1) {
											bVar3 = false;
											fVar27 = 0.0;
											fVar23 = 0.0;
											fVar24 = 0.0;
											fVar14 = 0.0;
											fVar26 = 0.0;
											fVar16 = 0.0;
											method_03 = extraout_x1;
										}
										else {
											uVar11 = 0;
											uVar10 = pSVar8.Length & 0xffffffff;
											fVar16 = 0.0;
											fVar26 = 0.0;
											fVar14 = 0.0;
											fVar24 = 0.0;
											fVar23 = 0.0;
											fVar27 = 0.0;
											bVar3 = false;
											do {
												if (uVar10 <= uVar11) goto LAB_02836c58;
												x_00 = pSVar8[uVar11];
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Equality(x_00,null);
												method_03 = extraout_x1_00;
												if (!bVar4) {
													if (x_00 == null) goto LAB_02836c54;
													bVar4 = UnityEngine_Collider.get_enabled(x_00);
													method_03 = extraout_x1_01;
													if ((bVar4) && (bVar4 = UnityEngine_Collider.get_isTrigger(x_00), method_03 = extraout_x1_02, !bVar4)) {
														if (bVar3) {
															UnityEngine_Collider.get_bounds(&UStack_b8,x_00);
															fVar29 = UStack_b8.m_Center.x - UStack_b8.m_Extents.x;
															fVar30 = UStack_b8.m_Center.y - UStack_b8.m_Extents.y;
															fVar31 = UStack_b8.m_Center.z - UStack_b8.m_Extents.z;
															fVar15 = UStack_b8.m_Center.x + UStack_b8.m_Extents.x;
															fVar19 = fVar27 - fVar14;
															if (fVar29 <= fVar27 - fVar14) {
																fVar19 = fVar29;
															}
															fVar17 = UStack_b8.m_Center.y + UStack_b8.m_Extents.y;
															fVar20 = fVar23 - fVar26;
															if (fVar30 <= fVar23 - fVar26) {
																fVar20 = fVar30;
															}
															fVar18 = UStack_b8.m_Center.z + UStack_b8.m_Extents.z;
															fVar21 = fVar24 - fVar16;
															if (fVar31 <= fVar24 - fVar16) {
																fVar21 = fVar31;
															}
															fVar22 = fVar14 + fVar27;
															if (fVar14 + fVar27 <= fVar29) {
																fVar22 = fVar29;
															}
															fVar14 = fVar26 + fVar23;
															if (fVar26 + fVar23 <= fVar30) {
																fVar14 = fVar30;
															}
															fVar26 = fVar16 + fVar24;
															if (fVar16 + fVar24 <= fVar31) {
																fVar26 = fVar31;
															}
															fVar16 = (fVar22 - fVar19) * 0.5;
															fVar29 = (fVar14 - fVar20) * 0.5;
															fVar30 = (fVar26 - fVar21) * 0.5;
															fVar27 = (fVar19 + fVar16) - fVar16;
															fVar16 = fVar16 + fVar19 + fVar16;
															fVar23 = (fVar20 + fVar29) - fVar29;
															fVar29 = fVar29 + fVar20 + fVar29;
															fVar24 = (fVar21 + fVar30) - fVar30;
															if (fVar15 <= fVar27) {
																fVar27 = fVar15;
															}
															if (fVar17 <= fVar23) {
																fVar23 = fVar17;
															}
															if (fVar18 <= fVar24) {
																fVar24 = fVar18;
															}
															fVar30 = fVar30 + fVar21 + fVar30;
															if (fVar16 <= fVar15) {
																fVar16 = fVar15;
															}
															if (fVar29 <= fVar17) {
																fVar29 = fVar17;
															}
															if (fVar30 <= fVar18) {
																fVar30 = fVar18;
															}
															fVar14 = (fVar16 - fVar27) * 0.5;
															fVar26 = (fVar29 - fVar23) * 0.5;
															fVar16 = (fVar30 - fVar24) * 0.5;
															method_03 = extraout_x1_03;
															fVar27 = fVar27 + fVar14;
															fVar24 = fVar24 + fVar16;
															fVar23 = fVar23 + fVar26;
														}
														else {
															UnityEngine_Collider.get_bounds(&UStack_b8,x_00);
															method_03 = extraout_x1_04;
															fVar16 = UStack_b8.m_Extents.z;
															fVar26 = UStack_b8.m_Extents.y;
															fVar14 = UStack_b8.m_Extents.x;
															fVar27 = UStack_b8.m_Center.x;
															fVar24 = UStack_b8.m_Center.z;
															fVar23 = UStack_b8.m_Center.y;
														}
														bVar3 = true;
													}
												}
												uVar1 = (uint)pSVar8.Length;
												uVar10 = (ulong)uVar1;
												uVar11 = uVar11 + 1;
											} while ((long)uVar11 < (long)(int)uVar1);
										}
										if (bVar3) {
											UVar32.y = fVar23;
											UVar32.x = fVar27;
											UVar32.z = fVar24;
											UVar32 = Wardraft_Maps_RollDoor.WorldToLocal(d,UVar32,method_03);
											if (pWVar6 == null) goto LAB_02836c54;
											if (fVar28 - (fVar26 + UVar32.y) <= pWVar6.itemPushAhead) {
												pUVar7 = UnityEngine_Component.get_transform(d);
												if (pUVar7 == null) goto LAB_02836c54;
												vector.y = fVar26;
												vector.x = fVar14;
												vector.z = fVar16;
												UVar33 = UnityEngine_Transform.InverseTransformVector(pUVar7,vector);
												fVar26 = Wardraft_Maps_RollDoor.get_CurtainZ(d,method_04);
												fVar16 = -1.0;
												if (0.0 <= UVar32.z - fVar26) {
													fVar16 = 1.0;
												}
												fVar26 = Wardraft_Maps_RollDoor.get_CurtainZ(d,method_05);
												fVar26 = (fVar26 + fVar16 * (pWVar6.itemPushMargin + fVar25 + ABS(UVar33.z) + 0.001)) - UVar32.z;
												if (0.0 < fVar16 * fVar26) {
													pUVar7 = UnityEngine_Component.get_transform(d);
													if (pUVar7 == null) goto LAB_02836c54;
													UVar32 = UnityEngine_Transform.TransformDirection(pUVar7,0.0,0.0,fVar26);
													if (x == null) goto LAB_02836c54;
													UVar33 = UnityEngine_Rigidbody.get_position(x);
													value.x = UVar32.x + UVar33.x;
													value.y = UVar32.y + UVar33.y;
													value.z = UVar32.z + UVar33.z;
													UnityEngine_Rigidbody.set_position(x,value);
													pUVar7 = UnityEngine_Component.get_transform(__this_00);
													if (pUVar7 == null) goto LAB_02836c54;
													UVar33 = UnityEngine_Transform.get_position(pUVar7);
													value_00.x = UVar32.x + UVar33.x;
													value_00.y = UVar32.y + UVar33.y;
													value_00.z = UVar32.z + UVar33.z;
													UnityEngine_Transform.set_position(pUVar7,value_00);
													pUVar7 = UnityEngine_Component.get_transform(d);
													UVar32 = UnityEngine_Rigidbody.get_velocity(x);
													if (pUVar7 == null) goto LAB_02836c54;
													UVar32 = UnityEngine_Transform.InverseTransformDirection(pUVar7,UVar32);
													pUVar7 = UnityEngine_Component.get_transform(d);
													if (pUVar7 == null) goto LAB_02836c54;
													fVar26 = (float)NEON_fminnm(UVar32.y,0);
													UVar32 = UnityEngine_Transform.TransformDirection(pUVar7,UVar32.x,fVar26,fVar16 * fVar16 * UVar32.z);
													UnityEngine_Rigidbody.set_velocity(x,UVar32);
													this._ItemsPushed_k__BackingField = this._ItemsPushed_k__BackingField + 1;
												}
											}
										}
									}
								}
							}
							uVar13 = uVar13 + 1;
						} while (uVar13 != uVar5);
					}
					return;
				}
			}
		}
		LAB_02836c54:
		ThrowNullReferenceException();
	}

	private void KeepFireOnItsSide(ref Vector3 center, ref Vector3 normal, ref float radius)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		ulong uVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Maps_RollDoor_o *__this_00;
		UnityEngine_Object_o *y;
		Wardraft_Maps_RollDoor_array *pWVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o l;
		UnityEngine_Vector3_o origin;
		float fStack_dc;
		UnityEngine_RaycastHit_o UStack_d0;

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
		pWVar5 = this.doors;
		if (pWVar5 != null) {
			if (0 < (int)pWVar5.Length) {
				fStack_dc = 0.1;
				uVar6 = 0;
				uVar3 = pWVar5.Length & 0xffffffff;
				do {
					__this_00 = pWVar5[uVar6];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00 == null) goto LAB_02837b6c;
						if ((__this_00._Moving_k__BackingField == false) && (((__this_00._Record_k__BackingField).targetOpen & 1U) == 0)) {
							UVar13 = Wardraft_Maps_RollDoor.WorldToLocal(__this_00,*center,method_00);
							fVar9 = UVar13.z;
							if ((ABS(UVar13.x) <= (__this_00.shape).halfWidth + *radius) && ((__this_00.closedBottom + -0.8 <= UVar13.y && (UVar13.y <= __this_00.height)))) {
								fVar12 = (__this_00.shape).halfThick + 0.008;
								fVar7 = Wardraft_Maps_RollDoor.get_CurtainZ(__this_00,method_01);
								fVar10 = fVar12 + *radius + 0.03;
								if (ABS(fVar9 - fVar7) < fVar10) {
									fVar8 = (float)NEON_fminnm(fVar10 - ABS(fVar9 - fVar7),0x3f800000);
									fVar10 = -fVar8;
									if (0.0 <= fVar9 - fVar7) {
										fVar10 = fVar8;
									}
									fVar7 = Wardraft_Maps_RollDoor.get_CurtainZ(__this_00,method_02);
									fVar12 = (ABS((fVar9 + fVar10) - fVar7) - fVar12) + -0.03;
									fVar7 = *radius;
									if (fVar12 <= *radius) {
										fVar7 = fVar12;
									}
									if (fVar7 <= 0.1) {
										fVar7 = fStack_dc;
									}
									*radius = fVar7;
									l.z = fVar9 + fVar10;
									l.x = (float)(int)UVar13._0_8_;
									l.y = (float)(int)((ulong)UVar13._0_8_ >> 0x20);
									UVar13 = Wardraft_Maps_RollDoor.LocalToWorld(__this_00,l,method_03);
									fVar10 = UVar13.z;
									fVar7 = UVar13.y;
									fVar9 = UVar13.x;
									pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar11 = (pUVar4.upVector).x;
									fVar8 = (pUVar4.upVector).y;
									fVar12 = (pUVar4.upVector).z;
									if (cRam0000000005e09130 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09130 = '\x01';
										pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									UVar13 = pUVar4.downVector;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									origin.x = fVar9 + fVar11 * 0.6;
									origin.y = fVar7 + fVar8 * 0.6;
									origin.z = fVar10 + fVar12 * 0.6;
									bVar2 = UnityEngine_Physics.Raycast(origin,UVar13,&UStack_d0,1.6,1,1);
									if (bVar2) {
										x =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
										y = __this_00.curtainCollider;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar2 = UnityEngine_Object.op_Inequality(x,y);
										if (bVar2) {
											UVar13 = UnityEngine_RaycastHit.get_point(&UStack_d0);
											fVar10 = UVar13.z;
											fVar7 = UVar13.y;
											fVar9 = UVar13.x;
											UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
											normal.x = UVar13.x;
											normal.y = UVar13.y;
											normal.z = UVar13.z;
										}
									}
									center.x = fVar9;
									center.y = fVar7;
									center.z = fVar10;
								}
							}
						}
					}
					uVar1 = (uint)pWVar5.Length;
					uVar3 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02837b6c:
		ThrowNullReferenceException();
	}

	internal void OnMessage(int sender, MapEventCode code, byte[] payload)
	{
		uint uVar1;
		uint uVar2;
		byte bVar3;
		bool bVar4;
		int nowMs;
		uint uVar6;
		int iVar7;
		System_Byte_array *payload_00;
		MethodInfo *pMVar9;
		MethodInfo *in_x6;
		Wardraft_Maps_RollDoor_array *pWVar10;
		ulong uVar11;
		undefined8 uVar12;
		uint uVar13;
		undefined8 uVar14;
		Wardraft_Maps_RollDoor_o *pWVar15;
		float fVar16;
		Wardraft_Maps_DoorRecord_o rec;
		Wardraft_Network_Items_NetReader_o WStack_80;
		uint uVar5;
		ulong uVar8;

		pMVar9 = 0x0;
		WStack_80.data = 0x0;
		WStack_80.position = 0;
		WStack_80.failed = false;
		WStack_80._13_3_ = 0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_80,payload);
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		nowMs = Wardraft_Maps_MapEvents.get_NowMs();
		switch(code) {
		case 0xaf:
			bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
			bVar4 = Wardraft_Network_Items_NetReader.get_HasMore(&WStack_80);
			if (bVar4) {
				nowMs = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			}
			if (WStack_80.failed == false) {
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Maps_MapEvents.get_IsMaster();
				if (bVar4) {
					pWVar10 = this.doors;
					if (pWVar10 == null) goto code_r0x02838054;
					uVar5 = (uint)pWVar10.Length;
					uVar6 = (uint)bVar3;
					if ((int)(uint)bVar3 < (int)uVar5) {
						if (uVar5 <= bVar3) {
		code_r0x02838058:
							ThrowIndexOutOfRangeException();
						}
						pWVar15 = pWVar10[uVar6];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pWVar15,null);
						if (!bVar4) {
							pWVar10 = this.doors;
							if (pWVar10 != null) {
								if ((uint)pWVar10.Length <= uVar6) goto code_r0x02838058;
								pWVar15 = pWVar10[uVar6];
								if (pWVar15 != null) {
									uVar14._0_1_ = (pWVar15._Record_k__BackingField).targetOpen;
									uVar14._1_3_ = *(undefined3 *)&(pWVar15._Record_k__BackingField).field_0x1;
									uVar14._4_4_ = (pWVar15._Record_k__BackingField).startMs;
									Wardraft_Maps_MapDoors.MasterStart(this,pWVar15,sender,nowMs,method);
									uVar12._0_1_ = (pWVar15._Record_k__BackingField).targetOpen;
									uVar12._1_3_ = *(undefined3 *)&(pWVar15._Record_k__BackingField).field_0x1;
									uVar12._4_4_ = (pWVar15._Record_k__BackingField).startMs;
									if (uVar12._4_4_ != uVar14._4_4_) {
										return;
									}
									if ((((uint)uVar12 ^ (uint)uVar14) & 1) != 0) {
										return;
									}
									if (this.writer != null) {
										Wardraft_Network_Items_NetWriter.Clear(this.writer);
										if (this.writer != null) {
											Wardraft_Network_Items_NetWriter.Byte(this.writer,1);
											Wardraft_Maps_MapDoors.Write(this,pWVar15.id,pWVar15._Record_k__BackingField,method);
											if (this.writer != null) {
												payload_00 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
												if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
												}
												Wardraft_Maps_MapEvents.Send(0xb0,payload_00,sender);
												return;
											}
										}
									}
								}
							}
		code_r0x02838054:
							ThrowNullReferenceException();
						}
					}
				}
			}
			break;
		case 0xb0:
		case 0xb2:
			if (code == 0xb2) {
				this._SnapshotReceived_k__BackingField = true;
			}
			bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
			uVar5 = (uint)bVar3;
			if (bVar3 != 0) {
				do {
					bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
					bVar4 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
					uVar8 = (ulong)bVar4;
					uVar6 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
					iVar7 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
					if (WStack_80.failed != false) {
						return;
					}
					pWVar10 = this.doors;
					if (pWVar10 == null) goto code_r0x02838054;
					uVar2 = (uint)pWVar10.Length;
					uVar13 = (uint)bVar3;
					if ((int)(uint)bVar3 < (int)uVar2) {
						if (uVar2 <= bVar3) goto code_r0x02838058;
						pWVar15 = pWVar10[uVar13];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar9 = 0x0;
						bVar4 = UnityEngine_Object.op_Equality(pWVar15,null);
						if (!bVar4) {
							pWVar10 = this.doors;
							if (pWVar10 == null) goto code_r0x02838054;
							if ((uint)pWVar10.Length <= uVar13) goto code_r0x02838058;
							pWVar15 = pWVar10[uVar13];
							if (pWVar15 == null) goto code_r0x02838054;
							uVar11._0_1_ = (pWVar15._Record_k__BackingField).targetOpen;
							uVar11._1_3_ = *(undefined3 *)&(pWVar15._Record_k__BackingField).field_0x1;
							uVar11._4_4_ = (pWVar15._Record_k__BackingField).startMs;
							if (((iVar7 != (pWVar15._Record_k__BackingField).presser) || ((uVar11 & 1) != uVar8)) || (uVar6 != uVar11._4_4_)) {
								bVar4 = false;
								if ((code != 0xb2) && ((uVar11 & 1) == uVar8)) {
									fVar16 = Wardraft_Maps_RollDoor.ProgressAt(pWVar15,nowMs,pMVar9);
									if (1.0 <= fVar16) {
										bVar4 = false;
									}
									else {
										uVar2 = uVar11._4_4_ - uVar6;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uVar1 = -uVar2;
										if (-1 < (int)uVar2) {
											uVar1 = uVar2;
										}
										bVar4 = uVar1 < 0x4b0;
									}
								}
								pWVar10 = this.doors;
								if (pWVar10 == null) goto code_r0x02838054;
								if ((uint)pWVar10.Length <= uVar13) goto code_r0x02838058;
								if (pWVar10[uVar13] == null) goto code_r0x02838054;
								uVar8 = uVar8 | (ulong)uVar6 << 0x20;
								rec.presser = iVar7;
								rec.targetOpen = (bool)(char)uVar8;
								rec._1_3_ = (int3)(uVar8 >> 8);
								rec.startMs = (int)(uVar8 >> 0x20);
								Wardraft_Maps_RollDoor.Apply(pWVar10[uVar13],rec,nowMs, (int)(nowMs - uVar6) < 3000 && (code != 0xb2 && !bVar4),code != 0xb2,in_x6);
								if (code != 0xb2) {
									pWVar10 = this.doors;
									if (pWVar10 == null) goto code_r0x02838054;
									if ((uint)pWVar10.Length <= (uint)bVar3) goto code_r0x02838058;
									if (pWVar10[uVar13] == null) goto code_r0x02838054;
									pWVar10[uVar13]._LastPressMs_k__BackingField = nowMs;
								}
							}
						}
					}
					uVar5 = uVar5 - 1;
				} while (uVar5 != 0);
			}
			break;
		case 0xb1:
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Maps_MapEvents.get_IsMaster();
			if (bVar4) {
				Wardraft_Maps_MapDoors.SendSnapshot(this,sender,pMVar9);
			}
		}
		return;
	}

	private void SendSnapshot(int target)
	{
		uint uVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar4;
		System_Byte_array *pSVar5;
		undefined8 uVar6;
		MethodInfo *in_x4;
		int iVar7;
		Wardraft_Maps_IMapEventTransport_c *pWVar8;
		Wardraft_Maps_RollDoor_array *pWVar9;
		int *piVar10;
		ulong uVar11;
		Wardraft_Maps_IMapEventTransport_o *pWVar12;
		Wardraft_Maps_RollDoor_o *pWVar13;
		Wardraft_Maps_DoorRecord_o r;

		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if ((this.doors != null) && (this.writer != null)) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this.doors.Length);
				pWVar9 = this.doors;
				if (pWVar9 != null) {
					uVar11 = 0;
					do {
						uVar1 = (uint)pWVar9.Length;
						if ((long)(int)uVar1 <= (long)uVar11) {
							if (this.writer != null) {
								pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
								}
								method_00 = Wardraft_Maps_MapEvents_TypeInfo;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar3 = Wardraft_Maps_MapEvents.get_Online(method_00);
								if (!bVar3) {
									return;
								}
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar7 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar12 = Wardraft_Maps_MapEvents.Transport;
								Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar7 + 1;
								pWVar8 = pWVar12.klass;
								uVar2._0_1_ = (pWVar8._2).rank;
								uVar2._1_1_ = (pWVar8._2).minimumAlignment;
								uVar11 = (ulong)uVar2;
								if (uVar11 == 0) goto LAB_0282c884;
								piVar10 = &((pWVar8._1).interfaceOffsets).offset;
								goto LAB_0282c86c;
							}
							break;
						}
						if (uVar1 <= uVar11) {
		LAB_028381cc:
							ThrowIndexOutOfRangeException();
						}
						pWVar13 = pWVar9[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar13,null);
						if (bVar3) {
							pWVar9 = this.doors;
							if (pWVar9 == null) break;
							if ((uint)pWVar9.Length <= uVar11) goto LAB_028381cc;
							pWVar13 = pWVar9[uVar11];
							if (pWVar13 == null) break;
							uVar6._0_1_ = (pWVar13._Record_k__BackingField).targetOpen;
							uVar6._1_3_ = *(undefined3 *)&(pWVar13._Record_k__BackingField).field_0x1;
							uVar6._4_4_ = (pWVar13._Record_k__BackingField).startMs;
							iVar7 = (pWVar13._Record_k__BackingField).presser;
						}
						else {
							iVar7 = 0;
							uVar6 = 0xc000000000000001;
						}
						r.presser = iVar7;
						r.targetOpen = (bool)(char)uVar6;
						r._1_3_ = (int3)((ulong)uVar6 >> 8);
						r.startMs = (int)((ulong)uVar6 >> 0x20);
						Wardraft_Maps_MapDoors.Write(this,(int)uVar11,r,in_x4);
						pWVar9 = this.doors;
						uVar11 = uVar11 + 1;
					} while (pWVar9 != null);
				}
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar11 = uVar11 - 1;
			piVar10 = piVar10 + 4;
			if (uVar11 == 0) break;
		LAB_0282c86c:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
				pVVar4 = pWVar8.vtable + (*piVar10 + 4);
				goto LAB_0282c8b8;
			}
		}
		LAB_0282c884:
		pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pWVar12,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
		(*pVVar4.methodPtr)(pWVar12,0xb2,pSVar5,target,pVVar4.method);
		return;
	}

	public void ResetAll()
	{
		uint uVar1;
		bool bVar2;
		int nowMs;
		MethodInfo *extraout_x1;
		MethodInfo *in_x6;
		ulong uVar3;
		Wardraft_Maps_RollDoor_o *__this_00;
		Wardraft_Maps_RollDoor_array *pWVar4;
		ulong uVar5;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		nowMs = Wardraft_Maps_MapEvents.get_NowMs();
		pWVar4 = this.doors;
		if (pWVar4 != null) {
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				do {
					__this_00 = pWVar4[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if (__this_00 == null) goto LAB_028382d8;
						Wardraft_Maps_RollDoor.Apply(__this_00,(Wardraft_Maps_DoorRecord_o)ZEXT812(0xc000000000000001),nowMs,false, false,in_x6);
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			return;
		}
		LAB_028382d8:
		ThrowNullReferenceException();
	}

	public void TestPress(int id)
	{
		uint uVar1;
		uint pressMs;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		uint uVar5;
		int iVar6;
		undefined4 uVar7;
		uint nowMs;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar8;
		System_Byte_array *pSVar9;
		undefined8 uVar10;
		Wardraft_Maps_RollDoor_o *d;
		MethodInfo *pMVar11;
		MethodInfo *in_x3;
		MethodInfo *in_x6;
		Wardraft_Maps_IMapEventTransport_c *pWVar12;
		Wardraft_Maps_RollDoor_array *pWVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Maps_IMapEventTransport_o *pWVar16;
		float fVar17;
		Wardraft_Maps_DoorRecord_o WVar18;
		Wardraft_Maps_MapDoors_o *__this_00;

		if (-1 < id) {
			pWVar13 = this.doors;
			uVar5 = (uint)pWVar13.Length;
			if (id < (int)uVar5) {
				d = pWVar13[(uint)id];
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar5 = Wardraft_Maps_MapEvents.get_NowMs();
				__this_00 = (ulong)uVar5;
				bVar4 = Wardraft_Maps_MapDoors.AcceptsPress(__this_00,d,uVar5,in_x3);
				if (!bVar4) {
					return;
				}
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Maps_MapEvents.get_IsMaster();
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				iVar6 = Wardraft_Maps_MapEvents.get_LocalActor();
				if (bVar4) {
					if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					nowMs = Wardraft_Maps_MapEvents.get_NowMs();
					uVar1 = uVar5;
					if (600 < (int)(nowMs - uVar5)) {
						uVar1 = nowMs;
					}
					pressMs = nowMs;
					if ((int)uVar5 <= (int)nowMs) {
						pressMs = uVar1;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar11 = 0x0;
					bVar4 = UnityEngine_Object.op_Equality(d,null);
					if (bVar4) {
						return;
					}
					if (d != null) {
						fVar17 = Wardraft_Maps_RollDoor.ProgressAt(d,nowMs,pMVar11);
						if ((fVar17 < 1.0) && ((int)(pressMs - d._LastPressMs_k__BackingField) < 0x1c2)) {
							return;
						}
						if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						WVar18 = Wardraft_Maps_MapDoors.NextMove(d,pressMs,iVar6,__this_00);
						pMVar11 = 0x1;
						Wardraft_Maps_RollDoor.Apply(d,WVar18,nowMs,true,true,in_x6);
						d._LastPressMs_k__BackingField = pressMs;
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Clear(this.writer);
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Byte(this.writer,1);
								Wardraft_Maps_MapDoors.Write(this,d.id,WVar18,pMVar11);
								if (this.writer != null) {
									pSVar9 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
									}
									uVar10 = 0xb0;
									uVar7 = 0;
		Wardraft_Maps_MapEvents__Send:
									method_00 = Wardraft_Maps_MapEvents_TypeInfo;
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									bVar4 = Wardraft_Maps_MapEvents.get_Online(method_00);
									if (!bVar4) {
										return;
									}
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar6 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar16 = Wardraft_Maps_MapEvents.Transport;
									Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar6 + 1;
									pWVar12 = pWVar16.klass;
									uVar2._0_1_ = (pWVar12._2).rank;
									uVar2._1_1_ = (pWVar12._2).minimumAlignment;
									uVar14 = (ulong)uVar2;
									if (uVar14 != 0) {
										piVar15 = &((pWVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
												pVVar8 = pWVar12.vtable + (*piVar15 + 4);
												goto LAB_0282c8b8;
											}
											uVar14 = uVar14 - 1;
											piVar15 = piVar15 + 4;
										} while (uVar14 != 0);
									}
									pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
									(*pVVar8.methodPtr)(pWVar16,uVar10,pSVar9,uVar7,pVVar8.method);
									return;
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar18 = Wardraft_Maps_MapDoors.NextMove(d,uVar5,iVar6,in_x3);
				if (d != null) {
					Wardraft_Maps_RollDoor.Apply(d,WVar18,uVar5,true,true,in_x6);
					d._LastPressMs_k__BackingField = uVar5;
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Clear(this.writer);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)d.id);
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Int(this.writer,uVar5);
								if (this.writer != null) {
									pSVar9 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
									pWVar16 = Wardraft_Maps_MapEvents.Transport;
									if (pWVar16 != null) {
										pWVar12 = pWVar16.klass;
										uVar3._0_1_ = (pWVar12._2).rank;
										uVar3._1_1_ = (pWVar12._2).minimumAlignment;
										uVar14 = (ulong)uVar3;
										if (uVar14 != 0) {
											piVar15 = &((pWVar12._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
													pVVar8 = pWVar12.vtable + (*piVar15 + 2);
													goto LAB_02834150;
												}
												uVar14 = uVar14 - 1;
												piVar15 = piVar15 + 4;
											} while (uVar14 != 0);
										}
										pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_02834150:
										uVar7 = (*pVVar8.methodPtr)(pWVar16,pVVar8.method);
										uVar10 = 0xaf;
										goto Wardraft_Maps_MapEvents__Send;
									}
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Maps_RollDoor_array *pWVar1;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		System_Collections_Generic_Dictionary_RollDoor__bool__o *__this_01;

		pWVar1 = func_0x02600adc(Wardraft_Maps_RollDoor___TypeInfo,0);
		this.doors = pWVar1;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
		Wardraft_Network_Items_NetWriter.ctor(__this_00);
		this.writer = __this_00;
		func_0x026009b8(&this.writer,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<RollDoor,_bool>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_bool>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<RollDoor,_bool>__ctor__);
		this.ignoring = __this_01;
		func_0x026009b8(&this.ignoring,__this_01);
		this.requestAgainAt = -1.0;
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
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_RaycastHit_array **ppUVar5;

		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,0x10);
		ppUVar5 = &Wardraft_Maps_MapDoors.groundHits;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

